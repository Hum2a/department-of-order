using UnityEngine;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        sealed partial class CutPaper
        {
            void Jacket()
            {
                // A red nib and an ink skirt. A belt with the Ministry's concentric stamp.
                Loft(0,16,new(494,197,141,-6),new(525,206,149,-6),new(843,225,145,-14),new(906,172,127,-12));
                Loft(24,16,new(823,254,174,-17),new(849,241,170,-15),new(880,220,162,-12));
                Loft(6,16,new(880,220,162,-12),new(1004,125,132),new(1069,107,123),new(1204,156,143,9),
                    new(1352,256,158,9),new(1446,299,116,-14),new(1465,231,118),new(1494,86,81));
                Loft(9,12,new(1440,66,69),new(1517,48,57),new(1603,55,56,4));
                Loft(2,12,new(1410,86,85),new(1501,84,79),new(1530,76,76));
                Fold(2,24,P(-56,1481,141),P(-31,1297,183),P(31,1297,183),P(56,1481,141));
                for(int s=-1;s<=1;s+=2){
                    // Wing, shadow and brass piping on the knife-edge shoulder.
                    Fold(25,184,P(128*s,1444,92),P(263*s,1312,92),P(376*s,1467,73));
                    Fold(7,186,P(70*s,1467,129),P(265*s,1366,122),P(383*s,1492,89));
                    Rod(3,P(265*s,1370,126),P(379*s,1491,94),4,4);
                    Fold(0,24,P(73*s,1517,119),P(166*s,1435,154),P(0,1144,157),P(30*s,1390,188));
                    Fold(1,11,P(80*s,1517,127),P(165*s,1432,162),P(117*s,1383,187),P(46*s,1412,193));
                    Rod(3,P(7*s,1164,163),P(110*s,1380,190),3,4);
                }
                // The back yoke is the other half of the nib. Its seam leads to a
                // second, much smaller fastener, so the back can pass inspection too.
                for(int s=-1;s<=1;s+=2){
                    Fold(25,26,P(0,1466,-114),P(188*s,1442,-101),P(0,1262,-144));
                    Fold(7,27,P(0,1466,-120),P(183*s,1446,-104),P(0,1337,-147));
                    Rod(3,P(0,1329,-175),P(177*s,1443,-132),4,3);
                    Rod(25,P(0,1264,-151),P(44*s,1069,-120),4,3);
                    Fold(25,13,P(0,885,-179),P(66*s,831,-182),P(9*s,1011,-133));
                }
                Loft(0,16,new(1004,135,142),new(1073,116,135));
                Fold(3,21,P(-24,1039,-139),P(0,1015,-141),P(24,1039,-139),P(0,1063,-139));
                for(int j=0;j<3;j++){
                    float w=43-12*j,d=153+j*4;
                    Fold(j==1?0:3,24,P(-w,1039,d),P(0,1039-w,d),P(w,1039,d),P(0,1039+w,d));
                }
                Rod(0,P(-4,1246,193),P(-4,1475,154),9,11);
                Rod(3,P(-4,1430,176),P(-4,1462,174),14,14);
                Fold(3,12,P(-20,1254,195),P(-4,1208,197),P(12,1254,195),P(-4,1279,193));
                // Three citations for keeping the other citations aligned.
                for(int i=0;i<3;i++){
                    float x=117+28*i,y=1325+7*i,z=161-11*i;
                    Fold(21,36,P(x-11,y,z),P(x-10,y-30,z),P(x+11,y-25,z-6),P(x+11,y+5,z-6));
                    Oval(3,x,y-39,z-6,14,16,15,0,8);
                }
            }
            void Cardigan()
            {
                // Slumped on one side with a bow of carbon ribbon and uneven pockets.
                Loft(18,14,new(657,180,129,-42),new(755,195,145,-45),new(949,149,119,-62),
                    new(1106,139,142,-82),new(1235,182,161,-86),new(1326,207,174,-56),
                    new(1402,189,167,5),new(1455,149,132,69),new(1474,94,100,129));
                Loft(14,12,new(1331,68,65,51),new(1426,74,73,141),new(1501,72,75,239));
                Fold(22,26,P(-77,1352,137),P(10,1067,99),P(77,1357,137));
                for(int s=-1;s<=1;s+=2){
                    Fold(19,35,P(154*s,1292,109),P(6,991,96),P(67*s,1382,154));
                    Fold(23,17,P(6*s,1322,180),P(73*s,1280,161),P(111*s,1398,140));
                    Fold(24,15,P(3,1305,193),P(70*s,1345,174),P(64*s,1273,180));
                    // The slips are dated by stripe count instead of text.
                    int y=872+s*64;
                    for(int i=0;i<3;i++){
                        float z=67+i*11,j=s*(88+i*27);
                        Slip(j,y,z,s*(8+36*i),201-i*22-(s>0?40:0),i);
                    }
                    Fold(19,109,P(48*s,y,107),P(71*s,y-99,110),P(167*s,y-84,99),P(176*s,y+7,98));
                    Rod(20,P(48*s,y,110),P(176*s,y+7,103),7,7);
                }
                // One copy still pinned to yesterday's coat. The loop and the hem
                // sag towards the hip weighed down by the longer file.
                for(int s=-1;s<=1;s+=2){
                    Rod(19,P(0,731,-192),P(78*s,737+6*s,-174),6,6);
                    Rod(19,P(78*s,737+6*s,-174),P(136*s,742+9*s,-153),6,6);
                    Rod(19,P(0,1132,-237),P(73*s,1148,-211),6,6);
                    Rod(19,P(73*s,1148,-211),P(145*s,1164,-154),6,6);
                }
                Rod(19,P(0,1132,-237),P(0,1235,-249),4,4);
                Rod(19,P(0,1235,-249),P(0,1310,-237),4,4);
                Fold(20,19,P(-48,1355,-196),P(-62,1277,-231),P(28,1262,-238),P(39,1346,-198));
                Fold(22,19,P(-37,1351,-219),P(-26,1248,-248),P(45,1258,-246),P(34,1357,-218));
                for(int i=0;i<3;i++)Rod(19,P(-22,1317-11*i,-250-3*i),P(20-i*10,1320-11*i,-249-3*i),2,2,5);
                Oval(4,-3,1349,-232,10,12,15,0,6);
                Oval(6,0,1306,186,18,23,15);
                for(int i=0;i<4;i++)Oval(4,6,839+i*77,104,11,11,7);
                // Three copies where one visitor badge would have done.
                for(int i=0;i<3;i++)Slip(-106+i*12,1112+i*16,99+i*9,-16,64,i);
                Rod(3,P(-112,1199,123),P(-56,1207,121),6,5);
                // Draw the slips, collar and seams along the bowed spine. The hips
                // sit behind the ankles, then the shoulder hooks back over them.
                for(int i=0;i<v.Count;i++){
                    Vector3 p=v[i];
                    float hip=Mathf.Clamp01((1.1f-p.y)/.34f);
                    float neck=Mathf.Clamp01((p.y-1.18f)/.23f);
                    float front=Mathf.Clamp01((p.z+.13f)/.23f);
                    p.z-=.069f*hip+.023f*(1-front)*(1-hip);
                    p.z+=.084f*neck*neck*front;
                    v[i]=p;
                }
            }
            void Slip(float x,float y,float z,float tilt,float length,int i)
            {
                Vector3 Point(float u,float v,float d=0)=>P(x+u+tilt*v/120,y+v-u*tilt/120,z+d);
                Fold(i==0?20:i==1?22:21,5,Point(-40,-14),Point(40,-14),Point(40,length),Point(-40,length));
                for(int j=0;j<=i;j++)Rod(18,Point(-30,length-15-10*j,2),Point(12,length-15-10*j,2),2,2,5);
            }

            void Limbs(int s)
            {
                string k=s<0?"Left":"Right";
                var leg=Joint(c.transform,k+"Leg",s*(vale?88:75),vale?897:762,vale?0:-70);
                var knee=Joint(leg,k+"Shin",0,-413);
                var foot=Joint(knee,k+"Shoe",0,-413);
                var arm=Joint(c.coat,k+"Sleeve",s*(vale?266:185),vale?1391:1323,vale?0:16);
                var elbow=Joint(arm,k+"Cuff",0,vale?-293:-262);
                if(s<0){c.left=leg;c.shinL=knee;c.footL=foot;c.armL=arm;c.handL=elbow;}
                else{c.right=leg;c.shinR=knee;c.footR=foot;c.armR=arm;c.handR=elbow;}
                Loft(vale?0:29,10,new(-439,58,61),new(-269,70,71),new(32,77,83));
                Oval(vale?0:29,0,-409,0,59,60,61,0,10);Stitch(leg);
                Loft(vale?25:29,10,new(-416,40,46),new(-209,52,64,-10),new(-113,61,65),new(18,55,58));
                if(!vale)Loft(18,10,new(-357,58,60),new(-316,63,62));
                Stitch(knee);
                if(vale){
                    Loft(0,10,new(-69,52,120,68),new(-30,53,127,60),new(11,50,57),new(113,47,51));
                    Loft(3,10,new(84,49,55),new(94,49,55));
                }else{
                    Loft(0,12,new(-76,78,149,64),new(-44,78,152,65));
                    Loft(16,12,new(-48,76,150,66),new(-17,73,152,68),new(12,56,108,36),new(69,59,64));
                    for(int i=0;i<3;i++)Rod(4,P(-35,9+i*8,136-i*14),P(35,9+i*8,136-i*14),5,5);
                }
                Stitch(foot);
                if(vale)Loft(6,10,new(-316,44,56),new(-220,52,61),new(-31,68,92),new(51,79,89));
                else Loft(19,10,new(-281,53,57),new(-219,64,70),new(-188,56,62),
                    new(-54,73,90),new(21,66,75),new(97,24,42,0,-47*s));
                Oval(vale?6:19,0,vale?-290:-259,0,51,55,55);
                Stitch(arm);
                Loft(vale?6:19,10,new(-215,49,55),new(-87,vale?51:77,vale?54:75),new(19,49,56));
                Loft(vale?0:20,10,new(-223,60,61),new(-157,61,63));
                Loft(vale?3:2,10,new(-231,58,57),new(-211,58,59));
                Oval(3,s*53,-191,4,10,14,14);
                Stitch(elbow); // The unaltered wrist and props are a separate ending-swappable mesh.
                var original=Joint(elbow,k+"Ending original hand");
                int skin=vale?0:12;
                Oval(skin,0,-257,8,43,55,47);
                for(int j=0;j<4;j++){
                    float z=43-23*j;
                    float length=vale&&j==0&&s<0?100:52-j*5;
                    Rod(skin,P(0,-274,z),P(-s*(j==0?6:21),-274-length,z),16,10);
                    Oval(skin,-s*14,-285-length*.7f,z,13,19,12,0,6);
                }
                Oval(skin,-s*33,-259,41,17,43,22,s*16,7);
                if(!vale&&s>0)Slip(0,-339,50,21,134,1);
                Stitch(original);
            }
        }
    }
}
