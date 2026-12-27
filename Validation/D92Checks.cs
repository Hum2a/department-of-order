using System;
using System.IO;
using System.Text.RegularExpressions;

// D92 small bug fixes whose owners are pure data or Unity-free files. The four remaining
// fixes live in Unity classes, so their checks read the exact production source contract.
static class D92Checks
{
    static int checks;
    static void Require(bool ok, string what) { checks++; if (!ok) throw new Exception("D92Checks: " + what); }

    static string Game(string path) => File.ReadAllText(Path.Combine("Assets", "DepartmentOfOrder", path));

    static string Method(string source, string signature)
    {
        int at = source.IndexOf(signature, StringComparison.Ordinal);
        if (at < 0) return "";
        int open = source.IndexOf('{', at);
        if (open < 0) return "";
        int depth = 0;
        for (int i = open; i < source.Length; i++)
        {
            if (source[i] == '{') depth++;
            else if (source[i] == '}' && --depth == 0) return source.Substring(at, i - at + 1);
        }
        return "";
    }

    static void SettingsRecovery()
    {
        string session = Game("Gameplay/Session.cs");
        Require(session.Contains("LoadPreferences();") && !Regex.IsMatch(session, @"FromJsonOverwrite\(File\.ReadAllText\(known\)"),
            "startup uses the recovery loader");
        string read = Method(session, "bool ReadPreferences(string path)");
        Require(read.Length > 0 && read.Contains("JsonUtility.FromJsonOverwrite") && read.Contains("new Preferences()"),
            "preferences are read into a fresh object");
        string keep = Method(session, "string KeepDamagedPreferences(string path)");
        Require(keep.Length > 0 && keep.Contains(".damaged") && keep.Contains("File.Move") && keep.Contains("File.Exists(keep)"),
            "damaged preferences are kept under a fresh .damaged name");
        string load = Method(session, "void LoadPreferences()");
        Require(load.Length > 0, "LoadPreferences exists");
        Require(load.Contains("ReadPreferences(settings)") && load.Contains("ReadPreferences(settings+\".bak\")"),
            "primary and last-good .bak are tried");
        Require(load.Contains("KeepDamagedPreferences(settings)") && load.Contains("File.Copy(settings+\".bak\",settings,true)"),
            "damaged primary is kept aside and the good copy restored");
        Require(load.Contains("record.recovered") && load.Contains("session.unreadable-preferences-defaults"),
            "recovery and fallback warnings remain");
        Require(load.Contains("Path.Combine(folder,\"campaign-preferences.json\")") && load.Contains("old+\".bak\""),
            "older-folder preferences and their backups are still read-only fallbacks");
    }

    public static void Run()
    {
        SettingsRecovery();
        Console.WriteLine($"PASS D92: {checks} checks (settings recovery keeps damaged file and restores .bak)");
    }
}
