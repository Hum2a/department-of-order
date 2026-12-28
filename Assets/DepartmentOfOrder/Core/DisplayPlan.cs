namespace Veyr
{
    public enum ScreenKind { Borderless, Exclusive, Window }
    public enum FrameLimit { Match, Sixty, Half, Unlimited }

    public readonly struct DisplayPlan
    {
        public readonly ScreenKind Mode;
        public readonly FrameLimit Limit;
        public readonly int Width, Height, VSync, Cap;
        public readonly double Hz;

        public DisplayPlan(int width, int height, double hz, int mode=0, int limit=0,
            int savedWidth=0, int savedHeight=0)
        {
            Mode = mode>=0 && mode<=2 ? (ScreenKind)mode : ScreenKind.Borderless;
            Limit = limit>=0 && limit<=3 ? (FrameLimit)limit : FrameLimit.Match;
            if(width<1 || height<1){width=1280;height=720;}
            Width=width;
            Height=height;
            if(Mode!=ScreenKind.Borderless && savedWidth>=640 && savedHeight>=360 &&
                savedWidth<=width && savedHeight<=height)
            {
                Width=savedWidth;
                Height=savedHeight;
            }
            else if(Mode==ScreenKind.Window)
            {
                Width=System.Math.Min(width,1280);
                Height=System.Math.Min(height,720);
            }
            Hz=hz>=1 && hz<=1000 ? hz : 60;
            // A window and a borderless screen are shown by the desktop, which never tears. Waiting for
            // the swap as well makes frames late, worst where one graphics chip draws and another owns
            // the screen. So those two keep time by a limit at the screen's own rate. See D101-SMOOTH.md.
            int every=Limit==FrameLimit.Half ? 2 : 1;
            if(Limit==FrameLimit.Sixty)
                while(every<4 && Hz>60.01*every) every++;
            bool swap=Mode==ScreenKind.Exclusive;
            VSync=swap && Limit!=FrameLimit.Unlimited ? every : 0;
            Cap=swap || Limit==FrameLimit.Unlimited ? -1 : (int)System.Math.Round(Hz/every);
        }
    }
}
