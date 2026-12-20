$ErrorActionPreference='Stop'
if(Get-Process Unity,shinjuku-west -ea Ignore){throw 'Exit Unity or the game before checking UI.'}
$d=if ($env:GEO_DATA) { $env:GEO_DATA } else { "D:/data/geoscene" }
$dir="$d/exports/shinjuku-west"
$src="$env:USERPROFILE/AppData/LocalLow/GeoScene/Shinjuku West/verification"
$log="$d/logs/proof-$(Get-Date -Format yyyyMMdd-HHmmss).log"
$start=Get-Date
$p=Start-Process "$dir/shinjuku-west.exe" -WindowStyle Hidden -WorkingDirectory $dir -ArgumentList "-batchmode -silent -noaudio -force-d3d11 -dueltest -uitest -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -logFile $log" -PassThru
if(!$p.WaitForExit(65000)){$p.Kill();$p.WaitForExit();throw 'UI check timed out'}
if($p.ExitCode -ne 0 -or (Select-String -Path $log -Pattern 'Exception:|Shader error|missing portrait' -Quiet)){throw "UI check failed: $log"}
# A text-only fallback is valid for an empty slot, not for an installed portrait.
$loaded=0
foreach($slot in 'player','boss','beast','student'){
 $file="$dir/portraits/$slot.png"
 if(!(Test-Path -LiteralPath $file -PathType Leaf)){continue}
 if(!(Select-String -LiteralPath $log -Pattern "^\[cutin\] $slot [1-9]\d*x[1-9]\d*$" -Quiet)){
  throw "Installed portrait did not load: $file (see $log)"
 }
 $loaded++
}
if(!(Select-String -LiteralPath $log -Pattern "^\[canvas\] custom portraits=$loaded$" -Quiet)){
 throw "Unexpected portrait count on Canvas: expected $loaded (see $log)"
}
"Loaded $loaded installed portraits"
$files=foreach($name in 'intro','reply','duelist','adapt','combat-ui','guide','pause','outro','portrait-narrow'){
 $image=Get-Item -LiteralPath "$src/$name.png"
 if($image.LastWriteTime -lt $start -or $image.Length -lt 60000 -or !(Select-String -Path $log -Pattern "^\[canvas\] $name .*texts=[1-9]" -Quiet)){throw "No fresh UI capture: $name"}
 $image
}
if(@($files |Get-FileHash|Select-Object -ExpandProperty Hash -Unique).Count -ne $files.Count){throw 'Duplicate frames: check Canvas rendering'}
New-Item -ItemType Directory -Force "$dir/views" |Out-Null
foreach($f in $files){
 $target=Join-Path "$dir/views" $f.Name
 Copy-Item -LiteralPath $f.FullName -Destination $target
 if((Get-FileHash -LiteralPath $target).Hash -eq (Get-FileHash -LiteralPath $f.FullName).Hash){Remove-Item -LiteralPath $f.FullName}
}
Copy-Item -LiteralPath $log -Destination "$dir/views/ui.log"
"Passed: $log"
