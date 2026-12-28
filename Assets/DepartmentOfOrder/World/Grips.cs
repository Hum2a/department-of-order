using UnityEngine;

namespace Veyr
{
    // Hands for the close shots, made of short straight pieces from one joint to the next.
    // Fingers point along +z with the back of the hand up. These are right hands; a left hand is the same one mirrored.
    public static class Grips
    {
        public const int Sleeve=-1,Cuff=-2;
        const int Coal=2,Brass=5,Red=6,Wood=8,Ink=12,Skin=14;

        public readonly struct Piece
        {
            public readonly string name;public readonly Vector3 from,to;public readonly float wide,thick;public readonly int finish;
            public Piece(string name,float ax,float ay,float az,float bx,float by,float bz,float wide,float thick,int finish)
            {this.name=name;from=new Vector3(ax,ay,az);to=new Vector3(bx,by,bz);this.wide=wide;this.thick=thick;this.finish=finish;}
        }

        // The nib is at the origin.
        public static readonly Piece[] Writing=
        {
            new Piece("Nib",      0f,0f,0f,             .004f,.018f,-.006f,   .006f,.006f,Brass),
            new Piece("Barrel",   .004f,.016f,-.006f,   .040f,.150f,-.085f,   .012f,.012f,Ink),
            new Piece("Palm",     .050f,.054f,-.158f,   .032f,.062f,-.070f,   .086f,.036f,Skin),
            new Piece("Wrist",    .060f,.048f,-.215f,   .050f,.053f,-.145f,   .054f,.040f,Skin),
            new Piece("Index",    .001f,.068f,-.080f,  -.014f,.064f,-.030f,   .021f,.021f,Skin),
            new Piece("Index tip",-.014f,.066f,-.034f, -.003f,.030f,-.006f,   .018f,.018f,Skin),
            new Piece("Middle",   .025f,.064f,-.076f,   .020f,.050f,-.026f,   .021f,.021f,Skin),
            new Piece("Middle tip",.020f,.052f,-.030f,  .010f,.020f,-.012f,   .018f,.018f,Skin),
            new Piece("Ring",     .049f,.058f,-.078f,   .048f,.036f,-.032f,   .020f,.020f,Skin),
            new Piece("Ring tip", .048f,.038f,-.036f,   .034f,.012f,-.040f,   .018f,.018f,Skin),
            new Piece("Little",   .071f,.050f,-.086f,   .070f,.026f,-.050f,   .018f,.018f,Skin),
            new Piece("Little tip",.070f,.028f,-.053f,  .056f,.010f,-.060f,   .016f,.016f,Skin),
            new Piece("Thumb",    .008f,.044f,-.140f,  -.026f,.044f,-.082f,   .028f,.024f,Skin),
            new Piece("Thumb tip",-.027f,.044f,-.088f, -.010f,.034f,-.026f,   .022f,.018f,Skin),
            new Piece("Cuff",     .064f,.047f,-.238f,   .058f,.049f,-.196f,   .080f,.066f,Cuff),
            new Piece("Forearm",  .104f,.066f,-.440f,   .062f,.048f,-.226f,   .104f,.090f,Sleeve),
            new Piece("Elbow",    .172f,.090f,-.740f,   .100f,.064f,-.420f,   .138f,.118f,Sleeve)
        };

