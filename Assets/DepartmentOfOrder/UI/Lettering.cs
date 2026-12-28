using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Veyr
{
    // The Ministry's display face. Original letters cut from straight pieces of paper.
    // Each piece is a convex outline on a grid ten wide and fourteen high, two characters
    // to a point, x then y, counted 0-9 and on through the alphabet from the top left.
    public sealed class Lettering : MaskableGraphic
    {
        static readonly string[] Cuts={
            "A 30603e0e 4070ae7e 28888b2b",
            "B 00303e0e 0080a2a303 72a2a59676 05959808 7797a8ac7c 0babac8e0e",
            "C 2080a2a30302 0babac8e2e0c 02323c0c 72a2a475 79aaac7c",
            "D 00303e0e 0080a2a303 0babac8e0e 72a2ac7c",
            "E 00303e0e 00a09303 05858808 0b9bae0e",
            "F 00303e0e 00a09303 06868909",
            "G 2080a2a30302 0babac8e2e0c 02323c0c 72a2a475 77a7ac7c 57a7aa5a",
            "H 00303e0e 70a0ae7e 05a5a808",
            "I 00303e0e",
            "J 70a0ac7c 0babac8e2e0c 09393c0c",
            "K 00303e0e 70a05828 3656ae7e",
            "L 00303e0e 0b9bae0e",
            "M 00303e0e a0d0deae 00308a5a a0d08a5a",
            "N 00303e0e 70a0ae7e 0030ae7e",
            "O 2080a2a30302 0babac8e2e0c 02323c0c 72a2ac7c",
            "P 00303e0e 0080a2a303 72a2a777 06a6a78909",
            "Q 2080a2a30302 0babac8e2e0c 02323c0c 72a2ac7c 59899f6f",
            "R 00303e0e 0080a2a303 72a2a777 06a6a78909 4878ae7e",
            "S 2080a2a30302 02323706 0585a7a82806 77a7ac7c 0babac8e2e0c 72a2a473 0a3b3c0c",
            "T 00a0a303 32726e3e",
            "U 00303c0c 70a0ac7c 0babac8e2e0c",
            "V 00306e4e 70a06e4e",
            "W 00305e2e 53835e2e 6393ce9e b0e0ce9e",
            "X 0030ae7e 70a03e0e",
            "Y 00307838 70a07838 37776e3e",
            "Z 00a0a303 62a24c0c 0babae0e",
            "0 2080a2a30302 0babac8e2e0c 02323c0c 72a2ac7c",
            "1 30606e3e 03303505",
            "2 2080a2a30302 02323405 72a2a676 65a5a74c0c 0babae0e",
            "3 2080a2a30302 72a2a59676 35959838 7797a8ac7c 0babac8e2e0c 02323405 0a3b3c0c",
            "4 60909e6e 50803909 08a8ab0b",
            "5 00a09303 01313707 0585a7a808 77a7ac7c 0babac8e2e0c 0a3b3c0c",
            "6 2080a2a30302 0babac8e2e0c 02323c0c 0686a8a909 78a8ac7c 72a2a473",
            "7 00a0a303 62a25e2e",
            "8 2080a2a30302 0babac8e2e0c 02323c0c 72a2ac7c 05a5a808",
            "9 2080a2a30302 0babac8e2e0c 72a2ac7c 02323707 06a6a92907 0a3b3c0c",
            ". 0b3b3e0e",
            ", 0b3b3e1h0h",
            "' 00302505",
            "\" 00302505 40706545",
            "- 06666909",
            "! 00302909 0b3b3e0e",
            "? 2080a2a30302 02323405 72a2a676 46a6794a 4b7b7e4e",
            "/ 70a03e0e",
            ": 04343707 0a3a3d0d",
            "> 0242a7a868 66a6a74c0c",
            "< 62a2480807 0646ac6c07",
            "+ 05959808 32626b3b",
            "= 03838606 08888b0b",
            "% 00404404 70a03e0e 6aaaae6e"};
        static Dictionary<char,Vector2[][]> faces;
        static readonly Dictionary<char,float> widths=new Dictionary<char,float>();
        static readonly List<Vector2> scratch=new List<Vector2>();
        public const float Rows=14,Gap=1.5f,Space=4.4f,Lead=1.34f;
        static int At(char c)=>c<='9'?c-'0':c-'a'+10;
        public static Dictionary<char,Vector2[][]> Faces
        {
            get
            {
                if(faces!=null)return faces;
                var cut=new Dictionary<char,Vector2[][]>();
                foreach(var line in Cuts)
                {
                    var parts=line.Substring(2).Split(' ');
                    var shapes=new Vector2[parts.Length][];float wide=0;
                    for(int i=0;i<parts.Length;i++)
                    {
                        shapes[i]=new Vector2[parts[i].Length/2];
                        for(int k=0;k<shapes[i].Length;k++)
                        {
                            shapes[i][k]=new Vector2(At(parts[i][k*2]),At(parts[i][k*2+1]));
                            wide=Mathf.Max(wide,shapes[i][k].x);
                        }
                    }
                    cut.Add(line[0],shapes);widths[line[0]]=wide;
                }
                return faces=cut;
            }
        }
        public static bool Can(string text)
        {
            foreach(char c in text)if(c!=' '&&c!='\n'&&!Faces.ContainsKey(char.ToUpperInvariant(c)))return false;
            return true;
        }
        static float Wide(char c)=>c==' '?Space:Faces.ContainsKey(c)?widths[c]+Gap:0;
        static float Wide(string s){float w=0;foreach(char c in s)w+=Wide(c);return Mathf.Max(0,w-Gap);}

        readonly List<string> lines=new List<string>();
        string words="";
        Color32 tile,tileInk;
        bool centred;
        float wild;
        public float Cap {get;private set;}
        public string Words=>words;
        public float Widest {get{float w=0;foreach(var line in lines)w=Mathf.Max(w,Wide(line)*Cap/Rows);return w;}}
        public int Placed {get{int n=0;foreach(var line in lines)foreach(char c in line)if(char.IsLetter(c)&&Faces.ContainsKey(c))n++;return n;}}
        // The largest height, no taller than asked, at which the words fit their box.
        string original;
        float requested;
        Vector2 previousBox;
        public void Set(string text,float cap,bool centre,float disorder,Color32 patch,Color32 patchInk)
        {
            if(original==text && requested==cap && centred==centre && wild==disorder &&
                tile.Equals(patch) && tileInk.Equals(patchInk) && previousBox==rectTransform.sizeDelta && hopAt==-9)return;
            original=text;requested=cap;previousBox=rectTransform.sizeDelta;
            hopAt=-9;
            words=text.Trim().ToUpperInvariant();centred=centre;wild=disorder;tile=patch;tileInk=patchInk;
            var box=rectTransform.sizeDelta;
            for(Cap=cap;Cap>5;Cap-=.5f)if(Break(box.x/(Cap/Rows))&&lines.Count*Cap*Lead-(Lead-1)*Cap<=box.y)break;
            SetVerticesDirty();
        }
        // The clock all page movement runs on. A test can hold it still to photograph a moment.
        public static float Held;
        public static float Now=>Held>0?Held:Time.unscaledTime;
        // A wave runs along the word once, letter by letter.
        float hopAt=-9,hopHeight;
        const float HopSpan=.17f,HopLag=.014f;
        public bool Hopping=>Now<hopAt+HopSpan+HopLag*Mathf.Min(words.Length,24)+.05f;
        public bool Hop(float at,float height){hopAt=at;hopHeight=height;return Hopping;}
        float Bounce(int seat)
        {
            float t=(Now-hopAt-HopLag*Mathf.Min(seat,24))/HopSpan;
            return t<=0||t>=1?0:Mathf.Sin(t*Mathf.PI)*(1-t)*hopHeight;
        }
        bool Break(float room)
        {
            lines.Clear();
            foreach(var part in words.Split('\n'))
            {
                string line="";
                foreach(var word in part.Split(new[]{' '},System.StringSplitOptions.RemoveEmptyEntries))
                {
                    if(Wide(word)>room)return false;
                    string next=line.Length==0?word:line+" "+word;
                    if(Wide(next)<=room)line=next;else {lines.Add(line);line=word;}
                }
                if(line.Length>0)lines.Add(line);
            }
            return true;
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            float unit=Cap/Rows,soft=Cutout.Soft(this);
            var box=rectTransform.rect;
            float tall=lines.Count*Cap*Lead-(Lead-1)*Cap,top=box.center.y+tall/2;
            int seat=0;
            foreach(var line in lines)
            {
                float x=centred?box.center.x-Wide(line)*unit/2:box.xMin;
                bool rested=true;
                for(int i=0;i<line.Length;i++)
                {
                    char c=line[i];float wide=Wide(c)*unit;
                    if(c==' '||!Faces.TryGetValue(c,out var shapes)){x+=wide;rested=true;continue;}
                    seat++;
                    // Letters are unevenly pasted, but always in the same uneven way.
                    int luck=(c*31+seat*17+line.Length*7)%23;
                    float turn=(luck%7-3)*1.5f*wild,lift=(luck%5-2)*.022f*Cap*wild;
                    if(hopAt>0){float up=Bounce(seat);lift+=up*Cap;turn+=up*(luck%2==0?16:-16);}
                    bool patch=tile.a>0&&rested&&c>='A'&&c<='Z'&&luck%3!=0&&wild>0;
                    if(c>='A'&&c<='Z')rested=patch?false:luck%2==0;
                    var middle=new Vector2(x+(wide-Gap*unit)/2,top-Cap/2+lift);
                    float cos=Mathf.Cos(turn*Mathf.Deg2Rad),sin=Mathf.Sin(turn*Mathf.Deg2Rad);
                    Vector2 Place(float px,float py)
                    {
                        px=(px-widths[c]/2)*unit;py=(Rows/2-py)*unit;
                        return middle+new Vector2(px*cos-py*sin,px*sin+py*cos);
                    }
                    if(patch)
                    {
                        scratch.Clear();
                        scratch.Add(Place(-1.1f,-1.7f));scratch.Add(Place(widths[c]+.9f,-1.1f));
                        scratch.Add(Place(widths[c]+1.1f,Rows+1.5f));scratch.Add(Place(-.8f,Rows+1.1f));
                        Cutout.Fill(vh,scratch,tile,soft);
                    }
                    foreach(var shape in shapes)
                    {
                        scratch.Clear();
                        foreach(var p in shape)scratch.Add(Place(p.x,p.y));
                        Cutout.Fill(vh,scratch,patch?tileInk:(Color32)color,soft);
                    }
                    x+=wide;
                }
                top-=Cap*Lead;
            }
        }
    }
}
