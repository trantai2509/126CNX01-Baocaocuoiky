<#
  ChupManHinh.ps1 - Chup anh cac man hinh cua ung dung ma khong can thao tac chuot.

  Cach dung (AppDir = thu muc chua QuanLyNhanVienNhaHang.exe va cac thu muc Schemas, Reports, Data):
    .\ChupManHinh.ps1 -AppDir <dir> -ManHinh TatCa -OutDir C:\temp\anh            (moi chuc nang duoc phep)
    .\ChupManHinh.ps1 -AppDir <dir> -ManHinh NhanVien -Rong 1366 -Cao 768
    .\ChupManHinh.ps1 -AppDir <dir> -ManHinh DangNhap                               (man hinh dang nhap)
    .\ChupManHinh.ps1 -AppDir <dir> -Form QuanLyNhanVienNhaHang.GUI.FrmDoiMatKhau
    .\ChupManHinh.ps1 -AppDir <dir> -Form QuanLyNhanVienNhaHang.GUI.FrmXemBaoCao -FormArg "Tieu de|C:\bc.html" -ManHinhThat

  Tham so:
    -ManHinh      Ma chuc nang trong BUS.ChucNang (TongQuan, NhanVien, ...), "TatCa" hoac "DangNhap".
    -Form         Ten day du cua mot Form bat ky; -FormArg = cac tham so chuoi cua constructor, ngan cach boi "|".
    -VaiTro       QuanTri | QuanLy | KeToan (vai tro cua tai khoan gia lap "admin").
    -ManHinhThat  Chup tu man hinh that (CopyFromScreen, form TopMost o goc 0,0) - can cho WebBrowser.
                  Mac dinh: form dat ngoai man hinh va ve bang DrawToBitmap.
    -ToiDaGiay    Gioi han thoi gian; qua han tien trinh tu dung (khong bao gio treo).

  Anh duoc luu thanh <OutDir>\<ma>.png; duong dan cac anh duoc in ra.
  ThongBao.CheDoTuDong = true nen moi hop thoai/thong bao chi duoc ghi ra Console.Error.
  File chi chua ky tu ASCII de Windows PowerShell 5.1 doc dung.
#>
param(
    [Parameter(Mandatory = $true)][string]$AppDir,
    [string]$ManHinh = 'TatCa',
    [string]$Form = '',
    [string]$FormArg = '',
    [string]$OutDir = '',
    [int]$Rong = 1600,
    [int]$Cao = 900,
    [int]$ChoMs = 800,
    [ValidateSet('QuanTri', 'QuanLy', 'KeToan')][string]$VaiTro = 'QuanTri',
    [switch]$ManHinhThat,
    [int]$ToiDaGiay = 240
)

$ErrorActionPreference = 'Stop'

# Tien trinh canh gac: dung tien trinh nay neu vuot qua thoi gian cho phep.
$canhGac = $null
try {
    $lenh = "Start-Sleep -Seconds $ToiDaGiay; Stop-Process -Id $PID -Force -ErrorAction SilentlyContinue"
    $canhGac = Start-Process -FilePath 'powershell.exe' -ArgumentList @('-NoProfile', '-NonInteractive', '-Command', $lenh) -WindowStyle Hidden -PassThru
}
catch {
    Write-Warning ("Khong tao duoc tien trinh canh gac: " + $_.Exception.Message)
}

function Invoke-ChoXuLy([int]$ms) {
    $dongHo = [System.Diagnostics.Stopwatch]::StartNew()
    do {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 15
    } while ($dongHo.ElapsedMilliseconds -lt $ms)
}

function Save-AnhForm($f, [string]$duongDan) {
    if ($ManHinhThat) {
        # Chup vung khach cua cua so tu man hinh that.
        $goc = $f.PointToScreen([System.Drawing.Point]::Empty)
        $w = $f.ClientSize.Width
        $h = $f.ClientSize.Height
        $bmp = New-Object System.Drawing.Bitmap $w, $h
        $g = [System.Drawing.Graphics]::FromImage($bmp)
        try { $g.CopyFromScreen($goc.X, $goc.Y, 0, 0, (New-Object System.Drawing.Size $w, $h)) }
        finally { $g.Dispose() }
    }
    else {
        # Ve ca cua so roi cat lay vung khach (bo thanh tieu de cua Windows neu co).
        $toan = New-Object System.Drawing.Bitmap $f.Width, $f.Height
        $f.DrawToBitmap($toan, (New-Object System.Drawing.Rectangle 0, 0, $f.Width, $f.Height))
        $goc = $f.PointToScreen([System.Drawing.Point]::Empty)
        $dx = [Math]::Max(0, $goc.X - $f.Left)
        $dy = [Math]::Max(0, $goc.Y - $f.Top)
        $kc = $f.ClientSize
        $w = [Math]::Min($kc.Width, $f.Width - $dx)
        $h = [Math]::Min($kc.Height, $f.Height - $dy)
        $bmp = $toan.Clone((New-Object System.Drawing.Rectangle $dx, $dy, $w, $h), $toan.PixelFormat)
        $toan.Dispose()
    }
    try { $bmp.Save($duongDan, [System.Drawing.Imaging.ImageFormat]::Png) }
    finally { $bmp.Dispose() }
    Write-Output $duongDan
}

