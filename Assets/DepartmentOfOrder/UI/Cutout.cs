using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    // One piece of cut paper with softened edges, so slanted sides stay clean at 720p.
    public sealed class Cutout : MaskableGraphic
    {
        readonly List<Vector2> edge=new List<Vector2>();
        float dots;
        static readonly List<Vector2> scratch=new List<Vector2>();
        // Points are measured from the middle of the box, upwards positive.
        public void Set(IList<Vector2> points){
            if(dots==0&&edge.Count==points.Count)
            {
                int i=0;while(i<edge.Count&&edge[i].Equals(points[i]))i++;
                if(i==edge.Count)return;
            }
            edge.Clear();edge.AddRange(points);dots=0;SetVerticesDirty();
        }
        // A field of printed dots that swells towards the lower right.
        public void Print(float pitch){if(dots==pitch&&edge.Count==0)return;dots=pitch;edge.Clear();SetVerticesDirty();}
        public static float Soft(Graphic g){var c=g.canvas;return .55f/(c?Mathf.Max(.1f,c.scaleFactor):1);}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();float soft=Soft(this);
            if(dots<=0){Fill(vh,edge,color,soft);return;}
            var box=rectTransform.rect;
            int across=Mathf.CeilToInt(box.width/dots),down=Mathf.CeilToInt(box.height/dots);
            for(int j=0;j<down;j++)
                for(int i=0;i<across;i++)
                {
                    float r=dots*.66f*((i+.5f)/across*.6f+(j+.5f)/down*.6f-.25f);
                    if(r<.7f)continue;
                    var at=new Vector2(box.xMin+(i+(j%2==0?.25f:.75f))*dots,box.yMax-(j+.5f)*dots);
                    scratch.Clear();
                    for(int k=0;k<6;k++)scratch.Add(at+new Vector2(Mathf.Cos(k*Mathf.PI/3),Mathf.Sin(k*Mathf.PI/3))*r);
                    Fill(vh,scratch,color,soft);
                }
        }
        static readonly List<Vector2> way=new List<Vector2>();
        public static void Fill(VertexHelper vh,List<Vector2> p,Color32 tint,float soft)
        {
            int n=p.Count;if(n<3)return;
            Vector2 middle=Vector2.zero;float area=0;
            for(int i=0;i<n;i++){middle+=p[i];var q=p[(i+1)%n];area+=p[i].x*q.y-q.x*p[i].y;}
            middle/=n;
            float side=area<0?1:-1;
            way.Clear();
            for(int i=0;i<n;i++)
            {
                Vector2 a=(p[i]-p[(i+n-1)%n]).normalized,b=(p[(i+1)%n]-p[i]).normalized;
                var u=new Vector2(-a.y,a.x)*side;var v=new Vector2(-b.y,b.x)*side;
                var m=u+v;float d=Vector2.Dot(m,u);
                way.Add(d<.35f?u:m/d);
            }
            var clear=tint;clear.a=0;
            int start=vh.currentVertCount;
            vh.AddVert(middle,tint,Vector2.zero);
            for(int i=0;i<n;i++){vh.AddVert(p[i]-way[i]*soft,tint,Vector2.zero);vh.AddVert(p[i]+way[i]*soft,clear,Vector2.zero);}
            for(int i=0;i<n;i++)
            {
                int a=start+1+i*2,b=start+1+(i+1)%n*2;
                vh.AddTriangle(start,a,b);
                vh.AddTriangle(a,a+1,b+1);vh.AddTriangle(a,b+1,b);
            }
        }
    }
}
