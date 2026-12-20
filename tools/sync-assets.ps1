param(
  [string]$Tag = '',
  [string]$Repo = '',
  [switch]$Force
)
$ErrorActionPreference = 'Stop'

$repoRoot = (Resolve-Path "$PSScriptRoot/..").Path
$dataDir = if ($env:GEO_DATA) { $env:GEO_DATA } else { 'D:/data/geoscene' }

if (!(Get-Command gh -ErrorAction Ignore)) {
  throw 'GitHub CLI (gh) is required. Install from https://cli.github.com/ and run `gh auth login`.'
}

$tmp = Join-Path ([IO.Path]::GetTempPath()) ("geoscene-assets-" + [Guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Force $tmp | Out-Null

try {
  $repoArgs = if ($Repo) { @('--repo', $Repo) } else { @() }
  if (-not $Tag) {
    $Tag = (& gh release view @repoArgs --json tagName --jq '.tagName').Trim()
    if ($LASTEXITCODE -ne 0 -or -not $Tag) {
      throw 'Could not resolve latest GitHub release tag. Pass -Tag <vX.Y.Z> explicitly.'
    }
  }

  $archiveName = "geoscene-dev-assets-$Tag.zip"
  Write-Host "Downloading $archiveName and SHA256SUMS.txt from release $Tag..."
  & gh release download $Tag @repoArgs --pattern $archiveName --pattern 'SHA256SUMS.txt' --dir $tmp
  if ($LASTEXITCODE -ne 0) { throw "gh release download failed for tag $Tag" }

  $archivePath = Join-Path $tmp $archiveName
  $sumsPath = Join-Path $tmp 'SHA256SUMS.txt'
  if (!(Test-Path -LiteralPath $archivePath)) { throw "Missing downloaded archive: $archivePath" }

  if (Test-Path -LiteralPath $sumsPath) {
    $expectedLine = Select-String -LiteralPath $sumsPath -SimpleMatch -Pattern $archiveName | Select-Object -First 1
    if ($expectedLine) {
      $expectedHash = ($expectedLine.Line -split '\s+')[0].Trim().ToLowerInvariant()
      $actualHash = (Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash.ToLowerInvariant()
      if ($actualHash -ne $expectedHash) {
        throw "SHA-256 mismatch for $archiveName (expected $expectedHash, got $actualHash)"
      }
      Write-Host "Verified SHA-256: $actualHash"
    }
  }

  $extractDir = Join-Path $tmp 'unpack'
  New-Item -ItemType Directory -Force $extractDir | Out-Null
  Add-Type -AssemblyName System.IO.Compression.FileSystem
  [IO.Compression.ZipFile]::ExtractToDirectory($archivePath, $extractDir)

  $unitySrc = Join-Path $extractDir 'unity'
  if (Test-Path -LiteralPath $unitySrc) {
    $copied = 0
    $skipped = 0
    Get-ChildItem -LiteralPath $unitySrc -Recurse -File | ForEach-Object {
      $rel = $_.FullName.Substring($extractDir.Length + 1)
      $dest = Join-Path $repoRoot $rel
      $destParent = Split-Path -Parent $dest
      if (!(Test-Path -LiteralPath $destParent)) { New-Item -ItemType Directory -Force $destParent | Out-Null }
      if ($Force -or !(Test-Path -LiteralPath $dest)) {
        Copy-Item -LiteralPath $_.FullName -Destination $dest -Force
        $copied++
      } else {
        $skipped++
      }
    }
    Write-Host "Unity binary assets synced: copied=$copied skipped=$skipped"
  }

  $battleSrc = Join-Path $extractDir 'external/battle.wav'
  if (Test-Path -LiteralPath $battleSrc) {
    $battleDestDir = Join-Path $dataDir 'assets'
    New-Item -ItemType Directory -Force $battleDestDir | Out-Null
    $battleDest = Join-Path $battleDestDir 'battle.wav'
    if ($Force -or !(Test-Path -LiteralPath $battleDest)) {
      Copy-Item -LiteralPath $battleSrc -Destination $battleDest -Force
      Write-Host "Synced battle.wav -> $battleDest"
    } else {
      Write-Host "Kept existing $battleDest (use -Force to overwrite)"
    }
  }

  Write-Host "Done. You can now open $repoRoot\unity in Unity 6000.7.1f1."
} finally {
  if (Test-Path -LiteralPath $tmp) {
    Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue
  }
}
