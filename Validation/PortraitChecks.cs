using System;
using Veyr;

// D108: pure portrait motion — blink, breathe, talking mouth, one habit per person, mood jump
// and reduced motion that is still but keeps the mood change.
static class PortraitChecks
{
    static int checks;
    static void Require(bool ok, string what) { checks++; if (!ok) throw new Exception("PortraitChecks: " + what); }

    public static void Run()
    {
        var motion = new PortraitMotion("malk", "cup", "Neutral");
        float minEye = 1, minHead = 0, maxHead = 0, maxProp = 0;
        for (int i = 0; i < 500; i++)
        {
            var pose = motion.Tick(.02f, 0);
            minEye = Math.Min(minEye, pose.EyeScaleY);
            minHead = Math.Min(minHead, pose.HeadDy);
            maxHead = Math.Max(maxHead, pose.HeadDy);
            maxProp = Math.Max(maxProp, Math.Abs(pose.PropDx) + Math.Abs(pose.PropDy) + Math.Abs(pose.PropRot));
        }
        Require(minEye < .5f && minEye >= .08f, "a blink closes the eyes and opens them again");
        Require(maxHead - minHead > .4f && maxHead <= 0 && minHead >= -1.41f, "breath lifts the head gently");
        Require(maxProp > .3f, "Malk's cup moves");

        var talk = new PortraitMotion("vale", "pen", "Neutral");
        var quiet = talk.Tick(.05f, 0);
        Require(Math.Abs(quiet.MouthScaleY - 1) < .01f, "a closed mouth starts at rest");
        float open = 1;
        for (int i = 0; i < 10; i++) open = talk.Tick(.02f, 1).MouthScaleY;
        Require(open > 1.5f, "a talking mouth opens");
        float shut = open;
        for (int i = 0; i < 30; i++) shut = talk.Tick(.02f, 0).MouthScaleY;
        Require(shut < 1.1f, "the mouth closes after speech");

        var mood = new PortraitMotion("vale", "pen", "Neutral");
        mood.Tick(.02f, 0);
        Require(!mood.SetMood("Neutral"), "setting the same mood is not a change");
        Require(mood.SetMood("Alarmed") && mood.Mood == "Alarmed", "mood changes");
        float jumpLow = 0;
        for (int i = 0; i < 30; i++) jumpLow = Math.Min(jumpLow, mood.Tick(.02f, 0).GroupDy);
        Require(jumpLow < -1f, "a mood change jumps");
        for (int i = 0; i < 30; i++) mood.Tick(.02f, 0);
        Require(mood.Tick(.02f, 0).GroupDy == 0f, "the mood jump ends at rest");

        var calm = new PortraitMotion("sable", "biscuit", "Neutral", true);
        Require(calm.SetMood("Sulking") && calm.Mood == "Sulking", "reduced motion still changes mood");
        var rest = calm.Tick(.02f, 1);
        Require(rest.GroupDy == 0 && rest.HeadDy == 0 && rest.EyeScaleY == 1 && rest.MouthScaleX == 1 && rest.MouthScaleY == 1 &&
                rest.PropDx == 0 && rest.PropDy == 0 && rest.PropRot == 0, "reduced motion is completely still");

        foreach (string habit in new[] { "cup", "pen", "biscuit", "rule", "ladle", "watch", "keys", "paper", "fork", "antenna", "ticket", "umbrella", "form", "nod" })
        {
            float reach = 0;
            for (int i = 0; i < 120; i++)
            {
                var h = PortraitMotion.HabitPose(habit, i * .07f);
                reach = Math.Max(reach, Math.Abs(h.x) + Math.Abs(h.y) + Math.Abs(h.rot));
            }
            Require(reach > .5f, "habit moves: " + habit);
        }

        Console.WriteLine($"PASS D108: {checks} portrait motion checks");
    }
}
