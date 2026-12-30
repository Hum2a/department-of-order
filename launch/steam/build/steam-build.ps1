<#
Gets a checked package ready for Steam, and uploads it only when told to.

Prepare and check, nothing leaves this PC:
  .\launch\steam\build\steam-build.ps1 -Package Builds\<package folder> -AppId <app> -DepotId <depot>
Rehearse with Steam (signs in, lists the files, uploads nothing):
  add  -SteamCmd <path to steamcmd.exe> -Account <builder account>
Upload:
  add  -Upload

steamcmd asks for the password and the Steam Guard code itself. Never put either in this file or on the command line.
An uploaded build reaches nobody until it is set live by hand in Steamworks.
#>
param(
    [Parameter(Mandatory)][string]$Package,
    [Parameter(Mandatory)][ValidateRange(1,4294967295)][long]$AppId,
    [Parameter(Mandatory)][ValidateRange(1,4294967295)][long]$DepotId,
    [string]$SteamCmd,
    [ValidatePattern('^[A-Za-z0-9_]*$')][string]$Account,
    [switch]$Upload
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot\..\..\..").Path
$from = (Resolve-Path -LiteralPath $Package).Path.TrimEnd('\')
$stop = { param($why) throw "Not ready for Steam: $why" }

foreach ($need in 'DepartmentOfOrder.exe','DepartmentOfOrder_Data','UnityPlayer.dll','MonoBleedingEdge','D3D12','source.txt','Third-Party-Notices') {
    if (!(Test-Path -LiteralPath "$from\$need")) { & $stop "$need is missing from the package" }
}
$commit = (Get-Content -LiteralPath "$from\source.txt" -Raw).Trim()
if ($commit -notmatch '^[0-9a-f]{40}$') { & $stop 'source.txt does not name a commit' }
$files = @(Get-ChildItem -LiteralPath $from -Recurse -File -Force)
$private = @($files | Where-Object { $_.FullName.Substring($from.Length) -match 'DoNotShip|DontShipIt|BackUpThisFolder|BurstDebug|\\Evidence-|\.pdb$|\.log$|\\campaign-|\\citations\.json$|play-log-|steam_appid\.txt$' })
if ($private) { & $stop ('private files in the package: ' + (($private | Select-Object -First 5 -ExpandProperty Name) -join ', ')) }
# PLAY.md tells testers to unpack a private ZIP, so the Steam copy leaves it out.
$skip = @('PLAY.md')
$ship = @($files | Where-Object { $_.FullName.Substring($from.Length+1) -notin $skip })

$out = "$root\Builds\Steam\$AppId"
[void](New-Item -ItemType Directory -Force "$out\output")
$preview = if ($Upload) {0} else {1}
$excluded = ($skip | ForEach-Object { "      `"FileExclusion`" `"$_`"" }) -join "`r`n"
$vdf = @"
"AppBuild"
{
  "AppID" "$AppId"
  "Desc" "$($commit.Substring(0,10))"
  "Preview" "$preview"
  "ContentRoot" "$from\"
  "BuildOutput" "$out\output\"
  "Depots"
  {
    "$DepotId"
    {
      "FileMapping"
      {
        "LocalPath" "*"
        "DepotPath" "."
        "Recursive" "1"
      }
$excluded
    }
  }
}
"@
$script = "$out\app_build_$AppId.vdf"
[IO.File]::WriteAllText($script,$vdf,(New-Object Text.UTF8Encoding($false)))
"Ready: $($ship.Count) files, $([math]::Round(($ship | Measure-Object Length -Sum).Sum/1MB,1)) MB, from commit $($commit.Substring(0,10))"
"Build file: $script"
if (!$SteamCmd) { 'Nothing was sent. Add -SteamCmd and -Account to rehearse, then -Upload to send it.'; return }
if (!$Account) { & $stop 'name the builder account with -Account' }
if (!(Test-Path -LiteralPath $SteamCmd)) { & $stop 'steamcmd.exe is not at that path' }
if ($Upload) { "UPLOADING to app $AppId, depot $DepotId." } else { 'Rehearsal only. Nothing will be uploaded.' }
& $SteamCmd +login $Account +run_app_build $script +quit
if ($LASTEXITCODE) { throw "steamcmd stopped with code $LASTEXITCODE. Read the logs in $out\output" }
