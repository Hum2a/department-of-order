using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Veyr;

namespace CoreFuzz;

internal static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly JsonSerializerOptions JsonOpts = new() { IncludeFields = true };

    static string FindRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Assets", "DepartmentOfOrder", "Core", "Shift.cs")))
                    return dir.FullName;
                dir = dir.Parent;
            }
        }
        throw new InvalidOperationException("Repository root not found");
    }
    static readonly string Root = FindRoot();
    static string Res(string name) => Path.Combine(Root, "Assets", "DepartmentOfOrder", "Content", "Resources", name);
    static string Json(string name) => File.ReadAllText(Res(name));

    sealed class Finding
    {
        public string Severity, Area, Example, Detail, Fix;
    }
    static readonly List<Finding> Findings = new();
    static void AddFinding(string severity, string area, string example, string detail, string fix)
        => Findings.Add(new Finding { Severity = severity, Area = area, Example = example, Detail = detail, Fix = fix });

    // ---------- shared helpers ----------
    static string Sig(Shift s) => string.Join("|", s.Seed, s.Legacy, s.Biscuits, s.Day, s.Tape, s.Grade, s.Rank,
        s.Credits, s.Stability, s.Loyalty, s.Services, s.Tension, s.Trust, s.Ceremony, s.Works, s.Ledger,
        s.Standing, s.SponsorId, s.Hungry, s.Sulk, s.Empty, s.Commend, s.Found, s.Sheets, s.Cases, s.Signed,
        s.Minutes, s.Clock, s.Street, s.Outcome, s.Position, s.Local, s.StartIndex, s.Yesterday, s.Quota,
        string.Join(",", Enumerable.Range(1, 10).Select(d => s.Has(d) ? "1" : "0")));

    static string Invariant(Shift s, Book b)
    {
        if (s.Day < 1 || s.Day > b.DayCount) return "Day out of range " + s.Day;
        foreach (var (name, v) in new[] { ("Stability", s.Stability), ("Loyalty", s.Loyalty), ("Services", s.Services), ("Tension", s.Tension), ("Trust", s.Trust), ("Ceremony", s.Ceremony), ("Works", s.Works), ("Ledger", s.Ledger) })
            if (v < 0 || v > 100) return name + " out of 0..100: " + v;
        if (s.Credits < 0) return "Credits negative: " + s.Credits;
        if (s.Grade < 0 || s.Grade > 2) return "Grade out of range: " + s.Grade;
        if (s.Cases < 0 || s.Cases > s.Quota) return "Cases out of range: " + s.Cases;
        if (s.Position < 0 || s.Position > b.cards.Length || s.Tape.Length != s.Position) return "Position/Tape mismatch";
        if (s.Commend.Length > s.Day || (s.Local == 0 && s.Commend.Length > s.Day - 1)) return "Commend ahead of shift: " + s.Commend.Length + " day " + s.Day + " local " + s.Local;
        if (s.Found < 0 || (s.Found >> s.Day) != 0) return "Found ahead of shift: " + s.Found + " day " + s.Day;
        if (s.Sheets != System.Numerics.BitOperations.PopCount((uint)s.Found)) return "Sheets mismatch";
        if (s.Hungry < 0 || s.Hungry > Math.Max(0, s.Day - 1)) return "Hungry out of range: " + s.Hungry;
        if (s.Tape.Any(ch => ch < '0' || ch > '2')) return "Tape has illegal digit";
        if (s.Signed && s.Cases != s.Quota) return "Signed before quota";
        if (s.Day < b.DayCount || !s.Signed) { if (s.Outcome != Ending.Pending) return "Outcome before day 10 signed"; }
        else if (s.Outcome == Ending.Pending) return "Outcome pending after day 10 signed";
        return null;
    }

    static void Fail(ref int fails, ref string first, string msg)
    {
        fails++;
        first ??= msg;
    }

    // ---------- save mirror of Assets/DepartmentOfOrder/Content/Records.cs (which uses Unity JsonUtility) ----------
    sealed class RecordDto
    {
        public int version, seed, day, found;
        public string tape, rank, last, commend;
    }
    static string Checkpoint(Book b, Shift s) => s.Position == 0 ? "start" : s.Local == 0 ? $"{s.Day}/opening" : $"{s.Day}/{b.cards[s.Position - 1].id}/{s.Tape[s.Position - 1]}";

    static string MirrorSave(Book b, Shift s)
    {
        int version = s.Legacy ? 2 : s.Biscuits ? 6 : s.Found != 0 ? 5 : s.Commend.Length > 0 ? 4 : 3;
        return JsonSerializer.Serialize(new RecordDto
        {
            version = version, seed = s.Seed, day = s.Day, found = s.Found, tape = s.Tape, rank = s.Rank,
            last = Checkpoint(b, s), commend = s.Commend,
        }, JsonOpts);
    }

    static Shift MirrorRead(Book b, string json)
    {
        var r = JsonSerializer.Deserialize<RecordDto>(json, JsonOpts);
        if (r == null || r.version < 1 || r.version > 6 || (r.version == 1 && r.day != 1) || r.day < 1 || r.day > b.DayCount)
            throw new FormatException("Unsupported save");
        var s = Office.Replay(b, r.seed, r.tape, r.version < 3 && r.day > 1, r.version > 3 ? r.commend : "", r.version == 6);
        if (r.day == s.Day + 1 && s.Signed) s = Office.Advance(b, s, new StartShift(r.day)).State;
        if (r.found != 0) s = Office.Restore(s, r.found);
        int i = s.Position - 1;
        string expected = i < 0 ? "start" : s.Local == 0 ? $"{s.Day}/opening" : $"{s.Day}/{b.cards[i].id}/{r.tape[i]}";
        if (s.Day != r.day || s.Rank != r.rank || r.last != expected) throw new FormatException("Incomplete record");
        return s;
    }

    static int Hash(int a, int b, int c) => unchecked(a * 73856093 ^ b * 19349663 ^ c * 83492791);

    static List<int> LegalIndices(Book b, Shift s, Card c)
    {
        var list = new List<int>();
        for (int i = 0; i < c.options.Length; i++)
            if (Office.File(b, s, new FileDecision(c.id, i)).Accepted) list.Add(i);
        return list;
    }

    static (string tape, string commend, int[] foundDays) GenerateCampaign(Book b, int seed, int policySalt, bool awards, bool pickups, bool legacy,
        List<Shift> prefixStates = null)
    {
        var rng = new Random(Hash(seed, policySalt, legacy ? 7 : 3));
        var s = new Shift(seed, legacy, true);
        var sb = new StringBuilder();
        var found = 0;
        for (int guard = 0; guard < 500 && s.Outcome == Ending.Pending; guard++)
        {
            if (s.Signed)
            {
                s = Office.Advance(b, s, new StartShift(s.Day + 1)).State;
                continue;
            }
            var c = b.cards[s.Position];
            var legal = LegalIndices(b, s, c);
            int pick = legal[rng.Next(legal.Count)];
            s = Office.File(b, s, new FileDecision(c.id, pick)).State;
            sb.Append((char)('0' + pick));
            prefixStates?.Add(s);
            if (s.Signed && (s.Day == b.DayCount || s.Outcome != Ending.Pending)) break;
            if (awards && !s.Signed && !legacy && s.Cases == (s.Day == 1 ? 4 : 2) && s.Commend.Length < s.Day)
            {
                int g = rng.Next(3);
                var ar = Office.Award(s, g);
                if (ar.Accepted) s = ar.State;
            }
            if (pickups && !s.Has(s.Day) && rng.Next(2) == 0)
            {
                var pr = Office.PickUp(s);
                if (pr.Accepted) { s = pr.State; found |= 1 << (s.Day - 1); }
            }
        }
        return (sb.ToString(), s.Commend, Array.Empty<int>());
    }

    // ---------- Section 1: damaged histories ----------
    static void DamagedHistories(Book book, StringBuilder sb)
    {
        sb.AppendLine("== 1. Damaged histories (Office.Replay / Restore / save mirror) ==");
        int checks = 0, fails = 0; string firstFail = null;
        void Expect(bool ok, string msg) { checks++; if (!ok) Fail(ref fails, ref firstFail, msg); }

        var prefix = new List<Shift>();
        var gen = GenerateCampaign(book, 391, 11, awards: false, pickups: false, legacy: false, prefixStates: prefix);
        string tape = gen.tape;
        Expect(tape.Length == 76, "generated tape length " + tape.Length);
        Expect(prefix.Count == 76, "prefix state count " + prefix.Count);

        // null / too long
        Expect(ThrowsFormat(() => Office.Replay(book, 391, null)), "null tape accepted");
        Expect(ThrowsFormat(() => Office.Replay(book, 391, tape + "0")), "77-char tape accepted");
        Expect(ThrowsFormat(() => Office.Replay(book, 391, new string('0', 500))), "500-char tape accepted");

        // every truncation is accepted and equals the sequential state
        int truncOk = 0, truncBad = 0;
        for (int k = 0; k <= 76; k++)
        {
            checks++;
            try
            {
                var s = Office.Replay(book, 391, tape.Substring(0, k));
                if (Sig(s) != (k == 0 ? Sig(new Shift(391)) : Sig(prefix[k - 1]))) { truncBad++; Fail(ref fails, ref firstFail, "truncated replay mismatch at " + k); }
                else truncOk++;
            }
            catch (Exception ex) { truncBad++; Fail(ref fails, ref firstFail, "truncated replay " + k + " threw " + ex.GetType().Name); }
        }
        sb.AppendLine($"Truncated histories: 77 prefixes, {truncOk} match the sequential state, {truncBad} mismatches/exceptions.");

        // illegal digits at every position
        const string illegal = " /:;<>?@AZaz_-\u00e9\uFF13";
        int illegalRejected = 0, illegalAccepted = 0, illegalCrash = 0;
        for (int pos = 0; pos < tape.Length; pos++)
        foreach (char ch in illegal)
        {
            checks++;
            string mutated = tape.Substring(0, pos) + ch + tape.Substring(pos + 1);
            try
            {
                var s = Office.Replay(book, 391, mutated);
                illegalAccepted++;
                var inv = Invariant(s, book);
                if (inv != null) { illegalCrash++; Fail(ref fails, ref firstFail, "accepted illegal digit produced invalid state: " + inv); }
            }
            catch (FormatException) { illegalRejected++; }
            catch (Exception ex) { illegalCrash++; Fail(ref fails, ref firstFail, $"illegal digit '{ch}' at {pos} threw {ex.GetType().Name}"); }
        }
        sb.AppendLine($"Illegal digit substitutions: {illegalRejected} rejected with FormatException, {illegalAccepted} accepted (legal states), {illegalCrash} other exceptions/bad states.");

        // wrong seed
        int wrongAccepted = 0, wrongRejected = 0, wrongCrash = 0; int firstAcceptedSeed = -1; string firstAcceptedOutcome = "";
        for (int seed = 0; seed < 1000; seed++)
        {
            if (seed == 391) continue;
            checks++;
            try
            {
                var s = Office.Replay(book, seed, tape);
                var inv = Invariant(s, book);
                if (inv != null) { wrongCrash++; Fail(ref fails, ref firstFail, "wrong seed invalid state " + inv); continue; }
                if (firstAcceptedSeed < 0) { firstAcceptedSeed = seed; firstAcceptedOutcome = $"{s.Outcome}, rank {s.Rank}, credits {s.Credits}"; }
                wrongAccepted++;
            }
            catch (FormatException) { wrongRejected++; }
            catch (Exception ex) { wrongCrash++; Fail(ref fails, ref firstFail, "wrong seed threw " + ex.GetType().Name); }
        }
        sb.AppendLine($"Wrong seed on the unchanged 76-char tape: {wrongAccepted}/999 other seeds accepted as a different valid campaign (first: seed {firstAcceptedSeed} -> {firstAcceptedOutcome}), {wrongRejected} rejected (FormatException), {wrongCrash} crashes. Core has no checksum binding seed to tape.");

        // commend: bonuses ahead of days reached / illegal chars / legacy
        int commendChecks = 0, commendFails = 0;
        for (int k = 0; k <= 76; k++)
        {
            // day/local at prefix k from sequential prefix states
            int day, local;
            if (k == 0) { day = 1; local = 0; }
            else { var st = prefix[k - 1]; day = st.Day; local = st.Local; }
            for (int len = 0; len <= 10; len++)
            {
                string com = new string('2', len);
                bool expectedReject = len > day || (len == day && local == 0);
                commendChecks++;
                bool rejected = false; string err = null; Shift got = null;
                try { got = Office.Replay(book, 391, tape.Substring(0, k), false, com, true); }
                catch (FormatException) { rejected = true; }
                catch (Exception ex) { commendFails++; Fail(ref fails, ref firstFail, $"commend len {len} k {k} threw {ex.GetType().Name}"); continue; }
                if (rejected != expectedReject) { commendFails++; Fail(ref fails, ref firstFail, $"commend len {len} at k {k} (day {day}, local {local}): rejected={rejected}, expected={expectedReject}"); }
                if (got != null)
                {
                    var inv = Invariant(got, book);
                    if (inv != null) { commendFails++; Fail(ref fails, ref firstFail, "commend accepted state invalid: " + inv); }
                }
            }
        }
        checks += commendChecks;
        Expect(commendFails == 0, "commend ahead cases failed " + commendFails);
        foreach (string bad in new[] { "3", "a", " ", "-", "1a", "2x", "\uFF12" })
        {
            checks++;
            if (!ThrowsFormat(() => Office.Replay(book, 391, tape.Substring(0, 13), false, bad, true))) { fails++; firstFail ??= "bad commend accepted: " + bad; }
        }
        if (!ThrowsFormat(() => Office.Replay(book, 391, tape.Substring(0, 13), true, "2", true))) { checks++; fails++; firstFail ??= "legacy + commend accepted"; }
        else checks++;
        if (!ThrowsFormat(() => Office.Replay(book, 391, tape.Substring(0, 13), true, "2", true))) { checks++; fails++; firstFail ??= "legacy + commend accepted (2)"; }
        sb.AppendLine($"Commend records: {commendChecks} prefix/length combinations matched the exact rule reject iff length > Day or (length == Day && Local == 0); illegal chars and legacy+commend rejected; {commendFails} anomalies.");

        // impossible carbon sheets
        int carbonChecks = 0, carbonFails = 0;
        foreach (int k in new[] { 0, 5, 12, 13, 25, 40, 63, 76 })
        {
            var st = k == 0 ? new Shift(391) : prefix[k - 1];
            int day = st.Day;
            for (int found = -5; found < 2100; found++)
            {
                carbonChecks++;
                bool shouldAccept = found >= 0 && (found >> day) == 0;
                bool accepted = false; Shift got = null;
                try { got = Office.Restore(st, found); accepted = true; }
                catch (FormatException) { }
                catch (Exception ex) { carbonFails++; Fail(ref fails, ref firstFail, "Restore threw " + ex.GetType().Name + " for " + found); continue; }
                if (accepted != shouldAccept) { carbonFails++; Fail(ref fails, ref firstFail, $"Restore found={found} day={day}: accepted={accepted}, expected={shouldAccept}"); }
                if (accepted && (got.Found != found || SigNoFound(got) != SigNoFound(st))) { carbonFails++; Fail(ref fails, ref firstFail, "Restore changed other state for found " + found); }
            }
        }
        checks += carbonChecks;
        sb.AppendLine($"Impossible carbon sheets: {carbonChecks} Restore(state, found) values across 8 states; exact accept iff 0 <= found < 2^Day; {carbonFails} mismatches; accepted restores changed only Found.");

        // Wrong seed in a Records-style save (uses the mirror's rank/last guard as well as Core).
        var finState0 = Office.Replay(book, 391, tape, false, "", true);
        string finJson0 = MirrorSave(book, finState0);
        int seedAcc = 0, seedRej = 0, seedBad = 0; int seedFirst = -1;
        for (int seed = 0; seed < 1000; seed++)
        {
            if (seed == 391) continue;
            var rec = JsonSerializer.Deserialize<RecordDto>(finJson0, JsonOpts);
            rec.seed = seed;
            try { var back = MirrorRead(book, JsonSerializer.Serialize(rec, JsonOpts)); seedAcc++; if (seedFirst < 0) seedFirst = seed; if (Invariant(back, book) != null) seedBad++; }
            catch (FormatException) { seedRej++; }
            catch (Exception) { seedBad++; }
        }
        sb.AppendLine($"Wrong seed in the Records save mirror (rank/last guards active): {seedAcc}/999 accepted, {seedRej} rejected, {seedBad} bad states; first accepted seed {seedFirst}. Save has no checksum over seed/tape.");
        if (seedAcc > 0 || wrongAccepted > 0)
            AddFinding("Low", "Wrong seed accepted (no integrity check)", $"finished seed-391 tape + seed {seedFirst} (Records mirror) / any other seed (Core Replay)",
                $"Core Replay accepted {wrongAccepted}/999 other seeds on the same tape; with the Records rank/last guards {seedAcc}/999 were still accepted as a different valid campaign (e.g. seed {seedFirst}). No crash or invalid state, but a corrupted seed silently changes the campaign.",
                "If tamper/corruption detection is wanted, add a versioned checksum over seed|tape|commend|found|rank to Record (or reject mismatched checksum).");

        // random Replay fuzz
        var rng = new Random(12345);
        const string alphabet = "0123456789abzAZ /:;-\u00e9";
        int fuzz = 0, fuzzRejected = 0, fuzzAccepted = 0;
        for (int t = 0; t < 4000; t++)
        {
            string t2 = null;
            if (rng.Next(50) != 0)
            {
                int len = rng.Next(0, 82);
                var chars = new char[len];
                for (int i = 0; i < len; i++) chars[i] = rng.Next(3) == 0 ? alphabet[rng.Next(alphabet.Length)] : (char)('0' + rng.Next(3));
                t2 = new string(chars);
            }
            string com = null;
            if (rng.Next(20) != 0)
            {
                int len = rng.Next(0, 13);
                var chars = new char[len];
                for (int i = 0; i < len; i++) chars[i] = rng.Next(10) == 0 ? alphabet[rng.Next(alphabet.Length)] : (char)('0' + rng.Next(3));
                com = new string(chars);
            }
            bool legacy = rng.Next(4) == 0, biscuits = rng.Next(2) == 0;
            int seed = rng.Next(5) == 0 ? rng.Next(int.MinValue, int.MaxValue) : rng.Next(0, 1000);
            checks++; fuzz++;
            try
            {
                var s = Office.Replay(book, seed, t2, legacy, com, biscuits);
                fuzzAccepted++;
                var inv = Invariant(s, book);
                if (inv != null) { fails++; firstFail ??= "random replay accepted invalid state: " + inv + " tape=" + t2 + " com=" + com; }
            }
            catch (FormatException) { fuzzRejected++; }
            catch (Exception ex) { fails++; firstFail ??= $"random replay threw {ex.GetType().Name} for tape='{t2}' commend='{com}' legacy={legacy} biscuits={biscuits}: {ex.Message}"; }
        }
        sb.AppendLine($"Random Replay histories: {fuzz} cases ({fuzzAccepted} accepted legal, {fuzzRejected} FormatException, {fails} non-FormatException).");

        // Records-mirror version flags on a fixed finished save
        var fin = Office.Replay(book, 391, tape, false, "", true);
        string baseJson = MirrorSave(book, fin);
        int verTried = 0, verOk = 0, verUnexpected = 0, verAccepted = 0, verRejected = 0;
        var verDetail = new List<string>();
        for (int version = -1; version <= 8; version++)
        {
            var rec = JsonSerializer.Deserialize<RecordDto>(baseJson, JsonOpts);
            rec.version = version; verTried++;
            string js = JsonSerializer.Serialize(rec, JsonOpts);
            try { MirrorRead(book, js); verAccepted++; if (version < 1 || version > 6) { verUnexpected++; fails++; firstFail ??= "out-of-range version accepted: " + version; } else verOk++; }
            catch (FormatException) { verRejected++; verOk++; }
            catch (Exception ex) { verUnexpected++; fails++; firstFail ??= $"version {version} threw {ex.GetType().Name}"; continue; }
            verDetail.Add($"v{version}:{(version >= 1 && version <= 6 ? "ok" : "range-error")}");
        }
        sb.AppendLine($"Save-mirror version flags on a finished save: {verTried} versions tested ({verAccepted} accepted as a valid state, {verRejected} rejected with FormatException, {verUnexpected} unexpected/crash). Out-of-range versions -1,0,7,8 rejected.");

        if (fails > 0)
            AddFinding("Medium", "Damaged history", firstFail ?? "see anomalies", $"{fails} history checks failed out of {checks}.", "Fix Replay/validators as indicated.");
        sb.AppendLine($"History checks: {checks}, failures: {fails}{(firstFail != null ? " (first: " + firstFail + ")" : "")}.");
        sb.AppendLine();
    }

    static string SigNoFound(Shift s) => string.Join("|", s.Seed, s.Legacy, s.Biscuits, s.Day, s.Tape, s.Grade, s.Credits, s.Stability, s.Loyalty, s.Services, s.Tension, s.Trust, s.Ceremony, s.Works, s.Ledger, s.Hungry, s.Commend, s.Cases, s.Signed, s.Minutes, s.Outcome, s.Position);

    static bool ThrowsFormat(Action a)
    {
        try { a(); return false; }
        catch (FormatException) { return true; }
    }

    // ---------- Section 2: legal-campaign invariants and save every step ----------
    static void CampaignInvariants(Book book, StringBuilder sb)
    {
        sb.AppendLine("== 2. Legal campaign invariants, save/reload at every step ==");
        int checks = 0, fails = 0; string firstFail = null;
        void Expect(bool ok, string msg) { checks++; if (!ok) Fail(ref fails, ref firstFail, msg); }

        var visited = new HashSet<string>();
        int campaigns = 0, stepsSaved = 0, awardsApplied = 0, pickupsTaken = 0, advances = 0, legalOptionsTested = 0, rejects = 0;
        var messages = new Dictionary<string, int>();
        int maxCredits = 0;
        int saveMismatches = 0; string firstSaveMismatch = null; int saveMismatchLegacyDay1 = 0; int otherSaveMismatches = 0;

        void VerifySave(Book b, Shift s, string where)
        {
            string js = MirrorSave(b, s);
            stepsSaved++;
            try
            {
                var back = MirrorRead(b, js);
                if (Sig(back) != Sig(s))
                {
                    saveMismatches++;
                    if (s.Legacy && s.Day == 1) saveMismatchLegacyDay1++; else otherSaveMismatches++;
                    firstSaveMismatch ??= $"where={where} seed={s.Seed} day={s.Day} local={s.Local} version={JsonSerializer.Deserialize<RecordDto>(js, JsonOpts).version} original legacy={s.Legacy} reloaded legacy={back.Legacy} credits {s.Credits}->{back.Credits} tape={s.Tape}";
                }
            }
            catch (Exception ex)
            {
                Expect(false, $"save/reload threw {ex.GetType().Name} at {where}: {ex.Message}");
            }
        }

        for (int ci = 0; ci < 256; ci++)
        {
            int seed = ci < 4 ? new[] { 391, 1607, 4871, 9031 }[ci] : ci < 250 ? ci : ci == 250 ? int.MinValue : ci == 251 ? int.MaxValue : ci == 252 ? -1 : ci == 253 ? 123456789 : ci == 254 ? -999999 : 0;
            bool legacy = ci >= 236 && ci < 250;
            bool awards = !legacy && ci < 220 || ci >= 250 && ci < 254;
            bool pickups = ci < 230 || ci >= 254;
            if (ci == 254) awards = false; // deterministic no-award modern campaign
            var rng = new Random(Hash(seed, ci, legacy ? 13 : 5));
            var s = new Shift(seed, legacy, true);
            campaigns++;
            Expect(Invariant(s, book) == null, "initial invariant " + Invariant(s, book));
            VerifySave(book, s, "start");
            for (int guard = 0; guard < 500 && s.Outcome == Ending.Pending; guard++)
            {
                if (s.Signed)
                {
                    var adv = Office.Advance(book, s, new StartShift(s.Day + 1));
                    Expect(adv.Accepted, "Advance refused at signed day " + s.Day);
                    if (!adv.Accepted) break;
                    s = adv.State; advances++;
                    var inv = Invariant(s, book);
                    Expect(inv == null, "after Advance: " + inv);
                    VerifySave(book, s, "advance");
                    continue;
                }
                var c = book.cards[s.Position];
                var legal = new List<int>();
                for (int i = 0; i < c.options.Length; i++)
                {
                    var opt = c.options[i];
                    var r = Office.File(book, s, new FileDecision(c.id, i));
                    legalOptionsTested++;
                    bool expectedAccept = s.Grade >= opt.rank && opt.cost <= s.Credits;
                    Expect(r.Accepted == expectedAccept, $"File acceptance mismatch card {c.id} opt {i}");
                    if (!r.Accepted)
                    {
                        rejects++; messages[r.Message] = messages.GetValueOrDefault(r.Message) + 1;
                        Expect(r.State == s || Sig(r.State) == Sig(s), "rejected File changed state");
                        Expect(r.Id == null, "rejected File has id");
                        continue;
                    }
                    legal.Add(i);
                    var next = r.State;
                    Expect(r.Id == $"{s.Day}/{c.id}/{i}", "accepted File id " + r.Id);
                    Expect(next.Position == s.Position + 1 && next.Tape == s.Tape + i, "Tape/Position after File");
                    Expect(next.Seed == s.Seed && next.Legacy == s.Legacy && next.Biscuits == s.Biscuits, "identity after File");
                    var inv = Invariant(next, book);
                    Expect(inv == null, $"after File {c.id}/{i}: " + inv);
                    Expect(next.Flag(book, c.id) == i, "Flag after File");
                    ExpectedForecastExercise(book, r, next, c, i);
                }
                Expect(legal.Count > 0, $"no legal choice on {c.id} day {s.Day}");
                if (legal.Count == 0) break;
                // narrative helpers on the current state
                try { string ctx = book.Context(s); Expect(ctx != null, "Context null"); } catch (Exception ex) { Expect(false, "Context threw " + ex.GetType().Name + " on " + c.id); }
                if (book.calendar != null && s.Day >= 1 && s.Day <= book.DayCount)
                {
                    try { string h = book.Headline(s, s.Day); string e = book.Encounter(s, s.Day); Expect(!string.IsNullOrEmpty(h) && !string.IsNullOrEmpty(e), "empty headline/encounter"); }
                    catch (Exception ex) { Expect(false, "Headline/Encounter threw " + ex.GetType().Name + " day " + s.Day + " pos " + s.Position); }
                }
                int pick = legal[rng.Next(legal.Count)];
                var res = Office.File(book, s, new FileDecision(c.id, pick));
                Expect(res.Accepted, "chosen legal option refused");
                s = res.State;
                visited.Add($"{c.id}/{pick}");
                if (s.Credits > maxCredits) maxCredits = s.Credits;
                var inv2 = Invariant(s, book);
                Expect(inv2 == null, "after chosen File: " + inv2);
                VerifySave(book, s, "file");
                if (s.Signed && s.Day >= book.DayCount) break;
                if (awards && !s.Signed && !s.Legacy && s.Cases == (s.Day == 1 ? 4 : 2) && s.Commend.Length < s.Day)
                {
                    int g = rng.Next(3);
                    var before = s;
                    var ar = Office.Award(s, g);
                    if (ar.Accepted)
                    {
                        s = ar.State; awardsApplied++;
                        Expect(s.Commend == before.Commend + (char)('0' + g), "Award commend append");
                        Expect(s.Credits == before.Credits && s.Stability == before.Stability && s.Loyalty == before.Loyalty &&
                               s.Services == before.Services && s.Tension == before.Tension && s.Trust == before.Trust &&
                               s.Outcome == before.Outcome && s.Tape == before.Tape && s.Day == before.Day, "Award changed non-commend state");
                        var again = Office.Award(s, g);
                        Expect(!again.Accepted && again.State == s, "second Award same day accepted");
                        var inv = Invariant(s, book);
                        Expect(inv == null, "after Award: " + inv);
                        VerifySave(book, s, "award");
                    }
                    else Expect(false, "Award refused at duty slot");
                }
                if (pickups && !s.Has(s.Day) && rng.Next(2) == 0)
                {
                    var before = s;
                    var pr = Office.PickUp(s);
                    if (pr.Accepted)
                    {
                        s = pr.State; pickupsTaken++;
                        Expect(!before.Has(before.Day) && s.Has(s.Day) && s.Sheets == before.Sheets + 1, "PickUp sheet accounting");
                        Expect(s.SignatureExceptFound(before), "PickUp changed more than Found");
                        var again = Office.PickUp(s);
                        Expect(!again.Accepted && again.State == s, "second PickUp same day accepted");
                        var inv = Invariant(s, book);
                        Expect(inv == null, "after PickUp: " + inv);
                        VerifySave(book, s, "pickup");
                    }
                }
            }
            Expect(s.Outcome != Ending.Pending, "campaign ended Pending seed " + seed);
            if (s.Outcome == Ending.Pending) continue;
            // full replay after all steps including Found
            var replay = Office.Replay(book, seed, s.Tape, s.Legacy, s.Commend, s.Biscuits);
            var back2 = Office.Restore(replay, s.Found);
            Expect(Sig(back2) == Sig(s), "final Replay+Restore mismatch seed " + seed);
            var replay2 = Office.Restore(Office.Replay(book, seed, s.Tape, s.Legacy, s.Commend, s.Biscuits), s.Found);
            Expect(Sig(replay2) == Sig(back2), "Replay non-deterministic");
            // final state rejects Advance/further File
            Expect(!Office.Advance(book, s, new StartShift(s.Day + 1)).Accepted, "Advance after day 10 accepted");
            var dummy = book.cards[^1].id;
            Expect(!Office.File(book, s, new FileDecision(dummy, 0)).Accepted, "File after finish accepted");
        }

        // explicit API rejection checks
        var fresh = new Shift(391);
        var adv0 = Office.Advance(book, fresh, new StartShift(2));
        Expect(!adv0.Accepted && adv0.State == fresh && adv0.Message == "office.cannot-open", "Advance before signed accepted");
        Expect(!Office.Award(fresh, 1).Accepted, "Award at start accepted");
        Expect(!Office.File(book, fresh, new FileDecision("report", 0)).Accepted, "File report at start accepted");
        Expect(!Office.File(book, fresh, new FileDecision("arrival", -1)).Accepted, "negative index accepted");
        Expect(!Office.File(book, fresh, new FileDecision("arrival", 2)).Accepted, "index >= options accepted");
        Expect(!Office.File(book, fresh, new FileDecision("nope", 0)).Accepted, "wrong card id accepted");
        Expect(!Office.File(book, fresh, new FileDecision(null, 0)).Accepted, "null card id accepted");
        var first = Office.File(book, fresh, new FileDecision("arrival", 0));
        Expect(first.Accepted, "arrival option 0 refused");
        Expect(!Office.Award(first.State, -1).Accepted && !Office.Award(first.State, 3).Accepted, "Award grade out of range accepted");
        Expect(Office.Award(first.State, 0).Accepted, "Award grade 0 after first card refused");
        Expect(!Office.Award(new Shift(391, legacy: true), 0).Accepted, "Award on legacy state accepted");

        // report before quota / higher rank / insufficient credits / stale / already-signed rejection coverage
        Expect(messages.ContainsKey("office.higher-rank"), "higher-rank rejection not observed");
        Expect(messages.ContainsKey("office.insufficient-credits"), "insufficient-credits rejection not observed");
        var stale = Office.File(book, fresh, new FileDecision("report", 0));
        Expect(!stale.Accepted && stale.Message == "office.stale-docket" && stale.State == fresh, "stale-docket rejection");
        var doneTape = GenerateCampaign(book, 391, 21, false, false, false).tape;
        var doneState = Office.Replay(book, 391, doneTape);
        Expect(doneState.Signed && doneState.Day == 10, "generated campaign not finished");
        var signedFile = Office.File(book, doneState, new FileDecision("close.10", 0));
        Expect(!signedFile.Accepted && signedFile.Message == "office.already-signed" && signedFile.State == doneState, "already-signed rejection");

        // invalid narrative day arguments
        Expect(ThrowsAoo(() => book.Headline(fresh, 0)) && ThrowsAoo(() => book.Headline(fresh, 2)) &&
               ThrowsAoo(() => book.Encounter(fresh, 0)) && ThrowsAoo(() => book.Encounter(fresh, 2)), "Headline/Encounter out-of-range day did not throw ArgumentOutOfRange");

        sb.AppendLine($"Campaigns: {campaigns} (modern awards/pickups, no-award, legacy, extreme seeds). Steps saved & reloaded through the Records.cs mirror: {stepsSaved}.");
        sb.AppendLine($"Awards applied: {awardsApplied}; pickups: {pickupsTaken}; day advances: {advances}; option evaluations: {legalOptionsTested}; rejections {rejects} ({string.Join(", ", messages.OrderBy(k => k.Key).Select(k => k.Key + "=" + k.Value))}).");
        sb.AppendLine($"Visited card/option pairs: {visited.Count} of {book.cards.Sum(c => c.options.Length)}; max Credits observed {maxCredits}.");
        sb.AppendLine($"All steps: stats within 0..100, Credits >= 0, legal choice always present, replay deterministic. Core invariant failures: {fails}{(firstFail != null ? " (first: " + firstFail + ")" : "")}.");
        sb.AppendLine($"Save/reload mirror mismatches: {saveMismatches} of {stepsSaved} saves ({saveMismatchLegacyDay1} on legacy day-1 states, {otherSaveMismatches} other). First: {firstSaveMismatch ?? "none"}");
        if (otherSaveMismatches > 0) AddFinding("High", "Save/reload mismatch", firstSaveMismatch ?? "see output", $"{otherSaveMismatches} non-legacy-day-1 save/reload mismatches.", "Fix Records/Core save handling.");
        if (saveMismatchLegacyDay1 > 0)
            AddFinding("Medium", "Records.cs save round-trip (mirrored; Records.cs itself not run)",
                "Legacy campaign at day 1: Records.Save writes version 2; Records.Read calls Office.Replay(..., r.version<3 && r.day>1, ...) so day 1 reopens with Legacy=false and Biscuits=false",
                $"{saveMismatchLegacyDay1} day-1 legacy save/reload steps changed state in the mirror (first: {firstSaveMismatch}). Day 2 onward reopens as Legacy=true because day>1, so a legacy campaign reloaded on day 1 loses legacy terms from then on: Bid becomes active, Award is allowed and next morning Credits use the non-legacy cap/grant (Office.File/Bid/Award/Advance).",
                "In Records.Read use r.version < 3 (drop && r.day > 1) for the legacy flag, or keep Legacy=true from the saved version for every day; add a day-1 version-2 round-trip fixture.");
        if (fails > 0) AddFinding("High", "Campaign invariants", firstFail ?? "see output", $"{fails} of {checks} invariant checks failed.", "Fix state transition/save handling.");
        sb.AppendLine();
    }

    static bool ThrowsAoo(Action a)
    {
        try { a(); return false; }
        catch (ArgumentOutOfRangeException) { return true; }
    }

    static void ExpectedForecastExercise(Book book, Receipt r, Shift next, Card c, int i)
    {
        // Exercise Preview/Forecast text paths for the chosen option and phrasebook lookups.
        _ = r.State.Preview(c, i);
    }

    static bool SignatureExceptFound(this Shift a, Shift b)
        => a.Seed == b.Seed && a.Legacy == b.Legacy && a.Biscuits == b.Biscuits && a.Day == b.Day && a.Tape == b.Tape &&
           a.Grade == b.Grade && a.Credits == b.Credits && a.Stability == b.Stability && a.Loyalty == b.Loyalty &&
           a.Services == b.Services && a.Tension == b.Tension && a.Trust == b.Trust && a.Ceremony == b.Ceremony &&
           a.Works == b.Works && a.Ledger == b.Ledger && a.Hungry == b.Hungry && a.Commend == b.Commend &&
           a.Cases == b.Cases && a.Signed == b.Signed && a.Outcome == b.Outcome && a.Position == b.Position;

    // ---------- Section 3: content validation fuzz ----------
    static T LoadFresh<T>(string json) where T : class => JsonSerializer.Deserialize<T>(json, JsonOpts);

    static void RunSuite<T>(StringBuilder sb, string suite, string json, Func<T> load, List<(string name, Action<T> mutate)> mutations,
        Action<T> validate, Func<T, string> smoke, HashSet<string> baselineIds = null) where T : class
    {
        int tried = 0, rejected = 0, accepted = 0, harmless = 0, breaks = 0, crashes = 0;
        var lines = new List<string>();
        foreach (var (name, mutate) in mutations)
        {
            tried++;
            T obj;
            try { obj = load(); mutate(obj); }
            catch (Exception ex) { crashes++; lines.Add($"  CRASH-setup {name}: {ex.GetType().Name}: {ex.Message}"); continue; }
            try { validate(obj); }
            catch (FormatException fe) { rejected++; continue; }
            catch (Exception ex)
            {
                crashes++;
                string msg = $"  CRASH {name}: {ex.GetType().Name}: {ex.Message}";
                lines.Add(msg);
                AddFinding("Medium", suite + " Validate crash", name, $"{ex.GetType().Name}: {ex.Message}", "Add the missing null/shape guard so Validate throws FormatException.");
                continue;
            }
            accepted++;
            try
            {
                string issue = smoke != null ? smoke(obj) : null;
                if (issue != null)
                {
                    breaks++; lines.Add($"  ACCEPTED-BREAK {name}: {issue}");
                    AddFinding("Low", suite + " accepted-break", name, issue, "Reject or normalise the change in Validate (or make the reader tolerant).");
                }
                else harmless++;
            }
            catch (Exception ex)
            {
                breaks++; lines.Add($"  ACCEPTED-BREAK {name}: smoke threw {ex.GetType().Name}: {ex.Message}");
                AddFinding("Low", suite + " accepted-break", name, $"smoke threw {ex.GetType().Name}: {ex.Message}", "Reject the change in Validate (or make the reader tolerant).");
            }
        }
        sb.AppendLine($"{suite}: {tried} mutations -> {rejected} rejected (FormatException), {harmless} accepted harmless, {breaks} accepted-but-break, {crashes} crashes during Validate.");
        foreach (var l in lines) sb.AppendLine(l);
    }

    // --- mutations ---
    static List<(string, Action<Book>)> BookMutations()
    {
        var m = new List<(string, Action<Book>)>();
        void Add(string n, Action<Book> a) => m.Add((n, a));
        Add("cards=null", b => { b.cards = null; });
        Add("calendar=null", b => { b.calendar = null; });
        Add("cards take 20", b => { b.cards = b.cards.Take(20).ToArray(); });
        Add("cards take 13 (day one only)", b => { b.cards = b.cards.Take(13).ToArray(); });
        Add("cards drop last", b => { b.cards = b.cards.Take(b.cards.Length - 1).ToArray(); });
        Add("cards drop first", b => { b.cards = b.cards.Skip(1).ToArray(); });
        Add("duplicate card id", b => { b.cards[1].id = b.cards[0].id; });
        Add("first id changed", b => { b.cards[0].id = "x"; });
        Add("last id changed", b => { b.cards[^1].id = "x"; });
        Add("calendar length 9", b => { b.calendar = b.calendar.Take(9).ToArray(); });
        Add("calendar[0]=null", b => { b.calendar[0] = null; });
        Add("calendar[0] area 2", b => { b.calendar[0].area = 2; });
        Add("calendar[0] title blank", b => { b.calendar[0].title = ""; });
        Add("calendar[0] news whitespace", b => { b.calendar[0].news = "   "; });
        Add("calendar[0] decree one line", b => { b.calendar[0].decree = "one line"; });
        Add("calendar[0] decree three lines", b => { b.calendar[0].decree = "a\nb\nc"; });
        Add("calendar[0] decree line 16", b => { b.calendar[0].decree = new string('a', 16) + "\nb"; });
        Add("calendar[0] rule blank", b => { b.calendar[0].rule = ""; });
        Add("calendar[0] reason blank", b => { b.calendar[0].reason = ""; });
        Add("calendar[0] pencil blank", b => { b.calendar[0].pencil = ""; });
        Add("calendar[0] rumour blank", b => { b.calendar[0].rumour = ""; });
        Add("calendar[0] update blank", b => { b.calendar[0].update = ""; });
        Add("calendar[0] visitor blank", b => { b.calendar[0].visitor = ""; });
        Add("calendar[0] opening blank", b => { b.calendar[0].opening = ""; });
        Add("calendar[0] after blank", b => { b.calendar[0].after = ""; });
        Add("calendar[1] offers null", b => { b.calendar[1].offers = null; });
        Add("calendar[1] offers one", b => { b.calendar[1].offers = new[] { "a" }; });
        Add("calendar[1] offers blank", b => { b.calendar[1].offers = new[] { "a", " " }; });
        Add("calendar[0] topic missing", b => { b.calendar[0].topic = "nope"; });
        Add("calendar[0] headlines null", b => { b.calendar[0].headlines = null; });
        Add("calendar[0] headlines short", b => { b.calendar[0].headlines = new[] { "a" }; });
        Add("calendar[0] headlines duplicate", b => { b.calendar[0].headlines = new[] { "same", "same" }; });
        Add("calendar[0] headline blank", b => { b.calendar[0].headlines[0] = " "; });
        Add("calendar[0] headline line 16", b => { b.calendar[0].headlines[0] = new string('a', 16); });
        Add("calendar[0] headline 3 lines", b => { b.calendar[0].headlines[0] = "a\nb\nc"; });
        Add("calendar[0] headline text changed", b => { b.calendar[0].headlines[0] = "A different headline"; });
        Add("card[13] day wrong", b => { b.cards[13].day = 3; });
        Add("card[0] link self", b => { b.cards[0].link = b.cards[0].id; });
        Add("card[0] link forward", b => { b.cards[0].link = b.cards[1].id; });
        Add("card[1] link arrival", b => { b.cards[1].link = "arrival"; });
        Add("card[0] title blank", b => { b.cards[0].title = ""; });
        Add("card[0] body blank", b => { b.cards[0].body = ""; });
        Add("case card speaker set", b => { b.cards[2].speaker = "SOMEONE"; });
        Add("card[0] options null", b => { b.cards[0].options = null; });
        Add("card[0] options one", b => { b.cards[0].options = new[] { b.cards[0].options[0] }; });
        Add("card[0] options four", b => { b.cards[0].options = b.cards[0].options.Concat(new[] { b.cards[0].options[0] }).ToArray(); });
        Add("card[0] option null", b => { b.cards[0].options[0] = null; });
        Add("card[2] option cost 21", b => { b.cards[2].options[1].cost = 21; });
        Add("card[2] option cost -21", b => { b.cards[2].options[1].cost = -21; });
        Add("card[2] stability 31", b => { b.cards[2].options[0].stability = 31; });
        Add("card[2] loyalty -31", b => { b.cards[2].options[0].loyalty = -31; });
        Add("card[2] services 31", b => { b.cards[2].options[0].services = 31; });
        Add("card[2] tension -31", b => { b.cards[2].options[0].tension = -31; });
        Add("card[2] trust 31", b => { b.cards[2].options[0].trust = 31; });
        Add("card[2] patron 4", b => { b.cards[2].options[0].patron = 4; });
        Add("card[2] patron -1", b => { b.cards[2].options[0].patron = -1; });
        Add("card[2] rank 3", b => { b.cards[2].options[0].rank = 3; });
        Add("day1 card option rank1", b => { b.cards[2].options[0].rank = 1; });
        Add("day3 card option rank2", b => { var c = b.cards.First(x => x.Day == 3 && x.options.Length == 3); c.options[^1].rank = 2; });
        Add("day5 card option rank2", b => { var c = b.cards.First(x => x.Day == 5 && x.options.Length == 3); c.options[^1].rank = 2; });
        Add("card[2] label blank", b => { b.cards[2].options[0].label = ""; });
        Add("card[2] reply blank", b => { b.cards[2].options[1].reply = ""; });
        Add("card[2] echo blank", b => { b.cards[2].options[1].echo = ""; });
        Add("card[2] all options cost >=1", b => { foreach (var o in b.cards[2].options) if (o.cost <= 0) o.cost = 1; });
        Add("case 2 report flag change", b => { b.cards[12].id = "close.1"; });
        Add("card[1] effects changed in range", b => { b.cards[1].options[0].stability = 2; });
        Add("card[3] cost changed in range", b => { b.cards[3].options[0].cost = 1; });
        Add("card[2] option third appended", b => { var c = b.cards.First(x => x.Day == 4 && x.options.Length == 2 && !b.calendar.Any(e => e.topic == x.id)); c.options = c.options.Concat(new[] { c.options[0] }).ToArray(); });
        return m;
    }

    static List<(string, Action<TubeBook>)> TubeMutations()
    {
        var m = new List<(string, Action<TubeBook>)>();
        void Add(string n, Action<TubeBook> a) => m.Add((n, a));
        Add("days=null", t => { t.days = null; });
        Add("days length 9", t => { t.days = t.days.Take(9).ToArray(); });
        Add("day[0]=null", t => { t.days[0] = null; });
        Add("day[4]=null", t => { t.days[4] = null; });
        Add("day[0] title blank", t => { t.days[0].title = " "; });
        Add("day[0] topics null", t => { t.days[0].topics = null; });
        Add("day[0] topics 4", t => { t.days[0].topics = t.days[0].topics.Take(4).ToArray(); });
        Add("day[0] topics 6", t => { t.days[0].topics = t.days[0].topics.Concat(new[] { "EXTRA" }).ToArray(); });
        Add("day[0] topic duplicate", t => { t.days[0].topics[1] = t.days[0].topics[0]; });
        Add("day[0] topic blank", t => { t.days[0].topics[0] = " "; });
        Add("day[0] topic 10 chars", t => { t.days[0].topics[0] = "ABCDEFGHIJ"; });
        Add("day[0] orders null", t => { t.days[0].orders = null; });
        Add("day[0] orders 2", t => { t.days[0].orders = t.days[0].orders.Take(2).ToArray(); });
        Add("day[0] orders 4", t => { t.days[0].orders = t.days[0].orders.Concat(new[] { t.days[0].orders[0] }).ToArray(); });
        Add("day[0] order null", t => { t.days[0].orders[0] = null; });
        Add("day[0] order text blank", t => { t.days[0].orders[0].text = ""; });
        Add("day[0] order text 65", t => { t.days[0].orders[0].text = new string('a', 65); });
        Add("day[0] order tray -1", t => { t.days[0].orders[0].tray = -1; });
        Add("day[0] order tray 3", t => { t.days[0].orders[0].tray = 3; });
        Add("day[0] order kind bogus", t => { t.days[0].orders[0].kind = "bogus"; });
        Add("day[0] topic value not in topics", t => { t.days[0].orders[0].value = "NOPE"; });
        Add("day[0] seal over -1", t => { t.days[2].orders[1].over = -1; });
        Add("day[0] seal over 3", t => { t.days[2].orders[1].over = 3; });
        Add("day[2] seal over == tray", t => { t.days[2].orders[1].over = t.days[2].orders[1].tray; });
        Add("day[1] fee over int.Min", t => { var o = t.days[1].orders.First(x => x.kind == "fee"); o.over = int.MinValue; });
        Add("day[1] fee over 9999", t => { var o = t.days[1].orders.First(x => x.kind == "fee"); o.over = 9999; });
        Add("day[0] order text lied (Ledger -> Ceremony)", t => { t.days[0].orders[0].text = "LOAF to Ceremony. His slice is an appearance fee."; });
        Add("day[0] fee/damp text blank-ish", t => { t.days[0].orders[1].text = "DAMP to Ledger. Keep the steps dry until he waves."; });
        Add("day[0] order tray swapped", t => { t.days[0].orders[0].tray = 1; });
        Add("day[0] topics reordered with value mismatch", t => { t.days[0].topics[0] = "HAT2"; });
        Add("day[3] topic value changed", t => { t.days[3].orders[0].value = t.days[3].topics[1]; });
        return m;
    }

    static List<(string, Action<AirBook>)> AirMutations()
    {
        var m = new List<(string, Action<AirBook>)>();
        void Add(string n, Action<AirBook> a) => m.Add((n, a));
        Add("speeches=null", a => { a.speeches = null; });
        Add("speeches length 8", a => { a.speeches = a.speeches.Take(8).ToArray(); });
        Add("speech[0]=null", a => { a.speeches[0] = null; });
        Add("speech[3]=null", a => { a.speeches[3] = null; });
        Add("speech[0].day=3", a => { a.speeches[0].day = 3; });
        Add("speech[0].title blank", a => { a.speeches[0].title = ""; });
        Add("speech[0].by blank", a => { a.speeches[0].by = " "; });
        Add("speech[0].voice blank", a => { a.speeches[0].voice = ""; });
        Add("speech[0].parts null", a => { a.speeches[0].parts = null; });
        Add("speech[0].parts 2", a => { a.speeches[0].parts = a.speeches[0].parts.Take(2).ToArray(); });
        Add("speech[0].parts 4", a => { a.speeches[0].parts = a.speeches[0].parts.Concat(new[] { "One more part." }).ToArray(); });
        Add("speech[0].part blank", a => { a.speeches[0].parts[0] = " "; });
        Add("speech[0].part trailing space", a => { a.speeches[0].parts[0] += " "; });
        Add("speech[0].part leadingspace", a => { a.speeches[0].parts[0] = " " + a.speeches[0].parts[0]; });
        Add("speech[0].part double space", a => { a.speeches[0].parts[0] = a.speeches[0].parts[0].Replace(" the ", "  the "); });
        Add("speech[0].part empty brace choice", a => { a.speeches[0].parts[1] = "The Director was mistaken for a salesman. He now stands on the step for {nine|ten|} minutes in full uniform, holding a {pie|cake|goose}."; });
        Add("speech[0].part double space via brace choice", a => { a.speeches[0].parts[1] = "The Director was mistaken for a salesman. He now stands on the step for {nine| |forty} minutes in full uniform, holding a {pie|cake|goose}."; });
        Add("speech[0].rules null", a => { a.speeches[0].rules = null; });
        Add("speech[0].rules 2", a => { a.speeches[0].rules = a.speeches[0].rules.Take(2).ToArray(); });
        Add("speech[0].rules 4", a => { a.speeches[0].rules = a.speeches[0].rules.Concat(new[] { a.speeches[0].rules[0] }).ToArray(); });
        Add("speech[0].rule null", a => { a.speeches[0].rules[0] = null; });
        Add("speech[0].rule text blank", a => { a.speeches[0].rules[0].text = ""; });
        Add("speech[0].rule text 65", a => { a.speeches[0].rules[0].text = new string('a', 65); });
        Add("speech[0].rule kind bogus", a => { a.speeches[0].rules[0].kind = "bogus"; });
        Add("speech[0].rule long over 4", a => { a.speeches[0].rules[2].over = 4; });
        Add("speech[0].rule long over 11", a => { a.speeches[0].rules[2].over = 11; });
        Add("speech[0].rule word lowercase", a => { a.speeches[0].rules[0].value = "rent"; });
        Add("speech[0].rule starts lowercase", a => { a.speeches[0].rules[1].value = "s"; });
        Add("speech[0].rule word empty", a => { a.speeches[0].rules[0].value = ""; });
        Add("speech[0].rule starts empty", a => { a.speeches[0].rules[1].value = ""; });
        Add("speech[0].rule starts value ZZZ", a => { a.speeches[0].rules[1].value = "ZZZ"; });
        Add("speech[0].rule word RENT2", a => { a.speeches[0].rules[0].value = "RENT2"; });
        Add("speech[0].rule long value ignored", a => { a.speeches[0].rules[2].value = "WHATEVER"; });
        Add("speech[0].rule text lies (Cut nothing.)", a => { a.speeches[0].rules[0].text = "Cut NOTHING. This rule is a lie."; });
        Add("speech[0].rule text wrong value (REN)", a => { a.speeches[0].rules[0].text = "Cut REN. The word is wrong."; });
        Add("speech[0].rule text says over 9", a => { a.speeches[0].rules[2].text = "Over 9 letters sounds expensive. Cut it."; });
        Add("speech[0].rule text says starting with Z", a => { a.speeches[0].rules[1].text = "Cut words starting with Z. He was fully dressed."; });
        Add("speech[0].rule long over 5", a => { var r = a.speeches[0].rules[2]; r.over = 5; r.text = "Over 5 letters sounds expensive. Cut it."; });
        Add("speech[0].rule starts S extra", a => { a.speeches[0].rules[1].text = "Cut words starting with S. He was fully dressed."; });
        return m;
    }

    static List<(string, Action<GrievanceBook>)> GrievanceMutations()
    {
        var m = new List<(string, Action<GrievanceBook>)>();
        void Add(string n, Action<GrievanceBook> a) => m.Add((n, a));
        Add("days=null", g => { g.days = null; });
        Add("days length 9", g => { g.days = g.days.Take(9).ToArray(); });
        Add("day[0]=null", g => { g.days[0] = null; });
        Add("day[4]=null", g => { g.days[4] = null; });
        Add("day[0].day=2", g => { g.days[0].day = 2; });
        Add("day[0].day=0", g => { g.days[0].day = 0; });
        Add("day[0].title blank", g => { g.days[0].title = ""; });
        Add("day[0].slips=null", g => { g.days[0].slips = null; });
        Add("day[0].slips 5", g => { g.days[0].slips = g.days[0].slips.Take(5).ToArray(); });
        Add("day[0].slips 7", g => { g.days[0].slips = g.days[0].slips.Concat(new[] { g.days[0].slips[0] }).ToArray(); });
        Add("day[0].slip null", g => { g.days[0].slips[0] = null; });
        Add("day[0].topic blank", g => { g.days[0].slips[0].topic = ""; });
        Add("day[0].topic has digit", g => { g.days[0].slips[0].topic = "umbrella1"; });
        Add("day[0].topic uppercase", g => { g.days[0].slips[0].topic = "UMBRELLA"; });
        Add("day[0].complaint blank", g => { g.days[0].slips[0].complaint = ""; });
        Add("day[0].complaint 91 chars", g => { g.days[0].slips[0].complaint = g.days[0].slips[0].complaint.PadRight(91); });
        Add("day[0].refusal blank", g => { g.days[0].slips[0].refusal = ""; });
        Add("day[0].refusal 65 chars", g => { g.days[0].slips[0].refusal = g.days[0].slips[0].refusal.PadRight(65); });
        Add("day[0].complaint loses own topic", g => { g.days[0].slips[0].complaint = "No matching noun here."; });
        Add("day[0].refusal adds other topic", g => { g.days[0].slips[0].refusal += " " + g.days[0].slips[1].topic; });
        Add("day[0].complaint adds other topic", g => { g.days[0].slips[0].complaint += " " + g.days[0].slips[1].topic; });
        Add("day[0].refusal punctuation around topic", g => { g.days[0].slips[0].refusal = g.days[0].slips[0].refusal.Replace(g.days[0].slips[0].topic, "\"" + g.days[0].slips[0].topic + ",\""); });
        Add("day[0].complaint uppercase topic", g => { g.days[0].slips[0].complaint = g.days[0].slips[0].complaint.Replace("umbrella", "UMBRELLA"); });
        Add("day[0].topic becomes a word in other slip", g => { g.days[0].slips[0].topic = "bench"; });
        Add("day[0].title long 200", g => { g.days[0].title = new string('a', 200); });
        return m;
    }

    static List<(string, Action<CarbonBook>)> CarbonMutations()
    {
        var m = new List<(string, Action<CarbonBook>)>();
        void Add(string n, Action<CarbonBook> a) => m.Add((n, a));
        Add("sheets=null", c => { c.sheets = null; });
        Add("sheets length 9", c => { c.sheets = c.sheets.Take(9).ToArray(); });
        Add("sheet[0]=null", c => { c.sheets[0] = null; });
        Add("sheet[0].day=2", c => { c.sheets[0].day = 2; });
        Add("sheet[1].day=1", c => { c.sheets[1].day = 1; });
        Add("sheet[0].area=6 (not open)", c => { c.sheets[0].area = 6; });
        Add("sheet[1].area=3 (lift not day1)", c => { c.sheets[1].area = 3; });
        Add("sheet[1].area=1 (other street)", c => { c.sheets[1].area = 1; });
        Add("sheet[1].area=5 (valid lobby/lift/records? day2 street)", c => { c.sheets[1].area = 5; });
        Add("sheet[0].hint blank", c => { c.sheets[0].hint = ""; });
        Add("sheet[0].hint 91", c => { c.sheets[0].hint = new string('a', 91); });
        Add("sheet[0].text blank", c => { c.sheets[0].text = " "; });
        Add("sheet[0].text 331", c => { c.sheets[0].text = new string('a', 331); });
        Add("sheet[0].x=NaN", c => { c.sheets[0].x = float.NaN; });
        Add("sheet[0].y=Infinity", c => { c.sheets[0].y = float.PositiveInfinity; });
        Add("sheet[0].z=1e6", c => { c.sheets[0].z = 1e6f; });
        Add("sheet[0].x=-1e6", c => { c.sheets[0].x = -1e6f; });
        Add("sheet[0].tilt=NaN", c => { c.sheets[0].tilt = float.NaN; });
        Add("sheet[0].turn=Infinity", c => { c.sheets[0].turn = float.NegativeInfinity; });
        Add("sheet[0].x=10 (inside 25)", c => { c.sheets[0].x = 10f; });
        Add("sheet[0].tilt=720", c => { c.sheets[0].tilt = 720f; });
        Add("sheet[0].turn=720", c => { c.sheets[0].turn = 720f; });
        Add("sheet[0].hint changed harmless", c => { c.sheets[0].hint = "Look somewhere else entirely."; });
        return m;
    }

    static List<(string, Action<Phrasebook>)> PhraseMutations(HashSet<string> ids)
    {
        var m = new List<(string, Action<Phrasebook>)>();
        void Add(string n, Action<Phrasebook> a) => m.Add((n, a));
        Add("phrases=null", p => { p.phrases = null; });
        Add("phrases empty", p => { p.phrases = Array.Empty<Phrase>(); });
        Add("phrase[0]=null", p => { p.phrases[0] = null; });
        Add("phrase[0].id blank", p => { p.phrases[0].id = ""; });
        Add("phrase[0].text empty", p => { p.phrases[0].text = ""; });
        Add("phrase[0].text whitespace", p => { p.phrases[0].text = "   "; });
        Add("phrase duplicate id", p => { p.phrases[1].id = p.phrases[0].id; });
        Add("delete first phrase", p => { p.phrases = p.phrases.Skip(1).ToArray(); });
        Add("delete middle phrase", p => { var i = p.phrases.Length / 2; p.phrases = p.phrases.Where((_, k) => k != i).ToArray(); });
        Add("delete last phrase", p => { p.phrases = p.phrases.Take(p.phrases.Length - 1).ToArray(); });
        Add("phrase text stray close brace", p => { p.phrases[0].text = "broken }"; });
        Add("phrase text open brace", p => { p.phrases[0].text = "broken {0"; });
        Add("phrase text bad gap letter", p => { p.phrases[0].text = "broken {x}"; });
        Add("phrase text missing gap 0", p => { p.phrases[0].text = "broken {1}"; });
        Add("phrase text skipped gap", p => { p.phrases[0].text = "broken {0} {2}"; });
        Add("phrase text format spec 0.00", p => { p.phrases[0].text = "broken {0:0.00}"; });
        Add("phrase text format spec 00", p => { p.phrases[0].text = "broken {0:00}"; });
        Add("phrase text format spec empty", p => { p.phrases[0].text = "broken {0:}"; });
        Add("phrase text repeated gap", p => { p.phrases[0].text = "broken {0} {0}"; });
        Add("phrase text reordered gaps", p => { p.phrases[0].text = "broken {1} {0}"; });
        Add("phrase text gap 9 only", p => { p.phrases[0].text = "broken {9}"; });
        Add("phrase text changed harmless", p => { p.phrases[0].text = p.phrases[0].text + " (edited)"; });
        return m;
    }

    // --- smoke helpers ---
    static string SmokeBook(Book book)
    {
        try
        {
            var rng = new Random(77);
            var s = new Shift(391);
            for (int guard = 0; guard < 500 && s.Outcome == Ending.Pending; guard++)
            {
                if (s.Signed)
                {
                    var adv = Office.Advance(book, s, new StartShift(s.Day + 1));
                    if (!adv.Accepted) return $"Advance refused at day {s.Day}";
                    s = adv.State;
                    continue;
                }
                var c = book.cards[s.Position];
                _ = book.Context(s);
                if (book.calendar != null)
                {
                    string h = book.Headline(s, s.Day);
                    string e = book.Encounter(s, s.Day);
                }
                var legal = LegalIndices(book, s, c);
                if (legal.Count == 0) return $"no legal choice on {c.id} at position {s.Position}";
                int pick = legal[rng.Next(legal.Count)];
                var r = Office.File(book, s, new FileDecision(c.id, pick));
                if (!r.Accepted) return $"legal pick {c.id}/{pick} refused";
                s = r.State;
                var inv = Invariant(s, book);
                if (inv != null) return "state invariant: " + inv;
            }
            if (s.Outcome == Ending.Pending) return "campaign did not reach an ending";
            var rp = Office.Replay(book, s.Seed, s.Tape);
            if (Sig(rp) != Sig(s)) return "Replay mismatch after smoke campaign";
            return null;
        }
        catch (Exception ex) { return $"smoke exception {ex.GetType().Name}: {ex.Message}"; }
    }

    static string SmokeTube(TubeBook tubes)
    {
        try
        {
            for (int d = 0; d < tubes.days.Length; d++)
            {
                var day = tubes.days[d];
                for (int seed = 0; seed < 3; seed++)
                foreach (bool relaxed in new[] { false, true })
                {
                    var r = new Rush(day, seed, relaxed);
                    while (!r.Over)
                    {
                        r.Tick(0.05f);
                        if (!r.Over && r.Queue.Count > 0) r.Sort(r.Tray(r.Queue[0]));
                    }
                    if (r.Grade != 2) return $"perfect Rush not grade 2 on day {d + 1} seed {seed} relaxed={relaxed}: grade {r.Grade}";
                    if (r.Orders != 3) return $"Rush day {d + 1} orders {r.Orders}";
                }
                foreach (var o in day.orders)
                {
                    bool textOk = o.kind switch
                    {
                        "topic" => o.text.Contains(o.value, StringComparison.Ordinal),
                        "damp" => o.text.Contains("DAMP", StringComparison.Ordinal),
                        "urgent" => o.text.Contains("URGENT", StringComparison.Ordinal),
                        "fee" => o.text.Contains("Over " + o.over, StringComparison.OrdinalIgnoreCase),
                        "seal" => o.text.Contains(new[] { "SQUARE", "DIAMOND", "BARS" }[o.over], StringComparison.OrdinalIgnoreCase),
                        _ => false,
                    };
                    string trayName = new[] { "Ceremony", "Works", "Ledger" }[o.tray];
                    if (!textOk || !o.text.Contains(trayName, StringComparison.OrdinalIgnoreCase))
                        return $"order text '{o.text}' contradicts its fields ({o.kind}, value '{o.value}', over {o.over}, tray {o.tray}={trayName})";
                }
            }
            return null;
        }
        catch (Exception ex) { return $"smoke exception {ex.GetType().Name}: {ex.Message}"; }
    }

    static string SmokeAir(AirBook air)
    {
        try
        {
            foreach (var sp in air.speeches)
            {
                for (int seed = 0; seed < 3; seed++)
                foreach (bool relaxed in new[] { false, true })
                {
                    var w = new Wire(sp, seed, relaxed);
                    var banned = new List<int>();
                    for (int i = 0; i < w.Words.Count; i++) if (w.Words[i].Banned) banned.Add(i);
                    foreach (int i in banned)
                    {
                        var word = w.Words[i];
                        if (w.Elapsed < word.At) w.Tick(word.At - w.Elapsed);
                        if (w.Over) break;
                        var v = w.Cut();
                        if (v != Verdict.Caught || w.LastCutIndex != i)
                            return $"perfect Wire cut failed day {sp.day} seed {seed} relaxed={relaxed} word {i}: {v}, idx {w.LastCutIndex}";
                    }
                    while (!w.Over) w.Tick(w.Length - w.Elapsed);
                    if (w.Grade != 2 || w.Wrong != 0 || w.Slips != 0 || w.Jams != 0)
                        return $"perfect Wire not grade 2 day {sp.day} seed {seed} relaxed={relaxed}: grade {w.Grade} right {w.Right} wrong {w.Wrong} slips {w.Slips} jams {w.Jams}";
                    _ = w.Quote();
                }
                foreach (var r in sp.rules)
                {
                    bool textOk = r.kind switch
                    {
                        "word" => r.text.Contains(r.value, StringComparison.OrdinalIgnoreCase),
                        "starts" => r.text.IndexOf("starting with " + r.value, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    r.text.IndexOf("beginning with " + r.value, StringComparison.OrdinalIgnoreCase) >= 0,
                        "long" => r.text.IndexOf("over " + r.over, StringComparison.OrdinalIgnoreCase) >= 0,
                        _ => false,
                    };
                    if (!textOk) return $"rule text '{r.text}' contradicts predicate {r.kind} '{r.value}' over {r.over} (day {sp.day})";
                }
            }
            return null;
        }
        catch (Exception ex) { return $"smoke exception {ex.GetType().Name}: {ex.Message}"; }
    }

    static int CorrectLane(Grievance g, GrievanceDay day)
    {
        GrievanceSlip slip = day.slips.FirstOrDefault(s => s.complaint == g.Complaint);
        if (slip == null) return -1;
        for (int lane = 0; lane < Grievance.Lanes; lane++) if (g.Refusal(lane) == slip.refusal) return lane;
        return -1;
    }

    static string SmokeGrievance(GrievanceBook book)
    {
        try
        {
            foreach (var day in book.days)
            {
                for (int seed = 0; seed < 3; seed++)
                foreach (bool relaxed in new[] { false, true })
                {
                    var g = new Grievance(day, seed, relaxed);
                    for (int turn = 0; turn < Grievance.Count; turn++)
                    {
                        int lane = CorrectLane(g, day);
                        if (lane < 0) return $"no correct lane day {day.day} seed {seed} turn {turn}";
                        if (g.Refusal(0) == g.Refusal(1) || g.Refusal(0) == g.Refusal(2) || g.Refusal(1) == g.Refusal(2))
                            return $"duplicate refusal choices day {day.day} seed {seed} turn {turn}";
                        float wait = g.ReadTime - g.Age + 0.0001f;
                        if (wait > 0) g.Tick(wait);
                        if (g.Index != turn || g.Over) return $"grievance turn not ready day {day.day} seed {seed} turn {turn}";
                        var res = g.Stamp(lane);
                        if (res != StampResult.Refused) return $"stamp refused day {day.day} seed {seed} turn {turn}: {res}";
                        if (!g.Over) g.Tick(g.TurnLeft);
                    }
                    if (g.Grade != 2) return $"perfect Grievance not grade 2 day {day.day} seed {seed} relaxed={relaxed}: grade {g.Grade} right {g.Right}";
                }
                var idle = new Grievance(day, 0, false);
                idle.Tick(1000f);
                if (!idle.Over || idle.Grade != 0) return $"idle Grievance day {day.day} did not finish grade 0";
            }
            return null;
        }
        catch (Exception ex) { return $"smoke exception {ex.GetType().Name}: {ex.Message}"; }
    }

    static string SmokeCarbon(CarbonBook carbon)
    {
        foreach (var s in carbon.sheets)
        {
            float[] vals = { s.x, s.y, s.z, s.tilt, s.turn };
            if (vals.Any(v => float.IsNaN(v) || float.IsInfinity(v)))
                return $"sheet day {s.day} has a non-finite coordinate/orientation (x={s.x}, y={s.y}, z={s.z}, tilt={s.tilt}, turn={s.turn})";
            if (Math.Abs(s.x) > 25 || Math.Abs(s.y) > 25 || Math.Abs(s.z) > 25)
                return $"sheet day {s.day} is placed outside any plausible map (x={s.x}, y={s.y}, z={s.z}, tilt={s.tilt}, turn={s.turn})";
        }
        return null;
    }

    static string SmokePhrase(Phrasebook book, Dictionary<string, int> baselineGaps)
    {
        foreach (var kv in baselineGaps)
        {
            var p = book.phrases.FirstOrDefault(x => x.id == kv.Key);
            if (p == null)
                return $"phrase id '{kv.Key}' removed; any UI call Get('{kv.Key}') now throws KeyNotFoundException";
            if (book.Get(p.id) != p.text) return $"Get('{p.id}') mismatch";
            if (string.IsNullOrWhiteSpace(p.text)) return $"phrase id '{p.id}' has whitespace-only text";
            int gaps = Phrasebook.Gaps(p.id, p.text);
            if (gaps != kv.Value) return $"phrase id '{p.id}' gap count changed {kv.Value} -> {gaps}; callers pass {kv.Value} values and Get will throw FormatException";
        }
        return null;
    }

    static void ContentFuzz(StringBuilder sb)
    {
        sb.AppendLine("== 3. Damaged content: one small mutation at a time ==");
        string docket = Json("Docket.json"), tubes = Json("Tubes.json"), speeches = Json("Speeches.json"), griev = Json("Grievances.json"), carbons = Json("Carbons.json"), phrases = Json("Phrases.json");
        RunSuite(sb, "Book.Validate", docket, () => LoadFresh<Book>(docket), BookMutations(),
            b => b.Validate(), SmokeBook);
        RunSuite(sb, "TubeBook.Validate", tubes, () => LoadFresh<TubeBook>(tubes), TubeMutations(),
            t => t.Validate(10), SmokeTube);
        RunSuite(sb, "AirBook.Validate", speeches, () => LoadFresh<AirBook>(speeches), AirMutations(),
            a => a.Validate(10), SmokeAir);
        RunSuite(sb, "GrievanceBook.Validate", griev, () => LoadFresh<GrievanceBook>(griev), GrievanceMutations(),
            g => g.Validate(10), SmokeGrievance);
        RunSuite(sb, "CarbonBook.Validate", carbons, () => LoadFresh<CarbonBook>(carbons), CarbonMutations(),
            c => c.Validate(LoadFresh<Book>(docket)), SmokeCarbon);
        var phraseBase = LoadFresh<Phrasebook>(phrases);
        var phraseIds = phraseBase.phrases.Select(p => p.id).ToHashSet(StringComparer.Ordinal);
        var phraseGaps = phraseBase.phrases.ToDictionary(p => p.id, p => Phrasebook.Gaps(p.id, p.text), StringComparer.Ordinal);
        RunSuite(sb, "Phrasebook.Validate", phrases, () => LoadFresh<Phrasebook>(phrases), PhraseMutations(phraseIds),
            p => p.Validate(), p => SmokePhrase(p, phraseGaps));

        // Targeted search: AirBook.Validate only samples seeds 0..11 for idle rules. Try changing one placeholder alternative
        // to a non-matching token and see whether Validate still passes while some seed 0..499 leaves a rule idle (<3 words).
        // Phrasebook + Forecast self-check on valid data.
        {
            var ph = LoadFresh<Phrasebook>(phrases); ph.Validate();
            int bad = 0; string firstBad = null;
            foreach (var p in ph.phrases)
            {
                int gaps = Phrasebook.Gaps(p.id, p.text);
                var vals = Enumerable.Range(0, gaps).Select(i => (object)(i + 1)).ToArray();
                try { _ = ph.Get(p.id, vals); } catch (Exception ex) { bad++; firstBad ??= $"Get({p.id}): {ex.GetType().Name}"; }
            }
            var bk = LoadFresh<Book>(docket);
            foreach (var c in bk.cards)
            for (int i = 0; i < c.options.Length; i++)
            {
                try { _ = c.options[i].Forecast(0, 0, 0, ph); _ = c.options[i].Forecast(3, 2, 2, ph); _ = c.options[i].Forecast(words: ph); }
                catch (Exception ex) { bad++; firstBad ??= $"Forecast({c.id}/{i}): {ex.GetType().Name}: {ex.Message}"; }
            }
            int optCount = 0;
            foreach (var cc in bk.cards) optCount += cc.options.Length;
            string firstBadText = firstBad != null ? " (first: " + firstBad + ")" : "";
            sb.AppendLine($"Phrasebook/Forecast self-check on valid content: {ph.phrases.Length} phrases and {optCount} options, {bad} exceptions{firstBadText}.");
            if (bad > 0) AddFinding("Medium", "Phrasebook", firstBad, $"{bad} Get/Forecast calls threw on valid content.", "Add missing phrase ids / fix gap counts.");
        }
        int trials = 0, idleFinds = 0; string firstIdle = null;
        foreach (var sp in LoadFresh<AirBook>(speeches).speeches)
        {
            for (int part = 0; part < 3; part++)
            {
                var matches = Regex.Matches(sp.parts[part], @"\{([^}]*)\}");
                foreach (Match mt in matches)
                {
                    var choices = mt.Groups[1].Value.Split('|');
                    for (int alt = 0; alt < choices.Length; alt++)
                    {
                        if (choices[alt] == "ZZ") continue;
                        var newChoices = (string[])choices.Clone();
                        newChoices[alt] = "ZZ";
                        string newPart = sp.parts[part].Substring(0, mt.Index) + "{" + string.Join("|", newChoices) + "}" + sp.parts[part].Substring(mt.Index + mt.Length);
                        var copy = LoadFresh<AirBook>(speeches);
                        copy.speeches.First(s => s.day == sp.day).parts[part] = newPart;
                        trials++;
                        bool valid = true;
                        try { copy.Validate(10); } catch { valid = false; }
                        if (!valid) continue;
                        var sp2 = copy.speeches.First(s => s.day == sp.day);
                        for (int seed = 12; seed < 500; seed++)
                        {
                            var w = new Wire(sp2, seed, false);
                            for (int k = 0; k < 3; k++)
                            {
                                int count = w.Words.Count(x => x.Part >= k && sp2.rules[k].Covers(x.Key));
                                if (count < 3 && seed < 12) { /* not possible */ }
                                if (count < 3)
                                {
                                    idleFinds++;
                                    firstIdle ??= $"day {sp.day} part {part + 1} choice {alt} ('{choices[alt]}' -> 'ZZ'): rule {k} ({sp2.rules[k].text}) has only {count} matching words at seed {seed}, yet Validate passed";
                                    seed = 500; break;
                                }
                            }
                        }
                    }
                }
            }
        }
        sb.AppendLine($"AirBook placeholder search: {trials} single-choice alternatives tried; {idleFinds} passed Validate (seeds 0..11) but made a rule idle (<3 words) on another seed 0..499.");
        if (firstIdle != null)
        {
            sb.AppendLine("  " + firstIdle);
            AddFinding("Low", "AirBook.Validate idle-rule sampling", firstIdle, "Validate checks idle rules only on seeds 0..11, so a placeholder edit can pass validation but leave a rule covering fewer than 3 words on another round seed.", "Sample more seeds or analyse placeholder alternatives symbolically in AirBook.Validate.");
        }
        sb.AppendLine();
    }

    // ---------- Section 4: extreme frame times ----------
    static string RushIdleSig(TubeDay day, int seed, bool relaxed, IEnumerable<float> steps)
    {
        var r = new Rush(day, seed, relaxed);
        foreach (float dt in steps) r.Tick(dt);
        return $"elapsed={r.Elapsed.ToString("0.###", Inv)} left={r.Left.ToString("0.###", Inv)} over={r.Over} orders={r.Orders} queue={r.Queue.Count} jams={r.Jams} right={r.Right} wrong={r.Wrong} grade={r.Grade}";
    }
    static string WireIdleSig(AirDay sp, int seed, bool relaxed, IEnumerable<float> steps)
    {
        var w = new Wire(sp, seed, relaxed);
        foreach (float dt in steps) w.Tick(dt);
        // Core result first; residual Standby after Over is reported after '|' and excluded from the core comparison
        // (Tick returns early once Over, so a last-tick flood can leave standby=1.7 with no effect on scoring).
        return $"elapsed={w.Elapsed.ToString("0.###", Inv)} over={w.Over} rules={w.Rules} right={w.Right} wrong={w.Wrong} slips={w.Slips} jams={w.Jams} grade={w.Grade} cut={w.Words.Count(x => x.Cut)}|{w.Standby.ToString("0.###", Inv)}";
    }
    static string GrievanceIdleSig(GrievanceDay day, int seed, bool relaxed, IEnumerable<float> steps)
    {
        var g = new Grievance(day, seed, relaxed);
        foreach (float dt in steps) g.Tick(dt);
        string res = string.Concat(Enumerable.Range(0, Grievance.Count).Select(i => g.ResultAt(i).ToString()[0]));
        return $"elapsed={g.Elapsed.ToString("0.###", Inv)} left={g.Left.ToString("0.###", Inv)} over={g.Over} index={g.Index} right={g.Right} grade={g.Grade} res={res}";
    }

    static List<float> Steps(float total, float dt)
    {
        var list = new List<float>();
        int n = (int)Math.Floor(total / dt);
        float sum = 0;
        for (int i = 0; i < n; i++) { list.Add(dt); sum += dt; }
        float rem = total - sum;
        if (rem > 1e-7f) list.Add(rem);
        return list;
    }
    static List<float> Irregular(float total, int seed)
    {
        var rng = new Random(seed);
        var list = new List<float>();
        float sum = 0;
        while (sum < total - 0.0001f)
        {
            float dt = 0.001f + (float)rng.NextDouble() * 0.45f;
            if (sum + dt > total) dt = total - sum;
            list.Add(dt); sum += dt;
        }
        list.Add(total - sum);
        return list;
    }

    static string RushReactive(TubeDay day, int seed, bool relaxed, float dt, float total)
    {
        var r = new Rush(day, seed, relaxed);
        int guard = 0;
        while (!r.Over && guard++ < 2_000_000)
        {
            r.Tick(dt);
            if (r.Over) break;
            if (r.Queue.Count > 0) r.Sort(r.Tray(r.Queue[0]));
        }
        return $"grade={r.Grade} right={r.Right} wrong={r.Wrong} jams={r.Jams} orders={r.Orders} elapsed={r.Elapsed.ToString("0.##", Inv)}";
    }
    static string WireReactive(AirDay sp, int seed, bool relaxed, float dt, float total)
    {
        var w = new Wire(sp, seed, relaxed);
        int guard = 0;
        while (!w.Over && guard++ < 2_000_000)
        {
            w.Tick(dt);
            if (w.Over) break;
            var cur = w.Current;
            if (cur != null && cur.Banned && !cur.Cut && !cur.Slipped) w.Cut();
        }
        return $"grade={w.Grade} right={w.Right} wrong={w.Wrong} slips={w.Slips} jams={w.Jams} elapsed={w.Elapsed.ToString("0.##", Inv)}";
    }
    static string GrievanceReactive(GrievanceDay day, int seed, bool relaxed, float dt, float total)
    {
        var g = new Grievance(day, seed, relaxed);
        int guard = 0;
        while (!g.Over && guard++ < 2_000_000)
        {
            g.Tick(dt);
            if (g.Over) break;
            if (g.Ready && g.Result == StampResult.Waiting)
            {
                int lane = CorrectLane(g, day);
                if (lane >= 0) g.Stamp(lane);
            }
        }
        return $"grade={g.Grade} right={g.Right} index={g.Index} elapsed={g.Elapsed.ToString("0.##", Inv)}";
    }

    static void FrameTimes(StringBuilder sb, Book book)
    {
        var tubes = LoadFresh<TubeBook>(Json("Tubes.json"));
        var air = LoadFresh<AirBook>(Json("Speeches.json"));
        var griev = LoadFresh<GrievanceBook>(Json("Grievances.json"));
        sb.AppendLine("== 4. Extreme frame times ==");

        // 0, tiny, huge, NaN, Infinity, negative probes.
        {
            var r = new Rush(tubes.days[0], 0, false);
            bool z = r.Tick(0f);
            string zero = $"Rush Tick(0): returned {z}, elapsed {r.Elapsed}, left {r.Left}, queue {r.Queue.Count}";
            var r2 = new Rush(tubes.days[0], 0, false); r2.Tick(0.1f);
            int adv = 0; for (int i = 0; i < 10000; i++) { float before = r2.Elapsed; r2.Tick(1e-9f); if (r2.Elapsed != before) adv++; }
            string tiny = $"Rush 10,000 x 1e-9 s after 0.1 s: elapsed {r2.Elapsed} (advanced {adv} times; float ulp at 0.1 is ~7.45e-9)";
            var r3 = new Rush(tubes.days[0], 0, false); bool huge = r3.Tick(1000f);
            string hugeS = $"Rush Tick(1000): returned {huge}, over {r3.Over}, elapsed {r3.Elapsed}, orders {r3.Orders}, queue {r3.Queue.Count}";
            var r4 = new Rush(tubes.days[0], 0, false); r4.Tick(float.NaN);
            for (int i = 0; i < 20; i++) r4.Tick(0.05f);
            string nan = $"Rush Tick(NaN) then 20 normal ticks: over {r4.Over}, elapsed {r4.Elapsed}, left {r4.Left}, jams {r4.Jams}, grade {r4.Grade}";
            var r5 = new Rush(tubes.days[0], 0, false); r5.Tick(-0.5f);
            string neg = $"Rush Tick(-0.5): elapsed {r5.Elapsed}, left {r5.Left}, over {r5.Over}";

            var w = new Wire(air.speeches[0], 0, false);
            bool wz = w.Tick(0f);
            string wzero = $"Wire Tick(0): returned {wz}, elapsed {w.Elapsed}, slips {w.Slips}";
            var w2 = new Wire(air.speeches[0], 0, false); w2.Tick(0.1f);
            int wadv = 0; for (int i = 0; i < 10000; i++) { float before = w2.Elapsed; w2.Tick(1e-9f); if (w2.Elapsed != before) wadv++; }
            string wtiny = $"Wire 10,000 x 1e-9 s after 0.1 s: elapsed {w2.Elapsed} (advanced {wadv} times)";
            var w3 = new Wire(air.speeches[0], 0, false); bool whuge = w3.Tick(1000f);
            string whugeS = $"Wire Tick(1000): returned {whuge}, over {w3.Over}, elapsed {w3.Elapsed}, rules {w3.Rules}, slips {w3.Slips}, jams {w3.Jams}, grade {w3.Grade}, standby {w3.Standby}";
            var w4 = new Wire(air.speeches[0], 0, false); w4.Tick(float.NaN);
            for (int i = 0; i < 20; i++) w4.Tick(0.05f);
            string wnan = $"Wire Tick(NaN) then 20 normal ticks: over {w4.Over}, elapsed {w4.Elapsed}, left {w4.Left}, slips {w4.Slips}, jams {w4.Jams}, grade {w4.Grade}";
            var w5 = new Wire(air.speeches[0], 0, false); w5.Tick(-0.5f);
            string wneg = $"Wire Tick(-0.5): elapsed {w5.Elapsed}, left {w5.Left}, over {w5.Over}";

            var g = new Grievance(griev.days[0], 0, false);
            bool gz = g.Tick(0f);
            bool gnan = g.Tick(float.NaN), ginf = g.Tick(float.PositiveInfinity), gneg = g.Tick(-1f);
            string gzero = $"Grievance Tick(0/NaN/+Inf/-1): returns {gz}/{gnan}/{ginf}/{gneg}, elapsed {g.Elapsed}, index {g.Index} (unchanged)";
            var g3 = new Grievance(griev.days[0], 0, false); bool ghuge = g3.Tick(1000f);
            string ghugeS = $"Grievance Tick(1000): returned {ghuge}, over {g3.Over}, elapsed {g3.Elapsed}, index {g3.Index}, grade {g3.Grade}";

            sb.AppendLine("Zero / tiny / huge / hostile probes (day 1 Rush, day 2 Wire, day 1 Grievance, seed 0):");
            foreach (var line in new[] { zero, tiny, hugeS, nan, neg, wzero, wtiny, whugeS, wnan, wneg, gzero, ghugeS })
                sb.AppendLine("  " + line);

            if (!r4.Over || float.IsNaN(r4.Elapsed))
            {
                AddFinding("Medium", "Frame times: NaN dt", "new Rush(tubes.days[0], 0).Tick(float.NaN) then Tick(0.05f)",
                    "Rush.Elapsed becomes NaN; Over stays false for every later tick (elapsed NaN, Left NaN, grade 0). A caller looping while(!Over) never terminates. Wire.Tick(float.NaN) does the same.",
                    "At the top of Rush.Tick and Wire.Tick add the guard Grievance.Tick already has: if (!(dt > 0) || float.IsInfinity(dt)) return false; (or reject NaN/negative explicitly).");
            }
            if (r5.Elapsed < 0)
            {
                AddFinding("Low", "Frame times: negative dt", "new Rush(tubes.days[0], 0).Tick(-0.5f)",
                    "Rush.Elapsed goes to -0.5 and Left to 40.5 (Wire.Tick(-0.5f) also rewinds Elapsed; during Standby a negative dt extends Standby instead).",
                    "Reject non-positive dt in Rush.Tick and Wire.Tick as Grievance.Tick does.");
            }
            sb.AppendLine();
        }

        // Same total time: schedules for every day and a few seeds, idle and reactive.
        float[] dts = { 0.001f, 0.02f, 0.05f, 0.25f, 1.0f, 10.0f };
        var schedules = new List<(string name, Func<float, List<float>> make)>();
        foreach (float d in dts) schedules.Add(($"dt={d.ToString("0.###", Inv)}", total => Steps(total, d)));
        schedules.Add(("irregular", total => Irregular(total, 4242)));
        schedules.Add(("one step", total => new List<float> { total }));

        // Idle invariance across all days (seed 0), standard and relaxed.
        sb.AppendLine("Idle-round invariance across all days/seeds 0..4 (a schedule is 'same as dt=0.02' when the full final signature matches; Wire is ticked 10 extra wall seconds to cover Standby pauses and residual Standby after Over is excluded from the comparison):");
        foreach (string game in new[] { "Rush", "Wire", "Grievance" })
        {
            int cases = 0;
            var diff = schedules.ToDictionary(s => s.name, _ => 0);
            var example = new Dictionary<string, string>();
            int days = game == "Wire" ? 9 : 10;
            for (int d = 1; d <= days; d++)
            for (int seed = 0; seed < 5; seed++)
            foreach (bool relaxed in new[] { false, true })
            {
                float totalBase = game == "Rush" ? (relaxed ? 60f : 40f) : game == "Wire" ? new Wire(air.For(d + 1), seed, relaxed).Length : (relaxed ? 60f : 40f);
                // Wire Standby pauses the speech clock, so tick 10 extra seconds of wall time to let every schedule reach the end.
                float total = game == "Wire" ? totalBase + 10f : totalBase;
                string baselineSig = null;
                // baseline at dt=0.02 first
                string SigFor(string name, Func<float, List<float>> make)
                {
                    return game switch
                    {
                        "Rush" => RushIdleSig(tubes.days[d - 1], seed, relaxed, make(total)),
                        "Wire" => WireIdleSig(air.For(d + 1), seed, relaxed, make(total)),
                        _ => GrievanceIdleSig(griev.days[d - 1], seed, relaxed, make(total)),
                    };
                }
                baselineSig = SigFor("dt=0.02", total2 => Steps(total2, 0.02f));
                cases++;
                foreach (var (name, make) in schedules)
                {
                    if (name == "dt=0.02") continue;
                    string sig = SigFor(name, make);
                    bool coreDiff = game == "Wire"
                        ? sig.Substring(0, sig.IndexOf('|')) != baselineSig.Substring(0, baselineSig.IndexOf('|'))
                        : sig != baselineSig;
                    if (coreDiff) { diff[name]++; if (!example.ContainsKey(name)) example[name] = $"day {d} seed {seed} relaxed={relaxed}: {sig}"; }
                }
            }
            sb.AppendLine($"{game} ({cases} day/seed/speed idle rounds; differences vs dt=0.02):");
            foreach (var (name, _) in schedules)
            {
                if (name == "dt=0.02") continue;
                sb.AppendLine($"  {name}: {diff[name]}/{cases} differ" + (example.TryGetValue(name, out var ex) ? $" (e.g. {ex})" : ""));
            }
        }
        sb.AppendLine();

        // Explicit Rush step-dependence example + finding.
        {
            string rb = RushIdleSig(tubes.days[0], 0, false, Steps(40f, 0.02f));
            string rt = RushIdleSig(tubes.days[0], 0, false, Steps(40f, 0.001f));
            string rq = RushIdleSig(tubes.days[0], 0, false, Steps(40f, 0.25f));
            string r1 = RushIdleSig(tubes.days[0], 0, false, Steps(40f, 1f));
            string rX = RushIdleSig(tubes.days[0], 0, false, new List<float> { 40f });
            sb.AppendLine($"Rush step examples (day 1 seed 0 standard, idle 40 s): dt=0.02 [{rb}]; dt=0.001 [{rt}]; dt=0.25 [{rq}]; dt=1 [{r1}]; one step [{rX}].");
            string wb = WireIdleSig(air.speeches[0], 0, false, Steps(air.For(2) != null ? new Wire(air.For(2), 0, false).Length + 10f : 50f, 0.02f));
            string w10 = WireIdleSig(air.speeches[0], 0, false, Steps(new Wire(air.For(2), 0, false).Length + 10f, 10f));
            sb.AppendLine($"Wire step examples (day 2 seed 0 standard, idle until 10 s past Length): dt=0.02 [{wb}]; dt=10 [{w10}].");
            if (rb != rt || rb != rq || rb != r1)
                AddFinding("Low", "Frame times: Rush step dependence", "new Rush(tubes.days[0], 0, false), idle 40 s at dt=0.02 vs 0.001 vs 0.25 vs 1.0",
                    $"Same total time, different final state because Rush.Tick subtracts dt from due without carrying the overshoot and handles at most one arrival/jam per call. Day 1 seed 0 standard: dt=0.02 [{rb}]; dt=0.001 [{rt}]; dt=0.25 [{rq}]; dt=1 [{r1}]; one step [{rX}]. Wire and Grievance idle states match across schedules (Wire only breaks at dt=10 because a tick that starts in Standby discards dt beyond the 1.7 s pause: [{w10}]).",
                    "If frame-rate independence is required, carry the due-timer overshoot and loop arrivals per Tick (or run Rush on an internal fixed 0.02 s accumulator); otherwise document that Rush depends on frame step.");
        }

        // Reactive players: grade by step size, all days seed 0 standard and relaxed, plus example.
        sb.AppendLine("Reactive (scripted correct-as-soon-as-possible) players, all days seed 0, standard and relaxed, grade counts by step:");
        foreach (string game in new[] { "Rush", "Wire", "Grievance" })
        {
            var gradeCounts = dts.ToDictionary(d => d, _ => new int[3]);
            var example = new Dictionary<float, string>();
            int days = game == "Wire" ? 9 : 10;
            int totalRounds = 0;
            for (int d = 1; d <= days; d++)
            foreach (bool relaxed in new[] { false, true })
            {
                totalRounds++;
                float total = game == "Rush" ? (relaxed ? 60f : 40f) : game == "Wire" ? new Wire(air.For(d + 1), 0, relaxed).Length : (relaxed ? 60f : 40f);
                string baseRes = null;
                foreach (float dt in new[] { 0.001f, 0.02f, 0.05f, 0.25f, 1.0f })
                {
                    string res = game switch
                    {
                        "Rush" => RushReactive(tubes.days[d - 1], 0, relaxed, dt, total),
                        "Wire" => WireReactive(air.For(d + 1), 0, relaxed, dt, total),
                        _ => GrievanceReactive(griev.days[d - 1], 0, relaxed, dt, total),
                    };
                    int grade = res[6] - '0'; // "grade=X ..."
                    gradeCounts[dt][grade]++;
                    example.TryAdd(dt, $"day {d} relaxed={relaxed}: {res}");
                    if (dt == 0.02f) baseRes = res;
                }
            }
            sb.AppendLine($"{game} ({totalRounds} rounds; grade 0/1/2 counts per step):");
            foreach (float dt in new[] { 0.001f, 0.02f, 0.05f, 0.25f, 1.0f })
                sb.AppendLine($"  dt={dt.ToString("0.###", Inv)}: {gradeCounts[dt][0]}/{gradeCounts[dt][1]}/{gradeCounts[dt][2]}  example: {example[dt]}");
        }
        sb.AppendLine();
    }

    static void Main(string[] args)
    {
        var sb = new StringBuilder();
        var book = LoadFresh<Book>(Json("Docket.json"));
        book.Validate();
        sb.AppendLine("Department of Order - D50 core fuzz");
        sb.AppendLine("Reads Core/*.cs by link and all content JSON from Assets/DepartmentOfOrder/Content/Resources. Records.cs is NOT run (Unity JsonUtility); its read/write logic is mirrored in C#.");
        sb.AppendLine();
        DamagedHistories(book, sb);
        CampaignInvariants(book, sb);
        ContentFuzz(sb);
        FrameTimes(sb, book);
        sb.AppendLine("== Findings summary ==");
        if (Findings.Count == 0) sb.AppendLine("No findings recorded.");
        int n = 0;
        foreach (var f in Findings.OrderBy(f => f.Severity == "High" ? 0 : f.Severity == "Medium" ? 1 : 2).ThenBy(f => f.Area))
        {
            n++;
            sb.AppendLine($"[{n}] {f.Severity} | {f.Area} | Example: {f.Example}");
            sb.AppendLine($"    Detail: {f.Detail}");
            sb.AppendLine($"    Suggested fix: {f.Fix}");
        }
        Console.Write(sb.ToString());
    }
}
