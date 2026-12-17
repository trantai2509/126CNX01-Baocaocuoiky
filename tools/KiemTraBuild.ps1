<#
  KiemTraBuild.ps1 - Bien dich nhanh toan bo ma nguon bang Roslyn csc (khong qua MSBuild)
  de kiem tra loi. Nhieu nguoi co the chay dong thoi vi moi lan dung thu muc xuat rieng.

  Tham so:
    -Loc <chuoi>      Chi hien loi/canh bao co duong dan chua chuoi nay (vd "BUS\LuongBUS.cs")
    -OutDir <thu muc> Thu muc xuat exe (mac dinh: thu muc tam moi). Sau khi build thanh cong se
                      chep Schemas, Reports vao day; chep Data khi chua co (hoac khi co -LamMoiDuLieu)
                      de co the chay thu ung dung/chup man hinh.
    -CanhBao          Hien ca canh bao (mac dinh chi hien loi)
    -LamMoiDuLieu     Chep de thu muc Data tu ma nguon vao OutDir
    -NhapTu <thu muc> Thu muc "ban nhap" co cau truc giong thu muc du an (vd <NhapTu>\BUS\LuongBUS.cs).
                      Moi file .cs trong do se THAY THE file cung duong dan tuong doi trong du an
                      (hoac duoc THEM vao neu chua co) khi bien dich - dung de thu ma truoc khi chep vao du an.

  Ket qua: dong cuoi "BUILD OK -> <exe>" hoac "BUILD FAILED"; ma thoat 0 = thanh cong.
#>
param(
  [string]$Loc = "",
  [string]$OutDir = "",
  [switch]$CanhBao,
  [switch]$LamMoiDuLieu,
  [string]$NhapTu = ""
)
$ErrorActionPreference = 'Stop'
$proj = (Resolve-Path (Join-Path $PSScriptRoot "..\QuanLyNhanVienNhaHang")).Path
$csc = $null
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
if (Test-Path $vswhere) {
  $inst = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -property installationPath 2>$null | Select-Object -First 1
  if ($inst) {
    $cand = Join-Path $inst "MSBuild\Current\Bin\Roslyn\csc.exe"
    if (Test-Path $cand) { $csc = $cand }
  }
}
if (-not $csc) {
  $csc = @(
    "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\csc.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\Roslyn\csc.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\Roslyn\csc.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\Roslyn\csc.exe"
  ) | Where-Object { Test-Path $_ } | Select-Object -First 1
}
if (-not $csc) { throw "Khong tim thay Roslyn csc.exe (VS 2019/2022/18)." }
$refDir = "C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8"
$refs = @("mscorlib", "System", "System.Core", "System.Data", "System.Drawing", "System.Windows.Forms",
          "System.Windows.Forms.DataVisualization", "System.Xml", "System.Xml.Linq", "System.IO.Compression",
          "System.IO.Compression.FileSystem", "System.Security", "Microsoft.CSharp", "System.Design")

if (-not $OutDir) { $OutDir = Join-Path $env:TEMP ("qlnv_build_" + [guid]::NewGuid().ToString("N").Substring(0, 8)) }
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$OutDir = (Resolve-Path $OutDir).Path
$exe = Join-Path $OutDir "QuanLyNhanVienNhaHang.exe"

$map = [ordered]@{}
Get-ChildItem $proj -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' } | ForEach-Object {
  $map[$_.FullName.Substring($proj.Length + 1).ToLowerInvariant()] = $_.FullName
}
if ($NhapTu) {
  $nhap = (Resolve-Path $NhapTu).Path
  $soThay = 0
  Get-ChildItem $nhap -Recurse -Filter *.cs | ForEach-Object {
    $map[$_.FullName.Substring($nhap.Length + 1).ToLowerInvariant()] = $_.FullName
    $soThay++
  }
  "Ban nhap: $soThay file .cs tu $nhap"
}
$files = @($map.Values)

$a = New-Object System.Collections.Generic.List[string]
foreach ($x in @("/nologo", "/noconfig", "/nostdlib+", "/target:winexe", "/langversion:7.3", "/utf8output",
                 "/debug:full", "/define:DEBUG;TRACE", "/warn:4", "/nowarn:1591")) { $a.Add($x) }
$a.Add("/out:`"$exe`"")
$a.Add("/pdb:`"" + [IO.Path]::ChangeExtension($exe, ".pdb") + "`"")
$manifest = Join-Path $proj "app.manifest"
if (Test-Path $manifest) { $a.Add("/win32manifest:`"$manifest`"") }
$icon = Join-Path $proj "Resources\app.ico"
if (Test-Path $icon) { $a.Add("/win32icon:`"$icon`"") }
foreach ($r in $refs) {
  $p = Join-Path $refDir "$r.dll"
  if (Test-Path $p) { $a.Add("/reference:`"$p`"") }
}
foreach ($f in $files) { $a.Add("`"$f`"") }
$rsp = Join-Path $OutDir "build.rsp"
[IO.File]::WriteAllLines($rsp, $a, (New-Object System.Text.UTF8Encoding $false))

$output = & $csc "@$rsp"
$code = $LASTEXITCODE

$prefix = $proj + "\"
$errors = @($output | Where-Object { $_ -match ': error ' } | ForEach-Object { $_.Replace($prefix, "") })
$warnings = @($output | Where-Object { $_ -match ': warning ' } | ForEach-Object { $_.Replace($prefix, "") })
if ($Loc) {
  $errors = @($errors | Where-Object { $_ -like "*$Loc*" })
  $warnings = @($warnings | Where-Object { $_ -like "*$Loc*" })
}

$errors | Select-Object -First 200 | ForEach-Object { $_ }
if ($CanhBao) { $warnings | Select-Object -First 200 | ForEach-Object { $_ } }

if ($code -eq 0) {
  foreach ($d in @("Schemas", "Reports")) {
    $src = Join-Path $proj $d
    $dst = Join-Path $OutDir $d
    if (Test-Path $src) {
      New-Item -ItemType Directory -Force -Path $dst | Out-Null
      Copy-Item (Join-Path $src "*") -Destination $dst -Recurse -Force
    }
  }
  $dataSrc = Join-Path $proj "Data"
  $dataDst = Join-Path $OutDir "Data"
  if ($LamMoiDuLieu -or -not (Test-Path $dataDst)) {
    if (Test-Path $dataDst) { Remove-Item $dataDst -Recurse -Force }
    New-Item -ItemType Directory -Force -Path $dataDst | Out-Null
    if (Test-Path $dataSrc) { Copy-Item (Join-Path $dataSrc "*") -Destination $dataDst -Recurse -Force }
  }
  Copy-Item (Join-Path $proj "App.config") ($exe + ".config") -Force
  "Errors: $($errors.Count)  Warnings: $($warnings.Count)" + $(if ($Loc) { " (loc theo '$Loc')" } else { "" })
  "BUILD OK -> $exe"
  exit 0
}
else {
  "Errors: $($errors.Count)  Warnings: $($warnings.Count)" + $(if ($Loc) { " (loc theo '$Loc'; tong so loi co the nhieu hon)" } else { "" })
  "BUILD FAILED"
  exit 1
}
