# Rebuild a software-only image from current crowd geometry and pose.
# Windows .NET 8/WPF. No Unity process, external assets or game build.
$ErrorActionPreference='Stop'
$env:DOTNET_PROCESSOR_COUNT=2
$repo=(Resolve-Path "$PSScriptRoot/../..").Path
Push-Location $repo
try {
 $dst='Builds/D64/SoftwareCrowd'
 New-Item -ItemType Directory -Force $dst | Out-Null
 Copy-Item "$PSScriptRoot/d64-crowd-proof/Stubs.cs","$PSScriptRoot/d64-crowd-proof/Program.cs" $dst
 Copy-Item Assets/DepartmentOfOrder/World/CastCrowdPlan.cs,Assets/DepartmentOfOrder/World/CastRankPlan.cs,Assets/DepartmentOfOrder/World/CastRankPose.cs $dst
 '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0-windows</TargetFramework><UseWPF>true</UseWPF><ImplicitUsings>enable</ImplicitUsings><NuGetAudit>false</NuGetAudit></PropertyGroup></Project>' | Set-Content "$dst/Study.csproj"
 $tailor=[IO.File]::ReadAllText((Resolve-Path 'Assets/DepartmentOfOrder/Editor/CutPaper.cs'))
 $ringStart=$tailor.IndexOf('readonly struct Ring')
 $ring=$tailor.Substring($ringStart,$tailor.IndexOf('sealed partial class CutPaper',$ringStart)-$ringStart)
 $methodsStart=$tailor.IndexOf('void Vertex(')
 $methods=$tailor.Substring($methodsStart,$tailor.IndexOf('MeshFilter Fit(',$methodsStart)-$methodsStart)
 $prefix=@'
using UnityEngine;
using Veyr;
namespace DepartmentOfOrder.Editor {
public static class Study {
'@
 $middle=@'
public sealed class Cut {
 readonly CastCrowdPlan.Cut cut; readonly CastCrowdRig rig=new(); readonly Citizen c=new();
 readonly List<Vector3> v=new(); readonly List<int> tri=new(); readonly List<Vector2> uv=new();
 public List<Transform> bones=new(); public Citizen Person=>c; public int total;
 public Cut(int id){cut=CastCrowdPlan.Of(id);rig.id=id;rig.transform=c.transform;}
 static Vector3 P(float x,float y,float z)=>new(x,y,z);
 Transform Joint(Transform parent,string key,float x=0,float y=0,float z=0){
  var t=new Transform{name=key,parent=parent,localPosition=P(x,y,z)*.001f};bones.Add(t);return t;
 }
 void Stitch(Transform t){var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);m.RecalculateNormals();t.surfaces.Add(m);total+=m.tri.Count/3;v.Clear();tri.Clear();uv.Clear();}
'@
 $crowd=[IO.File]::ReadAllText((Resolve-Path 'Assets/DepartmentOfOrder/Editor/OtherCrowd.cs'))
 $start=$crowd.IndexOf('void CrowdHead()')
 $body=$crowd.Substring($start,$crowd.IndexOf('void SharedShoe(',$start)-$start)
 # Pull the exact shared shoe's authored loft from generator source. Count it
 # once per ankle, not once per shared asset.
 $shoe=$crowd.Substring($crowd.IndexOf('void SharedShoe('))
 $shoeStart=$shoe.IndexOf('Loft(0,8,')
 $shoeShape=$shoe.Substring($shoeStart,$shoe.IndexOf(';',$shoeStart)-$shoeStart+1)
 $ending=@'
 public void Form(float habit=0){
  rig.coat=Joint(rig.transform,"Coat");rig.head=Joint(rig.coat,"Head",0,cut.HeadY,0);
  CrowdHead();CrowdBody();CrowdLimbs(-1);CrowdLimbs(1);rig.Bind(c);
  var actor=new CrowdActor{Variant=cut.Id,family=cut.Family,rig=rig};
  actor.Plant(0,0,c);actor.Pose(c,0,0,0,0,habit,0);
  if(total>3800)throw new Exception("Budget exceeded "+cut.Name+" "+total);
 }
 } } }
namespace Veyr {
public class CastCrowdRig {
 public int id;public Transform transform,coat,head,left,right,shinL,shinR,footL,footR,armL,armR,handL,handR,eyes;
 public void Bind(Citizen c){c.coat=coat;c.head=head;c.left=left;c.right=right;c.shinL=shinL;c.shinR=shinR;c.footL=footL;c.footR=footR;c.armL=armL;c.armR=armR;c.handL=handL;c.handR=handR;}
 }
}
'@
 [IO.File]::WriteAllText((Join-Path (Resolve-Path $dst) 'Geometry.cs'),$prefix+$ring+$middle+$methods+$body+'void SharedShoe(Transform shoe){'+$shoeShape+'Stitch(shoe);}'+$ending)
 $actor=[IO.File]::ReadAllText((Resolve-Path 'Assets/DepartmentOfOrder/World/CastCrowdAct.cs'))
 $a=$actor.IndexOf('public void Plant(');$b=$actor.IndexOf('public void Rest(',$a)
 $plant=$actor.Substring($a,$b-$a)
 $pose=$actor.Substring($actor.IndexOf('static Quaternion Turn(')).Replace('void Pose(','public void Pose(')
 [IO.File]::WriteAllText((Join-Path (Resolve-Path $dst) 'Actor.cs'),"using UnityEngine;`nnamespace Veyr { public class CrowdActor {public int Variant,family; public CastCrowdRig rig; bool rankConfigured,rankActive,dissenter; int rank; float rankAge; CastRankPlan.Mood mood; CastRankPlan.Reaction reaction; readonly CastRankPlan.Encounter rankEncounter=new();`n"+$plant+$pose)
 # Offline restore from empty local folder only.
 dotnet restore "$dst/Study.csproj" --source (Resolve-Path $dst) -p:NuGetAudit=false
 if($LASTEXITCODE -ne 0){throw "offline restore failed"}
 dotnet run --project "$dst/Study.csproj" --no-restore
 if($LASTEXITCODE -ne 0){throw "source study failed"}
}finally{Pop-Location}
