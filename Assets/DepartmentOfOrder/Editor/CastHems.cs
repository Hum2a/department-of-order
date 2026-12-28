using UnityEditor;
using UnityEngine;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    public static partial class WorldBuilder
    {
        sealed partial class CutPaper
        {
            // Retain the named mesh asset and one visible renderer. Bone weights
            // are authored once, never allocated or uploaded during a stride.
            static CastHemRig FitHem(Transform coat,Transform root,int cut,float hip)
            {
                var p=CastHemPlan.Of(cut);
                if(!p.Active)return null;
                var source=coat.GetComponent<MeshFilter>();
                var flat=coat.GetComponent<MeshRenderer>();
                var mesh=source.sharedMesh;
                Transform NewFold(string name)
                {
                    var t=new GameObject(name).transform;
                    t.SetParent(coat,false);
                    return t;
                }
                var front=NewFold("D91 front paper fold");
                var back=NewFold("D91 back paper fold");
                var vertices=mesh.vertices;
                var weights=new BoneWeight[vertices.Length];
                for(int i=0;i<vertices.Length;i++)
                {
                    var v=vertices[i];var w=CastHemPlan.At(p,v.z,v.y,hip);
                    // Unity expects the strongest weights first.
                    var values=new[]{w.Coat,w.Front,w.Back};var ids=new[]{0,1,2};
                    System.Array.Sort(values,ids);System.Array.Reverse(values);System.Array.Reverse(ids);
                    weights[i]=new BoneWeight{boneIndex0=ids[0],weight0=values[0],
                        boneIndex1=ids[1],weight1=values[1],boneIndex2=ids[2],weight2=values[2]};
                }
                mesh.bindposes=new[]{Matrix4x4.identity,Matrix4x4.identity,Matrix4x4.identity};
                mesh.boneWeights=weights;
                EditorUtility.SetDirty(mesh);AssetDatabase.SaveAssetIfDirty(mesh);
                var skin=NewFold("D91 garment paper").gameObject.AddComponent<SkinnedMeshRenderer>();
                skin.rootBone=coat;skin.bones=new[]{coat,front,back};skin.sharedMesh=mesh;
                skin.sharedMaterial=flat.sharedMaterial;skin.quality=SkinQuality.Bone4;
                skin.shadowCastingMode=flat.shadowCastingMode;skin.receiveShadows=flat.receiveShadows;
                var bounds=mesh.bounds;
                skin.localBounds=bounds;
                flat.enabled=false;
                var rig=root.gameObject.AddComponent<CastHemRig>();
                rig.cut=cut;rig.front=front;rig.back=back;rig.surface=skin;rig.originalBounds=bounds;rig.Apply(0);
                return rig;
            }
        }
    }
}
