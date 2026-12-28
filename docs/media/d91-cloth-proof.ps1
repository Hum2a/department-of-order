param([switch]$Before)
# D91 source-only gait geometry; no Unity/downloads.
$ErrorActionPreference='Stop'
Set-Location (Join-Path $PSScriptRoot '../..')
$src='docs/media/d67-acting-proof'
$out=if($Before){'Builds/D91/Before'}else{'Builds/D91/After'}
New-Item -ItemType Directory -Force $out | Out-Null
foreach($f in 'Stubs.cs','LifeStudy.csproj'){Copy-Item "$src/$f" "$out/$f" -Force}
Copy-Item docs/media/d91-cloth-proof/Program.cs "$out/Program.cs" -Force
function Source([string]$path){if($Before){$s=git show "53dbb17:$path";if($LASTEXITCODE -ne 0){throw "Baseline missing $path"};return ($s -join "`n")}else{return (Get-Content $path -Raw)}}
foreach($f in 'Expression.cs','CastDesign.cs','CastFace.cs','CastCrowdPlan.cs','CastRankPlan.cs','CastRankPose.cs'){[IO.File]::WriteAllText((Join-Path (Get-Location) "$out/$f"),(Source "Assets/DepartmentOfOrder/World/$f"))}
function Method([string]$path,[string]$name){
    $s=Source $path
    $m=[regex]::Match($s,'(?:public\s+)?(?:static\s+)?void\s+'+[regex]::Escape($name)+'\s*\(')
    if(!$m.Success){throw "Method not found $name"}
    $open=$s.IndexOf('{',$m.Index);$depth=1;$end=$open+1
    while($depth -gt 0 -and $end -lt $s.Length){if($s[$end] -eq '{'){$depth++}elseif($s[$end] -eq '}'){$depth--};$end++}
    if($depth -ne 0){throw "Unclosed method $name"}
    $s.Substring($m.Index,$end-$m.Index)
}
$editor='Assets/DepartmentOfOrder/Editor';$world='Assets/DepartmentOfOrder/World'
$maps=@{
 'Geometry.cs'=@{'ShapeHead'="$editor/OtherPaper.cs";'Loop'="$editor/OtherPaper.cs";'ShapeCoat'="$editor/OtherUniforms.cs";'ShapeTails'="$editor/OtherUniforms.cs";'OtherLimbs'="$editor/OtherUniforms.cs";'PropsInHand'="$editor/OtherUniforms.cs"};
 'PairCut.cs'=@{'Head'="$editor/CharacterHeads.cs";'Chignon'="$editor/CharacterHeads.cs";'Spectacles'="$editor/CharacterHeads.cs";'Jacket'="$editor/CounterUniforms.cs";'Cardigan'="$editor/CounterUniforms.cs";'Slip'="$editor/CounterUniforms.cs";'Limbs'="$editor/CounterUniforms.cs";'Pose'="$world/CounterAct.cs";'Plant'="$world/Citizen.cs"};
 'CastAct.cs'=@{'Plant'="$world/CastAct.cs";'StandLeg'="$world/CastAct.cs";'Pose'="$world/CastAct.cs"}
}
foreach($n in $maps.Keys){
  $s=Get-Content "$src/$n.template" -Raw; if($Before){$s=$s.Replace(',wornSmile:wornSmile','')}
  foreach($key in $maps[$n].Keys){$m=Method $maps[$n][$key] $key;if($key -eq 'Pose'){$m=$m -replace '^void','public void'};if($key -eq 'Plant' -and $n -eq 'PairCut.cs'){$m=$m -replace '^static void','public static void'};$s=$s.Replace("/*METHOD:$key*/",$m)}
  if($n -eq 'Geometry.cs'){$s=$s.Replace('public Citizen Person=>c;','public Citizen Person=>c;public CastAct Actor;').Replace('var performer=new CastAct{style=p.Style,expression=mood};','var performer=new CastAct{style=p.Style,expression=mood};Actor=performer;')}
  if($n -eq 'PairCut.cs'){$s=$s.Replace('float headBeat,focus,breath;','float headBeat,focus;public float breath;')}
  if($n -eq 'CastAct.cs'){$s=$s.Replace('float turnAim,headAim,breath;','float turnAim,headAim;public float breath;')}
  [IO.File]::WriteAllText((Join-Path (Get-Location) "$out/$n"),$s)
}
# D64 exact crowd methods and the shared shoe, in a separate class.
$tailor=Source "$editor/CutPaper.cs"
$ringStart=$tailor.IndexOf('readonly struct Ring');$ring=$tailor.Substring($ringStart,$tailor.IndexOf('sealed partial class CutPaper',$ringStart)-$ringStart)
$methodsStart=$tailor.IndexOf('void Vertex(');$methods=$tailor.Substring($methodsStart,$tailor.IndexOf('MeshFilter Fit(',$methodsStart)-$methodsStart)
$prefix=@'
using UnityEngine;
using Veyr;
namespace DepartmentOfOrder.Editor {public static class CrowdStudy {
'@
$middle=@'
public sealed class Cut {
 readonly CastCrowdPlan.Cut cut; public CastCrowdRig rig=new(); readonly Citizen c=new();
 readonly List<Vector3> v=new(); readonly List<int> tri=new(); readonly List<Vector2> uv=new();
 public List<Transform> bones=new(); public Citizen Person=>c; public int total; public CrowdActor Actor;
 public Cut(int id){cut=CastCrowdPlan.Of(id);rig.id=id;rig.transform=c.transform;}
 static Vector3 P(float x,float y,float z)=>new(x,y,z);
 Transform Joint(Transform parent,string key,float x=0,float y=0,float z=0){var t=new Transform{name=key,parent=parent,localPosition=P(x,y,z)*.001f};bones.Add(t);return t;}
 void Stitch(Transform t){var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);m.RecalculateNormals();t.surfaces.Add(m);total+=m.tri.Count/3;v.Clear();tri.Clear();uv.Clear();}
'@
$crowd=Source "$editor/OtherCrowd.cs";$start=$crowd.IndexOf('void CrowdHead()');$body=$crowd.Substring($start,$crowd.IndexOf('void SharedShoe(',$start)-$start)
$shoe=$crowd.Substring($crowd.IndexOf('void SharedShoe('));$shoeStart=$shoe.IndexOf('Loft(0,8,');$shoeShape=$shoe.Substring($shoeStart,$shoe.IndexOf(';',$shoeStart)-$shoeStart+1)
$ending=@'
 public void Form(){rig.coat=Joint(rig.transform,"Coat");rig.head=Joint(rig.coat,"Head",0,cut.HeadY,0);CrowdHead();CrowdBody();CrowdLimbs(-1);CrowdLimbs(1);rig.Bind(c);Actor=new CrowdActor{Variant=cut.Id,family=cut.Family,rig=rig};Actor.Plant(0,0,c);Actor.Pose(c,0,0,0,0,0,0);if(total>3800)throw new Exception("D64 budget exceeded "+cut.Name+" "+total);}
 } } }
