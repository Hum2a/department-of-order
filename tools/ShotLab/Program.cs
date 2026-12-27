using System.Globalization;
using System.Text;
using Veyr;

namespace ShotLab;

internal static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("usage: ShotLab <shots.json> <outDir> [--only EndingId] [--frames] [--step 0.5]");
            return 2;
        }
        string input = Path.GetFullPath(args[0]);
        string outDir = Path.GetFullPath(args[1]);
        string only = null;
        bool frames = false;
        float step = .5f;
        for (int i = 2; i < args.Length; i++)
        {
            if (args[i] == "--only" && i + 1 < args.Length) only = args[++i];
            else if (args[i] == "--frames") frames = true;
            else if (args[i] == "--step" && i + 1 < args.Length) step = float.Parse(args[++i], Inv);
            else { Console.Error.WriteLine("unknown option " + args[i]); return 2; }
        }
        ShotBook book;
        try { book = Shots.Load(File.ReadAllText(input)); book.Validate(); }
        catch (Exception ex) { Console.Error.WriteLine("shot file rejected: " + ex.Message); return 3; }
        Directory.CreateDirectory(outDir);
        if (frames) Directory.CreateDirectory(Path.Combine(outDir, "frames"));
        int failed = 0;
        foreach (var ending in book.endings)
        {
            if (only != null && !string.Equals(only, ending.id, StringComparison.OrdinalIgnoreCase)) continue;
            var findings = Shots.Scan(ending, step);
            string sheet = Path.Combine(outDir, ending.id + ".sheet.svg");
            File.WriteAllText(sheet, BuildSheet(ending, findings), new UTF8Encoding(false));
            string report = BuildReport(ending, findings, step);
            File.WriteAllText(Path.Combine(outDir, ending.id + ".report.txt"), report, new UTF8Encoding(false));
            if (frames) WriteFrames(ending, outDir);
            Console.Write(report);
            Console.WriteLine($"SHOTLAB {ending.id}: {((int)Math.Floor(ending.duration / step) + 1)} samples, {findings.Count} findings -> {sheet}");
            if (findings.Count > 0) failed++;
        }
        return failed == 0 ? 0 : 1;
    }

    static string BuildReport(ShotEnding e, List<ShotFinding> findings, float step)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{e.id.ToUpperInvariant()} - {e.title}");
        sb.AppendLine($"Start: {e.feelingStart}");
        sb.AppendLine($"Turn: {e.feelingTurn}");
        sb.AppendLine($"Last: {e.feelingLast}");
        sb.AppendLine($"Moment: {e.momentTitle} - {e.moment}");
        sb.AppendLine($"Hand action: \"{e.handPrompt}\" at {e.handStart:0.0}-{e.handEnd:0.0} s (auto {e.handAuto:0.0} s, shot {e.handShot}) - {e.handMeaning}");
        sb.AppendLine($"Camera: {e.cameraStyle}");
        sb.AppendLine($"Light: {e.lightPromise}");
        sb.AppendLine("Remembered:");
        foreach (var r in e.remembered)
            sb.AppendLine($"  - {r.key}: {r.place} (shot {r.shotIndex}); {r.variants}; fallback {r.fallback}");
        sb.AppendLine("Light readout (scene pixels, before UI; target in brackets):");
        foreach (var s in e.shots)
        {
            float t = Math.Clamp(s.calmAt, s.start, s.end - .001f);
            sb.AppendLine($"  S{s.order} @ {t.ToString("0.0", Inv)} s [{(string.IsNullOrWhiteSpace(s.lighting) ? "any" : s.lighting)}]: {Shots.ReadLight(s, t).Describe()}");
            if (s.faces != null && s.faces.Length > 0)
                foreach (var fc in s.faces)
                    sb.AppendLine("     Face: " + Shots.ReadFaceCheck(e, s, fc).Describe());
            else if (!string.IsNullOrWhiteSpace(s.wideReason))
                sb.AppendLine("     Wide: \"" + s.wideReason + "\"");
            if (s.beats != null && s.beats.Length > 0)
                sb.AppendLine("     Beats: " + string.Join(" | ", s.beats.Select(b => $"{b.t.ToString("0.0", Inv)} {b.what}")));
        }
        sb.AppendLine($"Scan: every {step:0.0} s, plus each required face at the exact moment that counts; same data the sheet draws.");
        if (findings.Count == 0) sb.AppendLine("Findings: none - no hidden/cut/covered sign, remembered object or watch prop, no light promise, face below 70 px or unlit face failed.");
        else
        {
            sb.AppendLine($"Findings ({findings.Count}):");
            foreach (var f in findings) sb.AppendLine("  ! " + f.Describe());
        }
        sb.AppendLine();
        return sb.ToString();
    }

    static string T(float seconds)
    {
        int s = (int)Math.Floor(seconds);
        return $"{s / 60}:{s % 60:00}";
    }

    static string Esc(string s) => (s ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
    static string P(double v) => v.ToString("0.##", Inv);

    static List<string> Wrap(string text, int maxChars)
    {
        var lines = new List<string>();
        if (string.IsNullOrEmpty(text)) { lines.Add(""); return lines; }
        foreach (var para in text.Split('\n'))
        {
            var words = para.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string line = "";
            foreach (var w in words)
            {
                if (line.Length == 0) line = w;
                else if (line.Length + 1 + w.Length <= maxChars) line += " " + w;
                else { lines.Add(line); line = w; }
            }
            if (line.Length > 0) lines.Add(line);
        }
        if (lines.Count == 0) lines.Add("");
        return lines;
    }

    static int FaceCheckCount(ShotEnding e) => e.shots.Sum(s => s.faces == null ? 0 : s.faces.Length);
    static int WideCount(ShotEnding e) => e.shots.Count(s => (s.faces == null || s.faces.Length == 0) && !string.IsNullOrWhiteSpace(s.wideReason));

    static string BuildSheet(ShotEnding ending, List<ShotFinding> findings)
    {
        const double cols = 5;
        const double gap = 16, frameW = 416, frameH = 234, labelH = 74, headerH = 226;
        double sheetW = cols * frameW + (cols + 1) * gap;
        int count = (int)Math.Floor(ending.duration / 2f) + 1;
        int rows = (int)Math.Ceiling(count / cols);
        double gridH = rows * (frameH + labelH + gap);
        int stillCols = ending.shots.Length;
        double stillW = Math.Min(286, (sheetW - (stillCols + 1) * gap) / stillCols);
        double stillH = stillW * 9.0 / 16.0;
        double calmH = 54 + stillH + 58 + 28;
        double sheetH = headerH + 30 + gridH + 26 + calmH + 26;

        var sb = new StringBuilder();
        sb.Append($"<svg xmlns='http://www.w3.org/2000/svg' width='{P((float)sheetW)}' height='{P((float)sheetH)}' viewBox='0 0 {P((float)sheetW)} {P((float)sheetH)}' font-family='Consolas, \"Courier New\", monospace'>");
        sb.Append($"<rect width='100%' height='100%' fill='#e7dfcf'/>");
        sb.Append($"<rect x='0' y='0' width='{P((float)sheetW)}' height='{P(headerH - 10)}' fill='#14191d'/>");
        sb.Append($"<rect x='0' y='{P(headerH - 14)}' width='{P((float)sheetW)}' height='6' fill='#d3392b'/>");
        sb.Append($"<text x='{gap}' y='38' font-size='30' font-weight='700' fill='#f6ecd4'>{Esc(ending.id.ToUpperInvariant())} \u2014 {Esc(ending.title)}</text>");
        sb.Append($"<text x='{P((float)(sheetW - gap))}' y='38' text-anchor='end' font-size='14' fill='#b9ad98'>{ending.shots.Length} shots \u00b7 {ending.duration:0} s \u00b7 one picture every 2 s \u00b7 16:9</text>");
        double hy = 68;
        void HeaderLine(string label, string value, string color = "#f6ecd4")
        {
            sb.Append($"<text x='{gap}' y='{P((float)hy)}' font-size='14' fill='{color}'><tspan font-weight='700' fill='#e6b85c'>{Esc(label)}</tspan> {Esc(value)}</text>");
            hy += 23;
        }
        HeaderLine("START", ending.feelingStart);
        HeaderLine("TURN ", ending.feelingTurn);
        HeaderLine("LAST ", ending.feelingLast);
        HeaderLine("MOMENT", ending.momentTitle + " \u2014 " + ending.moment, "#f6ecd4");
        HeaderLine("HAND ", $"\"{ending.handPrompt}\" at {ending.handStart:0.0}-{ending.handEnd:0.0} s (auto {ending.handAuto:0.0} s, shot {ending.handShot}) \u2014 {ending.handMeaning}", "#f6ecd4");
        string findText = findings.Count == 0
            ? $"Auto checks: hidden/cut/covered targets, light promise, {FaceCheckCount(ending)} required face(s) >= 70 px and lit at the moment that counts; {WideCount(ending)} wide shot(s) opt out with a reason."
            : $"Auto checks: {findings.Count} finding group(s). See {ending.id}.report.txt.";
        sb.Append($"<text x='{gap}' y='{P(headerH - 28)}' font-size='13' fill='{((findings.Count == 0) ? "#9fd2b0" : "#ff9b8e")}'>{Esc(findText)}</text>");
        sb.Append($"<text x='{P((float)(sheetW - gap))}' y='{P(headerH - 28)}' text-anchor='end' font-size='12' fill='#b9ad98'>ShotLab \u00b7 visual shot sheet</text>");

        double y0 = headerH + 26;
        for (int i = 0; i < count; i++)
        {
            float t = Math.Min(ending.duration - .001f, i * 2f);
            int col = i % (int)cols, row = i / (int)cols;
            double x = gap + col * (frameW + gap);
            double y = y0 + row * (frameH + labelH + gap);
            var frame = ending.FrameAt(t);
            var issues = Shots.Analyze(ending, t);
            DrawFrame(sb, ending, t, x, y, frameW, frameH, out string clipId);
            if (issues.Count > 0)
            {
                sb.Append($"<circle cx='{P((float)(x + 18))}' cy='{P((float)(y + 18))}' r='12' fill='#c62d22' stroke='#f6ecd4' stroke-width='2'/>");
                sb.Append($"<text x='{P((float)(x + 18))}' y='{P((float)(y + 23))}' text-anchor='middle' font-size='16' font-weight='700' fill='#f6ecd4'>!</text>");
            }
            double ly = y + frameH + 8;
            var line = ending.LineAt(t);
            sb.Append($"<text x='{P((float)x)}' y='{P((float)(ly + 16))}' font-size='21' font-weight='700' fill='#942e26'>{T(t)}</text>");
            sb.Append($"<text x='{P((float)(x + frameW))}' y='{P((float)(ly + 15))}' text-anchor='end' font-size='11' fill='#6f6658'>shot {frame.order} \u00b7 {frame.end - frame.start:0} s{(frame.faces != null && frame.faces.Length > 0 ? " \u00b7 face " + frame.faces.Length : (string.IsNullOrWhiteSpace(frame.wideReason) ? "" : " \u00b7 wide"))}</text>");
            string text = line != null ? $"{line.speaker}: \"{line.text}\"" : (!string.IsNullOrWhiteSpace(ending.handPrompt) && ending.PromptAt(t) ? $"[Use] {ending.handPrompt}" : "\u2014 no spoken line \u2014");
            var wrapped = Wrap(text, 55);
            for (int k = 0; k < Math.Min(2, wrapped.Count); k++)
                sb.Append($"<text x='{P((float)x)}' y='{P((float)(ly + 36 + k * 17))}' font-size='13.5' fill='{(line != null || ending.PromptAt(t) ? "#22282c" : "#8a8174")}'>{Esc(wrapped[k])}</text>");
        }

        double calmY = y0 + rows * (frameH + labelH + gap) + 18;
        sb.Append($"<rect x='{gap}' y='{P((float)calmY)}' width='{P((float)(sheetW - 2 * gap))}' height='3' fill='#b9ad98'/>");
        sb.Append($"<text x='{gap}' y='{P((float)(calmY + 26))}' font-size='18' font-weight='700' fill='#14191d'>REDUCED MOTION \u2014 one held camera still for every shot</text>");
        sb.Append($"<text x='{P((float)(sheetW - gap))}' y='{P((float)(calmY + 26))}' text-anchor='end' font-size='12' fill='#6f6658'>camera, light, actors and sound still move; the frame holds</text>");
        double sy0 = calmY + 44;
        for (int i = 0; i < ending.shots.Length; i++)
        {
            var s = ending.shots[i];
            double x = gap + i * (stillW + gap);
            float t = Math.Clamp(s.calmAt, s.start, s.end - .001f);
            DrawFrame(sb, ending, t, x, sy0, stillW, stillH, out _);
            sb.Append($"<text x='{P((float)x)}' y='{P((float)(sy0 + stillH + 17))}' font-size='11.5' font-weight='700' fill='#22282c'>S{s.order} still @ {T(t)}</text>");
            var w = Wrap(s.title, 38);
            sb.Append($"<text x='{P((float)x)}' y='{P((float)(sy0 + stillH + 32))}' font-size='11' fill='#5c5348'>{Esc(w[0])}</text>");
        }
        sb.Append("</svg>");
        return sb.ToString();
    }

    static void DrawFrame(StringBuilder sb, ShotEnding ending, float t, double x, double y, double w, double h, out string clip)
    {
        var shot = ending.FrameAt(t);
        var cam = Shots.CameraAt(shot, t);
        var light = Shots.LightAt(shot, t);
        var faces = Shots.FacesAt(shot, t, out _, out _);
        clip = "c" + Guid.NewGuid().ToString("N").Substring(0, 8);
        double sx = w / 1280.0, sy = h / 720.0;
        sb.Append($"<g transform='translate({P((float)x)},{P((float)y)}) scale({P((float)sx)},{P((float)sy)})'>");
        sb.Append($"<clipPath id='{clip}'><rect x='0' y='0' width='1280' height='720'/></clipPath><g clip-path='url(#{clip})'>");
        var sky = light.sky;
        var top = new ShotRgb(Math.Min(1, sky.r * 1.10f + .03f), Math.Min(1, sky.g * 1.10f + .03f), Math.Min(1, sky.b * 1.10f + .03f));
        var bot = new ShotRgb(sky.r * .78f, sky.g * .78f, sky.b * .80f);
        string gid = "g" + clip;
        sb.Append($"<defs><linearGradient id='{gid}' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='{top.Hex}'/><stop offset='1' stop-color='{bot.Hex}'/></linearGradient></defs>");
        sb.Append($"<rect x='0' y='0' width='1280' height='720' fill='url(#{gid})'/>");

        // Polygons and sign text, sorted far to near.
        var items = new List<(float z, int order, string svg)>();
        var focal = (720 * .5f) / cam.tanHalf;
        int seq = 0;
        foreach (var f in faces)
        {
            float zsum = 0; bool ok = true;
            var pts = new List<(float x, float y)>();
            foreach (var p in f.pts)
            {
                if (!Shots.Project(cam, p, 1280, 720, out float px, out float py, out float pz)) { ok = false; break; }
                pts.Add((px, py)); zsum += pz;
            }
            if (!ok || pts.Count < 3) continue;
            float z = zsum / pts.Count;
            var poly = new StringBuilder();
            poly.Append("<polygon points='");
            for (int i = 0; i < pts.Count; i++) poly.Append($"{(i == 0 ? "" : " ")}{P(pts[i].x)},{P(pts[i].y)}");
            if (f.soft) poly.Append($"' fill='{f.color.Hex}' stroke='none'/>");
            else poly.Append($"' fill='{f.color.Hex}' stroke='#000000' stroke-opacity='0.10' stroke-width='0.8'/>");
            items.Add((z, seq++, poly.ToString()));
        }
        foreach (var thing in shot.things)
        {
            if (thing.type != "sign") continue;
            var st = Shots.StateAt(thing, t);
            if (!st.visible) continue;
            if (!Shots.Project(cam, new ShotVec(st.x, st.y, st.z), 1280, 720, out float cx, out float cy, out float depth)) continue;
            float yaw = thing.yaw * (float)Math.PI / 180f;
            var right = new ShotVec((float)Math.Cos(yaw), 0, -(float)Math.Sin(yaw));
            var c = new ShotVec(st.x, st.y, st.z);
            float halfW = st.w * .5f, halfH = st.h * .5f;
            if (!Shots.Project(cam, c + right * halfW + new ShotVec(0, halfH, 0), 1280, 720, out float rx, out float ry, out float rz) || rz <= .05f) continue;
            float pxW = Math.Abs(rx - cx) * 2f;
            float pxH = halfH / depth * focal * 2f;
            if (pxW <= 1 || pxH <= 1) continue;
            var lines = (thing.text ?? "").Split('\n');
            int longest = Math.Max(1, lines.Max(l => l.Length));
            float fs = Math.Min(pxH * .86f / lines.Length, pxW * .88f / (longest * .62f));
            if (fs < 3) fs = 3;
            var tx = new StringBuilder();
            tx.Append($"<text x='{P(cx)}' y='{P(cy)}' text-anchor='middle' font-family='Consolas, \"Courier New\", monospace' font-weight='700' font-size='{P(fs)}' fill='{(string.IsNullOrWhiteSpace(thing.ink) ? "#f6ecd4" : thing.ink)}'>");
            float lh = fs * 1.08f;
            float startY = cy - (lines.Length - 1) * lh * .5f;
            for (int i = 0; i < lines.Length; i++)
                tx.Append($"<tspan x='{P(cx)}' y='{P(startY + i * lh)}' dominant-baseline='central'>{Esc(lines[i])}</tspan>");
            tx.Append("</text>");
            items.Add((depth - .03f, seq++, tx.ToString()));
        }
        foreach (var it in items.OrderByDescending(q => q.z).ThenBy(q => q.order)) sb.Append(it.svg);

        sb.Append("<polygon points='0,0 1280,0 1280,40 0,52' fill='#050608'/>");
        sb.Append("<polygon points='0,52 1280,40 1280,44 0,56' fill='#d3392b'/>");
        sb.Append("<polygon points='0,650 1280,632 1280,720 0,720' fill='#050608'/>");
        sb.Append("<polygon points='0,646 1280,628 1280,636 0,654' fill='#d3392b'/>");
        sb.Append("<text x='1248' y='30' text-anchor='end' font-size='14' fill='#b8b0a4'>E Next   Tab Skip scene</text>");
        bool prompt = ending.PromptAt(t);
        if (prompt)
        {
            sb.Append("<rect x='430' y='560' width='420' height='42' fill='#101b22' stroke='#a92c22' stroke-width='3'/>");
            sb.Append("<rect x='432' y='562' width='42' height='38' fill='#f6ecd4'/>");
            sb.Append("<text x='453' y='588' text-anchor='middle' font-size='24' font-weight='700' fill='#942e26'>E</text>");
            sb.Append($"<text x='488' y='588' font-size='21' font-weight='700' fill='#f6ecd4'>{Esc(ending.handPrompt)}</text>");
        }
        var line = ending.LineAt(t);
        if (line != null)
        {
            sb.Append("<rect x='4' y='528' width='112' height='184' fill='#15262e' stroke='#d3392b' stroke-width='5'/>");
            sb.Append("<circle cx='60' cy='580' r='25' fill='#c99772'/><rect x='28' y='608' width='64' height='62' fill='#35506b'/>");
            sb.Append("<polygon points='30,628 60,610 90,628 90,650 30,650' fill='#b32d22'/>");
            sb.Append("<rect x='4' y='672' width='112' height='40' fill='#c62d22'/>");
            string shortName = line.speaker.Replace("Director ", "").Replace("Veyr ", "");
            sb.Append($"<text x='60' y='697' text-anchor='middle' font-size='11' font-weight='700' fill='#f6ecd4'>{Esc(shortName.ToUpperInvariant())}</text>");
            sb.Append("<rect x='118' y='654' width='1030' height='54' fill='#1b2025' stroke='#f6ecd4' stroke-width='2'/>");
            sb.Append("<rect x='118' y='654' width='224' height='54' fill='#c62d22'/>");
            sb.Append($"<text x='134' y='688' font-size='20' font-weight='700' fill='#f6ecd4'>{Esc(line.speaker.ToUpperInvariant())}</text>");
            var wrapped = Wrap(line.text, 60);
            for (int i = 0; i < Math.Min(2, wrapped.Count); i++)
                sb.Append($"<text x='360' y='{(wrapped.Count == 1 ? 686 : 674 + i * 21)}' font-size='20' font-weight='700' fill='#f6ecd4'>{Esc(wrapped[i])}</text>");
        }
        sb.Append("</g></g>");
    }

    static string SingleFrameSvg(ShotEnding ending, float t)
    {
        var sb = new StringBuilder();
        sb.Append("<svg xmlns='http://www.w3.org/2000/svg' width='1280' height='720' viewBox='0 0 1280 720' font-family='Consolas, \"Courier New\", monospace'>");
        DrawFrame(sb, ending, t, 0, 0, 1280, 720, out _);
        sb.Append("</svg>");
        return sb.ToString();
    }

    static void WriteFrames(ShotEnding ending, string outDir)
    {
        string dir = Path.Combine(outDir, "frames");
        Directory.CreateDirectory(dir);
        int count = (int)Math.Floor(ending.duration / 2f) + 1;
        for (int i = 0; i < count; i++)
        {
            float t = Math.Min(ending.duration - .001f, i * 2f);
            File.WriteAllText(Path.Combine(dir, $"{ending.id}-{T(t).Replace(":", "")}.svg"), SingleFrameSvg(ending, t), new UTF8Encoding(false));
        }
        foreach (var shot in ending.shots)
        {
            float t = Math.Clamp(shot.calmAt, shot.start, shot.end - .001f);
            File.WriteAllText(Path.Combine(dir, $"{ending.id}-still-{shot.order}.svg"), SingleFrameSvg(ending, t), new UTF8Encoding(false));
        }
    }
}
