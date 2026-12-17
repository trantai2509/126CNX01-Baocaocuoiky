<#
  KiemThu.ps1 — Bộ kiểm thử tự động tầng nghiệp vụ và dữ liệu XML.
  Chạy trên một bản sao dữ liệu mẫu riêng (thư mục tạm), không đụng tới dữ liệu thật.

  Cách chạy (sau khi build, ví dụ bằng tools\KiemTraBuild.ps1 -OutDir <thư mục>):
      powershell -ExecutionPolicy Bypass -File tools\KiemThu.ps1 -AppDir <thư mục chứa QuanLyNhanVienNhaHang.exe>
  Kết quả: bảng ĐẠT/KHÔNG ĐẠT trên màn hình và file docs\kiem-thu.json (dùng cho báo cáo).
#>
param(
  [Parameter(Mandatory = $true)][string]$AppDir,
  [string]$XuatJson = (Join-Path $PSScriptRoot "..\docs\kiem-thu.json")
)
$ErrorActionPreference = 'Stop'
[Reflection.Assembly]::LoadFrom((Join-Path $AppDir "QuanLyNhanVienNhaHang.exe")) | Out-Null
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$vi = New-Object Globalization.CultureInfo 'vi-VN'
[Threading.Thread]::CurrentThread.CurrentCulture = $vi
[Threading.Thread]::CurrentThread.CurrentUICulture = $vi

$thuMuc = Join-Path $env:TEMP ("qlnv_kiemthu_" + (Get-Date -Format 'yyyyMMdd_HHmmss'))
New-Item -ItemType Directory -Path $thuMuc | Out-Null
Copy-Item (Join-Path $AppDir 'Schemas') $thuMuc -Recurse
Copy-Item (Join-Path $AppDir 'Reports') $thuMuc -Recurse
$ctx = [QuanLyNhanVienNhaHang.DAL.XmlDataContext]::KhoiTao($thuMuc)
[QuanLyNhanVienNhaHang.BUS.DuLieuMauBUS]::DamBaoDuLieuBanDau()

$ketQua = New-Object System.Collections.Generic.List[object]
function KT([string]$ma, [string]$moTa, [string]$mongDoi, [scriptblock]$khoi) {
  $ghiChu = ''
  try { $kq = & $khoi; $dat = [bool]$kq } catch { $dat = $false; $ghiChu = $_.Exception.Message }
  if ($dat -and $script:thongTin) { $ghiChu = $script:thongTin }
  $script:thongTin = ''
  $ketQua.Add([pscustomobject]@{ Ma = $ma; MoTa = $moTa; MongDoi = $mongDoi; KetQua = $(if ($dat) { 'Đạt' } else { 'Không đạt' }); GhiChu = $ghiChu })
}
# true nếu khối lệnh ném BusinessException (hoặc XmlValidationException khi $loai = 'xsd'); ghi lại thông điệp.
function BiChan([scriptblock]$khoi, [string]$loai = 'bus') {
  try { & $khoi | Out-Null; return $false }
  catch {
    $e = $_.Exception; while ($e.InnerException -ne $null -and $e -is [System.Management.Automation.MethodInvocationException]) { $e = $e.InnerException }
    if ($e.InnerException -ne $null -and -not ($e -is [QuanLyNhanVienNhaHang.BUS.BusinessException]) -and -not ($e -is [QuanLyNhanVienNhaHang.DAL.XmlDataException])) { $e = $e.InnerException }
    $script:thongTin = ($e.Message -split "`n")[0]
    if ($loai -eq 'xsd') { return $e -is [QuanLyNhanVienNhaHang.DAL.XmlValidationException] }
    return $e -is [QuanLyNhanVienNhaHang.BUS.BusinessException]
  }
}
function TaoNV([string]$ma, [string]$ten, [string]$cccd, [string]$sdt) {
  $n = New-Object QuanLyNhanVienNhaHang.DTO.NhanVien
  $n.MaNV = $ma; $n.MaBP = 'BP01'; $n.HoTen = $ten; $n.NgaySinh = [datetime]'2000-05-10'; $n.CCCD = $cccd; $n.SoDienThoai = $sdt
  $n.ChucVu = 'Nhân viên phục vụ'; $n.NgayVaoLam = [datetime]::Today.AddDays(-30); $n.LuongCoBan = 6500000; $n.PhuCap = 300000
  return $n
}

