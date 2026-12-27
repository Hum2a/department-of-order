[CmdletBinding()]
param(
    [ValidateSet('Preflight','Generate','EditMode','PlayMode','Build','Review','Hands','Soak','Voiceless','Package','ExtractReview','Check')]
    [string]$Action = 'Check',
    [string]$EditorPath,
    [ValidateSet(720,1080)][int]$Height = 1080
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
function Invoke-VeyrPlayer([string]$Directory,[bool]$Verify) {
    $player = Join-Path $Directory 'DepartmentOfOrder.exe'
    $playerLog = Join-Path $root "Logs/CarbonCopy-$Action-player-$Height.log"
    $width = if ($Height -eq 720) {1280} else {1920}
    $arguments = @('-screen-fullscreen','0','-screen-width',$width,'-screen-height',$Height,'-logFile',('"' + $playerLog + '"'))
    if ($Verify) { $arguments += @('-veyReview','-batchmode','-force-d3d11','-noaudio') }
    if ($Action -eq 'Hands') { $arguments += '-veyHands' }
    if ($Action -eq 'Soak') { $arguments += '-veySoak' }
    if ($Action -eq 'Voiceless') { $arguments += '-veyVoices' }
    $window = 'Hidden'
    $process = Start-Process -FilePath $player -WindowStyle $window -WorkingDirectory $Directory -ArgumentList $arguments -PassThru
    # Windows trims the working set when memory is short. Compare builds by private memory.
    $peak = 0; $private = 0
    while (!$process.HasExited) {
        $process.Refresh()
        $peak = [math]::Max([long]$peak,[long]$process.WorkingSet64)
        $private = [math]::Max([long]$private,[long]$process.PrivateMemorySize64)
        if (((Get-Date) - $process.StartTime).TotalMinutes -gt 10) { throw "Player timed out. Inspect process $($process.Id)." }
        Start-Sleep -Milliseconds 300
    }
    $marker = if ($Verify) {'DOO FINISH'} else {'DOO preflight frame 60'}
    if ($process.ExitCode -or !(Select-String $marker $playerLog -Quiet) -or (Select-String 'Exception:|DOO FAIL' $playerLog -Quiet)) {
        throw "Inspect the private player log in Logs. Exit $($process.ExitCode)"
    }
    (Select-String '^DOO ' $playerLog).Line
    "Peak working set $([math]::Round($peak/1MB,1)) MiB, peak private $([math]::Round($private/1MB,1)) MiB" | Tee-Object -FilePath "$playerLog.mem"
}
if ($Action -eq 'Voiceless') {
    # A copy of the build with a broken speech bridge, then with none. Every line must become murmur.
    $mute = Join-Path $root 'Builds/Voiceless'
    if (Test-Path -LiteralPath $mute) { throw 'Remove or rename Builds/Voiceless first.' }
    Copy-Item -LiteralPath $output -Destination $mute -Recurse
    $bridge = Join-Path $mute 'VeyrSpeech.dll'
    [IO.File]::WriteAllText($bridge,'not a library')
    'Broken bridge'; Invoke-VeyrPlayer $mute $true
    [IO.File]::Delete($bridge)
    'Missing bridge'; Invoke-VeyrPlayer $mute $true
    return
}
if ($Action -in 'Review','Hands','Soak') { Invoke-VeyrPlayer $output $true; return }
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
        "Verified $($expected.Count) files by SHA-256 in Builds/$(Split-Path $clean -Leaf)"
        Invoke-VeyrPlayer $clean $true
        return
    }
    if ((Test-Path $zip) -or (Test-Path $stage)) { throw "Package exists for this revision." }
    [void][IO.Directory]::CreateDirectory($stage)
    Get-ChildItem $output | Where-Object { $_.Name -notmatch 'DoNotShip|BurstDebug|^Evidence-|BackUpThisFolder' } |
        Copy-Item -Destination $stage -Recurse
    Copy-Item docs/PLAY.md,docs/ART-LICENSES.md,docs/NOTICES.md -Destination $stage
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
        $method = @{Generate='WorldBuilder.Generate';Build='BuildRunner.BuildWindows';Preflight='BuildRunner.Blank'}[$Action]
        $arguments += @('-quit','-executeMethod',"DepartmentOfOrder.Editor.$method")
    }
    $process = Start-Process -FilePath $EditorPath -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
    (Select-String '^DOO |error CS[0-9]+|warning CS[0-9]+|^Build completed' $log).Line |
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
        & (Join-Path $PSScriptRoot 'BuildSpeech.ps1') -OutputFolder $output
        $revision = git rev-parse HEAD
        if (git status --porcelain -- Assets Packages ProjectSettings) { $revision += '-dirty' }
        Set-Content Builds/CarbonCopy/source.txt $revision
    }
} finally {
    $guard.ReleaseMutex()
    $guard.Dispose()
}