        // A fist on a rubber stamp. The face of the stamp is at the origin.
        public static readonly Piece[] Stamping=
        {
            new Piece("Rubber",   0f,.009f,-.058f,      0f,.009f,.058f,       .240f,.018f,Red),
            new Piece("Block",    0f,.036f,-.054f,      0f,.036f,.054f,       .230f,.038f,Wood),
            new Piece("Stem",     0f,.050f,0f,          0f,.120f,0f,          .034f,.034f,Wood),
            new Piece("Knob",     0f,.106f,-.020f,      0f,.106f,.024f,       .070f,.040f,Wood),
            new Piece("Palm",     0f,.150f,-.095f,      0f,.150f,.008f,       .090f,.040f,Skin),
            new Piece("Wrist",    0f,.158f,-.155f,      0f,.150f,-.085f,      .056f,.042f,Skin),
            new Piece("Index",   -.035f,.150f,.000f,   -.034f,.128f,.044f,    .021f,.024f,Skin),
            new Piece("Index tip",-.034f,.134f,.041f,  -.030f,.088f,.038f,    .019f,.020f,Skin),
            new Piece("Middle",  -.012f,.152f,.000f,   -.012f,.130f,.050f,    .021f,.024f,Skin),
            new Piece("Middle tip",-.012f,.136f,.047f, -.010f,.086f,.043f,    .019f,.020f,Skin),
            new Piece("Ring",     .011f,.150f,.000f,    .011f,.128f,.046f,    .021f,.024f,Skin),
            new Piece("Ring tip", .011f,.134f,.043f,    .011f,.088f,.039f,    .019f,.020f,Skin),
            new Piece("Little",   .034f,.146f,-.002f,   .034f,.124f,.036f,    .019f,.022f,Skin),
            new Piece("Little tip",.034f,.130f,.033f,   .032f,.090f,.030f,    .017f,.018f,Skin),
            new Piece("Thumb",   -.036f,.144f,-.070f,  -.056f,.122f,-.022f,   .026f,.026f,Skin),
            new Piece("Thumb tip",-.056f,.126f,-.027f, -.044f,.104f,.018f,    .021f,.021f,Skin),
            new Piece("Cuff",     0f,.164f,-.184f,      0f,.158f,-.140f,      .084f,.070f,Cuff),
            new Piece("Forearm",  0f,.215f,-.420f,      0f,.162f,-.170f,      .108f,.094f,Sleeve),
            new Piece("Elbow",    0f,.300f,-.760f,      0f,.208f,-.400f,      .142f,.122f,Sleeve)
        };

        // A flat hand that comes down on something small and takes it away. The thing is at the origin.
        public static readonly Piece[] Taking=
        {
            new Piece("Palm",     0f,.062f,-.105f,      0f,.038f,-.018f,      .092f,.034f,Skin),
            new Piece("Wrist",    0f,.092f,-.165f,      0f,.064f,-.095f,      .058f,.040f,Skin),
            new Piece("Index",   -.036f,.040f,-.024f,  -.042f,.036f,.036f,    .021f,.020f,Skin),
            new Piece("Index tip",-.042f,.038f,.032f,  -.043f,.012f,.066f,    .019f,.017f,Skin),
            new Piece("Middle",  -.012f,.041f,-.022f,  -.013f,.038f,.046f,    .021f,.020f,Skin),
            new Piece("Middle tip",-.013f,.040f,.042f, -.013f,.012f,.078f,    .019f,.017f,Skin),
            new Piece("Ring",     .012f,.040f,-.022f,   .016f,.036f,.040f,    .021f,.020f,Skin),
            new Piece("Ring tip", .016f,.038f,.036f,    .017f,.012f,.070f,    .019f,.017f,Skin),
            new Piece("Little",   .036f,.038f,-.026f,   .044f,.032f,.022f,    .019f,.018f,Skin),
            new Piece("Little tip",.044f,.034f,.018f,   .046f,.010f,.046f,    .017f,.015f,Skin),
            new Piece("Thumb",   -.040f,.050f,-.080f,  -.074f,.034f,-.036f,   .027f,.024f,Skin),
            new Piece("Thumb tip",-.073f,.036f,-.040f, -.070f,.014f,.006f,    .022f,.019f,Skin),
            new Piece("Cuff",     0f,.106f,-.196f,      0f,.092f,-.152f,      .086f,.070f,Cuff),
            new Piece("Forearm",  0f,.190f,-.430f,      0f,.102f,-.182f,      .110f,.096f,Sleeve),
            new Piece("Elbow",    0f,.300f,-.760f,      0f,.182f,-.410f,      .144f,.124f,Sleeve)
        };
    }
}
