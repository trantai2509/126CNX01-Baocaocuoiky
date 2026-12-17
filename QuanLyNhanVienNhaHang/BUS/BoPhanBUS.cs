using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Nghiệp vụ quản lý bộ phận (phục vụ, bếp, thu ngân, bảo vệ, tạp vụ...).</summary>
    public class BoPhanBUS
    {
        private static readonly Regex MauMa = new Regex(@"^BP[0-9]{2,4}$");

        private readonly BoPhanDAL _dal = new BoPhanDAL();
        private readonly NhanVienDAL _nvDal = new NhanVienDAL();

        /// <summary>Tất cả bộ phận, đã điền SoNhanVien (đang làm) và TenTruongBoPhan, sắp theo MaBP.</summary>
        public List<BoPhan> LayTatCa()
        {
            List<BoPhan> ds = _dal.LayTatCa().OrderBy(b => b.MaBP, StringComparer.Ordinal).ToList();
            DienThongTin(ds);
            return ds;
        }

        public BoPhan LayTheoMa(string maBP)
        {
            BoPhan bp = _dal.LayTheoMa(maBP);
            if (bp != null) DienThongTin(new List<BoPhan> { bp });
            return bp;
        }

        /// <summary>Từ điển MaBP → TenBoPhan (tiện cho các lớp khác điền tên bộ phận).</summary>
        public Dictionary<string, string> LayTenTheoMa()
        {
            return _dal.LayTatCa().ToDictionary(b => b.MaBP, b => b.TenBoPhan, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Mã kế tiếp dạng BP + 2 chữ số.</summary>
        public string TaoMaMoi()
        {
            return QuyTac.TaoMaTiepTheo(_dal.LayTatCaKhoa(), "BP", 2);
        }

        /// <summary>Danh sách lỗi nhập liệu (rỗng = hợp lệ).</summary>
        public List<string> KiemTra(BoPhan bp, bool laThemMoi)
        {
            var loi = new List<string>();
            if (bp == null)
            {
                loi.Add("Thiếu thông tin bộ phận.");
                return loi;
            }

            if (string.IsNullOrWhiteSpace(bp.MaBP) || !MauMa.IsMatch(bp.MaBP))
                loi.Add("Mã bộ phận phải có dạng BP + 2 đến 4 chữ số (ví dụ BP01).");
            else if (laThemMoi && _dal.TonTai(bp.MaBP))
                loi.Add("Mã bộ phận " + bp.MaBP + " đã tồn tại.");
            else if (!laThemMoi && !_dal.TonTai(bp.MaBP))
                loi.Add("Không tìm thấy bộ phận " + bp.MaBP + ".");

            if (string.IsNullOrWhiteSpace(bp.TenBoPhan)) loi.Add("Vui lòng nhập tên bộ phận.");
            else if (bp.TenBoPhan.Length > 50) loi.Add("Tên bộ phận tối đa 50 ký tự.");
            else
            {
                string ten = QuyTac.BoDau(bp.TenBoPhan);
                BoPhan trung = _dal.LayTatCa().FirstOrDefault(b => b.MaBP != bp.MaBP && QuyTac.BoDau(b.TenBoPhan) == ten);
                if (trung != null) loi.Add("Tên bộ phận \"" + bp.TenBoPhan + "\" trùng với bộ phận " + trung.MaBP + ".");
            }

            if (bp.MoTa != null && bp.MoTa.Length > 500) loi.Add("Mô tả tối đa 500 ký tự.");

            if (!string.IsNullOrEmpty(bp.MaTruongBoPhan))
            {
                NhanVien truong = _nvDal.LayTheoMa(bp.MaTruongBoPhan);
                if (truong == null || truong.TrangThai != TrangThaiNhanVien.DangLam || truong.MaBP != bp.MaBP)
                    loi.Add("Trưởng bộ phận phải là nhân viên đang làm thuộc chính bộ phận này.");
            }
            return loi;
        }

        /// <summary>Chuẩn hóa (trên chính đối tượng), kiểm tra rồi thêm vào BoPhan.xml.</summary>
        public void Them(BoPhan bp)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.BoPhan);
            ChuanHoa(bp);
            TienIchBUS.NemNeuCoLoi(KiemTra(bp, true));
            _dal.Them(bp);
        }

        /// <summary>Chuẩn hóa (trên chính đối tượng), kiểm tra rồi cập nhật BoPhan.xml.</summary>
        public void CapNhat(BoPhan bp)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.BoPhan);
            ChuanHoa(bp);
            TienIchBUS.NemNeuCoLoi(KiemTra(bp, false));
            _dal.CapNhat(bp);
        }

        /// <summary>null nếu được phép xóa; ngược lại là lý do (còn nhân viên thuộc bộ phận).</summary>
        public string KiemTraXoa(string maBP)
        {
            BoPhan bp = _dal.LayTheoMa(maBP);
            if (bp == null) return "Không tìm thấy bộ phận " + maBP + ".";
            int soNhanVien = _nvDal.DemTheoBoPhan(maBP, false);
            if (soNhanVien > 0)
                return "Bộ phận " + bp.TenBoPhan + " còn " + soNhanVien
                       + " nhân viên (kể cả đã nghỉ việc). Hãy chuyển họ sang bộ phận khác trước khi xóa.";
            return null;
        }

        public void Xoa(string maBP)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.BoPhan);
            string lyDo = KiemTraXoa(maBP);
            if (lyDo != null) throw new BusinessException(lyDo);
            _dal.Xoa(maBP);
        }

        private void DienThongTin(List<BoPhan> ds)
        {
            List<NhanVien> nhanVien = _nvDal.LayTatCa();
            var theoMa = nhanVien.ToDictionary(n => n.MaNV, StringComparer.OrdinalIgnoreCase);
            foreach (BoPhan bp in ds)
            {
                bp.SoNhanVien = nhanVien.Count(n => n.MaBP == bp.MaBP && n.TrangThai == TrangThaiNhanVien.DangLam);
                NhanVien truong;
                bp.TenTruongBoPhan = !string.IsNullOrEmpty(bp.MaTruongBoPhan) && theoMa.TryGetValue(bp.MaTruongBoPhan, out truong)
                    ? truong.HoTen
                    : null;
            }
        }

        private static void ChuanHoa(BoPhan bp)
        {
            if (bp == null) throw new ArgumentNullException("bp");
            bp.MaBP = (bp.MaBP ?? "").Trim().ToUpperInvariant();
            bp.TenBoPhan = QuyTac.ChuanHoaChuoi(bp.TenBoPhan);
            bp.MoTa = QuyTac.ChuanHoaChuoi(bp.MoTa);
            bp.MaTruongBoPhan = string.IsNullOrWhiteSpace(bp.MaTruongBoPhan) ? null : bp.MaTruongBoPhan.Trim().ToUpperInvariant();
        }
    }
}
