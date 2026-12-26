# Compile project-owned source with an existing desktop C++ workload. No installer or download.
[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$OutputFolder)
$ErrorActionPreference = 'Stop'
$cpp = Join-Path $PSScriptRoot 'VeyrSpeech.cpp'
$tools = Get-ChildItem "$env:ProgramFiles\Microsoft Visual Studio\*\*\VC\Tools\MSVC\*" -Directory -ErrorAction SilentlyContinue |
    Where-Object { Test-Path (Join-Path $_.FullName 'bin\Hostx64\x64\cl.exe') } | Sort-Object Name -Descending | Select-Object -First 1
$kits = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10'
$kit = Get-ChildItem "$kits\Include\*" -Directory -ErrorAction SilentlyContinue |
    Where-Object { Test-Path (Join-Path $_.FullName 'um\sapi.h') } | Sort-Object Name -Descending | Select-Object -First 1
$dest = Join-Path $OutputFolder 'VeyrSpeech.dll'
if (!$tools -or !$kit) {
    if(Test-Path $dest){throw 'A previous speech DLL is present. Use a fresh output folder.'}
    Write-Warning 'No optional C++ toolchain. Using the text-only player.'
    return
}
$work = Join-Path (Split-Path $PSScriptRoot -Parent) 'Logs\Speech'
[void][IO.Directory]::CreateDirectory($work)
[void][IO.Directory]::CreateDirectory($OutputFolder)
$vc = $tools.FullName
$compiler = Join-Path $vc 'bin\Hostx64\x64\cl.exe'
$inc = $kit.FullName
$lib = Join-Path $kits "Lib\$($kit.Name)"
$arguments = @('/nologo','/std:c++17','/MT','/W4','/O2','/LD','/EHsc','/DUNICODE','/D_UNICODE',
    "/I$vc\include","/I$inc\um","/I$inc\shared","/I$inc\ucrt","/I$inc\winrt",
    "/Fo$work\VeyrSpeech.obj",$cpp,'/link',"/OUT:$dest","/IMPLIB:$work\VeyrSpeech.lib",
    "/LIBPATH:$vc\lib\x64","/LIBPATH:$lib\um\x64","/LIBPATH:$lib\ucrt\x64",
    'ole32.lib','uuid.lib','sapi.lib')
& $compiler @arguments
if($LASTEXITCODE -or !(Test-Path $dest)){throw 'Speech bridge build failed.'}
Write-Output 'DOO Windows speech bridge built from project source'
