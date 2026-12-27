using System.Text;

// D60: every character the game can print has to be in the reading typeface.
// A missing one would be borrowed from Windows, and look different on every PC.
static class GlyphChecks
{
    const string Game = "Assets/DepartmentOfOrder";

    static HashSet<int> Read(string path)
    {
        var b = File.ReadAllBytes(path);
        int U16(int at) => b[at] << 8 | b[at + 1];
        int U32(int at) => U16(at) << 16 | U16(at + 2);
        int map = -1;
        for (int i = 0; i < U16(4); i++)
            if (Encoding.ASCII.GetString(b, 12 + i * 16, 4) == "cmap") map = U32(12 + i * 16 + 8);
        if (map < 0) throw new Exception("No character map in " + path);
        var set = new HashSet<int>();
        for (int i = 0; i < U16(map + 2); i++)
        {
            int at = map + U32(map + 4 + i * 8 + 4);
            if (U16(at) != 4) continue;
            int n = U16(at + 6) / 2;
            for (int k = 0; k < n; k++)
                for (int c = U16(at + 16 + n * 2 + k * 2); c <= U16(at + 14 + k * 2) && c < 0xffff; c++) set.Add(c);
        }
        return set;
    }

    static int Missing(HashSet<int> has, string text, string where)
    {
        foreach (char c in text)
            if (c >= ' ' && c != '\uFEFF' && !has.Contains(c))
                throw new FormatException($"{where} prints '{c}' (U+{(int)c:X4}), which the typeface lacks");
        return text.Length;
    }

    public static void Run()
    {
        var files = Directory.GetFiles(Game + "/Content/Resources", "*.json").ToList();
        foreach (var folder in new[] { "Core", "Gameplay", "UI", "World" }) files.AddRange(Directory.GetFiles(Game + "/" + folder, "*.cs"));
        long read = 0;
        foreach (var weight in new[] { "Regular", "Bold" })
        {
            var has = Read($"{Game}/UI/Resources/Type/IBMPlexMono-{weight}.ttf");
            // Accents for later translation.
            Missing(has, "ÀÂÄÅÆÇÉÈÊËÍÎÏÑÓÔÖØÚÜßŁŃŚŻČĚŘŠŽŐŰĞİŞ“”‘’«»¿¡–—…€£", "Translation");
            foreach (var f in files) read += Missing(has, File.ReadAllText(f), Path.GetFileName(f));
            bool caught = false;
            try { Missing(has, "\u25B2", "Self-check"); } catch (FormatException) { caught = true; }
            if (!caught) throw new Exception("The glyph check misses a missing character");
        }
        Console.WriteLine($"PASS typeface: every character in {files.Count} files is in both weights ({read / 2} read)");
    }
}
