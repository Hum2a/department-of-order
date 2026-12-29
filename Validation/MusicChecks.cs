using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Veyr;

// D107: silence, the quiet intro, the gentle first street tune, the softer title and the mix
// under speech. MusicPlan is pure C#, so the timing is checked by running it frame by frame.
static class MusicChecks
{
    static int checks;
    static void Require(bool ok, string what) { checks++; if (!ok) throw new Exception("MusicChecks: " + what); }
    static bool Near(float a, float b, float within) => Math.Abs(a - b) <= within;

    sealed class Rig
    {
        public readonly MusicPlan Plan = new MusicPlan();
        public int Starts, Releases;
        public void Ask(string cue) => Plan.Ask(cue);
        public void Run(float seconds, float dt = .05f, bool ready = true)
        {
            int steps = (int)Math.Round(seconds / dt);
            for (int i = 0; i < steps; i++)
            {
                Plan.Update(dt, cue => ready);
                if (Plan.StartPending)
                {
                    string cue = Plan.Wanted;
                    Starts++;
                    Plan.Started(cue, 1.25f);
                }
                if (Plan.ReleasePending)
                {
                    Releases++;
                    Plan.Released();
                }
            }
        }
    }

    public static void Run()
    {
        Silence();
        SilenceThenTune();
        TuneThenSilenceTwiceQuickly();
        SkippingIntroEarly();
        IntroThenTitleAgain();
        ComingStraightBack();
        VolumeZero();
        CueLevels();
        Console.WriteLine($"PASS D107: {checks} music checks");
    }

    static void Silence()
    {
        var r = new Rig();
        r.Ask("title");
        r.Run(1.25f);
        Require(r.Plan.Current == "title", "start-up title begins");
        Require(Near(r.Plan.Level, .5f, .04f), "start-up title is half risen after 1.25 s");
        r.Run(1.25f);
        Require(Near(r.Plan.Level, 1f, .04f), "start-up title rises over about 2.5 s");
        Require(r.Starts == 1, "one title stand started");

        r.Ask("");
        r.Run(.05f);
        Require(r.Plan.Wanted == "", "silence is wanted at once");
        Require(r.Plan.Stopping && r.Plan.Current == "title", "title starts fading out on silence");
        r.Run(.55f);
        Require(Near(r.Plan.Level, .5f, .05f), "silence fades the tune over about 1.2 s");
        r.Run(.6f);
        Require(r.Plan.Current == "" && r.Plan.Level == 0 && r.Releases == 1, "release after the 1.2 s fade");
        int starts = r.Starts;
        r.Run(5f);
        Require(r.Starts == starts && r.Plan.Current == "" && !r.Plan.StartPending, "nothing starts while silent");
    }

    static void SilenceThenTune()
    {
        var r = new Rig();
        r.Ask("title");
        r.Run(3f);
        r.Ask("");
        r.Run(1.5f);
        Require(r.Plan.Current == "" && r.Releases == 1, "silence releases the title");

        r.Ask("archive");
        r.Run(.05f);
        Require(r.Plan.Wanted == "archive" && r.Plan.WaitLeft > 2.9f, "the tune after silence waits about 3 s");
        r.Run(2.8f);
        Require(r.Plan.Current == "" && r.Starts == 1, "no tune starts during the 3 s wait");
        r.Run(.2f);
        Require(r.Plan.Current == "archive" && r.Starts == 2, "the tune starts after the wait");
        r.Run(2f);
        Require(Near(r.Plan.Level, .5f, .05f), "the returning tune is half risen after about 2 s");
        r.Run(2f);
        Require(Near(r.Plan.Level, 1f, .04f), "the returning tune rises over about 4 s");

        // Going back to a tune still starts cleanly at the top of a phrase.
        const int phrase = 8000 * 8, length = 95000 * 8000;
        int place = 1234567;
        Require(MusicPlan.PhraseStart(place, phrase, length) == place / phrase * phrase, "resume snaps to the top of a phrase");
        Require(MusicPlan.PhraseStart(length - 1, phrase, length) == (length - 1) / phrase * phrase && MusicPlan.PhraseStart(length - 1, phrase, length) < length, "resume stays inside the reel");
    }

