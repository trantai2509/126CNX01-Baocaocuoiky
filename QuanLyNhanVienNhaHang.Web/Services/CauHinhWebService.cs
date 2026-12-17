using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class CauHinhWebService
    {
        private static readonly Regex MauSoDienThoai = new Regex(@"^[0-9+][0-9 .\-]{7,19}$", RegexOptions.Compiled);
        private const decimal TienToiDa = 1000000000m;

        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly WebPermissionGuard _guard;

        public CauHinhWebService(SqlConnectionFactory factory, XmlMirrorService mirror, WebPermissionGuard guard)
        {
            _factory = factory;
            _mirror = mirror;
            _guard = guard;
        }

        public CauHinh Lay()
        {
            var ch = new CauHinh();
            using var conn = _factory.OpenPrimary();
            using (var cmd = new SqlCommand(@"
SELECT TOP 1 TenNhaHang, DiaChi, SoDienThoai, Email,
       SoPhutChoPhepMuon, SoPhutChoPhepVeSom, SoPhutToiThieuTangCa,
       NgayCongChuan, HeSoTangCaNgayThuong, HeSoTangCaNgayNghi, HeSoTangCaNgayLe,
       PhatDiMuonMoiLan, PhatNghiKhongPhep, ThuongChuyenCan, SoLanMuonToiDaDuocThuong,
       TyLeBHXH, TyLeBHYT, TyLeBHTN, SoNgayCongToiThieuDongBH, LuongToiThieuVung
FROM dbo.CauHinh WHERE Id = 1", conn))
            using (var r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    ch.TenNhaHang = r.GetString(0);
                    ch.DiaChi = r.GetString(1);
                    ch.SoDienThoai = r.GetString(2);
                    ch.Email = WebHelpers.Str(r, 3);
                    ch.SoPhutChoPhepMuon = r.GetInt32(4);
                    ch.SoPhutChoPhepVeSom = r.GetInt32(5);
                    ch.SoPhutToiThieuTangCa = r.GetInt32(6);
                    ch.NgayCongChuan = r.GetDecimal(7);
                    ch.HeSoTangCaNgayThuong = r.GetDecimal(8);
                    ch.HeSoTangCaNgayNghi = r.GetDecimal(9);
                    ch.HeSoTangCaNgayLe = r.GetDecimal(10);
                    ch.PhatDiMuonMoiLan = r.GetDecimal(11);
                    ch.PhatNghiKhongPhep = r.GetDecimal(12);
                    ch.ThuongChuyenCan = r.GetDecimal(13);
                    ch.SoLanMuonToiDaDuocThuong = r.GetInt32(14);
                    ch.TyLeBHXH = r.GetDecimal(15);
                    ch.TyLeBHYT = r.GetDecimal(16);
                    ch.TyLeBHTN = r.GetDecimal(17);
                    ch.SoNgayCongToiThieuDongBH = r.GetInt32(18);
                    ch.LuongToiThieuVung = r.GetDecimal(19);
                }
            }

            ch.DanhSachNgayLe = new List<NgayNghiLe>();
            using (var cmdLe = new SqlCommand("SELECT Ngay, Ten FROM dbo.NgayNghiLe ORDER BY Ngay", conn))
            using (var rLe = cmdLe.ExecuteReader())
            {
                while (rLe.Read())
                {
                    ch.DanhSachNgayLe.Add(new NgayNghiLe
                    {
                        Ngay = rLe.GetDateTime(0).Date,
                        Ten = rLe.GetString(1)
                    });
                }
            }
            return ch;
        }

        public List<string> KiemTra(CauHinh ch)
        {
            var loi = new List<string>();
            if (ch == null)
            {
                loi.Add("Thiếu dữ liệu cấu hình.");
                return loi;
            }

            if (string.IsNullOrWhiteSpace(ch.TenNhaHang)) loi.Add("Vui lòng nhập tên nhà hàng.");
            else if (ch.TenNhaHang.Length > 100) loi.Add("Tên nhà hàng tối đa 100 ký tự.");
            if (string.IsNullOrWhiteSpace(ch.DiaChi)) loi.Add("Vui lòng nhập địa chỉ nhà hàng.");
            else if (ch.DiaChi.Length > 500) loi.Add("Địa chỉ tối đa 500 ký tự.");
            if (string.IsNullOrWhiteSpace(ch.SoDienThoai) || !MauSoDienThoai.IsMatch(ch.SoDienThoai))
                loi.Add("Số điện thoại nhà hàng không hợp lệ (8–20 ký tự gồm chữ số, khoảng trắng, dấu chấm, gạch nối).");
            if (!string.IsNullOrWhiteSpace(ch.Email) && !QuyTac.LaEmailHopLe(ch.Email))
                loi.Add("Email nhà hàng không hợp lệ.");

            KiemTraKhoang(loi, ch.SoPhutChoPhepMuon, 0, 60, "Số phút cho phép đi muộn");
            KiemTraKhoang(loi, ch.SoPhutChoPhepVeSom, 0, 60, "Số phút cho phép về sớm");
            KiemTraKhoang(loi, ch.SoPhutToiThieuTangCa, 0, 240, "Số phút tối thiểu để tính tăng ca");

            if (ch.NgayCongChuan < 20 || ch.NgayCongChuan > 31 || WebHelpers.QuaSoLe(ch.NgayCongChuan, 1))
                loi.Add("Ngày công chuẩn phải từ 20 đến 31 (tối đa 1 chữ số thập phân).");

            bool heSoHopLe = ch.HeSoTangCaNgayThuong >= 1 && ch.HeSoTangCaNgayThuong <= ch.HeSoTangCaNgayNghi
                             && ch.HeSoTangCaNgayNghi <= ch.HeSoTangCaNgayLe && ch.HeSoTangCaNgayLe <= 5;
            if (!heSoHopLe) loi.Add("Hệ số tăng ca phải thỏa: 1 ≤ ngày thường ≤ ngày nghỉ ≤ ngày lễ ≤ 5.");
            if (WebHelpers.QuaSoLe(ch.HeSoTangCaNgayThuong, 2) || WebHelpers.QuaSoLe(ch.HeSoTangCaNgayNghi, 2)
                || WebHelpers.QuaSoLe(ch.HeSoTangCaNgayLe, 2))
                loi.Add("Hệ số tăng ca tối đa 2 chữ số thập phân.");

            KiemTraTien(loi, ch.PhatDiMuonMoiLan, "Tiền phạt đi muộn");
            KiemTraTien(loi, ch.PhatNghiKhongPhep, "Tiền phạt nghỉ không phép");
            KiemTraTien(loi, ch.ThuongChuyenCan, "Thưởng chuyên cần");
            KiemTraKhoang(loi, ch.SoLanMuonToiDaDuocThuong, 0, 31, "Số lần đi muộn tối đa vẫn được thưởng");

            KiemTraTyLe(loi, ch.TyLeBHXH, "Tỷ lệ BHXH");
            KiemTraTyLe(loi, ch.TyLeBHYT, "Tỷ lệ BHYT");
            KiemTraTyLe(loi, ch.TyLeBHTN, "Tỷ lệ BHTN");
            if (ch.TongTyLeBaoHiem > 50) loi.Add("Tổng tỷ lệ bảo hiểm người lao động đóng không được vượt quá 50%.");
            KiemTraKhoang(loi, ch.SoNgayCongToiThieuDongBH, 0, 31, "Số ngày công tối thiểu để đóng bảo hiểm");
            if (ch.LuongToiThieuVung < 1 || ch.LuongToiThieuVung > 100000000)
                loi.Add("Lương tối thiểu vùng phải từ 1 đến 100.000.000 đ.");

            var dsNgayLe = ch.DanhSachNgayLe ?? new List<NgayNghiLe>();
            foreach (var le in dsNgayLe)
            {
                if (string.IsNullOrWhiteSpace(le.Ten)) loi.Add("Ngày lễ " + DinhDang.Ngay(le.Ngay) + " chưa có tên.");
                else if (le.Ten.Length > 100) loi.Add("Tên ngày lễ " + DinhDang.Ngay(le.Ngay) + " tối đa 100 ký tự.");
            }
            foreach (var trung in dsNgayLe.GroupBy(n => n.Ngay.Date).Where(g => g.Count() > 1))
                loi.Add("Ngày lễ " + DinhDang.Ngay(trung.Key) + " bị khai báo trùng.");
            return loi;
        }

        public void Luu(CauHinh ch, bool boQuaQuyenKhiTestNoiBo = false)
        {
            if (!boQuaQuyenKhiTestNoiBo) _guard.DamBaoQuyenSua(ChucNangWeb.CaiDat);
            if (ch == null) throw new ArgumentNullException(nameof(ch));

            CauHinh c = ch.SaoChep();
            c.TenNhaHang = QuyTac.ChuanHoaChuoi(c.TenNhaHang);
            c.DiaChi = QuyTac.ChuanHoaChuoi(c.DiaChi);
            c.SoDienThoai = QuyTac.ChuanHoaChuoi(c.SoDienThoai);
            c.Email = QuyTac.ChuanHoaChuoi(c.Email);
            if (c.Email != null) c.Email = c.Email.ToLowerInvariant();
            c.PhatDiMuonMoiLan = QuyTac.LamTronTien(c.PhatDiMuonMoiLan);
            c.PhatNghiKhongPhep = QuyTac.LamTronTien(c.PhatNghiKhongPhep);
            c.ThuongChuyenCan = QuyTac.LamTronTien(c.ThuongChuyenCan);
            c.LuongToiThieuVung = QuyTac.LamTronTien(c.LuongToiThieuVung);
            foreach (var le in c.DanhSachNgayLe)
            {
                le.Ngay = le.Ngay.Date;
                le.Ten = QuyTac.ChuanHoaChuoi(le.Ten);
            }
            c.DanhSachNgayLe.Sort((a, b) => a.Ngay.CompareTo(b.Ngay));

            WebHelpers.NemNeuCoLoi(KiemTra(c));

            using var conn = _factory.OpenPrimary();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmd = new SqlCommand(@"
UPDATE dbo.CauHinh SET
    TenNhaHang = @TenNhaHang, DiaChi = @DiaChi, SoDienThoai = @SoDienThoai, Email = @Email,
    SoPhutChoPhepMuon = @Muon, SoPhutChoPhepVeSom = @VeSom, SoPhutToiThieuTangCa = @OtMin,
    NgayCongChuan = @NgayChuan, HeSoTangCaNgayThuong = @HsThuong, HeSoTangCaNgayNghi = @HsNghi, HeSoTangCaNgayLe = @HsLe,
    PhatDiMuonMoiLan = @PhatMuon, PhatNghiKhongPhep = @PhatNghi, ThuongChuyenCan = @ThuongCC, SoLanMuonToiDaDuocThuong = @MuonMax,
    TyLeBHXH = @Bhxh, TyLeBHYT = @Bhyt, TyLeBHTN = @Bhtn, SoNgayCongToiThieuDongBH = @CongBh, LuongToiThieuVung = @LuongMin
WHERE Id = 1", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@TenNhaHang", c.TenNhaHang);
                    cmd.Parameters.AddWithValue("@DiaChi", c.DiaChi);
                    cmd.Parameters.AddWithValue("@SoDienThoai", c.SoDienThoai);
                    cmd.Parameters.AddWithValue("@Email", WebHelpers.DbVal(c.Email));
                    cmd.Parameters.AddWithValue("@Muon", c.SoPhutChoPhepMuon);
                    cmd.Parameters.AddWithValue("@VeSom", c.SoPhutChoPhepVeSom);
                    cmd.Parameters.AddWithValue("@OtMin", c.SoPhutToiThieuTangCa);
                    cmd.Parameters.AddWithValue("@NgayChuan", c.NgayCongChuan);
                    cmd.Parameters.AddWithValue("@HsThuong", c.HeSoTangCaNgayThuong);
                    cmd.Parameters.AddWithValue("@HsNghi", c.HeSoTangCaNgayNghi);
                    cmd.Parameters.AddWithValue("@HsLe", c.HeSoTangCaNgayLe);
                    cmd.Parameters.AddWithValue("@PhatMuon", c.PhatDiMuonMoiLan);
                    cmd.Parameters.AddWithValue("@PhatNghi", c.PhatNghiKhongPhep);
                    cmd.Parameters.AddWithValue("@ThuongCC", c.ThuongChuyenCan);
                    cmd.Parameters.AddWithValue("@MuonMax", c.SoLanMuonToiDaDuocThuong);
                    cmd.Parameters.AddWithValue("@Bhxh", c.TyLeBHXH);
                    cmd.Parameters.AddWithValue("@Bhyt", c.TyLeBHYT);
                    cmd.Parameters.AddWithValue("@Bhtn", c.TyLeBHTN);
                    cmd.Parameters.AddWithValue("@CongBh", c.SoNgayCongToiThieuDongBH);
                    cmd.Parameters.AddWithValue("@LuongMin", c.LuongToiThieuVung);
                    cmd.ExecuteNonQuery();
                }

                using (var del = new SqlCommand("DELETE FROM dbo.NgayNghiLe", conn, tran))
                    del.ExecuteNonQuery();

                foreach (var le in c.DanhSachNgayLe)
                {
                    using var ins = new SqlCommand("INSERT INTO dbo.NgayNghiLe (Ngay, Ten) VALUES (@Ngay, @Ten)", conn, tran);
                    ins.Parameters.AddWithValue("@Ngay", le.Ngay);
                    ins.Parameters.AddWithValue("@Ten", le.Ten);
                    ins.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }

            _mirror.DongBoCauHinhRaXml(c);
        }

        public void ThemNgayLe(DateTime ngay, string ten)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CaiDat);
            var ch = Lay();
            ngay = ngay.Date;
            ten = QuyTac.ChuanHoaChuoi(ten);
            if (string.IsNullOrWhiteSpace(ten))
                throw new BusinessException("Vui lòng nhập tên ngày lễ.");
            if (ch.DanhSachNgayLe.Any(n => n.Ngay.Date == ngay))
                throw new BusinessException("Ngày lễ " + DinhDang.Ngay(ngay) + " đã tồn tại.");
            ch.DanhSachNgayLe.Add(new NgayNghiLe { Ngay = ngay, Ten = ten });
            Luu(ch);
        }

        public void XoaNgayLe(DateTime ngay)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CaiDat);
            var ch = Lay();
            int removed = ch.DanhSachNgayLe.RemoveAll(n => n.Ngay.Date == ngay.Date);
            if (removed == 0)
                throw new BusinessException("Không tìm thấy ngày lễ " + DinhDang.Ngay(ngay) + ".");
            Luu(ch);
        }

        private static void KiemTraKhoang(List<string> loi, int val, int min, int max, string ten)
        {
            if (val < min || val > max) loi.Add($"{ten} phải từ {min} đến {max}.");
        }
        private static void KiemTraTien(List<string> loi, decimal val, string ten)
        {
            if (val < 0 || val > TienToiDa) loi.Add($"{ten} phải từ 0 đến 1.000.000.000 đ.");
        }
        private static void KiemTraTyLe(List<string> loi, decimal val, string ten)
        {
            if (val < 0 || val > 100 || WebHelpers.QuaSoLe(val, 2))
                loi.Add($"{ten} phải từ 0 đến 100% (tối đa 2 chữ số thập phân).");
        }
    }
}
