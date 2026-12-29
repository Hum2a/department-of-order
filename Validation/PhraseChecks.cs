using System.Text.Json;
using System.Text.RegularExpressions;
using Veyr;

static class PhraseChecks
{
    const string Root = "Assets/DepartmentOfOrder/";
    // Keep the scan independent of Phrasebook.Required. A declaration is not evidence of use.
    public static void Run()
    {
        var book = JsonSerializer.Deserialize<Phrasebook>(
            File.ReadAllText(Root + "Content/Resources/Phrases.json"),
            new JsonSerializerOptions { IncludeFields = true });
        book.Validate();
        var gaps = book.phrases.ToDictionary(p => p.id, p => Phrasebook.Gaps(p.id, p.text));
        var used = new HashSet<string>();
        int calls = 0;
        void Check(string id, int count, string file)
        {
            if (!gaps.TryGetValue(id, out int expected))
                throw new Exception($"{file}: missing phrase {id}");
            if (expected != count)
                throw new Exception($"{file}: {id} expects {expected} arguments, got {count}");
            used.Add(id);
        }

        foreach (string dir in new[] { "Gameplay", "World", "Editor", "Content", "Core", "UI", "Audio" })
        foreach (string file in Directory.EnumerateFiles(Root + dir, "*.cs", SearchOption.AllDirectories))
        {
            if (Path.GetFileName(file) == "Phrasebook.cs") continue;
            string code = Regex.Replace(File.ReadAllText(file), @"//[^\r\n]*|/\*[\s\S]*?\*/", "");
            var direct = new HashSet<int>();
            foreach (Match m in Regex.Matches(code, @"\b(?:T|words\.Get)\s*\(\s*""([^""]+)"""))
            {
                Check(m.Groups[1].Value, Arguments(code, m.Index + m.Length), file);
                direct.Add(m.Groups[1].Index);
                calls++;
            }
            // These raw ids pass through data, e.g. a refusal code or a painted sign.
            foreach (Match m in Regex.Matches(code, @"""((?:sign|spot|board|rank|patron|effect|office|record|wheel)\.[a-z0-9-]*[a-z0-9])"""))
            {
                string id = m.Groups[1].Value;
                if (!direct.Contains(m.Groups[1].Index)) Check(id, 0, file);
            }
        }
        for (int i = 1; i <= 6; i++)
        {
            string id = "sign.shutter-" + i;
            Check(id, 0, "Wards.cs");
            var item = book.phrases.Single(x => x.id == id);
            Reject(book.phrases.Where(x => x != item).ToArray(), id);
            Reject(book.phrases.Select(x => x == item ? new Phrase { id = id, text = "{0}" } : x).ToArray(), id);
        }
        var unused = gaps.Keys.Except(used).OrderBy(x => x).ToArray();
        if (unused.Length > 0) throw new Exception("Unused phrases: " + string.Join(", ", unused));
        Console.WriteLine($"PASS D30: {used.Count} ids, {calls} literal calls, {gaps.Values.Count(v => v > 0)} formatted, six shutters and 12 invalid copies");
    }

    static void Reject(Phrase[] copy, string id)
    {
        try { new Phrasebook { phrases = copy }.Validate(); }
        catch (FormatException e) when (e.Message.EndsWith(" " + id, StringComparison.Ordinal)) { return; }
        throw new Exception("Accepted invalid shutter " + id);
    }

    // Count commas outside quoted strings, nested calls, indexers and initializers.
    static int Arguments(string code, int start)
    {
        int depth = 1, count = 0;
        char quote = '\0';
        for (int i = start; i < code.Length; i++)
        {
            char c = code[i];
            if (quote != '\0')
            {
                if (c == '\\') i++;
                else if (c == quote) quote = '\0';
            }
            else if (c == '"' || c == '\'') quote = c;
            else if (c is '(' or '[' or '{') depth++;
            else if (c is ')' or ']' or '}') { if (--depth == 0) return count; }
            else if (c == ',' && depth == 1) count++;
        }
        throw new Exception("Unclosed phrase call");
    }
}
