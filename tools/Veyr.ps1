[CmdletBinding()]
param(
    [ValidateSet('Preflight','Generate','EditMode','PlayMode','Build','Review','Hands','Mishaps','Soak','Package','ExtractReview','Framing','Storyboard','People','City','Streets','Probe','Reel','Smooth','Check')]
    [string]$Action = 'Check',
    [string]$EditorPath,
    [ValidateSet(720,1080)][int]$Height = 1080,
    # For Probe: compare picture settings, and pick a graphics chip by number and part of its name, as in 1:Radeon.
    [switch]$Looks,
    [switch]$Pauses,
    [switch]$Endings,
    [switch]$Sound,
    # For Smooth: a real window. -Full uses the whole screen, -Low the Low picture setting.
    [switch]$Full,
    [string]$Extra = '',
    # The checks draw off-screen. This plays Review in a real window instead, as a player would see it.
    [switch]$Window,
    [switch]$Low,
    [string]$Gpu = '',
    # For Reel: where ffmpeg.exe is, and which scenes to film. Empty films them all.
    [string]$Ffmpeg = '',
    [string]$Scenes = ''
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
Set-Location $root
# The content rules need only the .NET 8 SDK. They run before anything looks for Unity.
if ($Action -eq 'Check') {
    $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
    dotnet run --project Validation/Verify.csproj
    if ($LASTEXITCODE) { throw 'Core validation failed' }
    return
}
$pin = (Get-Content ProjectSettings/ProjectVersion.txt -First 1).Split(' ')[1]
if (!$EditorPath) { $EditorPath = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$pin/Editor/Unity.exe" }
if (!(Test-Path -LiteralPath $EditorPath)) { throw "Unity $pin is missing. Use Hub or pass -EditorPath." }
$actual = (Get-Item -LiteralPath $EditorPath).VersionInfo.ProductVersion.Split('_')[0]
if ($actual -ne $pin) { throw "Expected $pin but found $actual" }
$module = Join-Path (Split-Path $EditorPath) 'Data/PlaybackEngines/WindowsStandaloneSupport/Variations/win64_player_nondevelopment_mono'
if (!(Test-Path -LiteralPath $module)) { throw 'Windows x64 Mono support is missing.' }
$drive = (Get-Item .).PSDrive
if ($drive.Free -lt 5GB) { throw 'Free at least 5 GB before building. A first import can take considerably more.' }
foreach ($f in 'Builds','Logs') { [void][IO.Directory]::CreateDirectory((Join-Path $root $f)) }
$probe = Join-Path $root ("Builds/" + [Guid]::NewGuid())
[IO.File]::WriteAllText($probe,'probe')
[IO.File]::Delete($probe)
$manifest = (Get-Content Packages/manifest.json -Raw | ConvertFrom-Json).dependencies
$lock = (Get-Content Packages/packages-lock.json -Raw | ConvertFrom-Json).dependencies
foreach ($id in $manifest.PSObject.Properties.Name) {
    if ($lock.$id.version -ne $manifest.$id) { throw "Package lock mismatch for $id" }
}
Write-Output "Unity $pin, x64 Mono and package lock present. Preflight builds and launches to test licensing."
$output = Join-Path $root 'Builds/CarbonCopy'
# What an error box says, so a failed launch can be explained.
function Read-VeyrBox([int]$Id) {
    if (!('VeyrBox' -as [type])) { Add-Type @"
using System;using System.Text;using System.Collections.Generic;using System.Runtime.InteropServices;
public static class VeyrBox {
 delegate bool Each(IntPtr h,IntPtr p);
 [DllImport("user32.dll")] static extern bool EnumWindows(Each e,IntPtr p);
 [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr h,Each e,IntPtr p);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint id);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr SendMessageTimeout(IntPtr h,uint m,IntPtr w,StringBuilder l,uint f,uint t,out IntPtr r);
 static string Text(IntPtr h){var b=new StringBuilder(2048);IntPtr r;SendMessageTimeout(h,13,(IntPtr)2048,b,2,500,out r);return b.ToString();}
 public static string Read(int id){var o=new List<string>();EnumWindows((h,p)=>{uint w;GetWindowThreadProcessId(h,out w);if(w==id){o.Add(Text(h));EnumChildWindows(h,(c,q)=>{o.Add(Text(c));return true;},IntPtr.Zero);}return true;},IntPtr.Zero);return string.Join(" | ",o);}
}
"@ }
    [VeyrBox]::Read($Id)
}
function Invoke-VeyrPlayer([string]$Directory,[bool]$Verify) {
    $player = Join-Path $Directory 'DepartmentOfOrder.exe'
    $playerLog = Join-Path $root "Logs/CarbonCopy-$Action-player-$(if ($Full) {'full'} else {$Height}).log"
    $width = if ($Height -eq 720) {1280} else {1920}
    $arguments = @('-screen-fullscreen','0','-screen-width',$width,'-screen-height',$Height,'-logFile',('"' + $playerLog + '"'))
    if ($Verify) { $arguments += @('-veyReview','-batchmode','-force-d3d11'); if (!$Sound -and $Action -ne 'Reel') { $arguments += '-noaudio' } }
    if ($Action -eq 'Smooth') { $arguments = @('-logFile',('"' + $playerLog + '"'),'-veyReview','-veySmooth'); if ($Full) { $arguments += '-veyFull' } else { $arguments += @('-screen-fullscreen','0','-screen-width',$width,'-screen-height',$Height) }; if ($Low) { $arguments += '-veyLow' }; if ($Extra) { $arguments += $Extra.Split(' ') }; if ($Gpu) { $arguments += @('-force-device-index',$Gpu.Split(':')[0]) } }
    if ($Action -eq 'Hands') { $arguments += '-veyHands' }
    if ($Action -eq 'Mishaps') { $arguments += @('-veyHands','-veyMishaps') }
    if ($Action -eq 'Soak') { $arguments += '-veySoak' }
    if ($Action -eq 'City') { $arguments += '-veyCity' }
    if ($Action -eq 'Streets') { $arguments += '-veyStreets'; if ($Extra) { $arguments += $Extra.Split(' ') } }
    if ($Action -eq 'Probe') { $arguments += '-veyProbe'; if ($Looks) { $arguments += '-veyLooks' }; if ($Pauses) { $arguments += '-veyPauses' }; if ($Endings) { $arguments += '-veyEndings' }; if ($Gpu) { $arguments += @('-force-device-index',$Gpu.Split(':')[0]) } }
    if ($Action -eq 'Reel') { if (!(Test-Path -LiteralPath $Ffmpeg)) { throw 'Reel needs -Ffmpeg <path to ffmpeg.exe>' }; $arguments += @('-veyReel',('"' + $Ffmpeg + '"')); if ($Scenes) { $arguments += $Scenes } }
    if ($Extra -and $Action -in 'Review','Soak','Probe') { $arguments += $Extra.Split(' ') }
    if ($Window) { $arguments = @($arguments | Where-Object { $_ -ne '-batchmode' }) }
    $style = if ($Window -or $Action -eq 'Smooth') {'Normal'} else {'Hidden'}
    $process = Start-Process -FilePath $player -WindowStyle $style -WorkingDirectory $Directory -ArgumentList $arguments -PassThru
    # Windows trims the working set when memory is short. Compare builds by private memory.
    $peak = 0; $private = 0; $passes = 0
    while (!$process.HasExited) {
        $process.Refresh()
        $peak = [math]::Max([long]$peak,[long]$process.WorkingSet64)
        $private = [math]::Max([long]$private,[long]$process.PrivateMemorySize64)
        if (((Get-Date) - $process.StartTime).TotalMinutes -gt $(if ($Window -or $Action -in 'Soak','Streets') {20} else {10})) { Stop-Process -Id $process.Id -Force; throw "Player timed out and was stopped. Inspect $playerLog" }
        if ($process.MainWindowTitle -eq 'Fatal error') { $said = Read-VeyrBox $process.Id; Stop-Process -Id $process.Id -Force; throw "The game stopped with an error box: $said" }
        # Seen once: a player that hung as it opened and never wrote a line.
        if (((Get-Date) - $process.StartTime).TotalSeconds -gt 90 -and !((Test-Path $playerLog) -and (Get-Item $playerLog).LastWriteTime -ge $process.StartTime)) {
            # What was it waiting for? This happens about once in ten launches and has never been explained.
            $process.Refresh(); "HUNG cpu $($process.TotalProcessorTime.TotalSeconds) s, window '$($process.MainWindowTitle)', $([int]($process.WorkingSet64/1MB)) MB" | Out-Host
            $process.Threads | Group-Object ThreadState,WaitReason | ForEach-Object { "  threads $($_.Count) $($_.Name)" } | Out-Host
            ($process.Modules | ForEach-Object ModuleName) -join ' ' | Out-Host
            Stop-Process -Id $process.Id -Force; throw "The game hung as it opened and wrote no log. Run this step again" }
        # A run that has thrown never finishes. Do not sit out the clock.
        if ((++$passes % 30) -eq 0 -and $Verify -and (Test-Path $playerLog) -and (Select-String 'Exception:' $playerLog -Quiet -ErrorAction SilentlyContinue)) { Stop-Process -Id $process.Id -Force; throw "The game threw an exception and was stopped. Inspect $playerLog" }
        Start-Sleep -Milliseconds 300
    }
    if ($Gpu -and !(Select-String ('Renderer:.*' + $Gpu.Split(':')[1]) $playerLog -Quiet)) { throw "Wrong graphics chip. Wanted $Gpu, got $((Select-String 'Renderer:' $playerLog | Select-Object -First 1).Line)" }
    $marker = if ($Verify) {'DOO FINISH'} else {'DOO preflight frame 60'}
    if ($process.ExitCode -or !(Select-String $marker $playerLog -Quiet) -or (Select-String 'Exception:|DOO FAIL' $playerLog -Quiet)) {
        throw "Inspect the private player log in Logs. Exit $($process.ExitCode)"
    }
    (Select-String '^DOO ' $playerLog).Line
    "Peak working set $([math]::Round($peak/1MB,1)) MiB, peak private $([math]::Round($private/1MB,1)) MiB" | Tee-Object -FilePath "$playerLog.mem"
}
if ($Action -in 'Review','Hands','Mishaps','Soak','City','Streets','Probe','Reel','Smooth') { Invoke-VeyrPlayer $output $true; return }
if ($Action -in 'Package','ExtractReview') {
    $commit = (Get-Content Builds/CarbonCopy/source.txt -Raw).Trim()
    if ($commit -notmatch '^[0-9a-f]{40}$') { throw 'Rebuild with the launcher from a clean source commit.' }
    $name = "DepartmentOfOrder-0.8.2-$($commit.Substring(0,10))-win64"
    $zip = Join-Path $root "Builds/$name.zip"
    $stage = Join-Path $root "Builds/$name"
    if ($Action -eq 'ExtractReview') {
        # Verify every file against the local staging tree before running the extracted player.
        $clean = Join-Path $root ("Builds/Verify-" + $commit.Substring(0,10) + "-" + [Guid]::NewGuid().ToString('N').Substring(0,8))
        if ((Test-Path -LiteralPath $clean) -or !(Test-Path -LiteralPath "$stage/source.txt") -or !(Test-Path -LiteralPath $zip)) {
            throw 'Expected the matching package and staging tree and an unused verification directory.'
        }
        if ((Get-Content -LiteralPath "$stage/source.txt" -Raw).Trim() -ne $commit) { throw 'Staging revision mismatch.' }
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        [IO.Compression.ZipFile]::ExtractToDirectory($zip,$clean)
        $expected = @(Get-ChildItem -LiteralPath $stage -File -Recurse -Force)
        $actual = @(Get-ChildItem -LiteralPath $clean -File -Recurse -Force)
        if ($actual.Count -ne $expected.Count) { throw 'Unexpected package contents.' }
        foreach ($file in $expected) {
            $path = Join-Path $clean $file.FullName.Substring($stage.Length+1)
            if ((Get-FileHash -LiteralPath $file.FullName).Hash -ne (Get-FileHash -LiteralPath $path).Hash) {
                throw "Package file mismatch for $($file.Name)"
            }
        }
        node tools/collect-notices.js --check "$clean/Third-Party-Notices"
        if ($LASTEXITCODE) { throw 'The extracted notices are incomplete.' }
        "Verified $($expected.Count) files by SHA-256 in Builds/$(Split-Path $clean -Leaf)"
        Invoke-VeyrPlayer $clean $true
        return
    }
    if (Test-Path (Join-Path $output 'VeyrSpeech.dll')) { throw 'Rebuild. This folder still holds the old speech library.' }
    if ((Test-Path $zip) -or (Test-Path $stage)) { throw "Package exists for this revision." }
    node tools/collect-notices.js
    if ($LASTEXITCODE) { throw 'The third-party notices are incomplete.' }
    [void][IO.Directory]::CreateDirectory($stage)
    Get-ChildItem $output | Where-Object { $_.Name -notmatch 'DoNotShip|BurstDebug|^Evidence-|BackUpThisFolder' } |
        Copy-Item -Destination $stage -Recurse
    Copy-Item docs/PLAY.md,docs/ART-LICENSES.md -Destination $stage
    Copy-Item Builds/Notices -Destination "$stage/Third-Party-Notices" -Recurse
    node tools/private-paths.js $stage --check
    if ($LASTEXITCODE) { throw 'The package holds a private folder path.' }
    node tools/check-notices.js $stage
    if ($LASTEXITCODE) { throw 'A packaged file has no notice.' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($stage,$zip)
    Get-FileHash $zip,(Join-Path $stage 'DepartmentOfOrder.exe') | Format-List
    return
}
if (Test-Path -LiteralPath Temp/UnityLockfile) {
    # A failed batch compile can leave an empty marker. Let Unity reclaim it only
    # when no Editor is running and the file can be opened exclusively.
    if (Get-Process -Name Unity -ErrorAction SilentlyContinue) { throw 'An Editor is running. Check which project it owns before continuing.' }
    try {
        $markerPath = (Resolve-Path -LiteralPath Temp/UnityLockfile).Path
        $stream = [IO.File]::Open($markerPath, 'Open', 'Read', 'None')
        try { if ($stream.Length) { throw 'Non-empty marker' } } finally { $stream.Dispose() }
    } catch { throw 'The project lock is in use or cannot be checked.' }
    Write-Output 'Empty, unlocked marker found after Editor exit. Unity will check the project lock.'
}
$guard = [Threading.Mutex]::new($false,'Local\VeyrUnitySlot')
if (!$guard.WaitOne(0)) { throw 'Another Veyr editor task is running.' }
try {
    $log = Join-Path $root "Logs/CarbonCopy-$Action.log"
    $arguments = @('-batchmode','-projectPath',('"' + $root + '"'),'-buildTarget','Win64','-logFile',('"' + $log + '"'))
    if ($Action -in 'EditMode','PlayMode') {
        $xml = Join-Path $root "Logs/CarbonCopy-$Action.xml"
        $arguments += @('-runTests','-testPlatform',$Action,'-testResults',('"' + $xml + '"'))
    } else {
        $method = @{Generate='WorldBuilder.Generate';Build='BuildRunner.BuildWindows';Preflight='BuildRunner.Blank';Framing='FramingCheck.Run';Storyboard='Storyboard.Run';People='WorldBuilder.RebuildPeople'}[$Action]
        $arguments += @('-quit','-executeMethod',"DepartmentOfOrder.Editor.$method")
    }
    $process = Start-Process -FilePath $EditorPath -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
    (Select-String '^DOO |^\[(FAIL|BLOCKED|D57-REPORT)\]|error CS[0-9]+|warning CS[0-9]+|^Build completed' $log).Line |
        Where-Object { $_ } | ForEach-Object { $_.Replace($root,'<project>').Replace($root.Replace('\','/'),'<project>') } |
        Tee-Object -FilePath "$log.summary"
    if ($process.ExitCode) { throw "Unity exit $($process.ExitCode). Review private Logs/CarbonCopy-$Action.log and Hub activation." }
    if ($xml) {
        $suite = ([xml](Get-Content $xml -Raw)).'test-run'
        if ($suite.result -ne 'Passed' -or [int]$suite.passed -lt 1) { throw 'No passing suite.' }
        Write-Output "$($suite.passed) passed."
    }
    if ($Action -eq 'Preflight') { Invoke-VeyrPlayer (Join-Path $root 'Builds/Preflight') $false }
    if ($Action -eq 'Build') {
        # Builds before the gibberish voices left a Windows speech library in this folder.
        $old = Join-Path $output 'VeyrSpeech.dll'
        if (Test-Path -LiteralPath $old) { [IO.File]::Delete($old) }
        $revision = git rev-parse HEAD
        if (git status --porcelain -- Assets Packages ProjectSettings) { $revision += '-dirty' }
        Set-Content Builds/CarbonCopy/source.txt $revision
        node tools/private-paths.js $output
        if ($LASTEXITCODE) { throw 'The build holds a private folder path.' }
    }
} finally {
    $guard.ReleaseMutex()
    $guard.Dispose()
}
