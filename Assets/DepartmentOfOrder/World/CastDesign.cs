using UnityEngine;
using static UnityEngine.Mathf;

namespace Veyr
{
    // Original cutting patterns for the seven signatories.
    // All dimensions are millimetres and all faces look towards +Z.
    public static class CastDesign
    {
        public sealed class Profile
        {
            public readonly string Name;
            public readonly int Style, Skin, Hair, Coat, Trim, Trousers, Posture, Brow;
            public readonly float Hip, Bone, HipX, HipZ, ShoulderX, ShoulderY, ShoulderZ, Forearm, ArmLength;
            public readonly float HeadY, HeadZ, EyeX, EyeY, EyeW, EyeOpening, EyeTilt, BrowY, MouthY, MouthW;
            public readonly float LensY, LensDistance, LensFov, Stride;
            public readonly Vector4[] Rows;
            public Profile(string name,int style,int skin,int hair,int coat,int trim,int trousers,int posture,int brow,
                float hip,float bone,float hipX,float hipZ,float shoulderX,float shoulderY,float shoulderZ,
                float armLength,float forearm,float headY,float headZ,
                float eyeX,float eyeY,float eyeW,float eyeOpening,float eyeTilt,float browY,float mouthY,float mouthW,
                float lensY,float lensDistance,float lensFov,float stride,params Vector4[] rows)
            {
                Name=name;Style=style;Skin=skin;Hair=hair;Coat=coat;Trim=trim;Trousers=trousers;Posture=posture;Brow=brow;
                Hip=hip;Bone=bone;HipX=hipX;HipZ=hipZ;ShoulderX=shoulderX;ShoulderY=shoulderY;ShoulderZ=shoulderZ;
                ArmLength=armLength;Forearm=forearm;HeadY=headY;HeadZ=headZ;
                EyeX=eyeX;EyeY=eyeY;EyeW=eyeW;EyeOpening=eyeOpening;EyeTilt=eyeTilt;BrowY=browY;
                MouthY=mouthY;MouthW=mouthW;LensY=lensY;LensDistance=lensDistance;LensFov=lensFov;Stride=stride;Rows=rows;
            }
            public float HeadScale=>Style==11?.66f:Style==9?.82f:1f;
            // Where each head really hangs once its owner has finished leaning.
            public float LensX=>Style switch{6=>-0.004f,8=>-0.164f,5=>0.133f,7=>0.107f,10=>0.034f,_=>0};
            public float Surface(float x,float y)
            {
                int i=1;
                while(i<Rows.Length-1&&Rows[i].x<y)i++;
                var p=Vector4.Lerp(Rows[i-1],Rows[i],InverseLerp(Rows[i-1].x,Rows[i].x,y));
                return p.w+p.z*Sqrt(Max(0,1-x*x/(p.y*p.y)));
            }
        }
        static readonly Profile[] profiles={
            // Ilk: an upright type case with a sideways measuring jaw.
            new Profile("Ilk",5,28,16,5,18,0,4,-2,843,385,76,-28,178,1392,35,317,242,1584,86,
                57,12,37,45,12,68,-90,36,1.495f,1.75f,24.8f,.48f,
                new(-158,18,30,44),new(-134,47,62,40),new(-94,96,105,17),new(-47,127,132,3),
                new(8,132,128,0),new(65,112,112,-10),new(122,94,88,-25),new(153,42,49,-32)),
            // Voss: a solid kiln. Her broad apron and powerful shoulders are her authority.
            new Profile("Voss",6,8,16,6,22,29,2,5,705,315,159,-7,287,1281,12,268,224,1492,29,
                74,10,49,53,-1,76,-96,54,1.501f,1.58f,22.6f,.43f,
                new(-155,70,65,33),new(-139,119,105,22),new(-91,153,129,13),new(-24,168,152,0),
                new(37,170,149,-2),new(91,139,127,-9),new(139,98,88,-17),new(160,45,52,-24)),
            // Quen: all knees, elbows and forward momentum.
            new Profile("Quen",7,12,16,19,21,18,-2,-9,1015,470,77,-22,159,1517,45,310,283,1741,48,
                51,3,33,43,7,66,-96,32,1.715f,1.58f,25.2f,.58f,
                new(-156,19,35,48),new(-132,48,60,43),new(-88,83,99,19),new(-37,97,124,4),
                new(14,115,123,0),new(75,118,116,-4),new(128,83,80,-18),new(154,40,43,-20)),
            // Avra: a rain-drained taper with a long, mournful jaw and lopsided keys.
            new Profile("Avra",8,28,16,4,15,0,6,4,903,417,74,-40,183,1373,-32,356,301,1611,90,
                55,7,35,42,-12,68,-109,34,1.529f,1.66f,27.3f,.43f,
                new(-185,24,29,44),new(-161,56,57,33),new(-109,78,91,17),new(-53,98,116,2),
                new(3,115,128,0),new(60,123,112,-11),new(126,87,79,-18),new(155,39,44,-23)),
            // Esch: low head lodged in the shoulders of a huge foundry coat.
            new Profile("Esch",9,8,0,17,16,29,1,11,1032,478,187,-26,375,1751,-20,345,300,1910,60,
                77,-5,43,41,-4,61,-104,56,1.832f,1.67f,21.4f,.55f,
                new(-157,77,70,18),new(-143,133,111,14),new(-93,158,132,8),new(-31,173,147,0),
                new(40,162,143,-5),new(90,142,126,-10),new(134,110,91,-20),new(160,63,46,-23)),
            // Veil: folded pale envelope with a flat printer's cap.
            new Profile("Veil",10,12,0,22,29,16,3,-6,826,376,81,-4,205,1427,0,306,254,1610,7,
                62,4,43,37,6,67,-96,51,1.619f,1.68f,19.5f,.43f,
                new(-156,34,39,44),new(-130,68,76,28),new(-92,113,102,11),new(-41,133,121,2),
                new(18,130,129,1),new(83,112,117,-6),new(124,91,82,-17),new(157,45,46,-28)),
            // Sable: a delicate face in a scallop of grand borrowed importance.
            new Profile("Sable",11,12,15,24,3,0,-3,13,580,251,78,1,335,1133,5,245,229,1331,42,
                48,7,32,48,3,65,-76,32,1.337f,1.26f,20.3f,.36f,
                new(-122,29,44,38),new(-111,73,79,29),new(-84,103,101,10),new(-26,116,124,0),
                new(34,113,119,-4),new(87,94,102,-14),new(132,65,67,-18),new(147,34,41,-24))
            ,// The replacement: tall pressed office crease, fresh forms, a paper-corner quiff.
            new Profile("NewClerk",12,28,0,19,21,18,-2,1,882,402,82,0,202,1443,12,290,240,1643,10,
                57,13,39,50,-3,72,-87,44,1.64f,1.56f,24f,.49f,
                new(-147,29,42,40),new(-122,66,83,22),new(-81,106,114,6),new(-26,126,131,0),
                new(25,127,125,-4),new(80,114,108,-11),new(131,89,82,-21),new(153,42,44,-29)),
            // Queue front A reuses the D64 rain scarf proportions, but trades the umbrella for a closed warm wrap.
            new Profile("QueueA",13,8,15,4,22,29,8,2,682,307,99,-8,218,1205,15,246,218,1390,22,
                52,8,33,32,-9,57,-82,37,1.38f,1.5f,24f,.40f,
                new(-125,35,45,12),new(-109,75,83,5),new(-48,121,99,1),new(27,121,106,-5),new(95,103,92,-12),new(126,60,60,-15)),
            // Queue front B is a long thin wrapped commuter; no generic umbrella or office badge.
            new Profile("QueueB",14,12,16,29,20,18,9,3,919,425,64,-22,185,1485,-7,295,259,1670,32,
                43,6,30,34,-10,58,-85,35,1.61f,1.56f,24f,.51f,
                new(-127,35,46,12),new(-109,78,83,5),new(-48,104,99,1),new(27,104,106,-5),new(95,88,92,-12),new(126,51,60,-15)),
            // One ladder worker: barrel shoulder, practical square rolled sleeves and a knotted headcloth.
            new Profile("WorkerL",15,28,16,17,4,0,6,4,730,330,104,0,271,1265,4,254,221,1450,0,
                59,8,37,34,2,59,-84,40,1.44f,1.58f,24f,.45f,
                new(-127,52,46,12),new(-109,105,83,5),new(-48,131,104,1),new(27,131,106,-5),new(95,111,92,-12),new(126,64,60,-15)),
            // Other worker: long narrow sleeves, split work vest, low bun and high elbows.
            new Profile("WorkerR",16,12,0,18,21,29,5,2,906,416,79,0,164,1493,12,300,252,1678,9,
                43,8,30,35,2,58,-83,33,1.63f,1.6f,24f,.49f,
                new(-127,34,46,12),new(-109,76,83,5),new(-48,103,99,1),new(27,103,106,-5),new(95,88,92,-12),new(126,51,60,-15))
        };
        public static Profile Of(int style)
        {
            if(style<5||style>16)throw new System.ArgumentOutOfRangeException(nameof(style));
            return profiles[style-5];
        }
    }
}
