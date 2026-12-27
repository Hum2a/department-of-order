using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    // Remembers which phrase a painted sign shows, so new wording needs no new scene.
    // The words are kept as plain type and shown in the Ministry's own cut letters.
    [RequireComponent(typeof(Text))] public sealed class Placard : MonoBehaviour
    {
        public string id;
        Lettering cut;
        string shown;
        public Lettering Letters=>cut&&cut.gameObject.activeSelf?cut:null;
        public void Print(Phrasebook words)=>GetComponent<Text>().text=words.Get(id);
        // Signwriters space their letters by hand. The cut letters do their own spacing.
        public static string Close(string text)=>string.Join("\n",System.Array.ConvertAll(text.Split('\n'),line=>
            string.Join(" ",System.Array.ConvertAll(Regex.Split(line.Trim()," {2,}"),word=>Regex.IsMatch(word,"^\\S( \\S)+$")?word.Replace(" ",""):word))));
        public void Cut(bool pasted=false)
        {
            var type=GetComponent<Text>();
            if(shown==type.text)return;
            shown=type.text;
            bool can=shown.Trim().Length>0&&Lettering.Can(shown);
            type.enabled=!can;
            if(cut)cut.gameObject.SetActive(can);
            if(!can)return;
            if(!cut)
            {
                var g=new GameObject("Cut letters",typeof(RectTransform));g.transform.SetParent(transform.parent,false);
                cut=g.AddComponent<Lettering>();cut.raycastTarget=false;cut.color=type.color;
                cut.rectTransform.sizeDelta=type.rectTransform.sizeDelta*.95f;
            }
            // Anything on more than one line was put up in a hurry.
            float disorder=pasted?1:shown.IndexOf('\n')>0&&shown.Length>9?.55f:0;
            cut.Set(Close(shown),Mathf.Min(170,cut.rectTransform.sizeDelta.y*.8f),true,disorder,
                pasted?new Color32(196,41,28,255):default,new Color32(246,236,212,255));
        }
    }
}
