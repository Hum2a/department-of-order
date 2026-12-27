using UnityEngine;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        sealed partial class CutPaper
        {
            void Head()
            {
                var rows=vale?Portrait.Vale:Portrait.Malk;
                var shape=new Ring[rows.Length];
                for(int i=0;i<shape.Length;i++){
                    var r=rows[i];shape[i]=new Ring(r.x,r.y,r.z,r.w);
                }
                Loft(vale?8:12,32,shape);
                for(int s=-1;s<=1;s+=2){
                    Oval(vale?8:12,s*(vale?143:136),-22,0,vale?24:38,vale?40:53,26,-s*14);
                    Oval(vale?9:13,s*(vale?150:148),-23,16,vale?13:21,26,12,-s*12);
                }
                if(vale)Chignon();else Spectacles();
            }
            void Chignon()
            {
                // A side-part rising to one point, pulled back through a brass ferrule.
                Oval(0,0,55,-84,152,143,107,-6,16);
                Oval(0,33,153,-165,106,89,97,-26,16);
                Oval(1,57,174,-171,80,65,71,-36);
                Rod(3,P(-39,137,-117),P(87,113,-141),32,27);
                Loft(0,20,new(100,145,121,-6),new(127,182,156,-9,-4),
                    new(174,196,146,-17,12),new(204,162,113,-16,30),
                    new(225,103,75,-9,49),new(237,21,14,-2,115));
                // Ink swoop over one temple. The two paper-thin glints follow its bend.
                Oval(0,-33,162,95,169,49,66,15,20);
                Oval(1,-38,180,130,135,24,30,15,16);
                Oval(30,-42,186,155,63,5,7,15);
                Oval(0,125,137,68,54,92,46,18,14);
                Oval(1,139,140,75,24,81,34,24);
                Fold(0,21,P(-170,119,88),P(-135,57,67),P(-110,115,133));
                Fold(0,18,P(149,111,83),P(130,45,78),P(98,130,138));
                // The signature pen is the pin that holds the whole arrangement up.
                Rod(0,P(-211,213,26),P(157,118,-84),8,6);
                Rod(3,P(-217,215,27),P(-191,208,19),10,10);
                Rod(3,P(-179,205,17),P(-172,203,14),10,10);
                Fold(3,7,P(-244,220,28),P(-225,230,26),P(-208,214,31),P(-220,204,29));
                // Strong bridge, turned-up wedge, one reflected edge and two nostrils.
                Loft(9,10,new(-56,13,13,134),new(-45,26,30,143),
                    new(-34,16,30,152),new(8,10,12,131),new(22,7,6,128));
                Fold(8,7,P(-3,-37,185),P(14,-43,175),P(10,7,143),P(-1,6,145));
                for(int s=-1;s<=1;s+=2){
                    Oval(11,s*15,-50,157,6,3,4,10*s);
                    Oval(3,155*s,-56,20,13,13,13);
                    Fold(3,14,P(155*s,-64,26),P(140*s,-86,26),P(155*s,-112,26),P(170*s,-86,26));
                    Fold(0,2,P(155*s,-75,28),P(148*s,-86,28),P(155*s,-99,28),P(162*s,-86,28));
                }
            }
            void Spectacles()
            {
                // Receding, carefully parted, twice carboned and then caught in the tube.
                Oval(15,-3,54,-86,141,115,99,-5,16);
                Oval(15,0,124,-26,123,52,122,6,18);
                Oval(27,24,150,25,96,25,60,11);
                Oval(15,17,161,50,12,45,22,-29);
                Oval(27,-23,159,77,16,50,26,41);
                Oval(15,-58,146,76,15,50,31,69);
                for(int s=-1;s<=1;s+=2){
                    Oval(15,s*125,53,-25,29,70,74,s*18);
                    Fold(27,34,P(s*115,77,65),P(s*171,83,28),P(s*144,48,56));
                    Fold(15,37,P(s*120,52,63),P(s*177,47,24),P(s*132,15,39));
                    // Rolled ink outside a thin bright rim. Eyes occupy the lens plane.
                    Rod(12,P(s*68,-1,54),P(s*75,-1,150),55,69,28);
                    int first=v.Count;
                    Loft(18,36,new(-9,74,74),new(-8,66,66),new(8,66,66),new(9,74,74));
                    // Open both ends. Form the outer rim with a second shell.
                    tri.RemoveRange(tri.Count-6*34,6*34);
                    for(int j=0;j<36;j++){
                        int a=first+j,b=first+(j+1)%36;
                        T(a,b,a+108);T(a+108,b,b+108);
                    }
                    // Reverse the inside wall so the hollow shows from both sides.
                    int end=tri.Count-216;
                    for(int i=end-648;i<end;i+=3)(tri[i],tri[i+1])=(tri[i+1],tri[i]);
                    for(int i=first;i<v.Count;i++)v[i]=P(s*75,-1,165)*.001f+Quaternion.Euler(90,0,0)*v[i];
                    Vector3 Arc(float a)=>P(s*75+69*Mathf.Cos(a),-1+69*Mathf.Sin(a),175);
                    for(int j=0;j<18;j++)Rod(3,Arc(.17f*j),Arc(.17f*(j+1)),2.4f,2.4f,5);
                    Rod(18,P(s*147,6,166),P(s*144,6,-11),7,6);
                    Rod(3,P(s*150,7,154),P(s*150,7,133),8,7);
                    Oval(2,s*75+44,49,179,9,3,3,-41);
                }
                Rod(3,P(-13,15,171),P(13,15,171),6,6);
                Loft(12,12,new(-79,13,16,165),new(-65,31,43,172),new(-43,23,37,161),new(20,8,11,128));
                Oval(13,0,-59,192,33,27,33,0,14);
                Oval(28,8,-49,221,10,4,4,-18);
                for(int s=-1;s<=1;s+=2)Oval(14,s*18,-76,204,7,4,6,12*s);
            }
        }
    }
}