$nvBus = New-Object QuanLyNhanVienNhaHang.BUS.NhanVienBUS
$bpBus = New-Object QuanLyNhanVienNhaHang.BUS.BoPhanBUS
$caBus = New-Object QuanLyNhanVienNhaHang.BUS.CaLamBUS
$pcBus = New-Object QuanLyNhanVienNhaHang.BUS.PhanCaBUS
$ccBus = New-Object QuanLyNhanVienNhaHang.BUS.ChamCongBUS
$lBus = New-Object QuanLyNhanVienNhaHang.BUS.LuongBUS
$homNay = [datetime]::Today
$thangTruoc = $homNay.AddMonths(-1)
$tt = $thangTruoc.Month; $nt = $thangTruoc.Year
$D = $homNay.AddDays(25)   # ngày ngoài lịch mẫu (lịch mẫu kéo dài đến hôm nay + 13 ngày)

KT 'TC01' 'Khởi tạo dữ liệu mẫu' '8 file XML hợp lệ theo XSD' { $ctx.KiemTraToanBo().Count -eq 0 -and $nvBus.LayTatCa().Count -ge 30 }
KT 'TC02' 'Thêm nhân viên hợp lệ' 'Thêm thành công, có trong NhanVien.xml' { $n = TaoNV ($nvBus.TaoMaMoi()) 'trần thị kiểm thử' '079300123499' '0901112299'; $nvBus.Them($n); $x = $nvBus.LayTheoMa($n.MaNV); $script:thongTin = 'Họ tên chuẩn hóa: ' + $x.HoTen; $x -ne $null -and $x.HoTen -eq 'Trần Thị Kiểm Thử' }
KT 'TC03' 'Thêm nhân viên trùng CCCD' 'Bị từ chối, báo trùng CCCD' { BiChan { $nvBus.Them((TaoNV ($nvBus.TaoMaMoi()) 'Lê Văn Trùng' '079300123499' '0901112288')) } }
KT 'TC04' 'Số điện thoại sai định dạng (0123)' 'Bị từ chối' { BiChan { $nvBus.Them((TaoNV ($nvBus.TaoMaMoi()) 'Lê Văn Sai' '079300123488' '0123')) } }
KT 'TC05' 'Nhân viên chưa đủ 15 tuổi' 'Bị từ chối theo Bộ luật Lao động' { $n = TaoNV ($nvBus.TaoMaMoi()) 'Lê Văn Nhỏ' '079300123477' '0901112277'; $n.NgaySinh = $homNay.AddYears(-14); BiChan { $nvBus.Them($n) } }
KT 'TC06' 'Lương thấp hơn lương tối thiểu vùng' 'Bị từ chối' { $n = TaoNV ($nvBus.TaoMaMoi()) 'Lê Văn Thấp' '079300123466' '0901112266'; $n.LuongCoBan = 3000000; BiChan { $nvBus.Them($n) } }
KT 'TC07' 'Ghi dữ liệu sai lược đồ thẳng qua DAL' 'XSD chặn, file không đổi' { $dal = New-Object QuanLyNhanVienNhaHang.DAL.NhanVienDAL; $truoc = $dal.Dem(); $n = TaoNV 'NV999' 'Lê Văn Xsd' '079300123455' '12345'; (BiChan { $dal.Them($n) } 'xsd') -and $dal.Dem() -eq $truoc }
KT 'TC08' 'Tìm kiếm không dấu "nguyen"' 'Trả về các nhân viên họ Nguyễn' { $ds = $nvBus.TimKiem('nguyen', $null, $null, $null); $script:thongTin = "$($ds.Count) kết quả"; $ds.Count -gt 0 -and @($ds | Where-Object { -not ([QuanLyNhanVienNhaHang.BUS.QuyTac]::BoDau($_.HoTen + ' ' + $_.Email + ' ' + $_.ChucVu)).Contains('nguyen') }).Count -eq 0 }
KT 'TC09' 'Xóa nhân viên đã có chấm công' 'Bị chặn, gợi ý chuyển Đã nghỉ việc' { BiChan { $nvBus.Xoa('NV001') } }
KT 'TC10' 'Xóa bộ phận còn nhân viên' 'Bị chặn' { BiChan { $bpBus.Xoa('BP01') } }

