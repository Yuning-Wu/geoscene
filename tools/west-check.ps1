$ErrorActionPreference = 'Stop'
$d = if ($env:GEO_DATA) { $env:GEO_DATA } else { 'D:/data/geoscene' }
$dir = "$d/exports/shinjuku-west"
$log = "$d/logs/west-play-$(Get-Date -Format yyyyMMdd-HHmmss).log"
$src = "$env:USERPROFILE/AppData/LocalLow/GeoScene/Shinjuku West/verification"
if (Get-Process -Name shinjuku-west,Unity -ErrorAction Ignore) { throw 'Close the running player or editor before testing.' }
$started = Get-Date
$proc = Start-Process "$dir/shinjuku-west.exe" -ArgumentList "-batchmode -noaudio -silent -walktest -force-d3d11 -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -logFile $log" -WorkingDirectory $dir -WindowStyle Hidden -PassThru
try {
 $proc.PriorityClass = 'BelowNormal'
 if (!$proc.WaitForExit(115000)) { throw 'West test timeout' }
} finally {
 if (!$proc.HasExited) { $proc.Kill();$proc.WaitForExit() }
}
Select-String -Path $log -Pattern '^\[west\]|^\[audio\]|^\[duel\]|Exception:|^Error' | ForEach-Object Line | Select-Object -First 12
if ($proc.ExitCode -ne 0 -or !(Select-String $log -Pattern 'PASS=True' -Quiet) -or (Select-String $log -Pattern 'Exception:|Shader error' -Quiet)) {throw "Test failed: $log"}
$files = foreach ($name in 'axis','arcade','impact','crossing','plaza','columns','evening','finish','rotunda','street','before','burst','after','north','south') {
 $f = Get-Item -LiteralPath "$src/$name.png"
 if ($f.LastWriteTime -lt $started -or $f.Length -lt 60000) {throw "No fresh render: $name"}
 $f
}
New-Item -Type Directory -Force "$dir/views" | Out-Null
$files | Copy-Item -Destination "$dir/views"
Copy-Item $log "$dir/views/verification.log"
# Keep only verified copies in the deliverable, never a second set in LocalLow.
foreach ($f in $files) {
 $target=Join-Path "$dir/views" $f.Name
 if ((Get-FileHash -LiteralPath $f.FullName).Hash -eq (Get-FileHash -LiteralPath $target).Hash) {
  Remove-Item -LiteralPath $f.FullName
 }
}
"Passed $log"