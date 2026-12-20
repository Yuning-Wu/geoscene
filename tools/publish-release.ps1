param(
  [Parameter(Mandatory = $true)]
  [string]$Tag,
  [string]$Title = '',
  [string]$Notes = '',
  [switch]$DryRun,
  [switch]$SkipDevAssets
)
$ErrorActionPreference = 'Stop'

$repoRoot = (Resolve-Path "$PSScriptRoot/..").Path
$dataDir = if ($env:GEO_DATA) { $env:GEO_DATA } else { 'D:/data/geoscene' }
$exportDir = Join-Path $dataDir 'exports/shinjuku-west'
$distDir = Join-Path $repoRoot "dist/$Tag"

if (!(Test-Path -LiteralPath (Join-Path $exportDir 'shinjuku-west.exe'))) {
  throw "Playable build not found at $exportDir. Run tools/west-build.ps1 first."
}

New-Item -ItemType Directory -Force $distDir | Out-Null
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Add-ZipFileEntry {
  param(
    [IO.Compression.ZipArchive]$Archive,
    [string]$SourcePath,
    [string]$EntryName,
    [IO.Compression.CompressionLevel]$Level = [IO.Compression.CompressionLevel]::Fastest
  )
  $normalized = $EntryName.Replace('\', '/')
  [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($Archive, $SourcePath, $normalized, $Level)
}

# 1. Build clean standalone Windows playable archive
$gameZipName = "shinjuku-west-$Tag-win64.zip"
$gameZipPath = Join-Path $distDir $gameZipName
if (Test-Path -LiteralPath $gameZipPath) { Remove-Item -LiteralPath $gameZipPath -Force }

Write-Host "Packing playable build -> $gameZipPath ..."
$zip = [IO.Compression.ZipFile]::Open($gameZipPath, [IO.Compression.ZipArchiveMode]::Create)
try {
  $excludeRegex = '^(views|shinjuku-west_BackUpThisFolder_ButDontShipItWithYourGame)(\\|$)|^(play|silent)\.cmd$'
  $count = 0
  Get-ChildItem -LiteralPath $exportDir -Recurse -File | ForEach-Object {
    $rel = $_.FullName.Substring($exportDir.Length + 1)
    if ($rel -match $excludeRegex) { return }
    Add-ZipFileEntry -Archive $zip -SourcePath $_.FullName -EntryName "shinjuku-west/$rel"
    $count++
  }
  Write-Host ("Packed {0} game files ({1:N1} MB)" -f $count, ((Get-Item $gameZipPath).Length / 1MB))
} finally {
  $zip.Dispose()
}

$artifacts = @($gameZipPath)

# 2. Build dev binary assets archive (all gitignored heavy Unity binary assets + battle.wav)
if (-not $SkipDevAssets) {
  $assetsZipName = "geoscene-dev-assets-$Tag.zip"
  $assetsZipPath = Join-Path $distDir $assetsZipName
  if (Test-Path -LiteralPath $assetsZipPath) { Remove-Item -LiteralPath $assetsZipPath -Force }

  Write-Host "Packing dev binary assets -> $assetsZipPath ..."
  $azip = [IO.Compression.ZipFile]::Open($assetsZipPath, [IO.Compression.ZipArchiveMode]::Create)
  try {
    $acount = 0
    $unityRoot = Join-Path $repoRoot 'unity'
    Get-ChildItem -LiteralPath (Join-Path $unityRoot 'Assets') -Recurse -File | ForEach-Object {
      $rel = $_.FullName.Substring($repoRoot.Length + 1)
      $isHeavy = $false
      if ($rel -match '^unity\\Assets\\(survey\\(west|district|walk)\.asset|duel\\street\.asset)$') { $isHeavy = $true }
      elseif ($rel -match '^unity\\Assets\\survey\\data\\' -and $rel -notmatch '\.meta$') { $isHeavy = $true }
      elseif ($rel -match '^unity\\Assets\\survey\\street\\' -and $rel -match '\.(bin|jpg|jpeg|png|hdr|exr|tga|wav|bytes)$') { $isHeavy = $true }
      elseif ($rel -match '^unity\\Assets\\duel\\resources\\' -and $rel -notmatch '\.meta$') { $isHeavy = $true }
      if (-not $isHeavy) { return }
      Add-ZipFileEntry -Archive $azip -SourcePath $_.FullName -EntryName $rel
      $acount++
    }
    $battleTrack = Join-Path $dataDir 'assets/battle.wav'
    if (!(Test-Path -LiteralPath $battleTrack)) {
      $battleTrack = Join-Path $exportDir 'battle.wav'
    }
    if (Test-Path -LiteralPath $battleTrack) {
      Add-ZipFileEntry -Archive $azip -SourcePath $battleTrack -EntryName 'external/battle.wav'
      $acount++
    }
    Write-Host ("Packed {0} dev asset files ({1:N1} MB)" -f $acount, ((Get-Item $assetsZipPath).Length / 1MB))
  } finally {
    $azip.Dispose()
  }
  $artifacts += $assetsZipPath
}

# 3. Write SHA-256 checksums
$sumsPath = Join-Path $distDir 'SHA256SUMS.txt'
$sumLines = foreach ($a in $artifacts) {
  $h = (Get-FileHash -LiteralPath $a -Algorithm SHA256).Hash.ToLowerInvariant()
  "$h  $(Split-Path -Leaf $a)"
}
$sumLines | Set-Content -LiteralPath $sumsPath -Encoding ascii
$artifacts += $sumsPath
Write-Host "Wrote checksums -> $sumsPath"
$sumLines | ForEach-Object { Write-Host "  $_" }

if ($DryRun) {
  Write-Host "DryRun enabled; skipping GitHub Release upload."
  exit 0
}

if (!(Get-Command gh -ErrorAction Ignore)) {
  throw 'GitHub CLI (gh) is required to publish a release.'
}

$releaseTitle = if ($Title) { $Title } else { "Shinjuku West $Tag" }
$releaseNotes = if ($Notes) {
  $Notes
} else {
@"
## 游玩方式（Windows x64，无需安装 Unity）
1. 下载 ``$gameZipName`` 并解压；
2. 双击目录里的 ``shinjuku-west.exe`` 直接开始游戏（已内置默认 D3D11 与 1600×900 窗口模式）。

## 开发者同步（跨机恢复 Unity 工程）
``````powershell
git clone https://github.com/Yuning-Wu/geoscene.git
cd geoscene
.\tools\sync-assets.ps1 -Tag $Tag
``````
"@
}

Write-Host "Publishing GitHub Release $Tag ..."
Push-Location $repoRoot
try {
  $exists = $true
  & gh release view $Tag *> $null
  if ($LASTEXITCODE -ne 0) { $exists = $false }

  if ($exists) {
    & gh release upload $Tag @artifacts --clobber
  } else {
    & gh release create $Tag @artifacts --title $releaseTitle --notes $releaseNotes
  }
  if ($LASTEXITCODE -ne 0) { throw "gh release command failed" }
  & gh release view $Tag --json url,tagName,assets --jq '{url, tagName, assets: [.assets[] | {name, size}]}'
} finally {
  Pop-Location
}
