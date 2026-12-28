using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Whatever somebody carries stays in the hand that carries it.
    public sealed partial class ShotStage
    {
        readonly struct Grasp
        {
            public readonly string ending, cast, prop;
            public readonly int shot;
            public readonly bool left;
            public readonly float from, to;
            public readonly Vector3? at;
            public Grasp(string ending, int shot, string cast, bool left, string prop, float from, float to, Vector3? at = null)
            {
                this.ending = ending; this.shot = shot; this.cast = cast; this.left = left; this.prop = prop;
                this.from = from; this.to = to; this.at = at;
            }
        }

        const string Cup = "Spare cup";
        // Offsets are from the fingers, in the set's own directions. Without one, the plan's own spacing is kept.
        static readonly Grasp[] Held =
        {
            new Grasp(Con, 6, "Vale", true, "Fourth key shaft", 38.2f, 46), new Grasp(Con, 6, "Vale", true, "Fourth key ring", 38.2f, 46),
            new Grasp(Con, 6, "Vale", true, "Fourth key ribbon", 38.2f, 46),
            new Grasp(Bet, 2, "Sable", false, "ACTING CLERK name strip", 10.35f, 11.15f),
            // Held in front of the sleeve, or the sleeve is all anybody reads.
            new Grasp(Bet, 3, "Sable", false, "Sable folded name strip", 15.9f, 17.2f, new Vector3(0, -.11f, -.15f)),
            new Grasp(Bet, 4, "Malk", true, "Warm badge", 22.3f, 25.6f, new Vector3(0, .03f, -.05f)),
            new Grasp(Bet, 4, "NewClerk", false, "Warm badge", 25.5f, 27.2f, new Vector3(0, .03f, -.05f)),
            new Grasp(Bet, 4, "Malk", false, Cup, 22, 30, new Vector3(0, .02f, -.07f)),
            new Grasp(Bet, 5, "Malk", false, Cup, 30, 38, new Vector3(0, .02f, -.07f)),
            new Grasp(Bet, 5, "Malk", true, "Your warm badge", 37.1f, 38, new Vector3(0, .03f, -.05f)),
            new Grasp(Bet, 6, "Malk", false, Cup, 38, 48, new Vector3(0, .02f, -.07f)),
            new Grasp(Bet, 6, "Malk", true, "Malk folded name strip", 42.2f, 43.3f, new Vector3(0, -.08f, -.1f)),
            new Grasp(Col, 3, "QueueA", false, "Taken cup", 18.3f, 24, new Vector3(0, .03f, -.06f)),
            new Grasp(Col, 4, "QueueA", false, "Second cup slid out", 27.8f, 32, new Vector3(0, .03f, -.06f)),
            new Grasp(Col, 6, "Nima", true, "Nima lifted cup", 37, 42.2f, new Vector3(0, .03f, -.07f))
        };

        // On these steps Malk's visitor stands to Malk's left, so the performance is played the other way round.
        bool Mirrored(Body body, int shot) => plan.id == Bet && shot >= 4 && shot <= 6 && body.role == CastEndingPlan.Actor.Malk;
        // At the firepot the written performance reaches everything by itself.
        bool Alone(Body body, int shot) => plan.id == Col && (shot == 1 || shot == 7) && body.scored && body.role == CastEndingPlan.Actor.Nima;

        // Which hand the written performance keeps busy just then, if it is only one of them.
        bool? Busy(Body body, int shot, float t)
        {
            if (!body.scored || CastEndingPlan.Find(plan.id, shot, body.role) is not { HandsOnly: false }) return null;
            if (!CastEndingPlan.TryPose(plan.id, shot, body.role, t, false, out var pose)) return null;
            if (plan.id == Col && shot == 6) return true;
            if (Mirrored(body, shot)) pose = pose.Mirrored();
            bool l = Free(pose.Left), r = Free(pose.Right);
            return l == r ? (bool?)null : r;
        }
        static bool Free(CastEndingPlan.Hand h) => h == CastEndingPlan.Hand.Rest || h == CastEndingPlan.Hand.Fire || h == CastEndingPlan.Hand.Cup;

        void Lend(Scene s, int number)
        {
            foreach (var g in Held)
            {
                if (g.ending != plan.id || g.shot != number) continue;
                Prop p = null; Part who = null;
                foreach (var item in s.props) if (item.thing.name == g.prop) p = item;
                foreach (var part in s.parts) if (who == null && part.thing.cast == g.cast) who = part;
                if (who == null) throw new InvalidOperationException(g.cast + " is not here to hold " + g.prop);
                if (p == null)
                {
                    if (g.prop != Cup) throw new InvalidOperationException("Nothing called " + g.prop);
                    p = Make(s.root.transform, new ShotThing { name = Cup, type = "cylinder", color = "f2e7d2", visibleFrom = -1, visibleTo = -1,
                        x = who.thing.x, y = 1.2f, z = who.thing.z - .3f, radius = .07f, w = .14f, h = .16f, d = .14f, text = "", rememberedKey = "", role = "" }, number);
                    s.props.Add(p);
                }
                p.held.Add((who.body, g));
                // Nobody in the queue has a hand in the plan, so theirs goes to whatever they are taking.
                if (!who.body.scored) who.reaches.Add(new Reach { hand = p.thing, left = g.left, opens = g.from - .5f, shuts = g.to + 1 });
            }
        }

        // The planned mug was a box. This one can be drunk from.
        void Mug(Prop p, ShotThing th)
        {
            p.body = Rod(p.root, th.name, Vector3.zero, .14f, .16f, th.color, null, false).transform;
            Rod(p.root, "Tea", new Vector3(0, .078f, 0), .115f, .008f, "6b4327", null, false);
            Box(p.root, "Handle", new Vector3(.095f, 0, 0), new Vector3(.018f, .085f, .025f), th.color, null, false);
            Box(p.root, "Handle top", new Vector3(.08f, .038f, 0), new Vector3(.04f, .018f, .025f), th.color, null, false);
            Box(p.root, "Handle foot", new Vector3(.08f, -.038f, 0), new Vector3(.04f, .018f, .025f), th.color, null, false);
        }

        static Vector3 Fingers(Body body, bool left)
        {
            if (body.scored && CastEndingAct.TrySocket(body.citizen, left, out var socket)) return socket.position;
            var l = left ? body.left : body.right;
            return l.fore.position + l.fore.TransformDirection(l.foreAxis) * l.foreLength;
        }

        void Carry(Scene s, float t)
        {
            foreach (var p in s.props)
            {
            if (p.held.Count == 0) continue;
            var planned = Where(p.thing, t);
            var here = planned;
            foreach (var (holder, g) in p.held) // in order: a thing handed over goes from one to the next
            {
                if (!p.root.gameObject.activeSelf || !holder.go.activeSelf) continue;
                float hold = Mathf.Min(g.from <= s.plan.start + .01f ? 1 : Mathf.Clamp01((t - g.from) / .3f), g.to >= s.plan.end - .01f ? 1 : Mathf.Clamp01((g.to - t) / .2f));
                if (hold <= 0) continue;
                Vector3 off = g.at ?? Vector3.zero;
                if (g.at == null)
                    foreach (var part in s.parts)
                        if (part.body == holder)
                            foreach (var r in part.reaches) if (t >= r.opens && t <= r.shuts) off = planned - Where(r.hand, t);
                var at = transform.InverseTransformPoint(Fingers(holder, g.left)) + off;
                here = Vector3.Lerp(here, at, Shots.Smooth(hold));
                p.root.localPosition = here;
            }
            }
        }
    }
}