    static void TuneThenSilenceTwiceQuickly()
    {
        var r = new Rig();
        r.Ask("archive");
        r.Run(4f);
        Require(r.Plan.Current == "archive" && r.Starts == 1 && Near(r.Plan.Level, 1f, .04f), "archive is playing");

        r.Ask("");
        r.Run(.15f);
        Require(r.Plan.Stopping && r.Plan.Level < 1f && r.Plan.Level > 0, "first silence begins fading");
        r.Ask("archive");
        r.Run(.15f);
        Require(r.Starts == 1 && r.Plan.Stopping, "returning to the same tune does not double up during the fade");
        r.Ask("");
        r.Run(.1f);
        Require(r.Plan.Wanted == "", "the second silence wins");
        r.Run(2f);
        Require(r.Plan.Current == "" && r.Plan.Level == 0 && r.Releases == 1 && r.Starts == 1, "one clean release, no tune left");
        r.Run(4f);
        Require(r.Plan.Current == "" && r.Plan.Wanted == "" && r.Starts == 1, "nothing starts later and nothing leaks");

        var d = new Rig();
        d.Ask("archive");
        d.Run(4f);
        d.Ask("");
        d.Run(.15f);
        d.Ask("office");
        d.Run(.05f);
        Require(d.Plan.Wanted == "office", "a different tune can be wanted during the silence fade");
        d.Run(.2f);
        Require(d.Starts == 1 && d.Plan.Stopping && d.Plan.Current == "archive", "a different tune is not started on top of the fading one");
        d.Ask("");
        d.Run(2f);
        Require(d.Plan.Current == "" && d.Releases == 1 && d.Starts == 1 && d.Plan.Wanted == "", "the second quick silence leaves no pending tune");
    }

    static void SkippingIntroEarly()
    {
        var r = new Rig();
        r.Ask("title");
        r.Run(4f);
        Require(r.Plan.Current == "title" && r.Starts == 1, "title is playing before the intro");
        r.Ask("");
        r.Run(.5f);
        Require(r.Plan.Stopping && r.Plan.Level < 1f, "title fades under the first line of the intro");
        r.Run(1.5f);
        Require(r.Plan.Current == "" && r.Releases == 1, "title is released during the intro");

        // Skip the intro after about two seconds, long before its 29.4 s.
        r.Ask("archive");
        r.Run(.05f);
        Require(r.Plan.Wanted == "archive" && r.Plan.WaitLeft > 2.9f, "skipping early still waits about 3 s");
        r.Run(1.4f);
        Require(r.Starts == 1, "no tune during the wait after an early skip");
        r.Run(1.6f);
        Require(r.Starts == 2 && r.Plan.Current == "archive", "the street tune starts after the wait");
        r.Run(2f);
        Require(Near(r.Plan.Level, .5f, .06f), "the first street tune is still gentle after an early skip");
        r.Run(2f);
        Require(Near(r.Plan.Level, 1f, .04f), "the first street tune reaches full after about 4 s");
    }

    static void IntroThenTitleAgain()
    {
        var r = new Rig();
        r.Ask("title");
        r.Run(4f);
        Require(r.Plan.Current == "title" && r.Starts == 1, "title starts at boot");
        r.Ask("");
        r.Run(29.4f);
        Require(r.Plan.Current == "" && r.Releases == 1 && r.Starts == 1, "the whole intro is silent");

        r.Ask("title");
        r.Run(.05f);
        Require(r.Plan.Wanted == "title" && r.Plan.WaitLeft > 2.9f, "title after the intro waits bravely");
        r.Run(2.8f);
        Require(r.Starts == 1, "title does not rush back during the wait");
        r.Run(.2f);
        Require(r.Starts == 2 && r.Plan.Current == "title", "title returns after the wait");
        r.Run(1.95f);
        Require(Near(r.Plan.Level, .5f, .06f), "the returning title rises gently after the intro");
        r.Run(2.05f);
        Require(Near(r.Plan.Level, 1f, .04f) && r.Starts == 2, "the returning title reaches full once");
        r.Ask("");
        r.Run(1.2f);
        Require(r.Plan.Current == "" && r.Releases == 2, "a later intro still silences the title");
    }

