using System.Linq;
using UnityEngine;
using UnityEditor;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        [MenuItem("Veyr/People/Rebuild ending extras only")]
        public static void RebuildEndingExtras()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new System.InvalidOperationException("Leave play mode first.");
            for(int style=12;style<=16;style++)MakeRestPerson(style);
            AssetDatabase.SaveAssets();
            // The game only packs people it is told about.
            var boot=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(Root+"Boot.unity",UnityEditor.SceneManagement.OpenSceneMode.Single);
            var session=Object.FindAnyObjectByType<Session>();
            session.cast=session.cast.Take(12).Concat(EndingExtras()).ToArray();
            EditorUtility.SetDirty(session);UnityEditor.SceneManagement.EditorSceneManager.SaveScene(boot);
        }
        static GameObject[] EndingExtras()=>Enumerable.Range(12,5).Select(i=>AssetDatabase.LoadAssetAtPath<GameObject>(Root+CastDesign.Of(i).Name+".prefab")).Where(g=>g).ToArray();
        sealed partial class CutPaper
        {
            // D90: the new clerk earns the same cutting pattern and features as
            // named officials; four extras retain D64's cheaper rounded cuts.
            void EndingHead()
            {
                var p=design;bool clerk=p.Style==12;float w=p.Rows[3].y;
                var rows=new Ring[p.Rows.Length];for(int i=0;i<rows.Length;i++){var r=p.Rows[i];rows[i]=new(r.x,r.y,r.z,r.w);}
                Loft(p.Skin,clerk?22:12,rows);
                if(clerk){
                    // Long narrow, slightly upturned nose with an eager cheek.
                    Loft(p.Skin,10,new(-55,13,13,p.Surface(0,-55)+9),new(-36,20,30,p.Surface(0,-36)+24),new(17,11,17,p.Surface(0,17)+9));
                    for(int side=-1;side<=1;side+=2){
                        Oval(p.Skin,side*119,-12,-5,23,36,23,side*12,8);
                        Oval(13,side*128,-13,8,9,17,7,side*12,6);
                        Rod(13,P(side*42,-51,116),P(side*77,-48,110),2,2,5);
                    }
                    // A sharply combed paper-corner peak, visible from the rear.
                    Loft(p.Hair,16,new(48,128,112,-36),new(93,136,117,-25),new(134,119,95,-19),new(155,70,60,-24));
                    Fold(p.Hair,57,P(-122,111,38),P(-42,207,13),P(136,155,31),P(112,68,70));
                    Fold(1,27,P(-114,122,66),P(-42,202,67),P(105,150,73),P(34,102,101));
                    Fold(p.Hair,43,P(-127,108,67),P(-39,145,111),P(-71,65,124),P(-121,48,98));
                    for(int i=0;i<3;i++)Rod(1,P(-70+i*31,137-i*3,-103),P(-13+i*29,178-i*8,-45),3,3,6);
                    // Sideburn + two conspicuous little printed freckles, not a mannequin.
                    Fold(0,9,P(111,70,54),P(125,72,26),P(127,-22,31),P(111,-5,67));
                    for(int j=0;j<3;j++)Oval(13,-67+j*12,-31-j*4,p.Surface(-67+j*12,-31-j*4)+5,3,3,2,0,5);
                    return;
                }
                Oval(p.Skin,0,-32,103,16,21,19,0,6);
                for(int side=-1;side<=1;side+=2){Oval(p.Skin,side*w,-19,-3,16,27,17,side*10,6);}
                switch(p.Style){
                    case 13:
                        // D64 scarf family: low triangular cloth, broad face, wool ends.
                        Loft(22,10,new(-50,w+5,66,-65),new(22,w+14,75,-58),new(94,w,67,-46),new(136,w*.66f,52,-33));
                        Fold(22,28,P(-w-5,42,14),P(-w-34,-78,26),P(-w*.79f,-179,44),P(-w*.80f,-104,57));
                        Fold(22,20,P(w*.98f,62,43),P(w+29,-36,24),P(w*.70f,-144,50),P(w*.77f,-39,62));
                        // Warm scarf hangs as a spare triangular flap behind, at a glance.
                        Fold(22,27,P(-96,-69,-83),P(63,-105,-93),P(-75,-244,-105));
                        break;
                    case 14:
                        // Long, painfully thin and wrapped: one tall ribbed cap and neck fringe.
                        Loft(20,10,new(72,w+12,111,-9),new(101,w+9,103,-17),new(167,w*.79f,75,-30,-21),new(204,28,39,-55,-47));
                        for(int side=-1;side<=1;side+=2){Fold(16,22,P(side*w,76,36),P(side*(w+13),-66,4),P(side*w*.67f,-108,37));}
                        Rod(18,P(-55,143,46),P(-38,174,23),3,3,5);Rod(18,P(0,148,62),P(0,185,31),3,3,5);
                        break;
                    case 15:
                        // Low workman's knotted bandanna leaves the head square.
                        Loft(16,10,new(69,w,104,-22),new(109,w*.88f,96,-18),new(140,w*.44f,51,-14));
                        Loft(4,10,new(56,w+6,110,-9),new(82,w+9,111,-13));
                        Fold(4,23,P(111,71,-53),P(185,69,-84),P(163,-12,-97));
                        Fold(4,18,P(116,68,-63),P(188,102,-82),P(156,45,-100));
                        break;
                    case 16:
                        // A low bun with unmistakable two paper-pin ends.
                        Loft(0,10,new(70,w+8,118,-3),new(112,w*.95f,106,-8),new(151,w*.55f,61,-19));
                        Oval(0,-72,24,-103,77,51,65,-15,9);
                        Fold(0,22,P(-w,79,66),P(-w*.44f,21,94),P(-w*.18f,89,100));
                        Rod(21,P(-88,15,-122),P(24,52,-150),6,5,6);
                        Rod(21,P(-79,65,-125),P(8,4,-151),5,5,6);
                        break;
                }
            }
            void EndingCoat()
            {
                var p=design;float top=p.HeadY-137;
                Loft(p.Skin,8,new(top-118,54,53,p.HeadZ-7),new(top+24,50,53,p.HeadZ));
                switch(p.Style){
                    case 12:
                        // Tight fresh jacket, narrow waist, very eager broad lapel; clean trouser break.
                        Loft(19,16,new(823,202,136,3),new(859,211,145,4),new(1009,146,115,0),new(1241,173,117,9),new(1437,216,111,6),new(1499,73,66,10));
                        Fold(18,24,P(-56,1492,82),P(-197,1432,95),P(-11,1198,139));
                        Fold(18,24,P(59,1492,82),P(200,1432,95),P(12,1198,139));
                        Fold(2,20,P(-39,1503,90),P(40,1498,90),P(26,1340,132),P(-18,1340,132));
                        Fold(6,11,P(-12,1468,113),P(9,1468,113),P(28,1294,139),P(0,1263,146),P(-20,1298,143));
                        // New job, all the files too neatly stacked and a sharp back crease.
                        Fold(29,34,P(-177,1222,139),P(-67,1235,146),P(-65,1062,139),P(-175,1052,124));
                        for(int i=0;i<3;i++)Fold(i==1?22:2,9,P(-167+i*13,1285+i*14,158),P(-85+i*8,1281+i*14,160),P(-83+i*8,1145,162),P(-169+i*13,1145,162));
                        Rod(3,P(-99,1258,173),P(-99,1306,169),5,5,7);
                        Loft(18,12,new(844,214,150,4),new(861,214,150,4));
                        Fold(18,14,P(-187,1424,-92),P(-31,1480,-58),P(0,1052,-125),P(-138,1024,-127));
                        Fold(18,14,P(187,1424,-92),P(31,1480,-58),P(0,1052,-125),P(138,1024,-127));
                        Rod(21,P(0,1480,-58),P(0,1117,-121),4,4,6);
                        // Empty brass badge receiver at breast, waiting for its first reward.
                        Fold(29,8,P(65,1335,130),P(131,1335,130),P(131,1286,138),P(65,1286,138));
                        Rod(3,P(71,1332,139),P(125,1332,139),4,4,6);
                        for(int i=0;i<3;i++)Oval(3,0,1130-i*72,139,10,10,5,0,6);
                        break;
                    case 13:
                        // Re-cut the D64 Rain scarf dress into a shorter winter shell; warm layers, no umbrella.
                        Loft(p.Coat,10,new(606,252,174,14),new(642,253,179,14),new(805,226,160,9),new(1044,221,147,5),new(1206,218,108,10),new(1264,79,68,31));
                        Loft(22,10,new(608,252,175,15),new(631,254,178,15));
                        Loft(22,10,new(1120,186,142,21),new(1204,211,120,26),new(1263,77,79,37));
                        Fold(22,21,P(-125,1229,133),P(143,1201,148),P(81,962,174),P(-25,1045,166));
                        Fold(4,18,P(-223,836,133),P(-48,831,179),P(-61,711,177),P(-209,703,148));
                        Rod(29,P(-211,831,158),P(-48,832,195),3,3,5);
                        break;
                    case 14:
                        // Match D64 Rain long coat proportions but shorten skirt to leave knees free.
                        Loft(29,10,new(856,176,139,16),new(888,178,143,15),new(1051,143,107,0),new(1262,153,106,5),new(1484,184,98,8),new(1541,69,68,20));
                        Loft(20,10,new(1347,136,113,26),new(1447,188,110,31),new(1540,79,76,33));
                        Fold(20,26,P(-145,1475,111),P(141,1418,107),P(-40,1214,130));
                        Fold(20,32,P(-145,1457,107),P(-223,1409,87),P(-211,1110,110),P(-111,1197,132));
                        Fold(20,26,P(17,1461,-81),P(108,1440,-83),P(176,1055,-126),P(69,1091,-127));
                        Fold(29,14,P(59,1053,101),P(147,1052,97),P(139,973,117),P(56,978,120));
                        break;
                    case 15:
                        // Square upper body and wide leather work belt, rolled sleeves made for a ladder.
                        Loft(17,10,new(700,245,168,6),new(733,244,166,6),new(906,239,164,0),new(1080,243,142,3),new(1267,271,110,3),new(1321,74,66,0));
                        Loft(4,10,new(761,248,168,7),new(818,247,167,7));
                        Fold(29,20,P(-213,782,164),P(-73,781,182),P(-71,662,183),P(-214,657,162));
                        Fold(4,20,P(-81,1309,61),P(82,1309,61),P(130,1129,145),P(-130,1130,145));
                        Rod(3,P(-45,786,180),P(45,786,180),11,10,6);
                        Fold(4,15,P(-138,783,-153),P(112,782,-151),P(105,744,-161),P(-138,744,-163));
                        break;
                    case 16:
                        // Tall, narrow split vest; two straight paper straps and low tool belt.
                        Loft(21,10,new(897,156,113,4),new(1075,130,101,0),new(1304,145,100,7),new(1493,164,83,11),new(1543,62,58,15));
                        Loft(18,10,new(875,172,126,6),new(920,171,122,6),new(1073,140,109,7),new(1304,154,105,8),new(1491,174,92,7),new(1533,68,61,11));
                        Fold(29,16,P(-146,1488,73),P(-52,1530,67),P(2,1236,117));
                        Fold(29,16,P(146,1488,73),P(51,1530,67),P(2,1236,117));
                        Loft(4,10,new(942,171,128,7),new(982,167,127,7));
                        Fold(4,55,P(105,975,112),P(276,960,72),P(278,770,63),P(106,788,118));
                        Fold(21,12,P(118,972,131),P(266,963,106),P(252,932,108),P(122,938,130));
                        // Distinct rear shoulder strap and packet holder, plain clothes not uniform.
                        Fold(21,13,P(-137,1460,-78),P(-94,1478,-78),P(126,967,-127),P(84,961,-131));
                        break;
                }
            }
            void EndingLimbs(int s)
            {
                var p=design;string side=s<0?"Left":"Right";bool clerk=p.Style==12;int n=clerk?12:8;
                var leg=Joint(c.transform,side+"Leg",s*p.HipX,p.Hip,p.HipZ);var knee=Joint(leg,side+"Shin",0,-p.Bone);var boot=Joint(knee,side+"Shoe",0,-p.Bone);
                var arm=Joint(c.coat,side+"Sleeve",s*p.ShoulderX,p.ShoulderY,p.ShoulderZ);var elbow=Joint(arm,side+"Cuff",0,-p.ArmLength);
                if(s<0){c.left=leg;c.shinL=knee;c.footL=boot;c.armL=arm;c.handL=elbow;}else{c.right=leg;c.shinR=knee;c.footR=boot;c.armR=arm;c.handR=elbow;}
                float wide=p.Style switch{13=>67,14=>44,15=>81,16=>48,_=>59};float ankle=wide*.65f;
                Loft(p.Trousers,n,new(-p.Bone-8,wide*.62f,wide*.75f),new(-p.Bone*.48f,wide*.82f,wide*.85f),new(24,wide,wide));Stitch(leg);
                Loft(p.Trousers,n,new(-p.Bone,ankle,ankle),new(-p.Bone*.48f,wide*.72f,wide*.74f),new(18,wide*.71f,wide*.75f));
                if(p.Style==15||p.Style==16)Fold(4,12,P(-wide*.72f,-17,wide*.75f),P(wide*.72f,-17,wide*.75f),P(wide*.7f,-110,wide*.8f),P(-wide*.7f,-110,wide*.8f));
                Stitch(knee);
                Loft(0,8,new(-76,ankle+14,105,38),new(-50,ankle+17,108,38),new(-11,ankle+6,96,31),new(16,ankle*.84f,48,6));
                Loft(p.Trim,8,new(-50,ankle+15,108,38),new(-39,ankle+15,106,39));Stitch(boot);
                float upper=p.Style switch{13=>72,14=>49,15=>86,16=>49,_=>65};float cuff=upper*.75f;
                int coat=p.Style==16?21:p.Coat;
                Loft(coat,n,new(-p.ArmLength-10,cuff,cuff),new(-p.ArmLength*.48f,upper*.82f,upper*.86f),new(12,upper,upper));
                Oval(coat,0,0,0,upper,upper*.78f,upper,0,n);Stitch(arm);
                bool rolled=p.Style==15;
                Loft(coat,n,new(-p.Forearm*(rolled?.47f:1),cuff,cuff),new(-p.Forearm*.16f,upper*.82f,upper*.83f),new(14,cuff,cuff));
                Loft(p.Trim,n,new(-p.Forearm*(rolled?.50f:.96f),cuff+3,cuff+3),new(-p.Forearm*(rolled?.39f:.83f),cuff+4,cuff+4));
                if(rolled)Loft(p.Skin,8,new(-p.Forearm,cuff*.73f,cuff*.78f),new(-p.Forearm*.45f,cuff*.92f,cuff*.96f));
                Stitch(elbow);
                var hand=Joint(elbow,side+"Ending original hand");float hw=clerk?42:30;
                Oval(p.Skin,0,-p.Forearm-23,7,hw,40,hw*.85f,0,clerk?9:7);
                if(clerk){for(int j=0;j<4;j++)Rod(p.Skin,P((j-1.5f)*18,-p.Forearm-38,8),P((j-1.5f)*18,-p.Forearm-77+j*4,17),10,8,6);}
                else Rod(p.Skin,P(-s*hw*.68f,-p.Forearm-12,18),P(-s*hw*.86f,-p.Forearm-40,24),12,9,6);
                Stitch(hand);
            }
        }
    }
}
