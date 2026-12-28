using System;
using System.Collections.Generic;

namespace Veyr
{
    public enum IconMode { Still, Idle, Hit }

    // Pure C# animation evaluator for D102 Ministry icons (no Unity dependency).
    // Returns each named part's offset/rotation/scale at time `t` for Still, Idle, or Hit.
    public static class IconMotion
    {
        public readonly struct PartPose
        {
            public readonly float Dx, Dy, Rot, Sx, Sy;
            public PartPose(float dx, float dy, float rot, float sx, float sy)
            {
                Dx = dx; Dy = dy; Rot = rot; Sx = sx; Sy = sy;
            }
            public static readonly PartPose Rest = new PartPose(0f, 0f, 0f, 1f, 1f);
        }

        [Serializable] public sealed class Keyframe
        {
            public string part;
            public float time, dx, dy, rot, sx = 1f, sy = 1f;
        }

        public static PartPose Evaluate(Keyframe[] keys, float duration, string part, float time, IconMode mode)
        {
            if (mode == IconMode.Still || keys == null || keys.Length == 0 || string.IsNullOrEmpty(part))
                return PartPose.Rest;

            float t = duration > 0.0001f
                ? (mode == IconMode.Idle ? ((time % duration) + duration) % duration : Clamp(time, 0f, duration))
                : 0f;

            Keyframe prev = null, next = null;
            for (int i = 0; i < keys.Length; i++)
            {
                var k = keys[i];
                if (k == null || k.part != part) continue;
                if (k.time <= t && (prev == null || k.time >= prev.time)) prev = k;
                if (k.time >= t && (next == null || k.time <= next.time)) next = k;
            }

            if (prev == null && next == null) return PartPose.Rest;
            if (prev == null) return ToPose(next);
            if (next == null || Math.Abs(next.time - prev.time) < 0.0001f) return ToPose(prev);

            float u = (t - prev.time) / (next.time - prev.time);
            // Smoothstep for organic cut-paper snap/settle
            u = u * u * (3f - 2f * u);
            float psx = prev.sx == 0f ? 1f : prev.sx;
            float psy = prev.sy == 0f ? 1f : prev.sy;
            float nsx = next.sx == 0f ? 1f : next.sx;
            float nsy = next.sy == 0f ? 1f : next.sy;

            return new PartPose(
                Lerp(prev.dx, next.dx, u),
                Lerp(prev.dy, next.dy, u),
                Lerp(prev.rot, next.rot, u),
                Lerp(psx, nsx, u),
                Lerp(psy, nsy, u));
        }

        public static Dictionary<string, PartPose> EvaluateAll(Keyframe[] keys, float duration, float time, IconMode mode)
        {
            var map = new Dictionary<string, PartPose>(StringComparer.Ordinal);
            if (keys == null || mode == IconMode.Still) return map;
            for (int i = 0; i < keys.Length; i++)
            {
                var k = keys[i];
                if (k == null || string.IsNullOrEmpty(k.part) || map.ContainsKey(k.part)) continue;
                map[k.part] = Evaluate(keys, duration, k.part, time, mode);
            }
            return map;
        }

        static PartPose ToPose(Keyframe k) =>
            new PartPose(k.dx, k.dy, k.rot, k.sx == 0f ? 1f : k.sx, k.sy == 0f ? 1f : k.sy);

        static float Lerp(float a, float b, float u) => a + (b - a) * u;
        static float Clamp(float v, float lo, float hi) => v < lo ? lo : (v > hi ? hi : v);
    }
}
