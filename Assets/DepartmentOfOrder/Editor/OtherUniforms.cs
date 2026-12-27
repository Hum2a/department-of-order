using UnityEngine;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        sealed partial class CutPaper
        {
            void ShapeCoat()
            {
                var p=design;
                float neck=p.HeadY+p.Rows[0].x+41;
                Loft(p.Skin,10,new(neck-111,p.Style==9?72:52,56,p.HeadZ-14),new(neck-12,p.Style==9?78:54,57,p.HeadZ));
                switch(p.Style)
                {
                    case 5: // Two measuring jaws: the coat narrows and then kicks sideways.
                        Loft(19,16,new(679,197,122,-18,-36),new(789,183,125,-15,-24),
                            new(1014,118,105,4),new(1181,149,117,21),new(1371,186,125,38),
                            new(1431,107,90,47),new(1465,67,59,69));
                        Fold(18,42,P(-148,1364,155),P(-21,1425,150),P(1,1101,130));
                        Fold(5,45,P(15,1437,143),P(188,1388,130),P(83,1173,143));
                        Fold(29,20,P(-108,1350,166),P(-17,1390,162),P(-42,1284,163));
                        // Type slugs pinned in a pocket; she can measure the news against her chest.
                        Fold(20,55,P(49,1230,132),P(147,1217,118),P(143,1109,131),P(37,1124,143));
                        for(int i=0;i<4;i++)Rod(i%2==0?18:16,P(52+i*22,1170,168),P(56+i*22,1261-i*10,164),8,8,6);
                        Fold(2,15,P(-185,1090,86),P(-25,1114,138),P(4,1005,161),P(-145,972,136));
                        for(int i=0;i<3;i++)Rod(18,P(-139,1068-i*18,147),P(-34,1090-i*18,166),3,3,5);
                        Rod(3,P(0,875,136),P(8,1093,134),5,5);
                        break;
                    case 6: // Nima is a stove, broad from the ground with a solid work apron.
                        Loft(6,18,new(583,294,167,-10),new(705,316,204,-2),new(906,306,218,4),
                            new(1120,298,209,13),new(1295,316,153),new(1378,110,106,17));
                        Loft(22,16,new(537,278,185,15),new(637,289,210,17),new(899,279,232,34),
                            new(1081,242,219,38));
                        Fold(22,16,P(-119,1313,173),P(120,1313,173),P(221,1035,258),P(-214,1035,258));
                        for(int s=-1;s<=1;s+=2){
                            Fold(16,22,P(s*94,1370,63),P(s*122,1380,63),P(s*152,1117,252),P(s*120,1117,252));
                            Fold(22,52,P(s*92,925,268),P(s*234,923,242),P(s*238,744,247),P(s*91,758,265));
                            Rod(4,P(s*90,935,276),P(s*236,930,253),5,5,7);
                        }
                        for(int i=0;i<4;i++){
                            float x=-143+i*83,y=686+(i%2)*107;
                            Oval(4,x,y,237+((i%2)*16),25+i*5,19+i*4,7,15*(i-2),7);
                        }
                        Loft(16,14,new(1062,280,238,19),new(1094,281,228,15));
                        Fold(3,13,P(-28,1102,257),P(28,1102,257),P(25,1055,260),P(-25,1055,260));
                        break;
                    case 7: // The last tram, a split tail always trying to overtake its owner.
                        Loft(19,16,new(918,184,109,-10),new(1116,137,92,11),new(1265,126,99,24),
                            new(1461,164,112,42),new(1564,173,106,24),new(1626,76,69,32));
                        for(int s=-1;s<=1;s+=2){
                            Fold(19,68,P(s*28,1129,-67),P(s*159,1082,-49),P(s*217,708,-203),P(s*106,788,-164));
                            Fold(18,18,P(s*44,1618,83),P(s*184,1533,92),P(s*16,1269,126));
                            Rod(21,P(s*15,1283,129),P(s*163,1529,95),5,5,6);
                        }
                        Fold(3,34,P(-132,1476,129),P(-85,1489,133),P(152,990,126),P(100,991,126));
                        Loft(29,12,new(934,112,47,137,140),new(1008,116,58,147,139),new(1113,100,50,136,120));
                        Fold(21,9,P(65,1112,190),P(217,1077,187),P(178,1010,210),P(74,1041,210));
                        Oval(3,148,1038,224,16,12,8,0,8);
                        break;
                    case 8: // The key keeper: everything falls lower on the loaded side.
                        Loft(4,16,new(412,190,105,-45,-41),new(691,222,136,-27,-36),new(874,173,151,-33,-21),
                            new(1076,147,145,-61),new(1258,174,168,-71),new(1389,192,163,-23),
                            new(1462,104,114,44),new(1487,74,77,75));
                        // The folded collar follows the head forward. The hem is visibly asymmetric.
                        Fold(16,61,P(-101,1483,92),P(-201,1356,126),P(-28,1128,114),P(-16,1374,155));
                        Fold(4,42,P(79,1483,105),P(190,1398,118),P(84,1131,126),P(38,1387,167));
                        Fold(16,31,P(-199,705,-15),P(-21,736,99),P(-24,417,87),P(-171,369,-9));
                        Fold(29,21,P(-163,1314,121),P(-129,1294,148),P(-211,706,118),P(-222,692,114));
                        for(int i=0;i<6;i++){
                            float x=-27+i%2*11,y=1112-i*81;
                            Oval(16,x,y,139+(i>2?15:0),14,14,7,0,8);
                        }
                        break;
                    case 9: // The vulnerable head inside a wall of worker's shoulders.
                        Loft(17,18,new(675,314,162,-13),new(876,318,205,-10),new(1080,286,219,-7),
                            new(1335,331,233,-4),new(1536,352,188,-29),new(1595,243,163,-24),new(1620,96,109,12));
                        Loft(16,16,new(575,289,185,21),new(705,306,210,23),new(1070,288,247,35),new(1308,244,220,35));
                        Fold(16,29,P(-140,1503,158),P(136,1503,158),P(215,1200,251),P(-217,1201,251));
                        for(int s=-1;s<=1;s+=2){
                            Fold(4,37,P(s*125,1585,76),P(s*184,1572,112),P(s*188,1226,269),P(s*132,1215,269));
                            Oval(3,s*162,1215,271,20,13,10,0,8);
                        }
                        Fold(4,40,P(-114,988,286),P(121,989,280),P(131,771,272),P(-132,778,279));
                        for(int i=0;i<6;i++){
                            float x=-181+i*71,y=671+(i%3)*83;
                            Oval(4,x,y,241+(i%2)*20,21+i,28-i,6,(i-2)*9,8);
                            Rod(15,P(x-12,y-7,253),P(x+9,y+13,251),3,2,5);
                        }
                        break;
                    case 10: // The unopened letter, each flap interrupts the other.
                        Loft(22,16,new(586,249,117,-18),new(837,236,151,-11),
                            new(1077,173,132,0),new(1318,217,138,9),new(1458,237,111,-11),new(1515,99,79));
                        Fold(27,42,P(-415,1570,73),P(31,1412,117),P(226,1192,139),P(-188,1133,138));
                        // A stiff dog-ear projects above and beyond his left sleeve.
                        Fold(2,23,P(-415,1570,73),P(-353,1194,96),P(-188,1133,138));
                        Rod(29,P(-415,1570,100),P(-188,1133,153),4,4,6);
                        Fold(2,52,P(210,1360,147),P(247,1325,110),P(-177,899,163),P(-212,1019,157));
                        Fold(27,32,P(-183,1103,168),P(-13,1181,165),P(345,652,134),P(132,782,166),P(-79,907,179));
                        Fold(2,24,P(345,652,134),P(150,848,161),P(197,584,67));
                        Fold(2,53,P(-203,893,-67),P(197,893,-67),P(-191,577,-109));
                        Rod(29,P(-198,955,186),P(155,1326,168),3,3,7);
                        Rod(15,P(-214,700,126),P(-36,897,179),4,4,7);
                        // A single untouched proof.
                        Fold(2,11,P(104,1218,196),P(181,1286,177),P(208,1147,190),P(124,1096,204));
                        break;
                    case 11: // Small person, indecently magnificent coat. The honours make the silhouette.
                        Loft(24,20,new(429,304,165,-14),new(608,357,219,-7),new(799,330,214,7),
                            new(1025,297,225,6),new(1151,281,169,3),new(1192,107,101,28));
                        for(int s=-1;s<=1;s+=2){
                            Oval(6,s*258,1138,-1,119,111,164,-s*24,14);
                            Oval(24,s*303,1080,-4,90,96,150,-s*14,12);
                            Fold(3,107,P(s*221,1204,119),P(s*373,1162,111),P(s*310,1085,161),P(s*207,1122,174));
                            for(int i=0;i<3;i++)Rod(3,P(s*(243+i*25),1139,171),P(s*(254+i*24),1084,174),5,5,7);
                            Fold(0,36,P(s*65,1220,87),P(s*198,1139,181),P(0,914,232));
                        }
                        Fold(2,24,P(-65,1219,120),P(66,1218,122),P(24,983,232),P(-28,983,232));
                        Fold(7,12,P(-217,1131,195),P(-158,1171,203),P(-18,1008,245),P(-80,968,247));
                        Fold(7,12,P(-80,968,247),P(-18,1008,245),P(105,866,252),P(43,824,252));
                        Fold(7,12,P(43,824,252),P(105,866,252),P(228,697,239),P(154,661,246));
                        Loft(3,18,new(579,353,230,6),new(596,354,229,6));
                        for(int i=0;i<5;i++){
                            float x=92+(i%3)*49,y=1096-(i/3)*61;
                            Fold(21,13,P(x-13,y+15,232),P(x+13,y+16,232),P(x+11,y-18,241),P(x-11,y-19,241));
                            Oval(3,x,y-31,246,17,17,11,0,9);
                        }
                        Fold(3,15,P(-81,939,252),P(-54,969,252),P(-26,941,252),P(-53,911,252));
                        break;
                }
            }
            void OtherLimbs(int s)
            {
                var p=design;
                string side=s<0?"Left":"Right";
                var leg=Joint(c.transform,side+"Leg",s*p.HipX,p.Hip,p.HipZ);
                var shin=Joint(leg,side+"Shin",0,-p.Bone);
                var foot=Joint(shin,side+"Shoe",0,-p.Bone);
                var arm=Joint(c.coat,side+"Sleeve",s*p.ShoulderX,p.ShoulderY,p.ShoulderZ);
                var elbow=Joint(arm,side+"Cuff",0,-p.ArmLength);
                if(s<0){c.left=leg;c.shinL=shin;c.footL=foot;c.armL=arm;c.handL=elbow;}
                else{c.right=leg;c.shinR=shin;c.footR=foot;c.armR=arm;c.handR=elbow;}
                const int n=12;
                float wide=p.Style switch {6=>105,9=>102,11=>77,7=>48,8=>58,5=>53,_=>64};
                float ankle=p.Style switch {6=>72,9=>75,11=>45,7=>37,8=>42,_=>48};
                float bootlen=p.Style switch {6=>157,9=>174,11=>102,7=>128,8=>142,_=>119};
                Loft(p.Trousers,n,new(-p.Bone-26,wide*.68f,wide*.7f),
                    new(-p.Bone*.54f,wide*.87f,wide*.86f),new(31,wide,wide*1.06f));
                Stitch(leg);
                Loft(p.Trousers,n,new(-p.Bone-5,ankle,ankle),new(-p.Bone*.5f,wide*.77f,wide*.78f),
                    new(24,wide*.7f,wide*.71f));
                if(p.Style==8||p.Style==9)Loft(p.Trim,n,new(-p.Bone+38,ankle+8,ankle+9),new(-p.Bone+105,ankle+12,ankle+12));
                Stitch(shin);
                Loft(0,n,new(-76,ankle+17,bootlen,bootlen*.46f),new(-52,ankle+16,bootlen+3,bootlen*.47f));
                Loft(p.Style==11?16:p.Style==8?29:p.Style==9?16:18,n,
                    new(-50,ankle+14,bootlen,bootlen*.45f),new(-16,ankle+10,bootlen*.95f,bootlen*.45f),
                    new(18,ankle+2,ankle*1.18f,12),new(p.Style==7?108:61,ankle,ankle));
                for(int i=0;i<3;i++)Rod(p.Trim,P(-ankle*.48f,10+i*7,bootlen-i*11),P(ankle*.48f,10+i*7,bootlen-i*11),3,3,5);
                Stitch(foot);
                float au=p.Style switch {6=>100,9=>104,11=>84,7=>47,8=>66,5=>53,_=>64};
                float wrist=p.Style switch {6=>76,9=>79,11=>42,7=>36,5=>39,_=>47};
                Loft(p.Coat,n,new(-p.ArmLength-22,wrist*.94f,wrist),
                    new(-p.ArmLength*.55f,au*.78f,au*.89f),new(39,au,au*1.12f));
                Oval(p.Coat,0,-p.ArmLength,0,wrist,wrist,wrist,0,8);
                Stitch(arm);
                bool sleeves=p.Style==6||p.Style==9;
                Loft(p.Coat,n,new(-p.Forearm*(sleeves?.40f:1.02f),wrist,wrist),
                    new(-p.Forearm*.22f,au*.72f,au*.78f),new(23,wrist,wrist));
                Loft(p.Trim,n,new(-p.Forearm*(sleeves?.52f:.93f),wrist+5,wrist+4),
                    new(-p.Forearm*(sleeves?.34f:.81f),wrist+7,wrist+5));
                int skin=p.Style==10?22:p.Skin;
                if(sleeves)Loft(skin,n,new(-p.Forearm,wrist*.72f,wrist*.8f),new(-p.Forearm*.70f,wrist*.95f,wrist*.96f),
                    new(-p.Forearm*.48f,wrist*.91f,wrist*.93f));
                float handWidth=p.Style switch {6=>48,9=>54,11=>29,7=>31,_=>39};
                Oval(skin,0,-p.Forearm-28,9,handWidth,46,handWidth*.9f,0,9);
                {
                    for(int j=0;j<3;j++)
                        Rod(skin,P(-s*4,-p.Forearm-34,handWidth*.8f-j*handWidth*.65f),
                            P(-s*(10+j*2),-p.Forearm-73+j*6,handWidth*.8f-j*handWidth*.65f),12,8,6);
                    Oval(skin,-s*handWidth*.71f,-p.Forearm-25,29,14,32,18,s*15,7);
                }
                PropsInHand(s,p.Forearm);
                Stitch(elbow);
            }
            void PropsInHand(int s,float end)
            {
                float y=-end-31;
                switch(design.Style){
                    case 5 when s<0: // a composing stick clutches a line of tomorrow's news
                        Fold(18,65,P(-44,y+30,20),P(164,y+30,20),P(161,y-24,19),P(-44,y-24,19));
                        Fold(22,9,P(-13,y+55,60),P(161,y+56,61),P(158,y+16,63),P(-17,y+15,62));
                        for(int i=0;i<5;i++)Rod(29,P(i*29,y+34,66),P(i*29+12,y+34,66),3,3,5);
                        break;
                    case 6 when s>0: // raised enormous ladle
                        Rod(16,P(-49,y+3,39),P(284,y+43,67),15,18,10);
                        Oval(16,344,y+51,70,88,65,41,-9,13);
                        Oval(15,348,y+54,102,66,48,14,-9,12);
                        break;
                    case 7 when s>0: // ticket punch (a simple, fictional ticket-tool)
                        Fold(3,25,P(-41,y+43,30),P(35,y+43,30),P(42,y-37,30),P(-23,y-40,30));
                        Fold(18,28,P(-17,y+9,52),P(51,y+11,46),P(47,y-8,51),P(-13,y-13,52));
                        Fold(21,5,P(20,y+24,57),P(77,y+37,57),P(80,y+10,57),P(19,y-3,57));
                        break;
                    case 7 when s<0: // a watch emphatically showing the wrong time
                        Loft(3,10,new(-end+57,45,45),new(-end+79,45,45));
                        Rod(3,P(0,-end+70,42),P(0,-end+70,57),31,31,12);
                        Rod(2,P(0,-end+70,58),P(0,-end+70,61),24,24,12);
                        Rod(18,P(0,-end+70,64),P(12,-end+78,64),3,3,5);
                        Rod(18,P(0,-end+70,64),P(-4,-end+50,64),3,2,5);
                        break;
                    case 8 when s<0: // the absurd ring of keys pulls an entire sleeve
                        Loop(3,-38,y-89,40,83,8,24);
                        for(int i=0;i<6;i++){
                            float a=(i-2.5f)*.37f,x=-38+76*Mathf.Sin(a),z=40+i*4,j=y-89-74*Mathf.Cos(a);
                            Rod(3,P(x,j,z),P(x-14+i*3,j-98-i*8,z+8),7,7,7);
                            Fold(3,11,P(x-15,j-78-i*8,z+16),P(x+18,j-78-i*8,z+16),P(x+17,j-96-i*8,z+16),
                                P(x+5,j-96-i*8,z+16),P(x+5,j-111-i*8,z+16),P(x-15,j-111-i*8,z+16));
                        }
                        break;
                    case 9 when s<0: // his fork is a musical prop, not a weapon
                        Rod(15,P(40,y-20,43),P(-112,y+25,50),11,11,8);
                        Rod(15,P(-112,y+25,50),P(-168,y-16,73),12,12,8);
                        Rod(15,P(-112,y+25,50),P(-168,y+106,73),12,12,8);
                        Rod(15,P(-168,y-16,73),P(-335,y+10,87),12,11,8);
                        Rod(15,P(-168,y+106,73),P(-335,y+132,87),12,11,8);
                        break;
                    case 10 when s>0: // one clean fold held very still
                        Fold(2,5,P(-43,y+44,35),P(80,y+42,38),P(84,y-67,44),P(-33,y-68,44));
                        Rod(27,P(-43,y+44,42),P(20,y+3,47),2,2,5);
                        Rod(27,P(80,y+42,44),P(20,y+3,47),2,2,5);
                        break;
                    case 11 when s>0: // Director's evening biscuit, individually gilded
                        Rod(4,P(0,y+3,42),P(0,y+3,61),38,38,14);
                        Rod(21,P(0,y+3,61),P(0,y+3,65),31,30,14);
                        for(int i=0;i<4;i++)
                            Oval(4,(i%2==0?-1:1)*12,y+3+(i<2?11:-11),66,4,4,2,0,6);
                        break;
                }
            }
        }
    }
}