function Show-FormDeChup($f, [bool]$doiKichThuoc) {
    $f.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $f.ShowInTaskbar = $false
    $f.WindowState = [System.Windows.Forms.FormWindowState]::Normal
    if ($doiKichThuoc) {
        # MaximumSize lon cho phep cua so to hon man hinh that (Windows mac dinh gioi han theo man hinh).
        $f.MinimumSize = New-Object System.Drawing.Size 0, 0
        $f.MaximumSize = New-Object System.Drawing.Size $Rong, $Cao
        $f.Size = New-Object System.Drawing.Size $Rong, $Cao
    }
    if ($ManHinhThat) {
        $f.Location = New-Object System.Drawing.Point 0, 0
        $f.TopMost = $true
    }
    else {
        $f.Location = New-Object System.Drawing.Point -25000, 0
    }
    $f.Show()
    Invoke-ChoXuLy $ChoMs
}

$cacForm = New-Object System.Collections.ArrayList
try {
    $AppDir = (Resolve-Path $AppDir).Path
    if (-not $OutDir) { $OutDir = Join-Path $AppDir 'AnhChup' }
    if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Force $OutDir | Out-Null }
    $OutDir = (Resolve-Path $OutDir).Path

    Add-Type -AssemblyName System.Windows.Forms
    Add-Type -AssemblyName System.Drawing
    try { [System.Windows.Forms.Application]::SetUnhandledExceptionMode([System.Windows.Forms.UnhandledExceptionMode]::ThrowException) } catch { }
    try { [System.Windows.Forms.Application]::EnableVisualStyles() } catch { }
    try { [System.Windows.Forms.Application]::SetCompatibleTextRenderingDefault($false) } catch { }

    $vi = [System.Globalization.CultureInfo]::GetCultureInfo('vi-VN')
    [System.Threading.Thread]::CurrentThread.CurrentCulture = $vi
    [System.Threading.Thread]::CurrentThread.CurrentUICulture = $vi

    $exe = Join-Path $AppDir 'QuanLyNhanVienNhaHang.exe'
    $asm = [System.Reflection.Assembly]::LoadFrom($exe)

    [QuanLyNhanVienNhaHang.DAL.XmlDataContext]::KhoiTao($AppDir) | Out-Null
    (New-Object QuanLyNhanVienNhaHang.DAL.CauHinhDAL).DamBaoTonTai()
    [QuanLyNhanVienNhaHang.GUI.ThongBao]::CheDoTuDong = $true

    # "Quan Tri Vien" co dau, dung ma ky tu de file .ps1 van la ASCII.
    $hoTen = -join ([char[]](0x51, 0x75, 0x1EA3, 0x6E, 0x20, 0x54, 0x72, 0x1ECB, 0x20, 0x56, 0x69, 0xEA, 0x6E))
    $tk = New-Object QuanLyNhanVienNhaHang.DTO.TaiKhoan
    $tk.TenDangNhap = 'admin'
    $tk.HoTen = $hoTen
    $tk.VaiTro = [QuanLyNhanVienNhaHang.DTO.VaiTro]$VaiTro
    [QuanLyNhanVienNhaHang.BUS.PhienDangNhap]::BatDau($tk)

    if ($Form) {
        $kieu = $asm.GetType($Form, $true)
        $thamSo = @()
        if ($FormArg) { $thamSo = @($FormArg -split '\|') }
        $ctor = $kieu.GetConstructors() | Where-Object { $_.GetParameters().Count -eq $thamSo.Count } | Select-Object -First 1
        if (-not $ctor -and $thamSo.Count -eq 1) {
            $ctor = $kieu.GetConstructors() | Where-Object { $_.GetParameters().Count -eq 2 } | Select-Object -First 1
            if ($ctor) { $thamSo = @([System.IO.Path]::GetFileNameWithoutExtension($thamSo[0]), $thamSo[0]) }
        }
        if (-not $ctor) { throw ("Khong tim thay constructor phu hop cho " + $Form) }
        $f = $ctor.Invoke([object[]]$thamSo)
        [void]$cacForm.Add($f)
        Show-FormDeChup $f ($f -is [QuanLyNhanVienNhaHang.GUI.FrmMain])
        Save-AnhForm $f (Join-Path $OutDir ($kieu.Name + '.png'))
    }
    elseif ($ManHinh -eq 'DangNhap') {
        $f = New-Object QuanLyNhanVienNhaHang.GUI.FrmDangNhap
        [void]$cacForm.Add($f)
        Show-FormDeChup $f $false
        Save-AnhForm $f (Join-Path $OutDir 'DangNhap.png')
    }
    else {
        if ($ManHinh -eq 'TatCa') {
            $cacMa = @([QuanLyNhanVienNhaHang.BUS.ChucNang]::TatCa | Where-Object { [QuanLyNhanVienNhaHang.BUS.PhienDangNhap]::CoQuyen($_) })
        }
        else {
            $cacMa = @($ManHinh)
        }
        $f = New-Object QuanLyNhanVienNhaHang.GUI.FrmMain
        [void]$cacForm.Add($f)
        Show-FormDeChup $f $true
        foreach ($ma in $cacMa) {
            try {
                $f.ChuyenManHinh($ma)
                Invoke-ChoXuLy $ChoMs
                Save-AnhForm $f (Join-Path $OutDir ($ma + '.png'))
            }
            catch {
                Write-Warning ("Loi khi chup " + $ma + ": " + $_.Exception.ToString())
            }
        }
    }
}
catch {
    Write-Error ("ChupManHinh that bai: " + $_.Exception.ToString())
}
finally {
    foreach ($f in $cacForm) {
        try { $f.Close(); $f.Dispose() } catch { }
    }
    try { [System.Windows.Forms.Application]::DoEvents() } catch { }
    if ($canhGac -and -not $canhGac.HasExited) {
        try { $canhGac.Kill() } catch { }
    }
}
