using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Veyr.Tests
{
    public sealed class Opening
    {
        [UnityTest] public IEnumerator TitleAndDistrictLoad()
        {
            yield return SceneManager.LoadSceneAsync("Boot",LoadSceneMode.Single);
            var session=Object.FindAnyObjectByType<Session>();
            Assert.IsNotNull(session);
            for(int i=0;i<600 && !session.Ready;i++)yield return null;
            Assert.IsTrue(session.Ready);
            Assert.AreEqual(1,session.Location);
            Assert.IsTrue(Camera.main && Camera.main.isActiveAndEnabled);
            var q=Object.FindAnyObjectByType<Quarter>();
            Assert.Greater(q.blocks.Count,1000);
            Assert.IsTrue(System.Array.Exists(q.points,t=>t.id=="door"));
            Assert.AreEqual(4,q.variants.Length);
            q.Apply(Office.Replay(Records.Open(),391,"0000000110221"),true);
            Assert.IsTrue(q.variants[(int)District.NightLine].activeSelf);
            Assert.IsFalse(q.variants[(int)District.Morning].activeSelf);
        }
    }
}
