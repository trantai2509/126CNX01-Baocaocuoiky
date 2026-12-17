using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>
    /// Cấu hình hệ thống — toàn bộ file CauHinh.xml: thông tin nhà hàng,
    /// quy định chấm công, quy định tính lương và danh sách ngày lễ.
    /// Hàm dựng gán sẵn các giá trị mặc định.
    /// </summary>
    public class CauHinh
    {
        public CauHinh()
        {
            TenNhaHang = "Nhà hàng Sen Vàng";
            DiaChi = "125 Nguyễn Văn Trỗi, Phường Phú Nhuận, TP. Hồ Chí Minh";
            SoDienThoai = "028 3999 8888";
            Email = "lienhe@senvang.vn";

            SoPhutChoPhepMuon = 5;
            SoPhutChoPhepVeSom = 5;
            SoPhutToiThieuTangCa = 30;

            NgayCongChuan = 26m;
            HeSoTangCaNgayThuong = 1.5m;
            HeSoTangCaNgayNghi = 2.0m;
            HeSoTangCaNgayLe = 3.0m;
            PhatDiMuonMoiLan = 20000m;
            PhatNghiKhongPhep = 100000m;
            ThuongChuyenCan = 300000m;
            SoLanMuonToiDaDuocThuong = 2;
            TyLeBHXH = 8m;
            TyLeBHYT = 1.5m;
            TyLeBHTN = 1m;
            SoNgayCongToiThieuDongBH = 14;
            LuongToiThieuVung = 5310000m;

            DanhSachNgayLe = new List<NgayNghiLe>();
        }

        // ---------------- Thông tin nhà hàng ----------------
        public string TenNhaHang { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }

        // ---------------- Quy định chấm công ----------------

        /// <summary>Đến muộn không quá số phút này vẫn tính là đúng giờ.</summary>
        public int SoPhutChoPhepMuon { get; set; }

        /// <summary>Về sớm không quá số phút này vẫn không tính là về sớm.</summary>
        public int SoPhutChoPhepVeSom { get; set; }

        /// <summary>Làm quá giờ kết thúc ca từ số phút này trở lên mới được tính tăng ca.</summary>
        public int SoPhutToiThieuTangCa { get; set; }

        // ---------------- Quy định lương ----------------

        /// <summary>Số ngày công chuẩn trong tháng (lương ngày = lương cơ bản / ngày công chuẩn).</summary>
        public decimal NgayCongChuan { get; set; }

        /// <summary>Hệ số tăng ca ngày thường (Bộ luật Lao động 2019: tối thiểu 150%).</summary>
        public decimal HeSoTangCaNgayThuong { get; set; }

        /// <summary>Hệ số tăng ca ngày nghỉ hằng tuần — Chủ nhật (tối thiểu 200%).</summary>
        public decimal HeSoTangCaNgayNghi { get; set; }

        /// <summary>Hệ số tăng ca ngày lễ, Tết (tối thiểu 300%).</summary>
        public decimal HeSoTangCaNgayLe { get; set; }

        public decimal PhatDiMuonMoiLan { get; set; }

        /// <summary>Tiền phạt cho mỗi ca nghỉ không phép.</summary>
        public decimal PhatNghiKhongPhep { get; set; }

        /// <summary>Thưởng chuyên cần tháng cho nhân viên toàn thời gian đạt điều kiện.</summary>
        public decimal ThuongChuyenCan { get; set; }

        /// <summary>Số lần đi muộn tối đa trong tháng mà vẫn được thưởng chuyên cần.</summary>
        public int SoLanMuonToiDaDuocThuong { get; set; }

        /// <summary>Tỷ lệ % người lao động đóng BHXH.</summary>
        public decimal TyLeBHXH { get; set; }

        /// <summary>Tỷ lệ % người lao động đóng BHYT.</summary>
        public decimal TyLeBHYT { get; set; }

        /// <summary>Tỷ lệ % người lao động đóng BHTN.</summary>
        public decimal TyLeBHTN { get; set; }

        /// <summary>Làm dưới số ngày công này trong tháng thì không đóng bảo hiểm tháng đó.</summary>
        public int SoNgayCongToiThieuDongBH { get; set; }

        /// <summary>Lương tối thiểu vùng (tham chiếu khi kiểm tra lương cơ bản nhân viên toàn thời gian).</summary>
        public decimal LuongToiThieuVung { get; set; }

        // ---------------- Ngày lễ ----------------
        public List<NgayNghiLe> DanhSachNgayLe { get; set; }

        // ---------------- Tiện ích ----------------
        public decimal TongTyLeBaoHiem { get { return TyLeBHXH + TyLeBHYT + TyLeBHTN; } }

        public bool LaNgayLe(DateTime ngay)
        {
            return DanhSachNgayLe != null && DanhSachNgayLe.Any(n => n.Ngay.Date == ngay.Date);
        }

        public CauHinh SaoChep()
        {
            var c = (CauHinh)MemberwiseClone();
            c.DanhSachNgayLe = (DanhSachNgayLe ?? new List<NgayNghiLe>())
                .Select(n => new NgayNghiLe { Ngay = n.Ngay, Ten = n.Ten }).ToList();
            return c;
        }
    }

    /// <summary>Một ngày nghỉ lễ: &lt;NgayLe Ngay="2026-09-02" Ten="Quốc khánh"/&gt;.</summary>
    public class NgayNghiLe
    {
        public DateTime Ngay { get; set; }
        public string Ten { get; set; }
    }
}
