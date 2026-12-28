# D66: reuse original geometry/rig extraction from D64, then draw six rank/mood source streets.
$ErrorActionPreference='Stop';$env:DOTNET_PROCESSOR_COUNT=2
$repo=(Resolve-Path "$PSScriptRoot/../..").Path
Push-Location $repo
try {
  & "$PSScriptRoot/d64-crowd-proof.ps1"
  $from='Builds/D64/SoftwareCrowd';$dst='Builds/D66/SoftwareRank'
  New-Item -ItemType Directory -Force $dst|Out-Null
  Copy-Item "$from/Stubs.cs","$from/Geometry.cs","$from/Actor.cs","$from/Study.csproj","$from/CastCrowdPlan.cs","$from/CastRankPlan.cs","$from/CastRankPose.cs" $dst
  Copy-Item "$PSScriptRoot/d66-rank-proof/Program.cs" $dst
  $file=Join-Path $dst 'Geometry.cs';$g=[IO.File]::ReadAllText((Resolve-Path $file))
  $g=$g.Replace('public void Form(float habit=0){',@"
public void FormRank(int grade,CastRankPlan.Mood mood,CastRankPlan.Reaction reaction,float face,float walk,bool dissent){
  rig.coat=Joint(rig.transform,"Coat");rig.head=Joint(rig.coat,"Head",0,cut.HeadY,0);
  CrowdHead();CrowdBody();CrowdLimbs(-1);CrowdLimbs(1);rig.Bind(c);
  var actor=new CrowdActor{Variant=cut.Id,family=cut.Family,rig=rig};
  actor.Plant(.24f,walk,c);
  var pose=CastRankPose.Build(cut,face,walk,.3f*walk,0,0,0,true,grade,mood,reaction,1,.9f,false,dissent);
  Quaternion Turn(CastRankPose.Angles a)=>Quaternion.Euler(a.X,a.Y,a.Z);
  var tilt=Turn(pose.Body);c.coat.localRotation=tilt;
  c.coat.localPosition=Vector3.up*(c.left.localPosition.y-cut.Hip*.001f)+(Vector3.up-tilt*Vector3.up)*(cut.Hip*.001f);
  c.head.localRotation=Turn(pose.Head);c.armL.localRotation=Turn(pose.ArmL);c.armR.localRotation=Turn(pose.ArmR);
  c.handL.localRotation=Turn(pose.ElbowL);c.handR.localRotation=Turn(pose.ElbowR);
  if(rig.eyes)rig.eyes.localScale=new Vector3(1,pose.Eyes,1);
}
public void Form(float habit=0){
"@)
  [IO.File]::WriteAllText((Resolve-Path $file),$g)
  dotnet restore "$dst/Study.csproj" --source (Resolve-Path $dst) -p:NuGetAudit=false
  if($LASTEXITCODE -ne 0){throw "offline restore failed"}
  dotnet run --project "$dst/Study.csproj" --no-restore
  if($LASTEXITCODE -ne 0){throw "rank source study failed"}
}finally{Pop-Location}