namespace Veyr {public class CastCrowdRig {public int id;public Transform transform,coat,head,left,right,shinL,shinR,footL,footR,armL,armR,handL,handR,eyes;
 public void Bind(Citizen c){c.coat=coat;c.head=head;c.left=left;c.right=right;c.shinL=shinL;c.shinR=shinR;c.footL=footL;c.footR=footR;c.armL=armL;c.armR=armR;c.handL=handL;c.handR=handR;}}}
'@
[IO.File]::WriteAllText((Join-Path (Get-Location) "$out/CrowdGeometry.cs"),$prefix+$ring+$middle+$methods+$body+'void SharedShoe(Transform shoe){'+$shoeShape+'Stitch(shoe);}'+$ending)
$actor=Source "$world/CastCrowdAct.cs";$a=$actor.IndexOf('public void Plant(');$b=$actor.IndexOf('public void Rest(',$a);$plant=$actor.Substring($a,$b-$a);$pose=$actor.Substring($actor.IndexOf('static Quaternion Turn(')).Replace('void Pose(','public void Pose(')
[IO.File]::WriteAllText((Join-Path (Get-Location) "$out/CrowdActor.cs"),"using UnityEngine;`nnamespace Veyr { public class CrowdActor {public int Variant,family; public CastCrowdRig rig; bool rankConfigured,rankActive,dissenter; int rank; float rankAge; CastRankPlan.Mood mood; CastRankPlan.Reaction reaction; readonly CastRankPlan.Encounter rankEncounter=new();`n"+$plant+$pose)
$s=Get-Content "$out/Stubs.cs" -Raw;$s=$s.Replace('public bool onAir;','public bool onAir,calm;');[IO.File]::WriteAllText((Join-Path (Get-Location) "$out/Stubs.cs"),$s)
Copy-Item Assets/DepartmentOfOrder/World/CastHemPlan.cs "$out/CastHemPlan.cs" -Force
$env:DOTNET_PROCESSOR_COUNT=2
dotnet run --project "$out/LifeStudy.csproj" --property:RestoreSources="$(Get-Location)/$out" --no-launch-profile -- $(if($Before){'before'}else{'after'})
exit $LASTEXITCODE
