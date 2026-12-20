param([switch]$PlayerOnly,[switch]$CheckDuel)
$ErrorActionPreference='Stop'
$repo=(Resolve-Path "$PSScriptRoot/..").Path
$project=Join-Path $repo "unity"
$d=if ($env:GEO_DATA) { $env:GEO_DATA } else { "D:/data/geoscene" }
$exe=if ($env:GEO_UNITY) { $env:GEO_UNITY } else { 'D:/software/unity/6000.7.1f1/Editor/Unity.exe' }
$env:GEO_DATA=$d
$env:UPM_CACHE_ROOT="$d/cache/upm";$env:TEMP="$d/cache/tmp";$env:TMP=$env:TEMP
if(Get-Process -Name Unity,shinjuku-west -ea Ignore){throw '请先退出 Unity 或当前运行版。'}
$log="$d/logs/opt-$(Get-Date -Format yyyyMMdd-HHmmss).log"
$method=if ($PlayerOnly) {'WestBake.Player'} else {'WestBake.Build'}
$pr=Start-Process $exe -ArgumentList "-batchmode -noaudio -quit -job-worker-count 4 -projectPath $project -logFile $log -executeMethod $method" -WindowStyle Hidden -PassThru
"pid $($pr.Id) $log"
$pr.PriorityClass='BelowNormal'
$pr.WaitForExit()
"exit $($pr.ExitCode)"
Select-String -Path $log -pattern 'error CS\d+|Build failed|^Error |Exception:|Shader error|^\[west\]|^Aborting|^\[visibility\]'|% Line|sort -Unique|select -first 15
if($pr.ExitCode -ne 0){throw "Build failed: $log"}
$out="$d/exports/shinjuku-west"
New-Item -ItemType Directory -Force "$out/skins","$out/portraits" | Out-Null
# Runtime outfits belong to the user. Never overwrite them during a build.
# Only seed a slot that is missing, so a clean export still ships the defaults.
foreach ($pair in 'gojo=player','sukuna=boss','mahoraga=beast') {
 $a=$pair -split '='
 $from="$PSScriptRoot/../assets/skins/$($a[0]).png"
 if ((Test-Path -LiteralPath $from) -and !(Test-Path -LiteralPath "$out/skins/$($a[1]).png")) {
  Copy-Item -LiteralPath $from -Destination "$out/skins/$($a[1]).png"
 }
}
# Cut-in portraits follow the same rule: seed a missing slot, never clobber one
# the user has replaced. Regenerate them with tools/portraits/portraits.py.
foreach ($pair in 'gojo=player','sukuna=boss','mahoraga=beast','yuji=student') {
 $a=$pair -split '='
 $from="$PSScriptRoot/../assets/portraits/$($a[0]).png"
 if ((Test-Path -LiteralPath $from) -and !(Test-Path -LiteralPath "$out/portraits/$($a[1]).png")) {
  Copy-Item -LiteralPath $from -Destination "$out/portraits/$($a[1]).png"
 }
}
# Battle music is a large drop-in that lives beside the build, not in the repo.
$track="$d/assets/battle.wav"
if ((Test-Path -LiteralPath $track) -and !(Test-Path -LiteralPath "$out/battle.wav")) {
 Copy-Item -LiteralPath $track -Destination "$out/battle.wav"
}
Copy-Item "$PSScriptRoot/west.md" "$out/readme.md"
if (!(Test-Path -LiteralPath "$out/play.cmd")) {
 @('@echo off','start "" /D "%~dp0." "%~dp0shinjuku-west.exe" -force-d3d11 -screen-fullscreen 0') | Set-Content -Encoding ascii -LiteralPath "$out/play.cmd"
}
if (!(Test-Path -LiteralPath "$out/silent.cmd")) {
 @('@echo off','start "" /D "%~dp0." "%~dp0shinjuku-west.exe" -silent -noaudio -force-d3d11 -screen-fullscreen 0') | Set-Content -Encoding ascii -LiteralPath "$out/silent.cmd"
}
& "$PSScriptRoot/west-check.ps1"
if ($CheckDuel) {
 & "$PSScriptRoot/west-ui-check.ps1"
 & "$PSScriptRoot/west-duel-check.ps1"
}
# The source and the baked asset are the durable copies. Regenerate intermediate ray buffers next bake.
foreach ($file in 'floor.bin','vertex.bin','world.bin') {
 $tmp=Join-Path "$d/derived/westlight" $file
 if (Test-Path -LiteralPath $tmp -PathType Leaf) {Remove-Item -LiteralPath $tmp}
}
