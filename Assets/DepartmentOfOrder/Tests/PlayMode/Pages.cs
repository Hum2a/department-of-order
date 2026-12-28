using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr.Tests
{
    // Pages share one set of pieces. Whatever the last page used and this one does not has to be put away.
    public sealed class Pages
    {
        [Test]
        public void NothingOfTheLastPageIsLeftShowing()
        {
            var press=new GameObject("Press",typeof(RectTransform)).AddComponent<Letterpress>();
            try
            {
                press.Init();
                var corners=new[]{new Vector2(-9,-9),new Vector2(9,-9),new Vector2(0,9)};
                void Print(int boxes,int shapes)
                {
                    press.ResetPage();
                    for(int i=0;i<boxes;i++)press.Box(0,0,20,20,Letterpress.Cream);
                    for(int i=0;i<shapes;i++)press.Shape(0,0,20,20,Letterpress.Red,corners);
                    press.FinishPage();
                    string page=boxes+" boxes and "+shapes+" shapes";
                    Assert.AreEqual(shapes,press.GetComponentsInChildren<Cutout>().Length,page+", shapes showing");
                    int seen=0;foreach(var image in press.GetComponentsInChildren<Image>())if(image.enabled)seen++;
                    Assert.AreEqual(boxes,seen,page+", boxes showing");
                }
                // The third page takes a box out of storage while shapes are still up.
                Print(5,0);Print(0,3);Print(1,0);
                var chance=new System.Random(391);
                for(int i=0;i<200;i++)Print(chance.Next(7),chance.Next(7));
            }
            finally{Object.DestroyImmediate(press.gameObject);}
        }
    }
}