$dangLam = @($nvBus.LayDangLam() | Where-Object { $_.NgayVaoLam -le $homNay.AddDays(-30) })
$a = $dangLam[0].MaNV; $b = $dangLam[1].MaNV
KT 'TC11' 'Phân ca tối (22:00–06:00) rồi ca sáng hôm sau' 'Cả hai hợp lệ (không chồng giờ)' { $pcBus.PhanCong($a, 'CA03', $D) | Out-Null; $pcBus.PhanCong($a, 'CA01', $D.AddDays(1)) | Out-Null; $true }
$caThu = New-Object QuanLyNhanVienNhaHang.DTO.CaLam
$caThu.MaCa = $caBus.TaoMaMoi(); $caThu.TenCa = 'Ca kiểm thử'; $caThu.GioBatDau = [timespan]'05:00'; $caThu.GioKetThuc = [timespan]'13:00'; $caThu.SoNguoiToiDa = 1; $caThu.MauHienThi = '#0891B2'
$caBus.Them($caThu)
KT 'TC12' 'Phân ca 05:00–13:00 trùng với ca tối hôm trước' 'Bị từ chối do trùng giờ' { BiChan { $pcBus.PhanCong($a, $caThu.MaCa, $D.AddDays(1)) } }
KT 'TC13' 'Vượt định biên của ca (tối đa 1 người)' 'Người thứ hai bị từ chối' { $pcBus.PhanCong($b, $caThu.MaCa, $D.AddDays(3)) | Out-Null; BiChan { $pcBus.PhanCong($a, $caThu.MaCa, $D.AddDays(3)) } }
KT 'TC14' 'Phân ca hàng loạt 2 nhân viên × 3 ngày, chạy lại lần 2' 'Lần 1 thêm 6, lần 2 bỏ qua 6 (trùng)' {
  $thu = [System.DayOfWeek[]]@(0, 1, 2, 3, 4, 5, 6)
  $k1 = $pcBus.PhanCaHangLoat([string[]]@($a, $b), [string[]]@('CA02'), $D.AddDays(7), $D.AddDays(9), $thu)
  $k2 = $pcBus.PhanCaHangLoat([string[]]@($a, $b), [string[]]@('CA02'), $D.AddDays(7), $D.AddDays(9), $thu)
  $script:thongTin = 'Lần 1: ' + $k1.TomTat + '; lần 2: ' + $k2.TomTat
  $k1.SoThanhCong -eq 6 -and $k2.SoBoQua -eq 6 }

$dongHomNay = $ccBus.LayBangChamCongNgay($homNay, $null, $null)
$caChieu = @($dongHomNay | Where-Object { $_.MaCa -eq 'CA02' -and -not $_.DaChamCong })[0]
$caToi = @($dongHomNay | Where-Object { $_.MaCa -eq 'CA03' -and -not $_.DaChamCong })[0]
KT 'TC15' 'Chấm công ca chiều đúng giờ (14:00–22:00)' 'Trạng thái Đúng giờ, 8 giờ làm' { $c = $ccBus.GhiNhan($caChieu.MaPC, [timespan]'13:58', [timespan]'22:03', $null, $null, $null); $c.TrangThai -eq 'DungGio' -and $c.SoGioLam -eq 8 }
KT 'TC16' 'Chấm công đến 14:12 (muộn 12 phút)' 'Trạng thái Đi muộn, 12 phút' { $c = $ccBus.GhiNhan($caChieu.MaPC, [timespan]'14:12', [timespan]'22:00', $null, $null, $null); $script:thongTin = "Giờ làm $($c.SoGioLam)"; $c.TrangThai -eq 'DiMuon' -and $c.SoPhutMuon -eq 12 }
KT 'TC17' 'Ca qua đêm: vào 22:12, ra 07:10 hôm sau' 'Đi muộn 12 phút, 7,8 giờ làm, tăng ca 1 giờ' { $c = $ccBus.GhiNhan($caToi.MaPC, [timespan]'22:12', [timespan]'07:10', $null, $null, $null); $c.TrangThai -eq 'DiMuon' -and $c.SoGioLam -eq 7.8 -and $c.SoGioTangCa -eq 1 }
KT 'TC18' 'Chấm công cho ca ở tương lai' 'Bị từ chối' { $pc = @($pcBus.LayTheoNgay($D) | Where-Object { $_.MaNV -eq $a })[0]; BiChan { $ccBus.GhiNhan($pc.MaPC, [timespan]'22:00', [timespan]'06:00', $null, $null, $null) } }

