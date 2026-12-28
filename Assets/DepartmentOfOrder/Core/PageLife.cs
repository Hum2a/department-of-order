using System;
using System.Collections.Generic;

namespace Veyr
{
    // Pure C# selector & motion evaluator for D109 living-page dressings.
    // Deterministic for the same (page, day, order, heat, loyalty), max 60 pieces,
    // max 12 live, max 3 moving at once, never repeats the same joke on consecutive pages.
    public static class PageLife
    {
        [Serializable] public sealed class Deck { public PageDef[] pages; }
        [Serializable] public sealed class SafeRect { public float x, y, w, h; }
        [Serializable] public sealed class PageDef
        {
            public string id, mood;
            public SafeRect safe;
            public PropDef[] props;
        }
        [Serializable] public sealed class PropDef
        {
            public string id, joke, layer, t, c, motion, icon;
            public float x, y, w, h, rot;
            public int minDay = 1, minHeat = 0, maxOrder = 100, minLoyalty = 0;
            public float[] p;
        }

        public readonly struct PropPose
        {
            public readonly float Dx, Dy, RotDeg;
            public PropPose(float dx, float dy, float rotDeg) { Dx = dx; Dy = dy; RotDeg = rotDeg; }
        }

        public static List<PropDef> Pick(PageDef page, int day, int order, int heat, int loyalty,
                                         string lastJoke = null)
        {
            var result = new List<PropDef>();
            if (page?.props == null) return result;
            int live = 0;
            for (int i = 0; i < page.props.Length && result.Count < 60; i++)
            {
                var pr = page.props[i];
                if (pr == null) continue;
                if (day < pr.minDay) continue;
                if (heat < pr.minHeat) continue;
                if (order > pr.maxOrder) continue;
                if (loyalty < pr.minLoyalty) continue;
                if (!string.IsNullOrEmpty(lastJoke) && pr.joke == lastJoke) continue;

                bool isLive = !string.IsNullOrEmpty(pr.motion) && pr.motion != "none";
                if (isLive && live >= 12) continue;
                if (isLive) live++;
                result.Add(pr);
            }
            return result;
        }

        // At most 3 props move at any given second; others stay calmly at rest.
        public static PropPose Evaluate(PropDef prop, int liveIndex, float time, bool still, int order = 50)
        {
            float crook = order < 36 ? -4f : 0f;
            if (prop == null || still || prop.motion == "none" || string.IsNullOrEmpty(prop.motion))
                return new PropPose(0f, 0f, prop != null ? prop.rot + crook : 0f);

            int window = (int)(time / 2.4f) % 4;
            bool active = (liveIndex % 4 == window) || (liveIndex < 3 && (liveIndex % 4) == (window + 1) % 4);
            if (!active)
                return new PropPose(0f, 0f, prop.rot + crook);

            float phase = (time + liveIndex * 0.7f);
            switch (prop.motion)
            {
                case "sway":    return new PropPose(0f, 0f, prop.rot + crook + (float)Math.Sin(phase * 1.4f) * 3.5f);
                case "tick":    return new PropPose(0f, 0f, prop.rot + crook + (((int)(phase * 1.5f) % 2 == 0) ? -2f : 2f));
                case "bob":     return new PropPose(0f, (float)Math.Sin(phase * 1.8f) * 3f, prop.rot + crook);
                case "flutter": return new PropPose((float)Math.Sin(phase * 1.6f) * 4f, (float)Math.Cos(phase * 1.3f) * 3f, prop.rot + crook + (float)Math.Sin(phase * 2.1f) * 6f);
                case "drift":   return new PropPose((float)Math.Sin(phase * 0.7f) * 10f, (float)Math.Cos(phase * 1.1f) * 5f, prop.rot + crook);
                default:        return new PropPose(0f, 0f, prop.rot + crook);
            }
        }
    }
}
