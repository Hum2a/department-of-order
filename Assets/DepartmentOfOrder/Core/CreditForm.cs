using System;

namespace Veyr
{
    // Form CR-10. Who made the game and what it borrowed, on pages a clerk would recognise.
    [Serializable] public sealed class CreditForm
    {
        [Serializable] public sealed class Entry {public string label,text;}
        [Serializable] public sealed class Page {public string title;public Entry[] entries;}
        public Page[] pages;
        // Things the form has to say, whatever else is rewritten.
        public static readonly string[] Owed=
        {
            "Hum2a","fictional","AI assistants","Claude","Codex","OpenCode","Antigravity",
            "was made with Unity\u00ae","registered trademark of Unity Technologies","\u00a9 2005-","Mono runtime","IBM Plex Mono","SIL Open Font License 1.1"
        };
        public void Validate()
        {
            if(pages==null||pages.Length<1||pages.Length>9)throw new FormatException("Credits need one to nine pages");
            string all="";
            foreach(var p in pages)
            {
                if(p==null||string.IsNullOrWhiteSpace(p.title)||p.title.Length>30||p.entries==null||p.entries.Length<1||p.entries.Length>3)
                    throw new FormatException("Unreadable credits page");
                foreach(var e in p.entries)
                {
                    if(e==null||string.IsNullOrWhiteSpace(e.label)||e.label.Length>18||string.IsNullOrWhiteSpace(e.text)||e.text.Length>190)
                        throw new FormatException("Unreadable credits entry on "+p.title);
                    all+=e.text+"\n";
                }
            }
            foreach(var o in Owed)if(all.IndexOf(o,StringComparison.Ordinal)<0)throw new FormatException("The credits leave out "+o);
        }
    }
}