KT 'TC19' "Tính lương tháng $($tt.ToString('00'))/$nt" 'Có bảng lương, tổng khớp chi tiết' { $bl = $lBus.TinhLuong($tt, $nt); $tong = ($bl.ChiTiet | Measure-Object ThucLinh -Sum).Sum; $script:thongTin = "$($bl.SoNhanVien) nhân viên, tổng thực lĩnh " + $tong.ToString('#,##0', $vi); $bl.SoNhanVien -gt 0 -and $tong -eq $bl.TongThucLinh }
KT 'TC20' 'Công thức lương (ví dụ tính tay)' 'Thực lĩnh = 7.160.700 đ' {
  $cfg = New-Object QuanLyNhanVienNhaHang.DTO.CauHinh
  $ca = New-Object QuanLyNhanVienNhaHang.DTO.CaLam; $ca.MaCa = 'CA01'; $ca.TenCa = 'Ca sáng'; $ca.GioBatDau = [timespan]'06:00'; $ca.GioKetThuc = [timespan]'14:00'
  $tuDien = New-Object 'System.Collections.Generic.Dictionary[string,QuanLyNhanVienNhaHang.DTO.CaLam]'; $tuDien['CA01'] = $ca
  $ds = New-Object 'System.Collections.Generic.List[QuanLyNhanVienNhaHang.DTO.ChamCong]'
  for ($i = 1; $i -le 24; $i++) { $r = New-Object QuanLyNhanVienNhaHang.DTO.ChamCong; $r.MaCa = 'CA01'; $r.Ngay = [datetime]::new(2026, 10, $i); $r.TrangThai = 'DungGio'; $r.SoGioLam = 8; if ($i -eq 5) { $r.SoGioTangCa = 2 }; $ds.Add($r) }
  $r = New-Object QuanLyNhanVienNhaHang.DTO.ChamCong; $r.MaCa = 'CA01'; $r.Ngay = [datetime]'2026-10-26'; $r.TrangThai = 'DiMuon'; $r.SoGioLam = 7.67; $r.SoPhutMuon = 20; $ds.Add($r)
  $r = New-Object QuanLyNhanVienNhaHang.DTO.ChamCong; $r.MaCa = 'CA01'; $r.Ngay = [datetime]'2026-10-27'; $r.TrangThai = 'NghiKhongPhep'; $ds.Add($r)
  $n = TaoNV 'NV900' 'Nguyễn Văn Mẫu' '079300123400' '0901112200'; $n.LuongCoBan = 7800000; $n.PhuCap = 520000
  $ct = [QuanLyNhanVienNhaHang.BUS.LuongBUS]::TinhChiTiet($n, 'Phục vụ', $ds, $tuDien, $cfg, 0, 0, $null)
  $script:thongTin = "Ngày công $($ct.NgayCong); thu nhập $($ct.TongThuNhap.ToString('#,##0', $vi)); khấu trừ $($ct.TongKhauTru.ToString('#,##0', $vi))"
  $ct.NgayCong -eq 24.96 -and $ct.LuongNgayCong -eq 7488000 -and $ct.TienTangCa -eq 112500 -and $ct.PhuCap -eq 499200 -and $ct.BaoHiem -eq 819000 -and $ct.ThucLinh -eq 7160700 }
$pcThangTruoc = @((New-Object QuanLyNhanVienNhaHang.DAL.PhanCaDAL).LayTheoThang($tt, $nt))[0]
KT 'TC21' 'Chốt bảng lương rồi sửa chấm công tháng đó' 'Bị từ chối (tháng đã khóa)' { $lBus.ChotBangLuong($tt, $nt, 'admin'); BiChan { $ccBus.GhiNhan($pcThangTruoc.MaPC, [timespan]'06:00', [timespan]'14:00', $null, $null, $null) } }
KT 'TC22' 'Mở khóa bảng lương rồi sửa lại' 'Sửa được' { $lBus.MoKhoaBangLuong($tt, $nt); $ccBus.GhiNhan($pcThangTruoc.MaPC, [timespan]'06:00', [timespan]'14:00', $null, $null, $null) -ne $null }

