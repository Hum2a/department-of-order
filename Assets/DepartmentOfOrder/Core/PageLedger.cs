using System;
using System.Collections.Generic;
namespace Veyr
{
    public sealed class PageLedger
    {
        public int Reused,Changed,Created,Refitted,Canvases;
        readonly Dictionary<(string,float,float,int,bool,float),int> fits=
            new Dictionary<(string,float,float,int,bool,float),int>();
        float size;
        public void Begin(float scale)
        {
            Reused=Changed=Created=Refitted=Canvases=0;
            if(scale!=size){size=scale;fits.Clear();}
        }
        public void Piece(bool created,bool changed)
        {
            if(created)Created++;
            else if(changed)Changed++;
            else Reused++;
            if(created||changed)Canvases=1;
        }
        public bool Known(string text,float w,float h,int top,bool bold,float density,out int fit)
            =>fits.TryGetValue((text,w,h,top,bold,density),out fit);
        public void Remember(string text,float w,float h,int top,bool bold,float density,int fit)
        {
            if(fits.Count>=512)fits.Clear();
            fits[(text,w,h,top,bold,density)]=fit;
            Refitted++;
        }
    }
}
