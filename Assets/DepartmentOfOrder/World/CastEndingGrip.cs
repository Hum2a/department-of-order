using System;
using System.Collections.Generic;
using static Veyr.CastEndingPlan;

namespace Veyr
{
    // A right wrist at the origin. +Z points towards the fingers, +Y is the
    // back of the hand. Left hands are reflected about X; the socket follows it.
    // The prop is staged separately by the ending set, not welded to a hand.
    public static class CastEndingGrip
    {
        public readonly struct Part
        {
            public readonly V From, To;
            public readonly float Width, Depth;
            public Part(V from,V to,float width,float depth)
            {From=from;To=to;Width=width;Depth=depth;}
        }
        public sealed class Cut
        {
            public readonly Part[] Fingers;
            public readonly V Contact;
            public readonly float Clearance;
            public Cut(Part[] fingers,V contact,float clearance)
            {Fingers=fingers;Contact=contact;Clearance=clearance;}
        }
        static Part Line(float x,float y,float z,float a,float b,float c,float w,float d)=>new(new V(x,y,z),new V(a,b,c),w,d);
        public static Cut Of(Hand hand)
        {
            // Pinches hold an object's edge, not its centre. Fingers curve around
            // the handle on the cup, around the bow on the key, and around the
            // folded edge on the strip. The thumb is opposite the index finger.
            bool pinch=hand==Hand.Key||hand==Hand.Badge||hand==Hand.Form||hand==Hand.Strip;
            bool curl=hand==Hand.Cup||hand==Hand.Handle||hand==Hand.Fire;
            var pieces=new List<Part>{Line(0,0,0,0,0,.071f,.078f,.037f)};
            for(int i=0;i<4;i++){
                float x=(i-1.5f)*.021f,z=.075f-i*.003f;
                if(pinch&&i==0){
                    pieces.Add(Line(x,0,z,-.031f,.012f,.116f,.019f,.018f));
                    pieces.Add(Line(-.031f,.012f,.116f,-.037f,-.003f,.139f,.017f,.016f));
                }else if(curl){
                    pieces.Add(Line(x,0,z,x,-.008f,.116f,.019f,.018f));
                    pieces.Add(Line(x,-.008f,.116f,x,-.041f,.116f,.017f,.016f));
                    pieces.Add(Line(x,-.041f,.116f,x,-.049f,.087f,.015f,.014f));
                }else{
                    float fan=(i-1.5f)*(pinch?.002f:.012f),length=pinch?.030f:.066f-i*.005f;
                    pieces.Add(Line(x,0,z,x+fan,-.004f,z+length*.57f,.019f,.018f));
                    pieces.Add(Line(x+fan,-.004f,z+length*.57f,x+fan,-.010f,z+length,.017f,.016f));
                }
            }
            if(pinch){pieces.Add(Line(-.033f,-.006f,.035f,-.062f,-.027f,.085f,.026f,.023f));pieces.Add(Line(-.062f,-.027f,.085f,-.037f,-.023f,.139f,.021f,.018f));}
            else if(curl){pieces.Add(Line(-.033f,-.005f,.034f,-.058f,-.019f,.077f,.025f,.022f));pieces.Add(Line(-.058f,-.019f,.077f,-.031f,-.042f,.087f,.021f,.018f));}
            else {pieces.Add(Line(-.033f,-.005f,.035f,-.068f,-.008f,.074f,.025f,.022f));pieces.Add(Line(-.068f,-.008f,.074f,-.077f,-.012f,.100f,.021f,.018f));}
            V socket=pinch?new V(-.037f,-.013f,.139f):curl?new V(0,-.025f,.097f):new V(0,-.024f,.096f);
            // A pinch gap is 3 mm between opposing pad bounding faces; a
            // handle fits within the curl's empty centre. Use thin contacts
            // and place the rest of the prop OUTSIDE the hand envelope.
            return new Cut(pieces.ToArray(),socket,pinch?.003f:curl?.012f:.009f);
        }
        static readonly Cut[] cuts=Build();
        static Cut[] Build(){var a=new Cut[Enum.GetValues(typeof(Hand)).Length];foreach(Hand h in Enum.GetValues(typeof(Hand)))a[(int)h]=Of(h);return a;}
        public static Cut Get(Hand hand)=>cuts[(int)hand];
    }
}