$tkBus = New-Object QuanLyNhanVienNhaHang.BUS.TaiKhoanBUS
KT 'TC23' 'Đăng nhập đúng và sai mật khẩu' 'Đúng: vào được; sai: bị từ chối' { ($tkBus.DangNhap('admin', 'admin123')) -ne $null -and (BiChan { $tkBus.DangNhap('admin', 'sai-mat-khau') }) }
KT 'TC24' 'Thống kê nhân sự theo bộ phận' 'Tổng theo bộ phận = tổng số nhân viên' { $tk = (New-Object QuanLyNhanVienNhaHang.BUS.ThongKeBUS).LayThongKeNhanSu(); ($tk.TheoBoPhan | Measure-Object GiaTri2 -Sum).Sum -eq $tk.TongSo }
$cc = New-Object QuanLyNhanVienNhaHang.BUS.CongCuXmlBUS
KT 'TC25' 'Chạy 20 câu XPath mẫu' 'Tất cả trả về kết quả' { $loi = 0; $mau = $cc.LayCauXPathMau(); foreach ($m in $mau) { $k = $cc.ThucThiXPath($m.TenFile, $m.BieuThuc); if (-not $k.LaGiaTriDon -and $k.CacNut.Count -eq 0) { $loi++ } }; $script:thongTin = "$($mau.Count) câu"; $loi -eq 0 }
KT 'TC26' 'Kiểm tra 8 file dữ liệu theo DTD' 'Không có lỗi' { $tong = 0; foreach ($f in [QuanLyNhanVienNhaHang.DAL.TepXml]::TatCa) { $tong += $cc.KiemTraDtd($f).Count }; $tong -eq 0 }
$bc = New-Object QuanLyNhanVienNhaHang.BUS.BaoCaoBUS
KT 'TC27' 'Xuất phiếu lương bằng XSLT' 'HTML có họ tên và thực lĩnh đúng' { $bl = $lBus.LayBangLuong($tt, $nt); $ct = $bl.ChiTiet[0]; $p = $bc.XuatPhieuLuong($tt, $nt, $ct.MaNV); $h = [IO.File]::ReadAllText($p); $h.Contains($ct.HoTen) -and $h.Contains($ct.ThucLinh.ToString('#,##0', $vi)) }
KT 'TC28' 'Xuất bảng lương sang Excel (SpreadsheetML)' 'File XML hợp khuôn dạng, gốc Workbook' { $p = Join-Path $thuMuc 'BangLuong.xml'; $bc.XuatExcelBangLuong($tt, $nt, $p); $x = New-Object Xml.XmlDocument; $x.Load($p); $x.DocumentElement.LocalName -eq 'Workbook' }
$sl = New-Object QuanLyNhanVienNhaHang.BUS.SaoLuuBUS
KT 'TC29' 'Sao lưu → xóa một bộ phận → phục hồi' 'Dữ liệu trở lại như trước' { $z = $sl.SaoLuu(); $bpDal = New-Object QuanLyNhanVienNhaHang.DAL.BoPhanDAL; $truoc = $bpDal.Dem(); $bpDal.Xoa('BP07') | Out-Null; $sl.PhucHoi($z); $bpDal.Dem() -eq $truoc }
KT 'TC30' 'Phục hồi bản sao lưu chứa file sai XSD' 'Bị từ chối, dữ liệu giữ nguyên' {
  $hong = Join-Path $thuMuc 'SaoLuu_Hong.zip'
  $xml = [IO.File]::ReadAllText($ctx.DuongDan('NhanVien.xml')) -replace '<SoDienThoai>0\d{9}</SoDienThoai>', '<SoDienThoai>123</SoDienThoai>'
  $zip = [IO.Compression.ZipFile]::Open($hong, 'Create'); $e = $zip.CreateEntry('NhanVien.xml'); $w = New-Object IO.StreamWriter($e.Open()); $w.Write($xml); $w.Dispose(); $zip.Dispose()
  $truoc = (Get-FileHash $ctx.DuongDan('NhanVien.xml')).Hash
  (BiChan { $sl.PhucHoi($hong) }) -and (Get-FileHash $ctx.DuongDan('NhanVien.xml')).Hash -eq $truoc }

$ketQua | Format-Table Ma, KetQua, MoTa -AutoSize | Out-String -Width 200
$dat = @($ketQua | Where-Object { $_.KetQua -eq 'Đạt' }).Count
"Tổng: $dat/$($ketQua.Count) đạt. Dữ liệu kiểm thử: $thuMuc"
$ketQua | Where-Object { $_.KetQua -ne 'Đạt' } | ForEach-Object { "  ✗ $($_.Ma): $($_.GhiChu)" }
$json = $ketQua | ConvertTo-Json -Depth 3
[IO.File]::WriteAllText([IO.Path]::GetFullPath($XuatJson), $json, (New-Object Text.UTF8Encoding $false))
