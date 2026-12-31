using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Veyr;
using Object=UnityEngine.Object;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        [MenuItem("Veyr/People/Rebuild crowd only")]
        public static void RebuildCrowd()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Leave play mode first.");
            for(int family=0;family<3;family++)MakeCrowdFamily(family);
        }
        static GameObject MakeCrowdFamily(int family)
        {
            var ink=AssetDatabase.LoadAssetAtPath<Material>(Root+"CounterInk.mat");
            if(!ink)throw new InvalidOperationException("Rebuild the existing shared ink plate first.");
            var cuts=new CastCrowdRig[4];
            for(int cut=0;cut<cuts.Length;cut++)
                cuts[cut]=new CutPaper(CastCrowdPlan.Of(family*4+cut),ink).SaveCrowdRig();
            string name=CastCrowdPlan.FamilyName(family);
            var root=new GameObject(name);
            try{
                var c=root.AddComponent<Citizen>();
                var act=root.AddComponent<CastCrowdAct>();
                act.family=family;act.cuts=cuts;
                var active=(GameObject)PrefabUtility.InstantiatePrefab(cuts[0].gameObject,root.transform);
                act.rig=active.GetComponent<CastCrowdRig>();act.rig.Bind(c);
                c.posture=family==0?1:family==1?0:5; // exact legacy route speeds
                act.Plant(0,0,c);act.Rest(c);
                var path=Root+name+".prefab";
                var old=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                string Id(Object o)=>GlobalObjectId.GetGlobalObjectIdSlow(o).ToString();
                var expected=old?new[]{Id(old),Id(old.transform),Id(old.GetComponent<Citizen>())}:null;
                var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);
                if(!prefab||expected!=null&&!expected.SequenceEqual(new[]{Id(prefab),Id(prefab.transform),Id(prefab.GetComponent<Citizen>())}))
                    throw new InvalidOperationException("Crowd scene references changed for "+name);
                Debug.Log("DOO D64 "+name+" family root and Citizen links intact.");
                return prefab;
            }finally{Object.DestroyImmediate(root);}
        }
        sealed partial class CutPaper
        {
            CastCrowdPlan.Cut cut;
            CastCrowdRig rig;
            public CutPaper(CastCrowdPlan.Cut card,Material mat)
            {
                vale=false;ink=mat;cut=card;c=null;
                name="D64"+CastCrowdPlan.FamilyName(card.Family)+"Cut"+(card.Id%4);
                rig=new GameObject(name).AddComponent<CastCrowdRig>();rig.id=card.Id;
            }
            public CastCrowdRig SaveCrowdRig()
            {
                try{
                    rig.coat=Joint(rig.transform,"Coat");
                    rig.head=Joint(rig.coat,"Head",0,cut.HeadY,0);
                    CrowdHead();CrowdBody();CrowdLimbs(-1);CrowdLimbs(1);
                    rig.hem=FitHem(rig.coat,rig.transform,9+cut.Id,cut.Hip*.001f);
                    int count=total;
                    if(count>3800)throw new InvalidOperationException($"{name} {count} triangles exceeds 3800 target (4000 hard cap)");
                    var saved=PrefabUtility.SaveAsPrefabAsset(rig.gameObject,Root+name+".prefab");
                    Debug.Log($"DOO D64 {name} {count} triangles; one atlas.");
                    return saved.GetComponent<CastCrowdRig>();
                }finally{Object.DestroyImmediate(rig.gameObject);}
            }
            void CrowdHead()
            {
                var p=cut;float w=p.HeadW;
                // Rounded rectangle and tapered jaw, not the named cast's face meshes.
                Loft(p.Skin,12,new(-127,w*.46f,46,12),new(-109,w*.82f,83,5),new(-48,w,99,1),
                    new(27,w,106,-5),new(95,w*.85f,92,-12),new(126,w*.49f,60,-15));
                Oval(p.Skin,0,-26,104,15,25,22,-1,7);
                for(int s=-1;s<=1;s+=2){
                    Oval(p.Skin,s*w,-17,-2,17,29,19,s*9,6);
                    Fold(p.HairInk,4,P(s*24,45,103),P(s*(w*.75f),39,81),P(s*(w*.73f),33,87),P(s*23,37,106));
                    if(p.Age>=60){
                        Rod(13,P(s*46,-60,103),P(s*70,-64,93),2,2,5);
                        Rod(13,P(s*38,72,95),P(s*61,67,88),2,2,5);
                    }
                }
                Rod(0,P(-26,-84,95),P(24,-87,95),3,3,6);
                switch(p.HairStyle){
                    case CastCrowdPlan.Hair.Scarf:
                        Loft(p.Trim,10,new(-52,w+6,64,-68),new(19,w+14,68,-66),new(90,w,70,-56),new(133,w*.63f,50,-39));
                        Fold(p.Trim,28,P(-w,39,14),P(-w-36,-65,26),P(-w*.76f,-174,40),P(-w*.45f,-113,67));
                        Fold(p.Trim,19,P(w*.89f,62,54),P(w+24,-53,24),P(w*.44f,-141,54),P(w*.38f,-47,93));break;
                    case CastCrowdPlan.Hair.Bun:
                        Oval(p.HairInk,0,77,-52,w*.98f,67,86,0,9);
                        Oval(p.HairInk,13,133,-92,55,47,56,-11,9);
                        Fold(p.HairInk,19,P(-w,78,70),P(-w*.55f,31,93),P(-w*.19f,78,98));break;
                    case CastCrowdPlan.Hair.Bare:
                        for(int s=-1;s<=1;s+=2)Fold(p.HairInk,23,P(s*w,45,-44),P(s*w*.78f,-41,-29),P(s*w*.67f,62,63));
                        break;
                    case CastCrowdPlan.Hair.Long:
                        Oval(p.HairInk,0,72,-57,w,72,96,0,9);
                        for(int s=-1;s<=1;s+=2)
                            Fold(p.HairInk,44,P(s*(w*.76f),70,64),P(s*(w+26),-161,42),P(s*(w*.52f),-208,43),P(s*(w*.46f),-36,88));
                        if(p.Id==11){Rod(p.HairInk,P(w*.77f,-75,52),P(w+42,-274,85),27,20,8);Rod(p.Trim,P(w+41,-251,85),P(w+42,-273,85),22,16,6);}
                        break;
                    case CastCrowdPlan.Hair.Bob:
                        Loft(p.HairInk,10,new(-86,w+9,98,-45),new(-14,w+11,115,-38),new(87,w*.98f,102,-22),new(130,w*.61f,70,-19));
                        Fold(p.HairInk,27,P(-w,69,64),P(-w*.65f,-76,68),P(-w*.58f,45,100));
                        break;
                    case CastCrowdPlan.Hair.Cap:
                        Oval(p.HairInk,0,69,-55,w,69,79,0,8);
                        Loft(p.Trim,10,new(84,w+10,108,-5),new(113,w+10,111,-12),new(141,w*.6f,65,-18));
                        Fold(29,16,P(-w,85,52),P(w,85,52),P(w+11,74,145),P(-w,74,139));
                        break;
                    default:
                        Loft(p.HairInk,10,new(61,w,103,-22),new(107,w*.88f,96,-18),new(140,w*.44f,51,-14));break;
                }
                Stitch(rig.head);
                // Unit blink surface at its own pivot. No mutable mesh or animator
                // allocation; the whole two-eye plate compresses around its line.
                rig.eyes=Joint(rig.head,"Blink",0,15,114);
                for(int s=-1;s<=1;s+=2){
                    float x=s*w*.41f,depth=-(w/110)*8;
                    Fold(0,3,P(x-20,-6,depth),P(x+20,-9,depth),P(x+22,8,depth),P(x-21,10,depth));
                    Fold(2,2,P(x-16,-4,depth+2),P(x+16,-6,depth+2),P(x+15,5,depth+2),P(x-16,7,depth+2));
                    Fold(0,2,P(x-3,-5,depth+5),P(x+4,-5,depth+5),P(x+4,6,depth+5),P(x-3,6,depth+5));
                }
                Stitch(rig.eyes);
            }
            void CrowdBody()
            {
                var p=cut;
                float y=p.HeadY-185,hem=p.Hem,hip=p.Hip,sw=p.Shoulder,waist=p.Waist;
                float depth=p.Id==2||p.Id==5||p.Id==9?170:128;
                Loft(p.Skin,8,new(y-5,62,54),new(y+76,55,54));
                bool skirt=p.Clothes==CastCrowdPlan.Garment.Skirt||p.Clothes==CastCrowdPlan.Garment.Dress;
                bool dress=p.Clothes==CastCrowdPlan.Garment.Dress;
                if(skirt){
                    Loft(p.Cloth,12,new(hem,p.HipW+32,depth+45,23),new(hem+23,p.HipW+34,depth+46,23),
                        new(hip-12,p.HipW,depth+19,12),new(hip+104,waist,depth,8));
                    Loft(p.Cloth,12,new(hip+72,waist,depth),new(y-154,waist*.99f,depth),
                        new(y-14,sw,depth-14),new(y+44,67,61));
                    Loft(p.Trim,12,new(hem+2,p.HipW+33,depth+46,23),new(hem+15,p.HipW+34,depth+46,23));
                    // The belt goes round the outside of the flare, or the coat shows through it.
                    if(!dress)Loft(p.Trim,12,new(hip+73,Mathf.Lerp(waist,p.HipW,.27f)+9,depth+16,6),new(hip+113,waist+8,depth+12,4));
                }else{
                    Loft(p.Cloth,12,new(hem,p.HipW,depth+35,20),new(hem+38,p.HipW+8,depth+33,19),
                        new(hip+124,waist,depth,4),new(y-89,sw*.94f,depth-5),new(y-10,sw,depth-15),new(y+45,69,63));
                    Loft(p.Trim,10,new(hem+2,p.HipW+1,depth+36,20),new(hem+14,p.HipW+3,depth+36,20));
                }
                Fold(p.Trim,13,P(-67,y+45,65),P(-sw*.64f,y-44,depth),P(-13,y-244,depth+10));
                Fold(p.Trim,13,P(67,y+45,65),P(sw*.64f,y-44,depth),P(13,y-244,depth+10));
                for(int i=0;i<3;i++)Rod(p.Trim,P(-3,hip+177+i*74,depth+13),P(3,hip+177+i*74,depth+13),4,4,5);
                // Ordinary strap and one small bag. Palette and size are baked
                // into this silhouette; no renderer creates material instances.
                if(p.Id%4!=2){
                    float side=p.Id%2==0?-1:1;
                    Fold(29,18,P(-side*sw*.7f,y-19,depth),P(-side*sw*.53f,y-12,depth),
                        P(side*p.HipW*.92f,hip+37,depth+24),P(side*p.HipW*.76f,hip+29,depth+24));
                    float edge=p.HipW+(p.Id%4==1?67:32);float low=p.Id%4==3?hip-174:hip-110;
                    Fold(p.Trim,p.Id%4==1?82:52,P(side*(p.HipW*.55f),hip+43,depth+29),P(side*edge,hip+43,depth+29),
                        P(side*edge,low,depth+33),P(side*(p.HipW*.55f),low,depth+33));
                    Rod(29,P(side*(p.HipW*.55f),hip+10,depth+34),P(side*edge,hip+10,depth+34),3,3,6);
                }
                if(p.Family==0){
                    // Approved low canopy: the regulations require an umbrella
                    // barely above their head. Handle ends in the raised cuff.
                    float bx=p.Shoulder*.76f,by=p.HeadY+(p.HairStyle==CastCrowdPlan.Hair.Bun?201:174);
                    float span=p.Id switch{0=>382,1=>270,2=>355,_=>420};
                    float thick=p.Id switch{0=>69,1=>101,2=>38,_=>51};int panels=p.Id==2?6:12;
                    Loft(p.Trim,panels,new(by,span,span*.71f,12,bx*.45f),new(by+14,span,span*.71f,12,bx*.45f),
                        new(by+thick,span*.38f,span*.27f,12,bx*.45f),new(by+thick+17,17,17,12,bx*.45f));
                    Rod(29,P(p.Shoulder,y-p.Arm,p.Forearm+12),P(bx,by+thick-9,22),12,10,8);
                    Rod(29,P(p.Shoulder,y-p.Arm-44,p.Forearm+12),P(p.Shoulder,y-p.Arm+22,p.Forearm+12),12,10,6);
                }
                Stitch(rig.coat);
            }
            void CrowdLimbs(int s)
            {
                var p=cut;string n=s<0?"Left":"Right";float y=p.HeadY-185;
                var leg=Joint(rig.transform,n+" thigh",s*(p.HipW*.43f),p.Hip);
                var knee=Joint(leg,n+" knee",0,-p.Bone);var boot=Joint(knee,n+" boot",0,-p.Bone);
                var arm=Joint(rig.coat,n+" sleeve",s*p.Shoulder,y);
                var elbow=Joint(arm,n+" cuff",0,-p.Arm);
                if(s<0){rig.left=leg;rig.shinL=knee;rig.footL=boot;rig.armL=arm;rig.handL=elbow;}
                else{rig.right=leg;rig.shinR=knee;rig.footR=boot;rig.armR=arm;rig.handR=elbow;}
                float wide=p.HipW*.32f;float ankle=wide*.57f;
                int pants=p.Pants;
                Loft(pants,8,new(-p.Bone-12,wide*.68f,wide*.72f),new(-p.Bone*.54f,wide*.79f,wide*.79f),new(25,wide,wide));
                Stitch(leg);
                Loft(pants,8,new(-p.Bone,ankle,ankle),new(-p.Bone*.5f,wide*.73f,wide*.73f),new(19,wide*.7f,wide*.71f));
                Stitch(knee);
                // One truly shared shoe mesh across all 24 ankles, at the same sole plane.
                var shoe=Joint(boot,n+" shoe");
                shoe.localScale=new Vector3(ankle/41,1,Mathf.Lerp(.82f,1.12f,p.HeadY/1800f));
                SharedShoe(shoe);
                float upper=Mathf.Lerp(49,76,p.Shoulder/281f),cuff=upper*.79f;
                int sleeveInk=p.Clothes==CastCrowdPlan.Garment.Vest?p.Trim:p.Cloth;
                Loft(sleeveInk,8,new(-p.Arm-12,cuff,cuff),new(-p.Arm*.52f,upper*.85f,upper*.91f),new(21,upper,upper));
                Oval(sleeveInk,0,0,0,upper,upper*.88f,upper,0,8);Stitch(arm);
                bool rolled=p.Clothes==CastCrowdPlan.Garment.Rolled||p.Clothes==CastCrowdPlan.Garment.Vest||p.Id==11;
                Loft(sleeveInk,8,new(-p.Forearm*(rolled?.47f:1),cuff,cuff),new(-p.Forearm*.16f,upper*.82f,upper*.83f),new(14,cuff,cuff));
                Loft(p.Trim,8,new(-p.Forearm*(rolled?.50f:.96f),cuff+3,cuff+3),new(-p.Forearm*(rolled?.39f:.82f),cuff+4,cuff+4));
                if(rolled)Loft(p.Skin,8,new(-p.Forearm,cuff*.73f,cuff*.78f),new(-p.Forearm*.45f,cuff*.92f,cuff*.96f));
                Oval(p.Skin,0,-p.Forearm-18,9,32,40,29,0,8);
                float grip=-p.Forearm-19;
                int paperStart=v.Count;
                if(p.Family==1&&s>0){
                    Fold(2,5,P(-41,grip+42,38),P(47,grip+42,38),P(47,grip-40,38),P(-41,grip-40,38));
                    for(int i=0;i<3;i++)Rod(29,P(-28,grip+23-i*19,40),P(27,grip+23-i*19,40),2,2,5);
                }
                if(p.Family==2&&s<0){
                    Fold(22,5,P(-89,grip+58,31),P(0,grip+44,49),P(0,grip-54,49),P(-89,grip-42,31));
                    Fold(2,5,P(0,grip+44,49),P(92,grip+58,31),P(92,grip-42,31),P(0,grip-54,49));
                    for(int i=0;i<3;i++)Rod(29,P(13,grip+26-i*22,49),P(72,grip+32-i*22,37),2,2,5);
                }
                var paperPivot=P(0,grip,40)*.001f;
                Quaternion paperTurn=Quaternion.Euler(90,0,0);
                for(int i=paperStart;i<v.Count;i++)v[i]=paperPivot+paperTurn*(v[i]-paperPivot);
                Stitch(elbow);
            }
            void SharedShoe(Transform shoe)
            {
                const string asset="D64SharedShoe.asset";
                var m=AssetDatabase.LoadAssetAtPath<Mesh>(Root+asset);
                if(!m){
                    Loft(0,8,new(-76,55,107,43),new(-51,54,109,44),new(-14,49,102,43),new(18,38,43,10));
                    m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);m.RecalculateNormals();
                    m=Keep(m,asset);v.Clear();uv.Clear();tri.Clear();AssetDatabase.SaveAssetIfDirty(m);
                }
                total+=m.triangles.Length/3;
                shoe.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
                shoe.gameObject.AddComponent<MeshRenderer>().sharedMaterial=ink;
            }
        }
    }
}
