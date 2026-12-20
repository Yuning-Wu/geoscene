$ErrorActionPreference = 'Stop'
$d = if ($env:GEO_DATA) { $env:GEO_DATA } else { 'D:/data/geoscene' }
$dir = "$d/exports/shinjuku-west"
$log = "$d/logs/west-duel-$(Get-Date -Format yyyyMMdd-HHmmss).log"
$src = "$env:USERPROFILE/AppData/LocalLow/GeoScene/Shinjuku West/verification"
if (Get-Process -Name shinjuku-west,Unity -ErrorAction Ignore) { throw 'Close the running player or editor before testing.' }
$started = Get-Date
$proc = Start-Process "$dir/shinjuku-west.exe" -ArgumentList "-batchmode -noaudio -silent -dueltest -force-d3d11 -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -logFile $log" -WorkingDirectory $dir -WindowStyle Hidden -PassThru
try {
 $proc.PriorityClass = 'BelowNormal'
 if (!$proc.WaitForExit(195000)) { throw 'Duel timeout' }
} finally {
 if (!$proc.HasExited) { $proc.Kill();$proc.WaitForExit() }
}
Select-String -Path $log -Pattern '^\[west\]|^\[audio\]|^\[duel\]|^\[beast\]|^\[hands\]|^\[show\]|Exception:|^Error' | ForEach-Object Line | Select-Object -First 36
if ($proc.ExitCode -ne 0 -or !(Select-String -LiteralPath $log -SimpleMatch -Pattern "[show] PASS=True" -Quiet) -or !(Select-String -LiteralPath $log -SimpleMatch -Pattern "[hands] PASS=True" -Quiet) -or !(Select-String -LiteralPath $log -SimpleMatch -Pattern "[beast] PASS=True" -Quiet) -or !(Select-String $log -Pattern 'radiusCheck=True' -Quiet) -or !(Select-String $log -Pattern 'FINAL mode=Loss wins=1.*counter=True' -Quiet) -or (Select-String $log -Pattern 'Exception:|Shader error' -Quiet)) {throw "Test failed: $log"}
$files = foreach ($name in 'challenger','player','crosscut','domain','barrage','clash','ambush','flight','escape','guardian','guardian-field','melee','compact','furnace','detonation','protect') {
 $f = Get-Item -LiteralPath "$src/$name.png"
 if ($f.LastWriteTime -lt $started -or $f.Length -lt 60000) {throw "No fresh render: $name"}
 $f
}
New-Item -Type Directory -Force "$dir/views" | Out-Null
$files | Copy-Item -Destination "$dir/views"
Copy-Item $log "$dir/views/combat.log"
# Keep only verified copies in the deliverable, never a second set in LocalLow.
foreach ($f in $files) {
 $target=Join-Path "$dir/views" $f.Name
 if ((Get-FileHash -LiteralPath $f.FullName).Hash -eq (Get-FileHash -LiteralPath $target).Hash) {
  Remove-Item -LiteralPath $f.FullName
 }
}
"Passed $log"