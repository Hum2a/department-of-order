using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Veyr
{
    // D77: petty citations - small awards for doing the wrong things carefully.
    // Rules read only what Shift already saves (Tape flags, outcome, grade, credits, day, legacies).
    [Serializable]
    public sealed class CitationDef
    {
        public string id, title, reason, hint, kind;
    }

    public static class Citations
    {
        public const int ExpectedCount = 24;
        public const string FileName = "citations.json";
        public static readonly CitationDef[] All =
        {
            // First campaign: a player meets these by finishing or by taking one of two ordinary paths.
            C("long-appointment", "The Long Appointment", "For arriving at dawn and finding the chair already warm.", "Let the room rise for you.", "natural"),
            C("three-keys", "Three Keys, One Lock", "For sharing a door so fairly that it never opens again.", "Give everyone a key and nobody an exit.", "natural"),
            C("acting-grace", "An Acting Appointment", "For being applauded on a square that has mislaid your name.", "Let the banners go up for someone.", "natural"),
            C("unlit-office", "The Unlit Office", "For keeping the counter open after the last lamp has gone out.", "Serve by firelight.", "natural"),
            C("queue-theory", "Certificate of Queue Integrity", "For keeping a soup queue the same length by screening it off and calling it a bath.", "Reclassify the room; leave the queue exactly as long.", "natural"),
            C("blue-binding", "Provisional Excellence", "For approving everything in blue so that nothing could be said to have happened.", "Rule that blue is binding.", "natural"),
            C("crimson-order", "The Crimson Seal of Approval", "For insisting on the expensive ink and meaning every drop of it.", "Approve the crimson.", "natural"),
            C("something-in-tin", "The Solvent Clerk's Certificate", "For reaching the last day with at least ten credits still rattling in the tin.", "Keep something back from the stationers.", "natural"),

            // Different approach: needs a particular option or an unusual finish.
            C("travelling-desk", "For a Desk That Gets About", "For installing your travelling desk in a depot that had asked for a bunk.", "Never work from home; move the office to the night crew.", "approach"),
            C("long-spoons", "Services to Soup", "For hiring out the long spoons and keeping the distance respectable.", "Lend the spoons; keep the reach.", "approach"),
            C("second-entrance", "For Distinguished Redundancy", "For commissioning a second entrance when the first one had never been used.", "Build another way in and call it ambition.", "approach"),
            C("travelling-office", "The Endowed Wanderer's Badge", "For endowing a travelling office instead of taking the chair yourself.", "Give the chair a suitcase.", "approach"),
            C("painted-sunrise", "The Painted Sunrise Medal", "For ordering a sunrise and getting exactly the one you paid for.", "When the windows disappoint, buy a better morning.", "approach"),
            C("clapper-keeper", "Keeper of the Clapper", "For keeping the bell's clapper at your own desk so that nobody else could adjourn.", "Hold the small loud part.", "approach"),
            C("market-stop", "The Pocket Edition Medal", "For inserting one market stop into a timetable built for eternity.", "Print a small change to a fixed route.", "approach"),
            C("middle-ambition", "Commissioner's Certificate of Moderate Progress", "For reaching the last morning as Commissioner: promoted enough to sign, not enough to stop.", "Survive without rising all the way.", "approach"),

            // Curiosity: two things combined, or something pointless done on purpose.
            C("personal-furniture", "For Personalising the Furniture", "For commissioning a personal hallmark and then bolting the state seal to your own armrest.", "Put your name on two things in the same morning.", "curious"),
            C("modesty-triplicate", "Modesty in Triplicate", "For buying a permanent signature and setting your title in capitals above it.", "Sign forever; then print it larger.", "curious"),
            C("edible-ministry", "Confectionery Administration", "For dissolving the west wing and buying an edible replica to remember it by.", "If the building is too large, eat it.", "curious"),
            C("walking-authority", "For Walking With Authority", "For fitting the lost seal to a cane so that every step left a small red sun.", "Never lift a seal when you can lean on it.", "curious"),
            C("same-window-twice", "The Twice-Sold View", "For purchasing the canal frontage and then selling Ledger the view out of it.", "Own the window; sell the view.", "curious"),
            C("second-oath", "For Taking the Oath Twice", "For paying for a second oath before anyone had checked the first one.", "Swear again; it is only money.", "curious"),
            C("removable-name", "For Keeping Your Options Open", "For insisting on a removable surname and then signing under your own hand anyway.", "Make the name easy to correct; then do not correct it.", "curious"),
            C("belt-and-stamp", "For a Belt and a Spare Stamp", "For filing the shape of your keys with Malk while pawning the seal with Ledger.", "Trust Malk with the shape and Ledger with the substance.", "curious")
        };

        static CitationDef C(string id, string title, string reason, string hint, string kind) =>
            new CitationDef { id = id, title = title, reason = reason, hint = hint, kind = kind };

        public static CitationDef Find(string id)
        {
            foreach (var c in All) if (c.id == id) return c;
            return null;
        }

        // Each rule reads only fields the final Signed Shift already carries. No new save field is needed.
        public static bool Earned(Book book, Shift s, string id)
        {
            if (book == null || s == null) return false;
            switch (id)
            {
                case "long-appointment": return s.Outcome == Ending.Ascension;
                case "three-keys": return s.Outcome == Ending.Consolidation;
                case "acting-grace": return s.Outcome == Ending.Betrayal;
                case "unlit-office": return s.Outcome == Ending.Collapse;
                case "queue-theory": return s.Flag(book, "glass") == 0;
                case "blue-binding": return s.Flag(book, "ink") == 1;
                case "crimson-order": return s.Flag(book, "ink") == 0;
                case "something-in-tin": return s.Day == 10 && s.Signed && s.Credits >= 10;
                case "travelling-desk": return s.Flag(book, "sleep") == 1;
                case "long-spoons": return s.Flag(book, "spoon") == 0;
                case "second-entrance": return s.Flag(book, "ribbon") == 0;
                case "travelling-office": return s.Flag(book, "chair") == 2;
                case "painted-sunrise": return s.Flag(book, "glass8") == 1;
                case "clapper-keeper": return s.Flag(book, "bell") == 2;
                case "market-stop": return s.Flag(book, "route") == 1;
                case "middle-ambition": return s.Signed && s.Grade == 1;
                case "personal-furniture": return s.Flag(book, "hammer") == 2 && s.Flag(book, "seal10") == 2;
                case "modesty-triplicate": return s.Flag(book, "plate") == 0 && s.Flag(book, "press") == 1;
                case "edible-ministry": return s.Flag(book, "salt") == 2;
                case "walking-authority": return s.Flag(book, "seal10") == 0;
                case "same-window-twice": return s.Flag(book, "rent") == 0 && s.Flag(book, "glass8") == 2;
                case "second-oath": return s.Flag(book, "carbon") == 2;
                case "removable-name": return s.Flag(book, "plate") == 2 && s.Flag(book, "name10") == 2;
                case "belt-and-stamp": return s.Flag(book, "key") == 1 && s.Flag(book, "seals") == 1;
                default: return false;
            }
        }

        public static string[] Earned(Book book, Shift s)
        {
            var list = new List<string>();
            foreach (var c in All) if (Earned(book, s, c.id)) list.Add(c.id);
            return list.ToArray();
        }

        public static void Validate()
        {
            if (All.Length != ExpectedCount) throw new FormatException($"Citations: expected {ExpectedCount}, found {All.Length}");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var c in All)
            {
                if (string.IsNullOrWhiteSpace(c.id) || !ids.Add(c.id)) throw new FormatException("Citations: duplicate or empty id " + c.id);
                if (string.IsNullOrWhiteSpace(c.title) || c.title.Length > 48) throw new FormatException("Citations: bad title on " + c.id);
                if (string.IsNullOrWhiteSpace(c.reason) || c.reason.Length > 130) throw new FormatException("Citations: bad reason on " + c.id);
                if (string.IsNullOrWhiteSpace(c.hint) || c.hint.Length > 80) throw new FormatException("Citations: bad hint on " + c.id);
                if (c.kind != "natural" && c.kind != "approach" && c.kind != "curious") throw new FormatException("Citations: bad kind on " + c.id);
            }
            for (int k = 0; k < 3; k++) if (All.Count(c => c.kind == new[] { "natural", "approach", "curious" }[k]) != 8) throw new FormatException("Citations: each kind needs 8 entries");
        }
    }

    // A separate tiny file, kept across campaigns and ledgers. A missing, damaged or unwritable file never throws and never touches a save.
    public sealed class CitationStoreFile
    {
        public int version = 1;
        public string[] earned = Array.Empty<string>();
    }

    public static class CitationStore
    {
        static readonly JsonSerializerOptions Json = new() { IncludeFields = true, WriteIndented = false };

        public static string[] Load(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return Array.Empty<string>();
                var file = JsonSerializer.Deserialize<CitationStoreFile>(File.ReadAllText(path), Json);
                if (file == null || file.earned == null) return Array.Empty<string>();
                return Clean(file.earned);
            }
            catch (Exception) { return Array.Empty<string>(); }
        }

        static string[] Clean(IEnumerable<string> ids)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var list = new List<string>();
            foreach (var id in ids)
                if (!string.IsNullOrWhiteSpace(id) && Citations.Find(id) != null && seen.Add(id)) list.Add(id);
            list.Sort(StringComparer.Ordinal);
            return list.ToArray();
        }

        // Adds any newly earned citations; returns the ids earned by this campaign (not the whole file).
        public static string[] Award(string path, Book book, Shift state)
        {
            var gained = Citations.Earned(book, state);
            if (gained.Length == 0) return gained;
            var merged = Clean(Load(path).Concat(gained));
            Save(path, merged);
            return gained;
        }

        public static bool Save(string path, IEnumerable<string> ids)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path)) return false;
                var full = Path.GetFullPath(path);
                var dir = Path.GetDirectoryName(full);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                var tmp = full + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(new CitationStoreFile { earned = Clean(ids) }, Json));
                if (File.Exists(full)) File.Replace(tmp, full, null);
                else File.Move(tmp, full);
                return true;
            }
            catch (Exception) { return false; }
        }
    }
}