    static void ComingStraightBack()
    {
        var r = new Rig();
        r.Ask("archive"); r.Run(3f);
        r.Ask("office"); r.Run(3f);
        r.Ask("lift"); r.Run(.6f);
        float low = r.Plan.Level;
        Require(r.Plan.Current == "office" && low < .9f && low > .4f, "the office tune is part way out");
        r.Ask("office");
        float last = low;
        for (int i = 0; i < 60; i++)
        {
            r.Run(.05f);
            Require(Math.Abs(r.Plan.Level - last) <= .05f / MusicPlan.SwitchMin + .001f, "a tune called back never jumps");
            last = r.Plan.Level;
        }
        Require(r.Plan.Current == "office" && last == 1, "the office tune is back at its own level");
    }

    static void VolumeZero()
    {
        Require(MusicPlan.Mix(0f, false, false) == 0f && MusicPlan.Mix(0f, true, false) == 0f &&
                MusicPlan.Mix(0f, false, true) == 0f && MusicPlan.Mix(0f, true, true) == 0f, "music volume 0 is silent in every state");
        Require(Near(MusicPlan.Mix(MusicPlan.DefaultScore, false, false), .45f, 1e-6f), "the player's default 0.45 is left alone");
        float duck = MusicPlan.Mix(MusicPlan.DefaultScore, true, false) / MusicPlan.Mix(MusicPlan.DefaultScore, false, false);
        Require(Near(duck, MusicPlan.SpeechDuck, 1e-6f) && Near(MusicPlan.GainDb(duck), -9.1f, .1f), "main speech ducks the music by about 9 dB");
        Require(Near(MusicPlan.Mix(.45f, false, true), .45f * .16f, 1e-6f), "a menu pauses quietly");
        Require(MusicPlan.MainSpeech(true, false) && !MusicPlan.MainSpeech(true, true) && !MusicPlan.MainSpeech(false, false), "street mutters are not main speech");
        // Voice.Target .115 times the default dialogue .8 against the loudest normal cue allowed (-18.5 dB), at 0.45 and ducked.
        float speech = 20f * (float)Math.Log10(.115f * .8f);
        float music = -18.5f + 20f * (float)Math.Log10(MusicPlan.DefaultScore) + MusicPlan.GainDb(MusicPlan.SpeechDuck);
        Require(speech - music >= 10f, "main speech sits at least 10 dB above the loudest normal cue at defaults");

        var r = new Rig();
        r.Ask("office");
        r.Run(3f);
        Require(r.Plan.Current == "office" && MusicPlan.Mix(0f, false, false) == 0f, "volume 0 leaves the scheduled cue inaudible");
    }

    static void CueLevels()
    {
        string path = Path.Combine("Assets", "DepartmentOfOrder", "Audio", "Repertoire.cs");
        string text = File.ReadAllText(path);
        float? office = null, title = null;
        var levels = new Dictionary<string, float>();
        foreach (Match m in Regex.Matches(text, @"new Cue\{id=""(?<id>\w+)""(?<rest>[^}]*)", RegexOptions.Singleline))
        {
            string id = m.Groups["id"].Value, rest = m.Groups["rest"].Value;
            if (Regex.IsMatch(rest, @"sting=true")) continue;
            var lm = Regex.Match(rest, @"level=(?<v>-?\d+(?:\.\d+)?)f");
            float level = lm.Success ? float.Parse(lm.Groups["v"].Value, CultureInfo.InvariantCulture) : -17.7f;
            if (id == "office") office = level;
            if (id == "title") title = level;
            levels[id] = level;
        }
        Require(office == -21.5f && title.HasValue, "office and title levels are present");
        Require(title.HasValue && Near(title.Value, -17.7f - MusicPlan.TitleTrimDb, .11f), "title is cut by about 4 dB");
        foreach (string ending in new[] { "Ascension", "Consolidation", "Betrayal", "Collapse" }) levels.Remove(ending);
        foreach (var pair in levels)
            Require(Math.Abs(pair.Value - office.Value) <= 3f, $"cue {pair.Key} is within 3 dB of office ({pair.Value} against {office})");
        Require(levels.ContainsKey("tube") && levels.ContainsKey("air") && levels.ContainsKey("window") && levels.ContainsKey("credits"), "outlier cues were measured");
    }
}


