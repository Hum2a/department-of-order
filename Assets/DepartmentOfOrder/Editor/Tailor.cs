using UnityEngine;
using UnityEditor;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        // Elliptical cross-sections, with a separate cap and flat faces on the rim.
        static Mesh Shell(params Vector4[] rows)
        {
            const int n=12;
            var vertices=new System.Collections.Generic.List<Vector3>();
            var indices=new System.Collections.Generic.List<int>();
            foreach(var r in rows)for(int j=0;j<n;j++)
            {
                float a=2*Mathf.PI*(j+.5f)/n;
                vertices.Add(new Vector3(r.y*Mathf.Sin(a),r.x,r.w+r.z*Mathf.Cos(a)));
            }
            for(int k=0;k<rows.Length-1;k++)for(int j=0;j<n;j++)
            {
                int a=k*n+j,b=k*n+(j+1)%n;
                indices.AddRange(new[]{a,b,b+n,a,b+n,a+n});
            }
            int last=n*(rows.Length-1);
            for(int i=1;i<n-1;i++)indices.AddRange(new[]{0,i+1,i,last,last+i,last+i+1});
            var mesh=new Mesh();mesh.SetVertices(vertices);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();
            return mesh;
        }
        static Mesh faceMesh,coatMesh,roundMesh,capMesh;
        static void Pattern()
        {
            faceMesh=Keep(Shell(new Vector4(.05f,.058f,.058f,.022f),new Vector4(.089f,.094f,.088f,.016f),
                new Vector4(.162f,.118f,.117f,0),new Vector4(.24f,.117f,.116f,-.005f),
                new Vector4(.30f,.092f,.094f,-.01f),new Vector4(.323f,.04f,.049f,-.014f)),"Jaw.asset");
            coatMesh=Keep(Shell(new Vector4(.779f,.244f,.151f,-.006f),new Vector4(1.03f,.187f,.129f,0),
                new Vector4(1.27f,.212f,.143f,0),new Vector4(1.407f,.253f,.13f,-.014f),
                new Vector4(1.455f,.187f,.116f,-.006f),new Vector4(1.481f,.096f,.097f,0)),"Coat.asset");
            roundMesh=Keep(Shell(new Vector4(-.5f,.35f,.35f,0),new Vector4(-.44f,.49f,.49f,0),
                new Vector4(.38f,.5f,.5f,0),new Vector4(.5f,.34f,.34f,0)),"Rounded.asset");
            capMesh=Keep(Shell(new Vector4(-.5f,.41f,.43f,0),new Vector4(.09f,.52f,.48f,0),
                new Vector4(.39f,.42f,.40f,0),new Vector4(.5f,.17f,.17f,0)),"Crown.asset");
        }
        static GameObject MakePerson(int style)
        {
            if(style>=5)return MakeRestPerson(style);
            if(style>=2)return MakeCrowdFamily(style-2);
            var g=new GameObject(new[]{"Malk","Vale","Porter","Conductor","Reader","Ilk","Voss","Quen","Avra","Esch","Veil","Sable"}[style]);
            var c=g.AddComponent<Citizen>();
            int cloth=new[]{Blue,Red,Ochre,Green,Zinc,Ink,Green,Blue,Wood,Rust,Zinc,Coal}[style];
            int face=style==2||style==1||style==7||style==9?Rust:Skin;
            int hair=style==0||style==6||style==11?Stone:style==4||style==7||style==8?Wood:Ink;
            c.posture=new[]{3,-1,1,0,5,4,2,-2,6,1,3,-3}[style];
            Transform Joint(Transform p,string n,float x,float y,float z)=>Child(p,n,new Vector3(x,y,z)).transform;
            Transform Part(Transform p,int m,float x,float y,float z,float w,float h,float d,float rot=0,Mesh shape=null)
            {
                var a=Solid(p,"Tailoring",new Vector3(x,y,z),new Vector3(w,h,d),m);
                a.transform.localRotation=Quaternion.Euler(0,0,rot);
                if(shape)a.GetComponent<MeshFilter>().sharedMesh=shape;
                return a.transform;
            }
            c.coat=Joint(g.transform,"Breath",0,0,0);
            var b=c.coat;
            Part(b,cloth,0,0,0,style==2?1.15f:1,1,1,0,coatMesh);
            Part(b,Coal,0,1.022f,0,.415f,.067f,.29f,0,roundMesh);
            Part(b,Brass,0,1.022f,.147f,.082f,.053f,.015f);
            Part(b,Paper,0,1.41f,.108f,.126f,.113f,.054f);
            Part(b,Brass,0,1.356f,.143f,.038f,.151f,.021f);
            Part(b,Paper,-.13f,1.28f,.117f,.078f,.043f,.016f,-6);
            Part(b,Ink,-.13f,1.28f,.128f,.054f,.009f,.004f,-6);
            for(int j=0;j<3;j++)Part(b,Brass,0,1.11f+.064f*j,.14f,.018f,.019f,.014f);
            if(style==1)
            {
                Part(b,Red,0,.824f,-.046f,.53f,.48f,.37f,0,roundMesh);
                Part(b,Brass,.124f,1.328f,.126f,.057f,.057f,.018f,45);
            }
            if(style==2)Part(b,Wood,0,1.246f,.148f,.074f,.52f,.038f,37);
            if(style==4)
            {
                Part(b,Red,0,1.481f,0,.383f,.13f,.319f,-4,roundMesh);
                Part(b,Red,.14f,1.231f,.166f,.105f,.45f,.055f,-9);
            }
            c.head=Joint(b,"Gaze",0,1.468f,0);
            var h=c.head;
            Part(h,face,0,.051f,0,.138f,.156f,.137f,0,roundMesh);
            Part(h,face,0,0,0,style==1?.93f:1,1,1,0,faceMesh);
            Part(h,face,0,.155f,.118f,.035f,.068f,.046f,0,roundMesh);
            // A dark opening behind two lips. The lower lip and the opening share one signal.
            c.brow=new[]{-4,9,-7,2,0,-2,5,-9,4,11,-6,13}[style];
            var mouth=Joint(h,"Mouth",0,.107f,.113f);
            c.maw=Joint(mouth,"Opening",0,0,0);
            Part(c.maw,Ink,0,-.003f,0,.062f,.0085f,.008f);
            Part(mouth,style==1?Red:Rust,0,.006f,.0015f,.07f,.0075f,.01f);
            c.lip=Joint(mouth,"Lower lip",0,-.004f,0);
            Part(c.lip,style==1?Red:Rust,0,-.003f,.001f,.056f,.0085f,.01f);
            Part(h,hair,0,.289f,-.019f,.265f,.15f,.26f,style==0?8:0,capMesh);
            Part(h,hair,0,.209f,-.081f,.232f,.185f,.135f,0,roundMesh);
            if(style==1)
            {
                Part(h,Ink,0,.299f,-.144f,.17f,.199f,.17f,0,roundMesh);
                Part(h,Brass,0,.294f,-.154f,.206f,.026f,.184f,-12,roundMesh);
                Part(h,Ink,-.052f,.262f,.094f,.142f,.046f,.05f,20);
            }
            if(style==0)
            {
                Part(h,Brass,0,.188f,.13f,.044f,.009f,.018f);
                Part(h,Stone,0,.129f,.111f,.087f,.021f,.026f);
            }
            if(style==5) // Sera, press visor and striped inkproof sleeves
            {
                Part(h,Green,0,.27f,.124f,.29f,.026f,.247f,-5,roundMesh);
                Part(h,Green,0,.279f,0,.286f,.046f,.27f,0,roundMesh);
                Part(b,Paper,0,1.315f,.151f,.16f,.064f,.039f,-13);
            }
            if(style==6) // Nima, tied kerchief over greying curls and a full apron
            {
                Part(h,Ochre,0,.321f,-.03f,.304f,.161f,.311f,6,capMesh);
                Part(h,Red,-.124f,.281f,-.134f,.152f,.104f,.141f,22,roundMesh);
                Part(b,Paper,0,.967f,.159f,.381f,.592f,.038f);
                Part(b,Paper,0,1.292f,.151f,.235f,.245f,.029f);
                Part(b,Red,0,.917f,.183f,.178f,.103f,.018f);
                Part(b,Brass,.068f,1.042f,.194f,.019f,.247f,.019f,17);
            }
            if(style==7)
            {
                Part(b,Ochre,0,1.238f,.169f,.071f,.634f,.046f,37);
                Part(b,Wood,.193f,.963f,.159f,.261f,.246f,.129f,-11);
                Part(b,Brass,.192f,.981f,.227f,.057f,.051f,.01f);
            }
            if(style==8)
            {
                Part(h,Ink,0,.344f,0,.324f,.181f,.302f,0,capMesh);
                Part(h,Ink,0,.287f,0,.367f,.029f,.356f,0,roundMesh);
                for(int k=0;k<4;k++)Part(b,Brass,.062f+k*.041f,1.009f,.179f,.017f,.176f-k*.014f,.016f,k*6);
            }
            if(style==9)
            {
                Part(h,Ochre,0,.363f,0,.31f,.21f,.32f,0,capMesh);
                Part(h,Ochre,0,.283f,0,.383f,.046f,.382f,0,roundMesh);
                Part(h,Lamp,0,.343f,.173f,.075f,.065f,.041f);
                Part(b,Coal,0,1.293f,.149f,.254f,.268f,.036f);
            }
            if(style==10)
            {
                Part(h,Paper,0,.33f,0,.348f,.121f,.307f,14,capMesh);
                Part(b,Paper,0,1.461f,0,.34f,.137f,.32f,6,roundMesh);
                Part(b,Paper,-.12f,1.2f,.172f,.12f,.49f,.046f,7);
            }
            if(style==11)
            {
                Part(b,Red,0,1.189f,.157f,.095f,.671f,.036f,-35);
                Part(b,Coal,0,.826f,-.062f,.54f,.501f,.35f,0,roundMesh);
                for(int k=0;k<3;k++)Part(b,Brass,.071f+k*.049f,1.314f,.164f,.043f,.084f,.014f);
                Part(h,Stone,0,.132f,.118f,.123f,.019f,.022f);
            }
            if(style==3||style==2||style==7)
            {
                Part(h,cloth,0,.343f,0,.311f,.144f,.299f,style==2?13:0,capMesh);
                Part(h,Ink,0,.299f,.078f,.284f,.031f,.236f,0,roundMesh);
                Part(h,Brass,0,.345f,.142f,.048f,.048f,.018f,45);
            }
            foreach(int s in new[]{-1,1})
            {
                Part(h,Paper,.051f*s,.194f,.105f,.043f,.021f,.012f);
                var socket=Joint(h,"Socket",.049f*s,.194f,.114f);
                var pupil=Joint(socket,"Pupil",0,0,0);
                Part(pupil,Ink,0,0,0,.015f,.019f,.008f);
                // The lid hangs from the top of the eye, so scaling it closes downwards.
                var lid=Joint(h,"Lid",.051f*s,.2065f,.1165f);
                Part(lid,face,0,-.0125f,0,.049f,.025f,.0135f);
                var arch=Joint(h,"Brow",.052f*s,.225f,.107f);
                var ridge=Joint(arch,"Ridge",0,0,0);
                Part(ridge,hair,0,0,0,.06f,.013f,.017f);
                if(s<0){c.pupilL=pupil;c.lidL=lid;c.browL=ridge;}
                else{c.pupilR=pupil;c.lidR=lid;c.browR=ridge;}
                Part(h,face,.113f*s,.166f,0,.035f,.069f,.043f,0,roundMesh);
                if(style==1)Part(h,Brass,.119f*s,.116f,.007f,.021f,.041f,.02f,0,roundMesh);
                if(style==0)
                {
                    Part(h,Brass,.054f*s,.183f,.124f,.076f,.054f,.011f);
                    Part(h,Pane,.054f*s,.183f,.132f,.065f,.043f,.009f);
                    Part(h,Brass,.091f*s,.192f,.067f,.009f,.009f,.115f);
                }
                Part(b,Coal,.079f*s,1.356f,.12f,.059f,.23f,.023f,-22*s);
                Part(b,Brass,.191f*s,1.433f,0,.11f,.021f,.163f,-8*s);
                var leg=Joint(g.transform,"Thigh",.103f*s,.841f,0);
                var knee=Joint(leg,"Knee",0,-.413f,0);
                var boot=Joint(knee,"Ankle",0,-.413f,0);
                var arm=Joint(b,"Sleeve",(style==2?.266f:.238f)*s,1.392f,0);
                var forearm=Joint(arm,"Elbow",0,-.282f,0);
                if(s<0){c.left=leg;c.shinL=knee;c.footL=boot;c.armL=arm;c.handL=forearm;}
                else{c.right=leg;c.shinR=knee;c.footR=boot;c.armR=arm;c.handR=forearm;}
                Part(leg,Coal,0,-.21f,0,.159f,.485f,.18f,0,roundMesh);
                Part(knee,Coal,0,-.184f,0,.141f,.443f,.151f,0,roundMesh);
                Part(boot,Ink,0,-.002f,.048f,.159f,.137f,.282f,0,roundMesh);
                Part(boot,Coal,0,-.065f,.049f,.161f,.028f,.286f,0,roundMesh);
                Part(arm,cloth,0,-.116f,0,.151f,.355f,.196f,0,roundMesh);
                Part(forearm,cloth,0,-.111f,0,.135f,.284f,.162f,0,roundMesh);
                Part(forearm,Brass,0,-.213f,0,.139f,.031f,.165f,0,roundMesh);
                Part(forearm,face,0,-.294f,.013f,.107f,.155f,.123f,0,roundMesh);
                Part(forearm,face,-s*.043f,-.27f,.061f,.042f,.073f,.046f,0,roundMesh);
                if(style==4 && s<0)
                {
                    Part(forearm,Wood,0,-.537f,0,.146f,.312f,.437f);
                    Part(forearm,Brass,0,-.364f,0,.05f,.06f,.128f);
                }
            }
            var prefab=PrefabUtility.SaveAsPrefabAsset(g,Root+g.name+".prefab");
            Object.DestroyImmediate(g);return prefab;
        }
    }
}
