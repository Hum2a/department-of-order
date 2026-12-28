using System;

namespace Veyr
{
    // Per-visit visual bookkeeping only. Rank and mood are derived from the existing ledger;
    // this is not a new influence statistic, choice, save field or simulation rule.
    public static class CastRankPlan
    {
        public enum Mood { Content, Uneasy, Afraid }
        public enum Reaction { Ignore, Impatient, Straighten, Hide, PresentPermit, StepAside, Bow, Applaud, Withdraw, Refuse }
        // Same thresholds as Shift.Street's blackout; trust < 42 is the existing betrayal threshold.
        // A quiet but untrusting street isn't enthusiastic just because it still has running lights.
        public static Mood MoodOf(int heat,int trust,int services)
            =>heat>=65||services<36?Mood.Afraid:trust<42||heat>=50||services<50?Mood.Uneasy:Mood.Content;

        public static Reaction Choose(int rank,Mood mood,int family,int variant,bool dissenter)
        {
            if(rank<0||rank>2||family<0||family>2||variant<0||variant>=12||variant/4!=family||(int)mood<0||(int)mood>2)
                throw new ArgumentOutOfRangeException("Invalid crowd rank/cut");
            if(dissenter)return rank==0?Reaction.Impatient:Reaction.Refuse;
            if(rank==0)return mood==Mood.Afraid||variant%3==0?Reaction.Impatient:Reaction.Ignore;
            if(rank==1)
            {
                if(mood==Mood.Afraid)return family==0?Reaction.Hide:family==1?Reaction.PresentPermit:Reaction.Withdraw;
                return family==0?Reaction.Straighten:family==1?Reaction.PresentPermit:mood==Mood.Content?Reaction.Hide:Reaction.Withdraw;
            }
            // Fear creates a tight, silent street; confident praise is staged,
            // not a claim that the public genuinely loves the player.
            if(mood==Mood.Afraid)return family==0?Reaction.StepAside:family==1?Reaction.Bow:Reaction.Withdraw;
            if(mood==Mood.Uneasy)return family==0?Reaction.StepAside:family==1?Reaction.Bow:Reaction.StepAside;
            return family==0?Reaction.StepAside:family==1?Reaction.Bow:Reaction.Applaud;
        }
        public static float GiveWayDistance(int rank,bool configured,bool dissenter)=>configured&&rank==2&&!dissenter?2.45f:1.75f;
        public static int Dissenter(int seed,int ward,int count)
        {
            if(count<=0)return -1;
            if(ward!=1&&ward!=5&&ward!=6)throw new ArgumentOutOfRangeException(nameof(ward));
            return (int)(CastCrowdPlan.Hash(seed,ward+173)%(uint)count);
        }

        // Only for an externally certified spare route envelope; NEVER call this to move a
        // walking actor. Positive means outward to positive X, negative outward to negative X.
        // No displacement for a centre-lane walker, a dissenter, or a non-Director.
        public static float RouteOffset(float x,float maxSafeDistance,int rank,Mood mood,bool dissenter)
        {
            if(float.IsNaN(x)||float.IsInfinity(x)||float.IsNaN(maxSafeDistance)||float.IsInfinity(maxSafeDistance)
                ||rank!=2||dissenter||Math.Abs(x)<2.17f||maxSafeDistance<=0)return 0;
            float desired=mood==Mood.Afraid?.45f:mood==Mood.Uneasy?.33f:.27f;
            return Math.Sign(x)*Math.Min(desired,maxSafeDistance);
        }

        public sealed class Encounter
        {
            public const float Duration=2.4f, Cooldown=12f, Enter=3f, Leave=4.5f;
            public const int MaxCount=2;
            float remaining, cooldown;
            bool armed=true;
            public int Count{get;private set;}
            public float Weight
            {
                get
                {
                    if(remaining<=0)return 0;
                    float elapsed=Duration-remaining;
                    float x=Math.Clamp(Math.Min(elapsed/.32f,remaining/.48f),0,1);
                    return x*x*(3-2*x);
                }
            }
            public void Reset(){Count=0;remaining=cooldown=0;armed=true;}
            public bool Update(float dt,float distance,bool inView,bool eligible)
            {
                if(float.IsNaN(dt)||float.IsInfinity(dt)||dt<=0||float.IsNaN(distance)||float.IsInfinity(distance)||distance<0)
                    return remaining>0;
                cooldown=Math.Max(0,cooldown-dt);
                if(!eligible){remaining=0;armed=false;return false;}
                if(distance>=Leave){armed=true;remaining=0;return false;}
                if(remaining>0)
                {
                    remaining=Math.Max(0,remaining-dt);
                    if(!inView){remaining=0;return false;}
                    return remaining>0;
                }
                if(!armed||!inView||distance>Enter)return false;
                armed=false; // Crossing during cooldown must not queue a delayed salute.
                if(cooldown>0||Count>=MaxCount)return false;
                Count++;remaining=Duration;cooldown=Cooldown;
                return true;
            }
        }
    }
}
