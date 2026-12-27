using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    // Remembers which phrase a painted sign shows, so new wording needs no new scene.
    [RequireComponent(typeof(Text))] public sealed class Placard : MonoBehaviour
    {
        public string id;
        public void Print(Phrasebook words)=>GetComponent<Text>().text=words.Get(id);
    }
}
