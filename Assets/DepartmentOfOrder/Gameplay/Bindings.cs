using System;
using UnityEngine.InputSystem;
using static Veyr.Letterpress;

namespace Veyr
{
    public sealed partial class Session
    {
        const int UseIndex=4, RunIndex=5, LogIndex=6, SkipIndex=7, HintsIndex=8;
        string[] labels;
        string[] actions=>labels??=new[]{T("bindings.forward"),T("bindings.backwards"),T("bindings.left"),T("bindings.right"),T("bindings.use-confirm"),T("bindings.sprint"),T("bindings.journal"),T("bindings.skip-speech"),T("bindings.toggle-walking-guide"),T("bindings.stat-wheel")};
        int listening=-1;
        Key[] DefaultKeys(bool left)=>new[]{
            left?Key.I:Key.W,left?Key.K:Key.S,left?Key.J:Key.A,left?Key.L:Key.D,
            Key.E,Key.LeftShift,left?Key.U:Key.J,Key.Tab,Key.H,Key.R
        };
        static bool Usable(Key key)
        {
            int code=(int)key;
            return code>=(int)Key.A&&code<=(int)Key.Z ||
                code>=(int)Key.Digit1&&code<=(int)Key.Digit0 ||
                key==Key.Space||key==Key.Tab||key==Key.LeftShift||key==Key.RightShift;
        }
        void ValidateBindings()
        {
            var keys=prefs.keys;
            // Settings from before the stat wheel had a key. Everything the player chose stays as it was.
            if(keys!=null&&keys.Length==WheelIndex)
                foreach(var spare in new[]{Key.R,Key.T,Key.G,Key.V,Key.B})if(Array.IndexOf(keys,spare)<0)
                {Array.Resize(ref keys,WheelIndex+1);keys[WheelIndex]=spare;prefs.keys=keys;break;}
            if(keys!=null&&keys.Length==actions.Length)
            {
                bool valid=true;
                for(int i=0;i<keys.Length;i++)
                    if(!Usable(keys[i])||Array.IndexOf(keys,keys[i])!=i)valid=false;
                if(valid)return;
            }
            prefs.keys=DefaultKeys(prefs.leftHand);
            prefs.keys[UseIndex]=prefs.use==1?Key.F:prefs.use==2?Key.Space:Key.E;
        }
        string WalkKeys=>KeyLabel(0)+KeyLabel(2)+KeyLabel(1)+KeyLabel(3);
        string KeyboardPath(int index)
        {
            string key=prefs.keys[index].ToString();
            if(key.StartsWith("Digit",StringComparison.Ordinal))key=key.Substring(5);
            return "<Keyboard>/"+char.ToLowerInvariant(key[0])+key.Substring(1);
        }
        string KeyLabel(int index)=>prefs.keys[index].ToString().Replace("Digit","").Replace("Shift"," Shift");
        void RestoreLayout(bool left)
        {
            prefs.leftHand=left;prefs.use=0;prefs.keys=DefaultKeys(left);
            DisposeInput();SetupInput();SavePrefs();
        }
        void Bind()
        {
            if(focus==actions.Length)RestoreLayout(false);
            else if(focus==actions.Length+1)RestoreLayout(true);
            else if(focus==actions.Length+2){Back();return;}
            else listening=focus;
            Draw();
        }
        void Capture(Keyboard board,Gamepad padDevice)
        {
            if((board!=null&&board.escapeKey.wasPressedThisFrame)||(padDevice!=null&&padDevice.buttonEast.wasPressedThisFrame))
            {
                notice="";listening=-1;Draw();return;
            }
            if(board==null)return;
            foreach(var pressed in board.allKeys)
            {
                if(!pressed.wasPressedThisFrame)continue;
                Key key=pressed.keyCode;
                if(!Usable(key))notice=T("bindings.choose-a-letter");
                else
                {
                    int other=Array.IndexOf(prefs.keys,key);
                    if(other>=0&&other!=listening)notice=T("bindings.already-assigned-to")+actions[other]+T("bindings.choose-another-or");
                    else
                    {
                        prefs.keys[listening]=key;listening=-1;notice="";
                        DisposeInput();SetupInput();SavePrefs();audioBus.Key();
                    }
                }
                Draw();return;
            }
        }
        void BindingPage()
        {
            ui.Backdrop();ui.Slab(206,28,880,650,Red,14);ui.Slab(200,22,880,650,Base,14);
            ui.Headline(T("bindings.keyboard-personal-allocation"),240,38,790,42,30,Cream,.6f);
            ui.Type(listening<0?T("bindings.select-an-action"):T("bindings.press-a-letter"),240,83,796,39,ScaleNumber,Cream);
            for(int i=0;i<actions.Length;i++)
                ui.Choice(actions[i]+"      /      "+(i==listening?T("bindings.press-a-key"):KeyLabel(i)),focus,240,128+38*i,800,34);
            ui.Choice(T("bindings.restore-wasd-defaults"),focus,240,516,800,36);
            ui.Choice(T("bindings.restore-ijkl-defaults"),focus,240,556,800,36);
            ui.Choice(T("bindings.return-to-settings"),focus,240,596,800,36);
        }
    }
}
