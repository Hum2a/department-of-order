using System;

namespace Veyr
{
    // Offsets are in the portrait's 160 x 190 grid pixels; +y is down the page.
    public struct PortraitPose
    {
        public float GroupDx, GroupDy;
        public float HeadDy;
        public float EyeScaleY;
        public float MouthScaleX, MouthScaleY;
        public float PropDx, PropDy, PropRot;

        public bool Same(PortraitPose o) => GroupDx == o.GroupDx && GroupDy == o.GroupDy && HeadDy == o.HeadDy && EyeScaleY == o.EyeScaleY &&
            MouthScaleX == o.MouthScaleX && MouthScaleY == o.MouthScaleY && PropDx == o.PropDx && PropDy == o.PropDy && PropRot == o.PropRot;
        public static PortraitPose Rest => new PortraitPose { EyeScaleY = 1f, MouthScaleX = 1f, MouthScaleY = 1f };
    }

    // Pure C# acting for a flat portrait: blink, breathe, a talking mouth, one personal habit and
    // a little jump on a mood change. Reduced motion is still and keeps the mood change.
    public sealed class PortraitMotion
    {
        public const float JumpSeconds = .28f, JumpHeight = 6f, HeadBreath = 1.4f;
        public const float BlinkSeconds = .14f;
        const float Tau = (float)(Math.PI * 2);

        public string Portrait { get; }
        public string Habit { get; }
        public string Mood { get; private set; }
        public bool ReducedMotion { get; set; }
        public float Time { get; private set; }
        public float JumpLeft { get; private set; }
        public float BlinkLeft { get; private set; }
        public PortraitPose Pose { get; private set; }

        readonly float phase;
        readonly float seed;
        uint rng;
        float nextBlink, talk;

        public PortraitMotion(string portrait, string habit, string mood = "Neutral", bool reduced = false)
        {
            Portrait = portrait ?? "";
            Habit = habit ?? "";
            Mood = mood ?? "Neutral";
            ReducedMotion = reduced;
            uint hash = 2166136261u;
            foreach (char c in Portrait) { hash ^= c; hash *= 16777619u; }
            rng = hash == 0 ? 1u : hash;
            seed = (hash % 197u) / 31f;
            phase = seed;
            nextBlink = 1.2f + Rand() * 2.6f;
            Pose = PortraitPose.Rest;
        }

        float Rand()
        {
            rng = rng * 1664525u + 1013904223u;
            return ((rng >> 8) & 0xFFFFFF) / 16777216f;
        }

        // Returns true when the mood actually changed. A change starts the jump unless motion is reduced.
        public bool SetMood(string mood)
        {
            mood = mood ?? "";
            if (mood == Mood) return false;
            Mood = mood;
            if (!ReducedMotion) JumpLeft = JumpSeconds;
            return true;
        }

        public void Reset()
        {
            Time = 0; JumpLeft = 0; BlinkLeft = 0; talk = 0; Pose = PortraitPose.Rest;
            nextBlink = 1.2f + Rand() * 2.6f;
        }

