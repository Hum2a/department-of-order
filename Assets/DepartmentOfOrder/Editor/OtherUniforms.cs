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
                if(design.Style>=12){EndingCoat();return;}
                var p=design;
                float neck=p.HeadY+p.Rows[0].x*p.HeadScale+41;
                Loft(p.Skin,10,new(neck-111,p.Style==9?72:52,56,p.HeadZ-14),new(neck-12,p.Style==9?78:54,57,p.HeadZ));
                int bodyStart=v.Count;
                switch(p.Style)
                {
                    case 5: // Two measuring jaws: the coat narrows and then kicks sideways.
                        Loft(19,16,new(585,206,208,8,-36),new(620,213,211,5,-36),new(789,183,157,-15,-24),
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
                        Rod(3,P(0,875,153),P(8,1093,134),5,5);
                        Loft(18,16,new(587,207,209,8,-36),new(609,212,211,7,-36));
                        break;
                    case 6: // Nima is a stove, broad from the ground with a solid work apron.
                        Loft(6,18,new(432,295,254,8),new(480,312,257,8),new(705,316,239,-2),new(906,306,218,4),
                            new(1120,298,209,13),new(1295,316,153),new(1378,110,106,17));
                        Loft(22,16,new(408,296,254,32),new(464,301,257,32),new(899,279,232,34),
                            new(1081,242,219,38));
                        Fold(22,16,P(-119,1313,173),P(120,1313,173),P(221,1035,258),P(-214,1035,258));
                        for(int s=-1;s<=1;s+=2){
                            Fold(22,18,P(s*94,1370,63),P(s*122,1380,63),P(s*152,1185,231),P(s*120,1185,231));
                        }
                        Fold(22,23,P(-180,822,250),P(185,822,250),P(185,610,258),P(-180,610,258));
                        Rod(4,P(-180,821,278),P(185,821,278),5,5,7);
                        Rod(4,P(-175,604,281),P(180,604,281),5,5,7);
                        Loft(4,16,new(410,297,255,32),new(430,299,257,32));
                        Loft(22,14,new(1062,280,248,19),new(1094,281,239,15));

                        break;
                    case 7: // The last tram, a split tail always trying to overtake its owner.
                        Loft(19,16,new(918,184,156,-10),new(945,184,151,-6),new(1116,137,92,11),new(1265,126,99,24),
                            new(1461,164,112,42),new(1564,173,106,24),new(1626,76,69,32));
                        for(int s=-1;s<=1;s+=2){
                            Fold(18,18,P(s*44,1618,83),P(s*184,1533,92),P(s*16,1269,126));
                            Rod(21,P(s*15,1283,129),P(s*163,1529,95),5,5,6);
                        }
                        Fold(3,34,P(-132,1476,129),P(-85,1489,133),P(152,990,126),P(100,991,126));
                        Loft(29,12,new(934,112,47,137,140),new(1008,116,58,147,139),new(1113,100,50,136,120));
                        Fold(21,9,P(65,1112,190),P(217,1077,187),P(178,1010,210),P(74,1041,210));
                        Oval(3,148,1038,224,16,12,8,0,8);
                        Loft(18,16,new(920,185,157,-10),new(943,185,151,-6));
                        break;
                    case 8: // The key keeper: everything falls lower on the loaded side.
                        Loft(4,16,new(365,224,242,75,-41),new(410,231,247,76,-41),new(691,239,249,40,-36),new(874,191,208,13,-21),
                            new(1076,147,145,-61),new(1258,174,168,-71),new(1389,192,163,-23),
                            new(1462,104,114,44),new(1487,74,77,75));
                        // The folded collar follows the head forward. The hem is visibly asymmetric.
                        Fold(16,61,P(-101,1483,92),P(-201,1356,126),P(-28,1128,114),P(-16,1374,155));
                        Fold(4,42,P(79,1483,105),P(190,1398,118),P(84,1131,126),P(38,1387,167));
                        Fold(16,31,P(-212,705,7),P(-21,736,225),P(-24,417,267),P(-186,369,215));
                        Fold(29,21,P(-163,1314,121),P(-129,1294,148),P(-211,706,180),P(-222,692,168));
                        for(int i=0;i<6;i++){
                            float x=-27+i%2*11,y=1112-i*81;
                            Oval(16,x,y,i>2?254:163,14,14,7,0,8);
                        }
                        Loft(16,16,new(367,225,243,75,-41),new(390,230,246,76,-41));
                        break;
                    case 9: // The vulnerable head inside a wall of worker's shoulders.
                        Loft(17,18,new(594,314,245,65),new(642,318,258,55),new(876,318,251,10),new(1080,286,219,-7),
                            new(1335,331,233,-4),new(1536,352,188,-29),new(1595,243,163,-24),new(1620,96,109,12));
                        Loft(16,16,new(1012,292,225,21),new(1043,296,231,23),new(1230,278,232,27),new(1308,244,220,35));
                        Fold(16,25,P(-199,1519,155),P(198,1519,155),P(257,1310,216),P(-257,1310,216));
                        for(int s=-1;s<=1;s+=2){
                            Fold(4,37,P(s*125,1585,76),P(s*184,1572,112),P(s*188,1226,269),P(s*132,1215,269));
                            Oval(3,s*162,1215,271,20,13,10,0,8);
                        }
                        Fold(4,28,P(-201,982,240),P(-43,989,256),P(-27,813,274),P(-193,814,262));
                        for(int i=0;i<3;i++){
                            float x=65+i*49,y=920-i*75;
                            Oval(4,x,y,241+(i%2)*20,21+i,28-i,6,(i-2)*9,8);
                            Rod(15,P(x-12,y-7,253),P(x+9,y+13,251),3,2,5);
                        }
                        Loft(16,18,new(596,315,246,65),new(625,317,256,59));
                        for(int i=bodyStart;i<v.Count;i++)v[i]=Vector3.Scale(v[i],new Vector3(1.15f,1.13f,1.08f));
                        break;
                    case 10: // The whole letter: shallow shell, folded lapels, one sealed diagonal.
                        Loft(22,12,new(508,264,138,-1,33),new(542,270,145,-1,29),
                            new(845,244,158,-5,14),new(1080,204,118,-2,0),new(1318,226,112,-3,-6),
                            new(1458,245,96,-9,-13),new(1515,96,65,-4,0));
                        // Corners are extensions of the same shell, not a second oversize kite.
                        Fold(22,35,P(-362,1515,16),P(-228,1355,79),P(-208,1130,103),P(-198,1410,-48));
                        Fold(27,15,P(-362,1515,45),P(-103,1440,93),P(29,1110,139),P(-222,1240,108));
                        Fold(2,14,P(211,1442,91),P(108,1469,100),P(-203,905,151),P(-244,1120,121));
                        Fold(22,20,P(-239,1104,118),P(207,1340,103),P(304,523,132),P(-212,540,145));
                        Fold(27,13,P(-241,1100,143),P(-5,846,168),P(304,523,151),P(248,780,154));
                        Rod(29,P(-240,1100,159),P(-5,846,183),4,4,7);
                        Rod(15,P(-5,846,183),P(304,523,164),3,3,7);
                        Rod(27,P(-212,540,145),P(304,523,145),7,7,7);
                        Rod(16,P(23,847,187),P(23,847,197),25,25,14);
                        Rod(7,P(23,847,197),P(23,847,201),19,19,12);
                        break;
                    case 11: // Small person, indecently magnificent coat. The honours make the silhouette.
                        Loft(24,20,new(95,459,273,-14),new(139,471,278,-13),new(608,386,269,-7),new(799,350,247,7),
                            new(1025,330,225,6),new(1151,318,169,3),new(1244,105,101,28));
                        for(int s=-1;s<=1;s+=2){
                            Oval(6,s*293,1138,-1,138,116,164,-s*24,14);
                            Oval(24,s*336,1080,-4,113,112,150,-s*14,12);
                            Fold(3,107,P(s*221,1204,119),P(s*373,1162,111),P(s*310,1085,161),P(s*207,1122,174));
                            for(int i=0;i<3;i++)Rod(3,P(s*(243+i*25),1139,171),P(s*(254+i*24),1084,174),5,5,7);
                        }
                        Fold(2,24,P(-65,1219,120),P(66,1218,122),P(24,983,232),P(-28,983,232));
                        Fold(7,12,P(-217,1131,195),P(-158,1171,203),P(-18,1008,245),P(-80,968,247));
                        Fold(7,12,P(-80,968,247),P(-18,1008,245),P(105,866,252),P(43,824,252));
                        Fold(7,12,P(43,824,252),P(105,866,252),P(228,697,239),P(154,661,246));
                        Loft(3,20,new(106,462,275,-14),new(127,468,278,-13));
                        Loft(16,20,new(95,459,273,-14),new(105,463,274,-14));
                        for(int i=0;i<5;i++){
                            float x=92+(i%3)*49,y=1096-(i/3)*61;
                            Fold(21,13,P(x-13,y+15,232),P(x+13,y+16,232),P(x+11,y-18,241),P(x-11,y-19,241));
                            Oval(3,x,y-31,246,17,17,11,0,9);
                        }
                        Fold(3,15,P(-81,939,252),P(-54,969,252),P(-26,941,252),P(-53,911,252));
                        break;
                }
            }
            void ShapeTails(CastAct act)
            {
                act.tails=Joint(c.coat,"Trailing cloth",0,1100,0);
                for(int s=-1;s<=1;s+=2){
                    Fold(19,48,P(s*28,29,-67),P(s*159,-18,-49),P(s*240,-397,-232),P(s*106,-312,-164));
                    Rod(18,P(s*240,-397,-232),P(s*106,-312,-164),5,5,7);
                }
                Stitch(act.tails);
            }
            void OtherLimbs(int s,CastAct act)
            {
                if(design.Style>=12){EndingLimbs(s);return;}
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
                float au=p.Style switch {6=>108,9=>136,11=>104,7=>47,8=>66,5=>53,_=>64};
                float wrist=p.Style switch {6=>76,9=>103,11=>62,7=>36,5=>39,_=>47};
                Loft(p.Coat,n,new(-p.ArmLength-22,wrist*.94f,wrist),
                    new(-p.ArmLength*.55f,au*.78f,au*.89f),new(24,au,au*1.02f));
                // Round cloth around the true joint, continuous in every arm rotation.
                Oval(p.Coat,0,0,0,au*1.10f,au*1.02f,au*1.09f,0,12);
                Oval(p.Coat,0,-p.ArmLength,0,wrist,wrist,wrist,0,8);
                Stitch(arm);
                bool sleeves=p.Style==6||p.Style==9;
                Loft(p.Coat,n,new(-p.Forearm*(sleeves?.40f:p.Style==11?1.22f:1.02f),wrist,wrist),
                    new(-p.Forearm*.22f,au*.72f,au*.78f),new(23,wrist,wrist));
                Loft(p.Trim,n,new(-p.Forearm*(sleeves?.52f:.93f),wrist+5,wrist+4),
                    new(-p.Forearm*(sleeves?.34f:.81f),wrist+7,wrist+5));
                int skin=p.Style==10?22:p.Skin;
                if(sleeves)Loft(skin,n,new(-p.Forearm,wrist*.72f,wrist*.8f),new(-p.Forearm*.70f,wrist*.95f,wrist*.96f),
                    new(-p.Forearm*.48f,wrist*.91f,wrist*.93f));
                var original=elbow;
                if(p.Style==6||p.Style==11){Stitch(elbow);original=Joint(elbow,side+"Ending original hand");}
                float handWidth=p.Style switch {6=>48,9=>79,11=>29,7=>31,_=>39};
                if(p.Style==9){
                    // The free palm is open and enormous; the other thumb and index
                    // close around the fork while the remaining fingers spread.
                    Oval(skin,0,-p.Forearm-33,9,handWidth,66,43,0,10);
                    for(int j=0;j<4;j++){
                        float x=(j-1.5f)*31;
                        bool grip=s<0&&j<2;
                        Rod(skin,P(x,-p.Forearm-63,20),
                            P(x*(grip?.65f:1.42f),-p.Forearm-(grip?91:136-Mathf.Abs(j-1)*13),grip?47:16),
                            17,12,8);
                    }
                    Rod(skin,P(-s*54,-p.Forearm-29,12),P(-s*(s<0?33:96),-p.Forearm-70,36),23,16,8);
                }else{
                    Oval(skin,0,-p.Forearm-28,9,handWidth,46,handWidth*.9f,0,9);
                    for(int j=0;j<3;j++){
                        if(p.Style==10&&s<0&&j==0)continue;
                        Rod(skin,P(-s*4,-p.Forearm-34,handWidth*.8f-j*handWidth*.65f),
                            P(-s*(10+j*2),-p.Forearm-73+j*6,handWidth*.8f-j*handWidth*.65f),12,8,6);
                    }
                    Oval(skin,-s*handWidth*.71f,-p.Forearm-25,29,14,32,18,s*15,7);
                }
                PropsInHand(s,p.Forearm);
                Stitch(original);
                if(p.Style==10&&s<0){
                    // Only the free index finger is articulated. A tiny event in a
                    // character who refuses the broad gestures everyone else uses.
                    act.finger=Joint(elbow,"Deliberate finger",12,-p.Forearm-50,27);
                    Rod(skin,P(0,0,0),P(0,-43,0),10,8,8);
                    Rod(skin,P(0,-43,0),P(0,-69,7),8,5,7);
                    Stitch(act.finger);
                }
            }
            void PropsInHand(int s,float end)
            {
                float y=-end-31;
                switch(design.Style){
                    case 5 when s<0: // An overlong typesetter's ruler, raised between clerk and visitor.
                        Fold(3,21,P(-23,y,-80),P(21,y,-80),P(21,y,349),P(-23,y,349));
                        Fold(21,6,P(-15,y+14,-68),P(16,y+14,-68),P(16,y+14,337),P(-15,y+14,337));
                        for(int i=0;i<16;i++)Rod(29,P(-13,y+19,-58+i*24),P(i%4==0?10:0,y+19,-58+i*24),2,2,5);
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
                        Loop(3,-65,y-181,59,166,11,28);
                        for(int i=0;i<6;i++){
                            float a=(i-2.5f)*.37f,x=-65+154*Mathf.Sin(a),z=59+i*4,j=y-181-151*Mathf.Cos(a);
                            Rod(3,P(x,j,z),P(x-14+i*3,j-126-i*8,z+8),7,7,7);
                            Fold(3,11,P(x-15,j-106-i*8,z+16),P(x+18,j-106-i*8,z+16),P(x+17,j-124-i*8,z+16),
                                P(x+5,j-124-i*8,z+16),P(x+5,j-139-i*8,z+16),P(x-15,j-139-i*8,z+16));
                        }
                        break;
                    case 9 when s<0: // his fork is a musical prop, not a weapon
                        int forkStart=v.Count;
                        Rod(15,P(40,y-20,43),P(-112,y+25,50),11,11,8);
                        Rod(15,P(-112,y+25,50),P(-168,y-16,73),12,12,8);
                        Rod(15,P(-112,y+25,50),P(-168,y+106,73),12,12,8);
                        Rod(15,P(-168,y-16,73),P(-335,y+10,87),12,11,8);
                        Rod(15,P(-168,y+106,73),P(-335,y+132,87),12,11,8);
                        // Turn the fork over in the palm so the note reaches his ear.
                        for(int i=forkStart;i<v.Count;i++)v[i]=new Vector3(-v[i].x,2*y*.001f-v[i].y,v[i].z);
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
