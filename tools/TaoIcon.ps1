<#
  TaoIcon.ps1 - Tao file bieu tuong ung dung Resources\app.ico.
  Hinh: o vuong bo goc to chuyen sac cam (#F97316 -> #C2410C) va bieu tuong tach ca phe mau trang
  (phong "Segoe MDL2 Assets", ky tu 0xEC32), duoc can giua chinh xac theo khung bao cua ky tu.
  Cac kich thuoc: 16, 24, 32, 48 (anh DIB 32-bit co kenh alpha + mat na AND) va 256 (anh PNG).
  KiemTraBuild.ps1 tu dong them /win32icon khi file nay ton tai.

  Vi du:
    powershell -NoProfile -ExecutionPolicy Bypass -File tools\TaoIcon.ps1
    powershell -NoProfile -ExecutionPolicy Bypass -File tools\TaoIcon.ps1 -XemTruoc C:\temp\icon_preview.png

  File chi chua ky tu ASCII de Windows PowerShell 5.1 doc dung.
#>
param(
    [string]$Ra = '',
    [string]$XemTruoc = ''
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

if (-not $Ra) {
    $goc = Split-Path -Parent $PSScriptRoot
    $Ra = Join-Path $goc 'QuanLyNhanVienNhaHang\Resources\app.ico'
}
$thuMuc = Split-Path -Parent $Ra
if (-not (Test-Path $thuMuc)) { New-Item -ItemType Directory -Force $thuMuc | Out-Null }

function New-DuongBoGoc([single]$x, [single]$y, [single]$w, [single]$h, [single]$r) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = [single][Math]::Min($r * 2, [Math]::Min($w, $h))
    $p.AddArc($x, $y, $d, $d, 180, 90)
    $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    return $p
}

function New-AnhBieuTuong([int]$size) {
    $bmp = New-Object System.Drawing.Bitmap $size, $size, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    try {
        $g.Clear([System.Drawing.Color]::Transparent)
        $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
        $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
        $g.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality

        $le = [single]0
        if ($size -gt 24) { $le = [single]([Math]::Round($size * 0.03)) }
        $w = [single]($size - 2 * $le)
        $r = [single]($size * 0.22)
        $khung = New-Object System.Drawing.RectangleF $le, $le, $w, $w
        $duong = New-DuongBoGoc $le $le $w $w $r
        $mau1 = [System.Drawing.Color]::FromArgb(255, 249, 115, 22)
        $mau2 = [System.Drawing.Color]::FromArgb(255, 194, 65, 12)
        $co = New-Object System.Drawing.Drawing2D.LinearGradientBrush $khung, $mau1, $mau2, ([single]45)
        $g.FillPath($co, $duong)
        $co.Dispose()
        $duong.Dispose()

        # Ky tu tach ca phe: dung GraphicsPath de can giua theo khung bao thuc te cua hinh.
        $kyTu = [string][char]0xEC32
        $hoFont = New-Object System.Drawing.FontFamily 'Segoe MDL2 Assets'
        $hinh = New-Object System.Drawing.Drawing2D.GraphicsPath
        $hinh.AddString($kyTu, $hoFont, 0, [single]100, (New-Object System.Drawing.PointF 0, 0), [System.Drawing.StringFormat]::GenericTypographic)
        $bao = $hinh.GetBounds()
        $tyLe = [single](($size * 0.56) / [Math]::Max($bao.Width, $bao.Height))
        $mt = New-Object System.Drawing.Drawing2D.Matrix
        $mt.Translate([single](-$bao.X - $bao.Width / 2), [single](-$bao.Y - $bao.Height / 2), [System.Drawing.Drawing2D.MatrixOrder]::Append)
        $mt.Scale($tyLe, $tyLe, [System.Drawing.Drawing2D.MatrixOrder]::Append)
        $mt.Translate([single]($size / 2), [single]($size / 2), [System.Drawing.Drawing2D.MatrixOrder]::Append)
        $hinh.Transform($mt)
        $trang = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
        $g.FillPath($trang, $hinh)
        $trang.Dispose()
        $hinh.Dispose()
        $mt.Dispose()
        $hoFont.Dispose()
    }
    finally {
        $g.Dispose()
    }
    return $bmp
}

function Get-ByteDib([System.Drawing.Bitmap]$bmp) {
    $s = $bmp.Width
    $vung = New-Object System.Drawing.Rectangle 0, 0, $s, $s
    $dl = $bmp.LockBits($vung, [System.Drawing.Imaging.ImageLockMode]::ReadOnly, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $stride = $dl.Stride
    $tho = New-Object byte[] ($stride * $s)
    [System.Runtime.InteropServices.Marshal]::Copy($dl.Scan0, $tho, 0, $tho.Length)
    $bmp.UnlockBits($dl)

    $strideMatNa = [int]([Math]::Ceiling($s / 32.0) * 4)
    $matNa = New-Object byte[] ($strideMatNa * $s)
    $ms = New-Object System.IO.MemoryStream
    $bw = New-Object System.IO.BinaryWriter $ms
    # BITMAPINFOHEADER (chieu cao gap doi: anh XOR + mat na AND)
    $bw.Write([int]40)
    $bw.Write([int]$s)
    $bw.Write([int]($s * 2))
    $bw.Write([int16]1)
    $bw.Write([int16]32)
    $bw.Write([int]0)
    $bw.Write([int]($s * $s * 4 + $matNa.Length))
    $bw.Write([int]0)
    $bw.Write([int]0)
    $bw.Write([int]0)
    $bw.Write([int]0)
    # Dong anh tu duoi len tren (BGRA, khong nhan truoc alpha)
    for ($y = $s - 1; $y -ge 0; $y--) {
        $bw.Write($tho, $y * $stride, $s * 4)
        $dongMatNa = $s - 1 - $y
        for ($x = 0; $x -lt $s; $x++) {
            if ($tho[$y * $stride + $x * 4 + 3] -eq 0) {
                $i = $dongMatNa * $strideMatNa + [int][Math]::Floor($x / 8)
                $matNa[$i] = [byte]($matNa[$i] -bor (0x80 -shr ($x % 8)))
            }
        }
    }
    $bw.Write($matNa)
    $bw.Flush()
    $kq = $ms.ToArray()
    $bw.Dispose()
    return ,$kq
}

function Get-BytePng([System.Drawing.Bitmap]$bmp) {
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $kq = $ms.ToArray()
    $ms.Dispose()
    return ,$kq
}

$cacCo = @(16, 24, 32, 48, 256)
$cacAnh = New-Object System.Collections.ArrayList
foreach ($s in $cacCo) {
    $bmp = New-AnhBieuTuong $s
    if ($s -ge 256) { $b = Get-BytePng $bmp } else { $b = Get-ByteDib $bmp }
    [void]$cacAnh.Add(@($s, $b))
    $bmp.Dispose()
}

$fs = [System.IO.File]::Create($Ra)
$bw = New-Object System.IO.BinaryWriter $fs
try {
    $bw.Write([int16]0)
    $bw.Write([int16]1)
    $bw.Write([int16]$cacAnh.Count)
    $viTri = 6 + 16 * $cacAnh.Count
    foreach ($anh in $cacAnh) {
        $s = [int]$anh[0]
        $b = [byte[]]$anh[1]
        $kt = 0
        if ($s -lt 256) { $kt = $s }
        $bw.Write([byte]$kt)
        $bw.Write([byte]$kt)
        $bw.Write([byte]0)
        $bw.Write([byte]0)
        $bw.Write([int16]1)
        $bw.Write([int16]32)
        $bw.Write([int]$b.Length)
        $bw.Write([int]$viTri)
        $viTri += $b.Length
    }
    foreach ($anh in $cacAnh) { $bw.Write([byte[]]$anh[1]) }
}
finally {
    $bw.Dispose()
    $fs.Dispose()
}
Write-Output ("Da tao " + $Ra + " (" + (Get-Item $Ra).Length + " byte, " + $cacAnh.Count + " kich thuoc)")

if ($XemTruoc) {
    # Anh xem truoc: moi kich thuoc o ty le 1:1 tren nen sang va nen toi.
    $rong = 16 + 24 + 32 + 48 + 256 + 6 * 16
    $cao = 2 * (256 + 32)
    $xt = New-Object System.Drawing.Bitmap $rong, $cao
    $g = [System.Drawing.Graphics]::FromImage($xt)
    $g.Clear([System.Drawing.Color]::FromArgb(241, 245, 249))
    $toi = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(15, 23, 42))
    $g.FillRectangle($toi, 0, $cao / 2, $rong, $cao / 2)
    $ico = New-Object System.Drawing.Icon $Ra
    for ($hang = 0; $hang -lt 2; $hang++) {
        $x = 16
        foreach ($s in $cacCo) {
            $y = $hang * ($cao / 2) + 16 + (256 - $s)
            if ($s -ge 256) {
                $anhLon = New-AnhBieuTuong 256
                $g.DrawImage($anhLon, $x, $y, 256, 256)
                $anhLon.Dispose()
            }
            else {
                $icoCo = New-Object System.Drawing.Icon $ico, $s, $s
                $g.DrawIcon($icoCo, (New-Object System.Drawing.Rectangle $x, $y, $s, $s))
                $icoCo.Dispose()
            }
            $x += $s + 16
        }
    }
    $ico.Dispose()
    $toi.Dispose()
    $g.Dispose()
    $xt.Save($XemTruoc, [System.Drawing.Imaging.ImageFormat]::Png)
    $xt.Dispose()
    Write-Output ("Anh xem truoc: " + $XemTruoc)
}
