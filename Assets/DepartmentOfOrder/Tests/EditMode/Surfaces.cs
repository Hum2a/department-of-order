using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Veyr.Tests
{
    // Two finishes on one plane flicker. Compares every upright block with every other and
    // samples whether the shared patch is exposed or buried inside something else.
    public sealed class Surfaces
    {
        [Test] public void NoTwoFinishesShareAVisiblePlane([Values("District_Archive","Ministry_Lobby","Lift","RecordsOffice","District_Lantern","District_Iron")] string scene)
        {
            EditorSceneManager.OpenScene("Assets/DepartmentOfOrder/Generated/"+scene+".unity");
            var q=Object.FindAnyObjectByType<Quarter>();
            var lo=new List<Vector3>();var hi=new List<Vector3>();var ink=new List<int>();
            Vector3 min=Vector3.one*999,max=-min;
            foreach(var p in q.blocks)
            {
                bool square=true;
                for(int k=0;k<3;k++)square&=Mathf.Abs(Mathf.DeltaAngle(0,p.angle[k]*2))<.01f;
                if(!square)continue;
                var half=new Vector3(Mathf.Abs(p.size.x),Mathf.Abs(p.size.y),Mathf.Abs(p.size.z))*.5f;
                lo.Add(p.at-half);hi.Add(p.at+half);ink.Add(p.finish);
                min=Vector3.Min(min,p.at-half);max=Vector3.Max(max,p.at+half);
            }
            var found=new List<string>();
            for(int i=0;i<lo.Count;i++)for(int j=i+1;j<lo.Count;j++)
            {
                if(ink[i]==ink[j])continue;
                for(int k=0;k<3;k++)for(int side=0;side<2;side++)
                {
                    float a=side==0?lo[i][k]:hi[i][k],b=side==0?lo[j][k]:hi[j][k];
                    // The outermost shell of a set is never seen.
                    if(Mathf.Abs(a-b)>.0015f||Mathf.Abs(a-(side==0?min[k]:max[k]))<.01f)continue;
                    // Nor is anything resting on the ground from below.
                    if(k==1&&side==0&&a<.3f)continue;
                    int u=k==0?1:0,w=k==2?1:2;
                    float u0=Mathf.Max(lo[i][u],lo[j][u]),u1=Mathf.Min(hi[i][u],hi[j][u]),w0=Mathf.Max(lo[i][w],lo[j][w]),w1=Mathf.Min(hi[i][w],hi[j][w]);
                    if(u1-u0<.004f||w1-w0<.004f)continue;
                    int open=0;
                    for(int n=0;n<36;n++)
                    {
                        var at=Vector3.zero;at[k]=a+(side==0?-.004f:.004f);at[u]=Mathf.Lerp(u0,u1,(n%6+.5f)/6);at[w]=Mathf.Lerp(w0,w1,(n/6+.5f)/6);
                        bool buried=false;
                        for(int o=0;o<lo.Count&&!buried;o++)
                            buried=at.x>lo[o].x&&at.x<hi[o].x&&at.y>lo[o].y&&at.y<hi[o].y&&at.z>lo[o].z&&at.z<hi[o].z;
                        if(!buried)open++;
                    }
                    float area=(u1-u0)*(w1-w0)*open/36;
                    if(area>.004f)found.Add($"{area:F3} m2 on {"xyz"[k]} at {(lo[i]+hi[i])*.5f} and {(lo[j]+hi[j])*.5f}");
                }
            }
            Debug.Log($"DOO SURFACES {scene} {lo.Count} blocks, {found.Count} shared");
            Assert.IsEmpty(found);
        }
    }
}
