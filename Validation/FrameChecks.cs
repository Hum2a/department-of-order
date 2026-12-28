using Veyr;
using System.Diagnostics;
static class FrameChecks
{
    public static void Run()
    {
        void Check(bool ok){if(!ok)throw new Exception("D98 frame ledger");}
        foreach(int hz in new[]{60,75,100,120,144,165})
        {
            var plan=new DisplayPlan(1920,1080,hz);
            var test=new FrameLedger(100);
            for(int i=0;i<100;i++)test.Frame(1000d/hz,0,"desk");
            Check(plan.VSync==0 && plan.Cap==hz && test.Judder(hz)<1e-8);
            Check(new DisplayPlan(1920,1080,hz,1,1).VSync==(hz<=60?1:hz<=120?2:3));
            Check(new DisplayPlan(1920,1080,hz,2,2).Cap==(int)Math.Round(hz/2d) && new DisplayPlan(1920,1080,hz,0,3).Cap==-1);
            Check(new DisplayPlan(1920,1080,hz,0,1).Cap==(int)Math.Round((double)hz/(hz<=60?1:hz<=120?2:3)) && new DisplayPlan(1920,1080,hz,1).Cap==-1);
            for(int i=0;i<100;i++)test.Frame(1000d/120,0,"desk");
            if(hz==100)Check(Math.Abs(test.Judder(hz)-5d/3)<.001);
        }
        var bad=new DisplayPlan(1024,768,0,234,-4,3000,3000);
        Check(bad.Hz==60 && bad.Width==1024 && bad.Mode==ScreenKind.Borderless && bad.Cap==60 && new DisplayPlan(1920,1080,59.94).Cap==60);
        long clock=0;
        var f=new FrameLedger(1000,()=>clock);
        for(int i=0;i<1001;i++)f.Frame(i==0?999:10,0,"street");
        using(f.Mark("load")){
            clock+=20;
            using(f.Mark("setup"))clock+=130;
            using(f.Mark("paint"))clock+=45;
            using(f.Mark("paint"))clock+=5;
        }
        f.Frame(250,0,"office");
        using(f.Mark("save"))clock+=66;
        f.Frame(72,1,"stamp");
        var worst=f.Worst();
        Check(worst.Length==20 && worst[0].First.Name=="setup" && worst[0].Second.Own==50 &&
            worst[0].Third.Total==200 && worst[0].Unmarked==50 && worst[1].GC==1 && worst[1].First.Name=="save");
        var report=f.Report();
        Check(report.Contains("median 10.00 worst 1% 40.20 worst 0.1% 250.00") && report.Contains("2/2/2/1"));
        Console.WriteLine("D98 "+string.Join(" | ",report.Split('\n').Take(3)));
        var actual=new FrameLedger();
        void Loop(){
            for(int i=0;i<50000;i++){
                using(actual.Mark("draw")){using(actual.Mark("type")){}}
                actual.Frame(25,0,"desk");
            }
        }
        Loop();
        var start=Stopwatch.GetTimestamp();
        long before=GC.GetAllocatedBytesForCurrentThread();
        Loop();
        long bytes=GC.GetAllocatedBytesForCurrentThread()-before;
        double ms=Stopwatch.GetElapsedTime(start).TotalMilliseconds/50000;
        Check(bytes==0);
        Console.WriteLine($"D98 {bytes} bytes {ms:F6} ms/frame");
        f.Enable(false);
        using(f.Mark("ignore"))clock+=300;
        f.Frame(500,0,"pause");
        Check(f.Report()==report);
    }
}
