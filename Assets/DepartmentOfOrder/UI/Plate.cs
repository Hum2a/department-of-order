using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    // Many pieces of cut paper printed as one. For things made of small parts that move every frame.
    public sealed class Plate : MaskableGraphic
    {
        List<Vector2> points=new List<Vector2>(),drawn=new List<Vector2>();
        List<(int count,Color32 ink)> cuts=new List<(int,Color32)>(),shown=new List<(int,Color32)>();
        static readonly List<Vector2> scratch=new List<Vector2>();
        public void Begin(){points.Clear();cuts.Clear();}
        public void Add(IList<Vector2> shape,Vector2 at,float turn,Color32 ink)
        {
            float cos=Mathf.Cos(turn*Mathf.Deg2Rad),sin=Mathf.Sin(turn*Mathf.Deg2Rad);
            for(int i=0;i<shape.Count;i++){var p=shape[i];points.Add(at+new Vector2(p.x*cos-p.y*sin,p.x*sin+p.y*cos));}
            cuts.Add((shape.Count,ink));
        }
        // Printed again only if something on it is different.
        public void End()
        {
            bool same=points.Count==drawn.Count&&cuts.Count==shown.Count;
            for(int i=0;same&&i<cuts.Count;i++)same=cuts[i].count==shown[i].count&&cuts[i].ink.Equals(shown[i].ink);
            for(int i=0;same&&i<points.Count;i++)same=points[i].Equals(drawn[i]);
            if(same)return;
            (points,drawn)=(drawn,points);(cuts,shown)=(shown,cuts);SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();float soft=Cutout.Soft(this);int at=0;
            foreach(var cut in shown)
            {
                scratch.Clear();
                for(int i=0;i<cut.count;i++)scratch.Add(drawn[at+i]);
                at+=cut.count;Cutout.Fill(vh,scratch,cut.ink,soft);
            }
        }
    }
}
