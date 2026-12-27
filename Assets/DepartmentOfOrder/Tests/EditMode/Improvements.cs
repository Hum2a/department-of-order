using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr.Tests
{
    public sealed class Improvements
    {
        [Test] public void EveryDecreeIsBuiltInItsOwnWardAndStays([Values(1,5,6)] int area)
        {
            var book=Records.Open();
            string scene=area==1?"District_Archive":area==5?"District_Lantern":"District_Iron";
            EditorSceneManager.OpenScene("Assets/DepartmentOfOrder/Generated/"+scene+".unity");
            var q=Object.FindAnyObjectByType<Quarter>();
            Assert.AreEqual(book.DayCount,q.works.Length);
            for(int d=0;d<book.DayCount;d++)
            {
                Assert.AreEqual(book.calendar[d].area==area,(bool)q.works[d],"Improvement "+(d+1));
                if(!q.works[d])continue;
                Assert.Greater(q.works[d].GetComponentsInChildren<MeshRenderer>(true).Length,8);
                Assert.IsNotEmpty(q.works[d].GetComponentsInChildren<Text>(true));
            }
            for(int day=1;day<=book.DayCount;day++)
            {
                q.Improve(day);
                for(int d=0;d<book.DayCount;d++)if(q.works[d])Assert.AreEqual(d<day,q.works[d].activeSelf);
            }
        }
    }
}
