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
        Require(load.Contains("session.preferences-recovered") && load.Contains("session.unreadable-preferences-defaults"),
            "recovery and fallback warnings remain");
        Require(load.Contains("Path.Combine(folder,\"campaign-preferences.json\")") && load.Contains("old+\".bak\""),
            "older-folder preferences and their backups are still read-only fallbacks");
    }

    static void ControllerPrompts()
    {
        string curtain = Game("Gameplay/Curtain.cs");
        string device = Method(curtain, "void Device(");
        Require(device.Length > 0, "Device exists");
        Require(device.Contains("g==null||!g.added||!g.enabled") || device.Contains("g==null") && device.Contains("!g.added"),
            "an absent, removed or disabled controller clears the pad mode");
        Require(device.Contains("mouse.leftButton.wasPressedThisFrame") && device.Contains("mouse.rightButton.wasPressedThisFrame") &&
            device.Contains("mouse.middleButton.wasPressedThisFrame"),
            "a mouse click counts as mouse activity");
        Require(device.Contains("mouse.delta.IsActuated()") && device.Contains("k.anyKey.wasPressedThisFrame"),
            "keyboard press and mouse motion still switch to keyboard prompts");
        Require(device.Contains("if(pad!=was)Draw();"), "a prompt change redraws the current page");
        Require(Regex.Matches(curtain + Game("Gameplay/Session.cs"), @"Device\(k,g,mouse\);").Count >= 2,
            "both scene input and normal pages update the active device every frame");
    }

    static void BoothSame()
    {
        string booth = Game("World/Booth.cs");
        Require(!booth.Contains("Substring("), "Booth.Same no longer allocates substrings");
        string same = Method(booth, "bool FamilyMatches(");
        Require(same.Length > 0 && same.Contains("LastIndexOf(' ')") && same.Contains("string.CompareOrdinal("),
            "family comparison uses ordinal offsets");
        Require(same.Contains("person==null||speaker==null") && same.Contains("length==speaker.Length-b"),
            "family comparison keeps the null and length checks");
        Require(booth.Contains("public static bool Same(string person,string speaker)=>FamilyMatches(person,speaker)"),
            "Same delegates to the allocation-free comparison");
    }

    static void AudioCleanup()
    {
        string foley = Game("Audio/Foley.cs");
        string resonance = Game("Audio/Resonance.cs");
        string conductor = Game("Audio/Conductor.cs");
        Require(Regex.Matches(foley + conductor, @"void OnDestroy\(\)").Count == 1, "one OnDestroy tears down the sound bus");
        string destroy = Method(foley, "void OnDestroy()");
        Require(destroy.Length > 0 && destroy.Contains("Clear();") && destroy.Contains("ReleaseResonance();") &&
            destroy.Contains("ReleaseConductor();") && destroy.Contains("ReleaseFoley();"),
            "OnDestroy releases props, resonance, conductor and foley");
        string own = Method(foley, "void ReleaseFoley()");
        Require(own.Length > 0 && own.Contains("a.Stop()") && own.Contains("a.clip=null") && own.Contains("Destroy(c)"),
            "Foley stops sources before destroying its clips");
        foreach (var name in new[]
        {
            "bed", "motor", "keys", "shoes", "toy", "desk", "click", "thump", "bell", "step", "flick", "slap",
            "sweep", "pop", "buzz", "klaxon", "slam", "bleep", "complaint"
        })
            Require(Regex.IsMatch(own, @"\b" + name + @"\b"), "Foley releases " + name);
        string res = Method(resonance, "void ReleaseResonance()");
        Require(res.Length > 0 && res.Contains("station.Stop()") && res.Contains("a.Stop()") &&
            res.Contains("Destroy(station.gameObject)") && res.Contains("Destroy(c)"),
            "Resonance stops and releases its sources and clips");
        foreach (var name in new[] { "market", "foundry", "station", "rustle", "ring", "clack", "door" })
            Require(Regex.IsMatch(res, @"\b" + name + @"\b"), "Resonance releases " + name);
        string con = Method(conductor, "void ReleaseConductor()");
        Require(con.Length > 0 && con.Contains("fanfare.Stop()") && con.Contains("Strike(now)") &&
            con.Contains("Strike(next)") && con.Contains("leaving.Clear()") && con.Contains("stings.Clear()") &&
            con.IndexOf("fanfare.Stop()", StringComparison.Ordinal) < con.IndexOf("foreach(var s in stings.Values)Strike(s)", StringComparison.Ordinal),
            "Conductor stops the fanfare before releasing stings, parts and stands");
        string strike = Method(conductor, "void Strike(Stand s)");
        Require(strike.Length > 0 && strike.Contains("a.Stop()") && strike.IndexOf("a.Stop()", StringComparison.Ordinal) < strike.IndexOf("Destroy(a)", StringComparison.Ordinal) &&
            strike.Contains("if(c)Switchboard.Retire(c);") && strike.Contains("if(s==null||s.dropped)return;"),
            "Strike never releases a stand twice or stops a clip after destroying it");
        Require(Regex.IsMatch(Game("Audio/Switchboard.cs"), @"static void Retire\(AudioClip clip\)=>Destroy\(clip,\.5f\);"),
            "Retire destroys the clip, once the mixer has let go of it");
    }

    public static void Run()
    {
        SettingsRecovery();
        ControllerPrompts();
        BoothSame();
        AudioCleanup();
        Console.WriteLine($"PASS D92: {checks} checks (settings recovery, live controller prompts, allocation-free Booth.Same, released audio)");
    }
}