        public PortraitPose Tick(float dt, float talking)
        {
            if (ReducedMotion)
            {
                JumpLeft = 0; BlinkLeft = 0; talk = 0; Pose = PortraitPose.Rest;
                return Pose;
            }
            if (!(dt > 0) || float.IsInfinity(dt)) dt = 0;
            if (dt > .25f) dt = .25f;
            if (!(talking > 0) || float.IsInfinity(talking)) talking = 0;
            if (talking > 1) talking = 1;
            Time += dt;

            // Blink: a quick closed line, then a fresh gap seeded from the portrait's name.
            if (BlinkLeft > 0) BlinkLeft = Math.Max(0, BlinkLeft - dt);
            if (BlinkLeft <= 0)
            {
                nextBlink -= dt;
                if (nextBlink <= 0)
                {
                    BlinkLeft = BlinkSeconds;
                    nextBlink = 2.6f + Rand() * 2.4f;
                }
            }
            float eye = 1;
            if (BlinkLeft > 0)
            {
                float u = Math.Clamp((BlinkSeconds - BlinkLeft) / BlinkSeconds, 0f, 1f);
                eye = 1f - .92f * (float)Math.Sin(Math.PI * u);
            }

            // Breath lifts the head and its features a hair, slowly.
            float headDy = -HeadBreath * (.5f + .5f * (float)Math.Sin(Time * Tau / 4.2f + phase));

            // Talking opens the mouth quickly and closes it quickly when the voice stops.
            float target = talking;
            talk += Math.Clamp(target - talk, -dt * 8f, dt * 10f);
            float mouthY = 1f + .85f * Math.Max(0, talk);
            float mouthX = 1f + .08f * Math.Max(0, talk);

            // One habit each: the prop moves on a small, slow cycle of its own.
            var h = HabitPose(Habit, Time + phase);

            // Mood jump: one short hop that ends exactly at rest.
            float jump = 0;
            if (JumpLeft > 0)
            {
                float u = Math.Clamp((JumpSeconds - JumpLeft) / JumpSeconds, 0f, 1f);
                jump = -JumpHeight * (float)Math.Sin(Math.PI * u);
                JumpLeft = Math.Max(0, JumpLeft - dt);
            }
            Pose = new PortraitPose
            {
                GroupDx = 0, GroupDy = jump,
                HeadDy = headDy,
                EyeScaleY = eye,
                MouthScaleX = mouthX, MouthScaleY = mouthY,
                PropDx = h.x, PropDy = h.y, PropRot = h.rot
            };
            return Pose;
        }

        public static (float x, float y, float rot) HabitPose(string habit, float t)
        {
            switch (habit)
            {
                case "cup": return (1.2f * Sin(t * 1.7f), -3.5f * (.5f + .5f * Sin(t * 1.7f)), 4f * Sin(t * 1.7f + .3f));
                case "pen": return (1.8f * Sin(t * 4.2f), 0, 8f * Sin(t * 4.2f));
                case "biscuit": return (0, -4f * (.5f + .5f * Sin(t * 1.5f)), 5f * Sin(t * 1.5f));
                case "rule": return (1.5f * Sin(t * 1.8f), 0, 4f * Sin(t * 1.8f));
                case "ladle": return (3f * Sin(t * 1.4f), 2f * Cos(t * 1.4f), 7f * Sin(t * 1.4f + .5f));
                case "watch": return (4f * Sin(t * 2.2f), 1.2f * Cos(t * 2.2f), 12f * Sin(t * 2.2f));
                case "keys": return (2.5f * Sin(t * 3.2f), 1.5f * Cos(t * 4.1f), 5f * Sin(t * 3.2f));
                case "paper": return (1.5f * Sin(t * 1.4f), -.8f * (.5f + .5f * Sin(t * 1.4f)), 4f * Sin(t * 1.4f));
                case "fork": return (0, -2f * (.5f + .5f * Sin(t * 1.3f)), 2.5f * Sin(t * 9f));
                case "antenna": return (0, 0, 5f * Sin(t * 2.1f));
                case "ticket": return (2f * Sin(t * 1.7f), 1f * Cos(t * 2.2f), 5f * Sin(t * 1.7f));
                case "umbrella": return (1.2f * Sin(t * 1.2f), 0, 3f * Sin(t * 1.2f));
                case "form": return (1f * Sin(t * 1.6f), -1.2f * (.5f + .5f * Sin(t * 1.6f)), 3f * Sin(t * 1.6f));
                case "nod": return (0, -1.5f * (.5f + .5f * Sin(t * 1.1f)), 1.5f * Sin(t * 1.1f));
                default: return (0, 1.2f * Sin(t * 2f), 3f * Sin(t * 2f));
            }
        }

        static float Sin(float x) => (float)Math.Sin(x);
        static float Cos(float x) => (float)Math.Cos(x);
    }
}
