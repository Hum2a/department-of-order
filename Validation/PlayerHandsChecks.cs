using System.Text.RegularExpressions;
using System.Text.Json;
using Veyr;
using Action=Veyr.PlayerHandsPlan.Action;
static class PlayerHandsChecks
{
    public static void Run()
    {
        void Require(bool ok,string message){if(!ok)throw new Exception("D68 "+message);}
        // Every current authored target (including ternary check/vale and runtime Carbon) must have an explicit mapping.
        var ids=new HashSet<string>();
        // Match literal calls independently, not the Spot declaration.
        foreach(string file in Directory.GetFiles("Assets/DepartmentOfOrder/Editor","*.cs"))
        foreach(Match match in Regex.Matches(File.ReadAllText(file),"\\bSpot\\(\"([a-z]+)\""))
            ids.Add(match.Groups[1].Value);
        foreach(string file in Directory.GetFiles("Assets/DepartmentOfOrder/Editor","*.cs"))
        foreach(Match m in Regex.Matches(File.ReadAllText(file),"Spot\\(office\\?\"([a-z]+)\":\"([a-z]+)\""))
        {ids.Add(m.Groups[1].Value);ids.Add(m.Groups[2].Value);}
        foreach(Match match in Regex.Matches(File.ReadAllText("Assets/DepartmentOfOrder/Gameplay/Carbon.cs"),"\\.id=\"([a-z]+)\""))
            ids.Add(match.Groups[1].Value);
        var expected="door back up ride check desk ledger carbon post ticker decree stone pot bell shelf window source oren vale".Split(' ');
        Require(expected.All(ids.Contains)&&ids.IsSubsetOf(expected.Append("biscuit")),"target coverage: "+string.Join(", ",ids));
        foreach(string id in ids)for(int a=1;a<=6;a++)
            Require(PlayerHandsPlan.TryTarget(id,a,out _),"unmapped target "+id);
        Require(PlayerHandsPlan.ForTarget("biscuit",2)==Action.Biscuit,"biscuit hook");
        Require(PlayerHandsPlan.ForTarget("back",4)==Action.Lift&&PlayerHandsPlan.ForTarget("back",2)==Action.Door,"back depends on area");
        var draw=new PlayerHandsPlan.Drawing();int max=0,maxPieces=0,samples=0;
        foreach(float ratio in new[]{16f/9,16f/10,21f/9,4f/3})
        foreach(bool page in new[]{false,true})
        foreach(Action action in Enum.GetValues<Action>().Where(a=>a!=Action.None))
        foreach(int grade in new[]{0,1,2})
        foreach(bool ink in new[]{false,true})
        {
            Require(PlayerHandsPlan.Duration(action)>=.3f&&PlayerHandsPlan.Duration(action)<=.8f,"duration");
            var area=PlayerHandsPlan.Layout(ratio,page);
            Require(area.Left>=(page?1185:906)&&area.Bottom<=(page?620:642),"safe lanes");
            for(int k=1;k<100;k++)
            {
                draw.Draw(action,grade,ink,k*.01f,area);
                Require(draw.Count>0&&draw.Count*2<=PlayerHandsPlan.TriangleCap,"face budget");
                max=Math.Max(max,draw.Count*2);maxPieces=Math.Max(maxPieces,draw.Pieces);samples++;
                float foot=0;
                for(int i=0;i<draw.Count;i++)
                {
                    var f=draw[i];
                    foreach(var v in new[]{f.A,f.B,f.C,f.D})
                    {
                        foot=Math.Max(foot,v.Y);
                        // Below the strip only the sleeve remains, and it may not reach the page beside it.
                        bool sleeve=page&&v.Y>area.Bottom;
                        Require(float.IsFinite(v.X)&&float.IsFinite(v.Y)&&v.X>=area.Left-(sleeve?60:0)&&v.Y>=area.Top&&(sleeve||v.X<=area.Right&&v.Y<=area.Bottom),"outside protected margin "+v+" "+action+" "+k);
                    }
                }
                if(page&&k is >20 and <70)Require(foot>=360+area.Height/2,"sleeve ends in mid-air at "+foot);
            }
            draw.Draw(action,grade,ink,0,area);Require(draw.Count==0,"starts hidden");
            draw.Draw(action,grade,ink,1,area);Require(draw.Count==0,"finishes hidden");
        }
        Console.WriteLine($"PASS D68 {ids.Count} target IDs in six areas, {samples} projected action/rank/time/screen samples, {max} triangles and {maxPieces} pieces peak");
        // Optional proof data from the actual runtime projection, emitted only by the explicit local opt-in.
        if(Environment.GetEnvironmentVariable("VEYR_D68_PROOF")=="1")
        {
            var rows=new List<object>();
            void Sample(Action a,int rank,bool ink,float t,bool page)
            {
                var frame=PlayerHandsPlan.Layout(16f/9,page);draw.Draw(a,rank,ink,t,frame);
                var faces=Enumerable.Range(0,draw.Count).Select(i=>{
                    var f=draw[i];return new {points=new[]{f.A.X,f.A.Y,f.B.X,f.B.Y,f.C.X,f.C.Y,f.D.X,f.D.Y},colour=f.Colour};
                }).ToArray();
                rows.Add(new {action=a.ToString(),rank,ink,time=t,page,faces});
            }
            foreach(Action a in Enum.GetValues<Action>().Where(a=>a!=Action.None))
                foreach(float t in new[]{.14f,.45f,.85f})Sample(a,0,false,t,false);
            foreach(int rank in new[]{0,1,2})Sample(Action.Stamp,rank,rank==0,.49f,false);
            foreach(Action a in new[]{Action.Stamp,Action.Telephone,Action.Bulletin})Sample(a,2,false,.48f,true);
            Directory.CreateDirectory("Builds/D68");
            File.WriteAllText("Builds/D68/hands-proof.json",JsonSerializer.Serialize(rows));
        }
    }
}
