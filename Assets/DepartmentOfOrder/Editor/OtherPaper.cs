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
        // Keep the approved pair and every generated scene untouched. Only the
        // selected prefabs and their original, named art assets are written.
        [MenuItem("Veyr/People/Rebuild Sable, Voss and Avra only")]
        public static void RebuildGroupOne()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Leave play mode first.");
            foreach(int style in new[]{11,6,8})MakeRestPerson(style);
        }
        [MenuItem("Veyr/People/Rebuild Esch, Ilk, Quen and Veil only")]
        public static void RebuildGroupTwo()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Leave play mode first.");
            foreach(int style in new[]{9,5,7,10})MakeRestPerson(style);
        }
        [MenuItem("Veyr/People/Rebuild all seven remaining cast only")]
        public static void RebuildRest(){RebuildGroupOne();RebuildGroupTwo();}
        // Every person and nothing else: no scene, street or set is touched.
        public static void RebuildPeople(){RebuildPair();RebuildRest();RebuildCrowd();RebuildEndingExtras();AssetDatabase.SaveAssets();Debug.Log("DOO PEOPLE rebuilt");}
        static GameObject MakeRestPerson(int style)
        {
            var mat=AssetDatabase.LoadAssetAtPath<Material>(Root+"CounterInk.mat");
            if(!mat)throw new InvalidOperationException("Rebuild the approved pair first to create the shared ink plate.");
            return new CutPaper(style,mat).SaveOther();
        }

        sealed partial class CutPaper
        {
            CastDesign.Profile design;
            public CutPaper(int style,Material mat)
            {
                vale=false;ink=mat;design=CastDesign.Of(style);name=design.Name;
                c=new GameObject(name).AddComponent<Citizen>();
                c.posture=design.Posture;c.brow=design.Brow;
            }
            public GameObject SaveOther()
            {
                try {
                    var p=design;
                    c.coat=Joint(c.transform,"Breath");
                    c.head=Joint(c.coat,"Gaze",0,p.HeadY,p.HeadZ);
                    c.head.localScale=Vector3.one*p.HeadScale;
                    c.maw=Joint(c.head,"Opening");
                    var performance=c.gameObject.AddComponent<CastAct>();
                    performance.style=p.Style;
                    ShapeHead();Stitch(c.head);
                    var face=new Mesh();
                    new CastFace().Draw(face,p.Style,Expression.Neutral);
                    performance.features=Fit(Joint(c.head,"Print"),face);
                    performance.features.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    ShapeCoat();
                    Stitch(c.coat);
                    if(p.Style==7)ShapeTails(performance);
                    OtherLimbs(-1,performance);OtherLimbs(1,performance);
                    performance.Rest(c);
                    if(p.Style>=5&&p.Style<=11)c.hem=FitHem(c.coat,c.transform,p.Style-3,p.Hip*.001f);
                    int budget=p.Style>=13?3800:12000;
                    // Leave room for the largest speaking expression.
                    if(total+128>budget)throw new InvalidOperationException($"{name}: {total} triangles exceed the {budget} budget");
                    var path=Root+name+".prefab";
                    var old=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    string Id(Object o)=>GlobalObjectId.GetGlobalObjectIdSlow(o).ToString();
                    var ids=old?new[]{Id(old),Id(old.transform),Id(old.GetComponent<Citizen>())}:null;
                    var prefab=PrefabUtility.SaveAsPrefabAsset(c.gameObject,path);
                    if(!prefab||ids!=null&&!ids.SequenceEqual(new[]{Id(prefab),Id(prefab.transform),Id(prefab.GetComponent<Citizen>())}))
                        throw new InvalidOperationException("Scene reference changed for "+name);
                    Debug.Log($"DOO {name} {total} triangles, root and Citizen links intact.");
                    return prefab;
                }finally{Object.DestroyImmediate(c.gameObject);}
            }
            void ShapeHead()
            {
                if(design.Style>=12){EndingHead();return;}
                var p=design;
                var rows=new Ring[p.Rows.Length];
                for(int i=0;i<rows.Length;i++){var r=p.Rows[i];rows[i]=new(r.x,r.y,r.z,r.w);}
                Loft(p.Skin,28,rows);
                float nose=p.Style switch {5=>35,6=>42,7=>44,8=>45,9=>55,10=>19,11=>24,_=>29};
                float wide=p.Style switch {6=>28,9=>37,11=>19,8=>12,5=>10,_=>15};
                float under=p.Style==8?-58:p.Style==9?-50:-42;
                Loft(p.Skin,10,new(under-9,wide*.58f,9,p.Surface(0,under)-3),
                    new(under+2,wide,nose*.65f,p.Surface(0,under)+nose*.43f),
                    new(under+24,wide*.72f,nose*.52f,p.Surface(0,under+24)+nose*.43f),
                    new(31,wide*.38f,9,p.Surface(0,31)+3));
                for(int s=-1;s<=1;s+=2){
                    float edge=p.Rows[3].y;
                    Oval(p.Skin,s*edge,-11,-6,24,p.Style==8?48:36,24,s*14,8);
                    Oval(p.Skin==8?9:13,s*(edge+7),-13,13,11,19,9,s*12,6);
                    Oval(p.Skin==8?9:14,s*wide*.63f,under-1,p.Surface(0,under)+nose*.69f,5,3,3,s*12,6);
                }
                switch(p.Style){
                    case 5: // A quick press compositor, ruler visor and metronomic fringe.
                        Oval(16,0,75,-61,111,97,108,-10,12);
                        for(int s=-1;s<=1;s+=2)Fold(0,40,P(s*99,121,69),P(s*143,86,45),P(s*113,35,48));
                        Loft(5,12,new(102,130,120,-16),new(128,133,123,-19),new(159,111,100,-26),new(168,79,71,-38));
                        Fold(20,20,P(-135,117,76),P(145,111,78),P(179,91,215),P(-87,91,200));
                        Rod(18,P(-87,90,204),P(179,90,217),4,4,6);
                        Fold(2,7,P(66,142,91),P(96,142,78),P(96,125,78),P(66,125,91));
                        break;
                    case 6: // A kerchief wraps curls, not a hovering solid cap.
                        Oval(16,0,82,-74,158,98,105,0,14);
                        for(int j=0;j<5;j++){
                            float x=(j-2)*55,y=119-Mathf.Abs(j-2)*8;
                            Oval(j%2==0?16:15,x,y,-23,41,42,74,19*(j-2),8);
                        }
                        Loft(17,18,new(82,161,140,-20),new(117,165,145,-20),new(151,139,125,-21),new(179,89,82,-25),new(188,22,27,-31));
                        for(int j=0;j<5;j++)Rod(22,P(-126+j*48,103,89),P(-89+j*40,150,100),4,4,5);
                        Oval(17,-142,97,-69,27,28,24,0,8);
                        Fold(4,35,P(-147,103,-52),P(-218,63,-85),P(-198,157,-102));
                        Fold(17,30,P(-145,101,-74),P(-214,111,-152),P(-174,18,-110));
                        break;
                    case 7: // Long cap and ticket-yellow rail stripe.
                        Oval(16,0,73,-74,102,110,87,9,12);
                        Fold(16,29,P(-109,100,56),P(-120,38,47),P(-85,78,88));
                        Loft(19,16,new(105,120,124,-8),new(127,128,132,-15),new(174,105,102,-34),new(191,56,68,-41));
                        Loft(21,14,new(107,123,128,-10),new(117,132,133,-12));
                        Fold(18,18,P(-123,117,77),P(123,118,78),P(138,127,172),P(-113,126,160));
                        Fold(3,9,P(-21,149,95),P(21,149,95),P(14,126,108),P(-14,126,108));
                        break;
                    case 8: // The weight of yesterday's rain under a bowed brim.
                        Oval(16,0,85,-77,127,115,101,-8,10);
                        Oval(15,0,1,-64,111,82,54,0,10);
                        Loft(16,15,new(102,152,133,-10),new(115,158,141,-14),new(132,94,90,-24),new(181,102,95,-36),new(198,59,56,-41));
                        Fold(16,16,P(-160,117,15),P(132,114,17),P(163,122,136),P(-124,115,121));
                        Rod(15,P(-90,133,47),P(89,139,40),6,6,7);
                        Rod(20,P(-109,105,121),P(-108,58,136),3,2,6);
                        break;
                    case 9: // Low brow, protection pushed up where he can hear.
                        Oval(0,0,73,-79,160,95,102,-4,12);
                        Loft(16,14,new(72,160,132,-32),new(105,164,136,-34),new(128,141,113,-26),new(175,102,84,-31));
                        for(int s=-1;s<=1;s+=2){
                            Rod(0,P(s*85,103,82),P(s*85,107,143),43,39,16);
                            Rod(3,P(s*85,107,138),P(s*85,108,152),40,41,16);
                            Rod(20,P(s*85,109,151),P(s*85,110,156),31,31,16);
                            Rod(23,P(s*90,117,159),P(s*68,128,160),3,3,5);
                        }
                        Rod(0,P(-49,107,141),P(49,107,141),9,9,8);
                        Rod(16,P(-171,91,-44),P(171,91,-44),10,10,8);
                        break;
                    case 10: // A low, folded printer's cap and perfectly folded fringe.
                        Loft(0,14,new(47,124,103,-40),new(86,137,118,-27),new(125,111,91,-28),new(154,53,53,-35));
                        Fold(0,35,P(-120,103,55),P(-91,43,67),P(-74,107,93));
                        Fold(0,32,P(120,103,55),P(89,54,70),P(75,102,91));
                        Loft(22,14,new(109,142,134,-19),new(124,144,134,-24),new(157,132,120,-26),new(166,91,86,-26));
                        Fold(2,19,P(-135,146,86),P(-128,118,104),P(140,118,94),P(131,144,86));
                        Fold(27,14,P(-111,122,111),P(-66,167,87),P(130,142,93),P(140,121,96));
                        Rod(16,P(-126,122,117),P(138,122,103),5,5,6);
                        break;
                    case 11: // A little face crowned with perfect, completely unnecessary rolls.
                        Oval(15,0,57,-59,112,106,88,0,12);
                        Oval(27,0,117,-7,110,58,103,0,12);
                        for(int s=-1;s<=1;s+=2){
                            Oval(27,s*110,57,-31,27,66,65,s*8,10);
                            for(int j=0;j<3;j++)Oval(j==1?15:27,s*112,80-j*27,43,29,25,27,0,8);
                            Oval(15,s*23,-48,139,23,8,12,s*8,10);
                        }
                        Oval(27,55,116,68,48,31,49,-17,10);
                        Oval(15,-34,129,81,66,24,31,16,10);
                        Fold(3,10,P(-18,167,64),P(18,167,64),P(11,151,83),P(-11,151,83));
                        break;
                }
            }

            // An open ring in the front plane. Both sides are real geometry, no
            // billboard texture, and it can live on the wrist of a moving person.
            void Loop(int color,float x,float y,float z,float radius,float tube,int n=20)
            {
                int b=v.Count,k=6;
                for(int i=0;i<n;i++){
                    float a=2*Mathf.PI*i/n;
                    for(int j=0;j<k;j++){
                        float s=2*Mathf.PI*j/k,r=radius+tube*Mathf.Cos(s);
                        Vertex(color,P(x+r*Mathf.Cos(a),y+r*Mathf.Sin(a),z+tube*Mathf.Sin(s)));
                    }
                }
                for(int i=0;i<n;i++)for(int j=0;j<k;j++){
                    int a=b+i*k+j,c=b+((i+1)%n)*k+j,d=b+((i+1)%n)*k+(j+1)%k,e=b+i*k+(j+1)%k;
                    T(a,d,c);T(a,e,d);
                }
            }
        }
    }
}
