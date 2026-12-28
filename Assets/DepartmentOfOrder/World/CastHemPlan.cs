using System;

namespace Veyr
{
    // Authored lower hems, preserving the original cut at rest. The moving
    // front/back folds breathe away from the planted knees without changing gait.
    public static class CastHemPlan
    {
        public readonly struct Profile
        {
            public readonly float Front,Back,Width,Center,Depth;
            public Profile(float front,float back,float width,float center,float depth=.32f)
            {Front=front;Back=back;Width=width;Center=center;Depth=depth;}
            public bool Active=>Front>0||Back>0||Width>0;
        }
        public readonly struct Weight
        {
            public readonly float Coat,Front,Back;
            public Weight(float coat,float front,float back){Coat=coat;Front=front;Back=back;}
        }
        static readonly Profile[] profiles={
            new(.35f,.09f,.15f,-.105f,.17f), // Malk
            new(.40f,.16f,.20f,-.01f), // Vale
            new(.38f,.13f,.15f,0,.16f), // Ilk
            new(.11f,.09f,.08f,.024f), // Voss
            new(.18f,.12f,.10f,-.01f,.20f), // Quen
            new(.38f,.15f,.25f,.070f), // Avra
            new(.30f,.14f,.15f,.040f), // Esch
            new(.32f,.14f,.15f,0), // Veil
            new(.12f,.09f,.03f,-.014f), // Sable
            new(.27f,.10f,.14f,.02f,.24f), // Rain scarf
            new(.30f,.13f,.17f,.02f), // Rain long coat
            default, // Rain rolled sleeves
            new(.26f,.12f,.14f,.02f), // Rain bun
            new(.27f,.12f,.16f,.02f), // Permit retiree
            default, // Permit bob
            new(.23f,.10f,.14f,.02f), // Permit short coat
            new(.40f,.15f,.23f,.02f), // Permit wrap
            new(.33f,.14f,.15f,.02f,.24f), // Form bun
            default, // Form vest
            new(.35f,.11f,.16f,.02f,.24f), // Form elder
            new(.07f,.04f,.06f,.02f) // Form braid
        };
        public static Profile Of(int id)=>id>=0&&id<profiles.Length?profiles[id]:throw new ArgumentOutOfRangeException(nameof(id));
        static float Smooth(float t){t=Math.Clamp(t,0,1);return t*t*(3-2*t);}
        public static float Motion(float gaitWeight)=>MathF.Sqrt(Math.Clamp(gaitWeight,0,1));
        // Two bone translations open the front/back paper folds. Both have
        // the same lateral widening; at rest the skin is exactly the old mesh.
        public static Weight At(Profile p,float z,float y,float hip)
        {
            float lower=p.Active?Smooth((hip+.04f-y)/p.Depth):0,front=Smooth((z-p.Center+.05f)/.10f);
            return new Weight(1-lower,lower*front,lower*(1-front));
        }
    }
}
