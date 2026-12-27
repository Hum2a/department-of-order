using Veyr;

static class WireTargetChecks
{
    // Fixed timing fixture independent of the words in the shipping speeches.
    static readonly AirDay Speech = new AirDay
    {
        parts = new[] { "Please cut only cut cut cut cut.", "Please wait.", "Thank you." },
        rules = new[] {
            new AirRule { kind = "word", value = "CUT" },
            new AirRule { kind = "word", value = "WAIT" },
            new AirRule { kind = "word", value = "YOU" }
        }
    };

    static void Check(bool ok, string test)
    {
        if (!ok) throw new Exception("Cut target: " + test);
    }

    public static void Run()
    {
        foreach (bool relaxed in new[] { false, true })
        {
            foreach (int offset in new[] { -1, 0, 1 })
            {
                var w = new Wire(Speech, 391, relaxed);
                Check(w.LastCutIndex == -1 && w.Cut() == Verdict.None && w.LastCutIndex == -1, "before speech");
                var target = w.Words[1];
                w.Tick(offset < 0 ? target.At - .1f : offset == 0 ? target.At + .1f : target.End + .1f);
                Check(w.Current == w.Words[1 + offset], "fixture position");
                Check(w.Cut() == Verdict.Caught && w.LastCutIndex == 1, $"offset {offset}");
                Check(target.Cut && !w.Words[0].Cut && !w.Words[2].Cut && w.Right == 1, "neighbours");
                if (offset == 0)
                    Check(w.Cut() == Verdict.None && w.LastCutIndex == -1, "repeat clears match");
                if (offset == 1)
                    Check(w.Cut() == Verdict.Wasted && w.LastCutIndex == 2, "waste on following word");
            }
            var flood = new Wire(Speech, 391, relaxed);
            flood.Tick(flood.Words[0].At + .05f);
            Check(flood.Cut() == Verdict.Wasted && flood.LastCutIndex == 0 && flood.Wrong == 1, "wasted first word");
            Check(flood.Tick(flood.Words[5].End + .25f - flood.Elapsed) && flood.Standby > 0, "standby");
            Check(flood.Cut() == Verdict.None && flood.LastCutIndex == -1 && flood.Wrong == 1, "standby clears match");

            var end = new Wire(Speech, 391, relaxed);
            end.Tick(end.Words[1].At);
            Check(end.Cut() == Verdict.Caught, "exact start");
            while (!end.Over) end.Tick(end.Length);
            Check(end.Cut() == Verdict.None && end.LastCutIndex == -1, "end clears match");
        }
        Console.WriteLine("PASS Wire targets at both speeds: early, on time, late, wasted, repeated, standby and end");
    }
}
