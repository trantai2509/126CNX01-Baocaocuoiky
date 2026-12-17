<#
  XuatSoDo.ps1 - Xuat cac so do HTML trong docs\so-do thanh anh PNG (docs\hinh) bang Microsoft Edge
  che do headless, sau do tu dong cat bo le trang. Dung cho bao cao Word.
    -Ten    : chi xuat cac file co ten chua chuoi nay (mac dinh: tat ca)
    -TyLe   : he so phong (mac dinh 2 = anh net gap doi)
#>
param([string]$Ten = "", [int]$TyLe = 2)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$src = Join-Path $root "docs\so-do"
$dst = Join-Path $root "docs\hinh"
New-Item -ItemType Directory -Force -Path $dst | Out-Null
$edge = "C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
if (-not (Test-Path $edge)) { $edge = "C:\Program Files\Microsoft\Edge\Application\msedge.exe" }
$profileDir = Join-Path $env:TEMP "qlnv_edge_profile"

$widths = @{ "01" = 1120; "02" = 1400; "03" = 1620; "04" = 1520; "05" = 1500; "06" = 1180; "07" = 1440; "08" = 1220 }

function Crop-White([string]$path, [int]$pad) {
  $bmp = [System.Drawing.Bitmap]::FromFile($path)
  try {
    $w = $bmp.Width; $h = $bmp.Height
    $rect = New-Object System.Drawing.Rectangle 0, 0, $w, $h
    $data = $bmp.LockBits($rect, [System.Drawing.Imaging.ImageLockMode]::ReadOnly, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $bytes = New-Object byte[] ($data.Stride * $h)
    [System.Runtime.InteropServices.Marshal]::Copy($data.Scan0, $bytes, 0, $bytes.Length)
    $bmp.UnlockBits($data)
    $minX = $w; $minY = $h; $maxX = -1; $maxY = -1
    for ($y = 0; $y -lt $h; $y += 2) {
      $row = $y * $data.Stride
      for ($x = 0; $x -lt $w; $x += 2) {
        $i = $row + $x * 4
        if ($bytes[$i] -lt 245 -or $bytes[$i + 1] -lt 245 -or $bytes[$i + 2] -lt 245) {
          if ($x -lt $minX) { $minX = $x }; if ($x -gt $maxX) { $maxX = $x }
          if ($y -lt $minY) { $minY = $y }; if ($y -gt $maxY) { $maxY = $y }
        }
      }
    }
    if ($maxX -lt 0) { return }
    $x0 = [Math]::Max(0, $minX - $pad); $y0 = [Math]::Max(0, $minY - $pad)
    $x1 = [Math]::Min($w - 1, $maxX + $pad); $y1 = [Math]::Min($h - 1, $maxY + $pad)
    $crop = $bmp.Clone((New-Object System.Drawing.Rectangle $x0, $y0, ($x1 - $x0 + 1), ($y1 - $y0 + 1)), $bmp.PixelFormat)
  }
  finally { $bmp.Dispose() }
  $crop.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
  $crop.Dispose()
}

Get-ChildItem $src -Filter *.html | Where-Object { -not $Ten -or $_.Name -like "*$Ten*" } | Sort-Object Name | ForEach-Object {
  $key = $_.Name.Substring(0, 2)
  $w = 1600; if ($widths.ContainsKey($key)) { $w = $widths[$key] }
  $png = Join-Path $dst ($_.BaseName + ".png")
  if (Test-Path $png) { Remove-Item $png -Force }
  $url = ([Uri]$_.FullName).AbsoluteUri
  $args = @("--headless", "--disable-gpu", "--hide-scrollbars", "--no-first-run", "--user-data-dir=$profileDir",
            "--force-device-scale-factor=$TyLe", "--window-size=$w,1300", "--virtual-time-budget=1500", "--screenshot=$png", $url)
  $p = Start-Process -FilePath $edge -ArgumentList $args -PassThru -WindowStyle Hidden
  if (-not $p.WaitForExit(60000)) { $p.Kill(); throw "Edge timeout: $($_.Name)" }
  for ($i = 0; $i -lt 20 -and -not (Test-Path $png); $i++) { Start-Sleep -Milliseconds 250 }
  if (-not (Test-Path $png)) { throw "Khong tao duoc anh: $png" }
  Crop-White $png (16 * $TyLe)
  $img = [System.Drawing.Image]::FromFile($png); "{0}  {1}x{2}" -f $png, $img.Width, $img.Height; $img.Dispose()
}
