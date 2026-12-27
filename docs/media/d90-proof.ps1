# Source-only named-cast proof. No Unity, image generator or network package source.
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '../..')
$src='docs/media/d67-acting-proof'
$out='Builds/D90/Study'
New-Item -ItemType Directory -Force $out | Out-Null
foreach($f in 'Stubs.cs','LifeStudy.csproj'){Copy-Item "$src/$f" "$out/$f" -Force}
Copy-Item docs/media/d90-proof/Program.cs "$out/Program.cs" -Force
foreach($f in 'Expression.cs','CastDesign.cs','CastFace.cs','CastEndingPlan.cs','CastEndingGrip.cs'){Copy-Item "Assets/DepartmentOfOrder/World/$f" "$out/$f" -Force}
function Method([string]$path,[string]$name){
    $s=Get-Content $path -Raw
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
  $s=Get-Content "$src/$n.template" -Raw
  foreach($key in $maps[$n].Keys){$m=Method $maps[$n][$key] $key;if($key -eq 'Pose'){$m=$m -replace '^void','public void'};$s=$s.Replace("/*METHOD:$key*/",$m)}
  if($n -eq 'Geometry.cs'){$extra='';foreach($key in 'EndingHead','EndingCoat','EndingLimbs'){$extra+=(Method "$editor/EndingPaper.cs" $key)+"`n"};$s=$s.Replace('public void Form(', $extra+'public void Form(')}
  [IO.File]::WriteAllText((Join-Path (Get-Location) "$out/$n"),$s)
}
dotnet run --project "$out/LifeStudy.csproj" --property:RestoreSources="$(Get-Location)/$out" --no-launch-profile
if($LASTEXITCODE -ne 0){exit $LASTEXITCODE}
exit $LASTEXITCODE
