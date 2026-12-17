using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>
    /// Bảng lương của một tháng — tương ứng &lt;BangLuong Thang=".." Nam=".." TrangThai=".."&gt;
    /// trong Luong.xml, chứa nhiều &lt;ChiTietLuong MaNV=".."&gt;.
    /// </summary>
    public class BangLuong
    {
        public BangLuong()
        {
            TrangThai = TrangThaiBangLuong.TamTinh;
            ChiTiet = new List<ChiTietLuong>();
        }

        public int Thang { get; set; }
        public int Nam { get; set; }
        public TrangThaiBangLuong TrangThai { get; set; }

        /// <summary>Thời điểm tính (hoặc tính lại) gần nhất.</summary>
        public DateTime NgayTinh { get; set; }

        /// <summary>Thời điểm chốt bảng lương (null khi đang tạm tính).</summary>
        public DateTime? NgayChot { get; set; }

        /// <summary>Tên đăng nhập của người chốt.</summary>
        public string NguoiChot { get; set; }

        public List<ChiTietLuong> ChiTiet { get; set; }

        // ===================== Thuộc tính tính toán =====================

        public int SoNhanVien { get { return ChiTiet.Count; } }
        public decimal TongThuNhap { get { return ChiTiet.Sum(c => c.TongThuNhap); } }
        public decimal TongKhauTru { get { return ChiTiet.Sum(c => c.TongKhauTru); } }
        public decimal TongThucLinh { get { return ChiTiet.Sum(c => c.ThucLinh); } }

        /// <summary>Bảng lương đã chốt hoặc đã thanh toán thì không được sửa dữ liệu của tháng đó.</summary>
        public bool DaKhoa { get { return TrangThai != TrangThaiBangLuong.TamTinh; } }

        public string TenKy { get { return DinhDang.ThangNam(Thang, Nam); } }
        public string TenTrangThai { get { return TrangThai.Ten(); } }
    }

    /// <summary>Chi tiết lương của một nhân viên trong một tháng (ảnh chụp tại thời điểm tính).</summary>
    public class ChiTietLuong
    {
        public ChiTietLuong()
        {
            LoaiHinh = LoaiHinhLamViec.ToanThoiGian;
        }

        // ---- Kỳ lương: điền khi đọc từ XML (lấy từ BangLuong cha), không lưu trong ChiTietLuong ----
        public int Thang { get; set; }
        public int Nam { get; set; }

        // ---- Thông tin nhân viên (ảnh chụp tại thời điểm tính lương) ----
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string TenBoPhan { get; set; }
        public LoaiHinhLamViec LoaiHinh { get; set; }
        public decimal LuongCoBan { get; set; }
        public decimal LuongTheoGio { get; set; }
        public decimal NgayCongChuan { get; set; }

        // ---- Số liệu chấm công trong tháng ----
        public decimal NgayCong { get; set; }
        public decimal SoGioLam { get; set; }
        public decimal SoGioTangCa { get; set; }
        public int SoLanDiMuon { get; set; }
        public int SoPhutDiMuon { get; set; }
        public int SoNgayNghiCoPhep { get; set; }
        public int SoNgayNghiKhongPhep { get; set; }

        // ---- Các khoản thu nhập ----
        public decimal LuongNgayCong { get; set; }
        public decimal TienTangCa { get; set; }
        public decimal PhuCap { get; set; }
        public decimal PhuCapCaDem { get; set; }
        public decimal ThuongChuyenCan { get; set; }

        /// <summary>Thưởng khác — nhập tay (doanh số, lễ tết...).</summary>
        public decimal ThuongKhac { get; set; }

        // ---- Các khoản khấu trừ ----
        public decimal PhatDiMuon { get; set; }
        public decimal PhatNghiKhongPhep { get; set; }

        /// <summary>BHXH + BHYT + BHTN phần người lao động đóng.</summary>
        public decimal BaoHiem { get; set; }

        /// <summary>Khấu trừ khác — nhập tay (tạm ứng, bồi thường...).</summary>
        public decimal KhauTruKhac { get; set; }

        // ---- Tổng hợp ----
        public decimal TongThuNhap { get; set; }
        public decimal TongKhauTru { get; set; }
        public decimal ThucLinh { get; set; }

        /// <summary>Không bắt buộc.</summary>
        public string GhiChu { get; set; }

        public string TenLoaiHinh { get { return LoaiHinh.Ten(); } }
        public string TenKy { get { return DinhDang.ThangNam(Thang, Nam); } }
        public decimal Thuong { get { return ThuongChuyenCan + ThuongKhac; } }

        public ChiTietLuong SaoChep()
        {
            return (ChiTietLuong)MemberwiseClone();
        }
    }
}
