using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Nghiệp vụ cấu hình: đọc/lưu quy định chấm công, tính lương, ngày lễ, thông tin nhà hàng.</summary>
    public class CauHinhBUS
    {
        private static readonly Regex MauSoDienThoai = new Regex(@"^[0-9+][0-9 .\-]{7,19}$");
        private const decimal TienToiDa = 1000000000m;

        private readonly CauHinhDAL _dal = new CauHinhDAL();

        /// <summary>Cấu hình hiện tại (giá trị mặc định cho phần còn thiếu).</summary>
        public CauHinh Lay()
        {
            return _dal.Lay();
        }

        /// <summary>Danh sách lỗi (rỗng = hợp lệ).</summary>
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

            if (ch.NgayCongChuan < 20 || ch.NgayCongChuan > 31 || TienIchBUS.QuaSoLe(ch.NgayCongChuan, 1))
                loi.Add("Ngày công chuẩn phải từ 20 đến 31 (tối đa 1 chữ số thập phân).");

            bool heSoHopLe = ch.HeSoTangCaNgayThuong >= 1 && ch.HeSoTangCaNgayThuong <= ch.HeSoTangCaNgayNghi
                             && ch.HeSoTangCaNgayNghi <= ch.HeSoTangCaNgayLe && ch.HeSoTangCaNgayLe <= 5;
            if (!heSoHopLe) loi.Add("Hệ số tăng ca phải thỏa: 1 ≤ ngày thường ≤ ngày nghỉ ≤ ngày lễ ≤ 5.");
            if (TienIchBUS.QuaSoLe(ch.HeSoTangCaNgayThuong, 2) || TienIchBUS.QuaSoLe(ch.HeSoTangCaNgayNghi, 2)
                || TienIchBUS.QuaSoLe(ch.HeSoTangCaNgayLe, 2))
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
            foreach (NgayNghiLe le in dsNgayLe)
            {
                if (string.IsNullOrWhiteSpace(le.Ten)) loi.Add("Ngày lễ " + DinhDang.Ngay(le.Ngay) + " chưa có tên.");
                else if (le.Ten.Length > 100) loi.Add("Tên ngày lễ " + DinhDang.Ngay(le.Ngay) + " tối đa 100 ký tự.");
            }
            foreach (var trung in dsNgayLe.GroupBy(n => n.Ngay.Date).Where(g => g.Count() > 1))
                loi.Add("Ngày lễ " + DinhDang.Ngay(trung.Key) + " bị khai báo trùng.");
            return loi;
        }

        /// <summary>Chuẩn hóa, kiểm tra rồi lưu CauHinh.xml. Lỗi → BusinessException.</summary>
        public void Luu(CauHinh ch)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CaiDat);
            if (ch == null) throw new ArgumentNullException("ch");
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
            foreach (NgayNghiLe le in c.DanhSachNgayLe)
            {
                le.Ngay = le.Ngay.Date;
                le.Ten = QuyTac.ChuanHoaChuoi(le.Ten);
            }
            c.DanhSachNgayLe.Sort((a, b) => a.Ngay.CompareTo(b.Ngay));

            TienIchBUS.NemNeuCoLoi(KiemTra(c));
            _dal.Luu(c);
        }

        private static void KiemTraKhoang(List<string> loi, int giaTri, int min, int max, string ten)
        {
            if (giaTri < min || giaTri > max) loi.Add(ten + " phải từ " + min + " đến " + max + ".");
        }

        private static void KiemTraTien(List<string> loi, decimal giaTri, string ten)
        {
            if (giaTri < 0 || giaTri > TienToiDa) loi.Add(ten + " phải từ 0 đến 1.000.000.000 đ.");
        }

        private static void KiemTraTyLe(List<string> loi, decimal giaTri, string ten)
        {
            if (giaTri < 0 || giaTri > 100 || TienIchBUS.QuaSoLe(giaTri, 2))
                loi.Add(ten + " phải từ 0 đến 100% (tối đa 2 chữ số thập phân).");
        }
    }
}
