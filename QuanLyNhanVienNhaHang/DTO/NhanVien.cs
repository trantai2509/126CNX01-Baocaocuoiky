using System;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>
    /// Nhân viên — tương ứng một phần tử &lt;NhanVien MaNV=".." MaBP=".."&gt; trong NhanVien.xml.
    /// </summary>
    public class NhanVien
    {
        public NhanVien()
        {
            GioiTinh = GioiTinh.Nam;
            LoaiHinh = LoaiHinhLamViec.ToanThoiGian;
            TrangThai = TrangThaiNhanVien.DangLam;
            ChucVu = "Nhân viên";
            NgaySinh = new DateTime(2000, 1, 1);
            NgayVaoLam = DateTime.Today;
        }

        /// <summary>Mã nhân viên (khóa chính, thuộc tính XML), ví dụ NV001.</summary>
        public string MaNV { get; set; }

        /// <summary>Mã bộ phận (khóa ngoại tới BoPhan.xml, thuộc tính XML).</summary>
        public string MaBP { get; set; }

        public string HoTen { get; set; }
        public GioiTinh GioiTinh { get; set; }
        public DateTime NgaySinh { get; set; }

        /// <summary>Số căn cước công dân, 12 chữ số.</summary>
        public string CCCD { get; set; }

        /// <summary>Số điện thoại di động 10 chữ số, bắt đầu bằng 0.</summary>
        public string SoDienThoai { get; set; }

        /// <summary>Không bắt buộc.</summary>
        public string Email { get; set; }

        /// <summary>Không bắt buộc.</summary>
        public string DiaChi { get; set; }

        /// <summary>Chức vụ, ví dụ: Nhân viên, Trưởng bộ phận, Bếp trưởng, Thực tập sinh.</summary>
        public string ChucVu { get; set; }

        public LoaiHinhLamViec LoaiHinh { get; set; }
        public DateTime NgayVaoLam { get; set; }

        /// <summary>Lương cơ bản theo tháng (áp dụng cho nhân viên toàn thời gian; bán thời gian = 0).</summary>
        public decimal LuongCoBan { get; set; }

        /// <summary>Lương theo giờ (áp dụng cho nhân viên bán thời gian; toàn thời gian = 0).</summary>
        public decimal LuongTheoGio { get; set; }

        /// <summary>Phụ cấp cố định hằng tháng (ăn trưa, xăng xe, trách nhiệm...).</summary>
        public decimal PhuCap { get; set; }

        public TrangThaiNhanVien TrangThai { get; set; }

        /// <summary>Không bắt buộc.</summary>
        public string GhiChu { get; set; }

        // ===================== Thuộc tính hiển thị (KHÔNG lưu vào XML) =====================

        /// <summary>Tên bộ phận — do tầng BUS điền khi trả danh sách.</summary>
        public string TenBoPhan { get; set; }

        public string TenGioiTinh { get { return GioiTinh.Ten(); } }
        public string TenLoaiHinh { get { return LoaiHinh.Ten(); } }
        public string TenTrangThai { get { return TrangThai.Ten(); } }
        public int Tuoi { get { return TinhTuoi(DateTime.Today); } }

        /// <summary>"7.500.000 đ/tháng" hoặc "25.000 đ/giờ".</summary>
        public string MucLuongHienThi
        {
            get
            {
                return LoaiHinh == LoaiHinhLamViec.ToanThoiGian
                    ? DinhDang.Tien(LuongCoBan) + "/tháng"
                    : DinhDang.Tien(LuongTheoGio) + "/giờ";
            }
        }

        public int TinhTuoi(DateTime ngay)
        {
            int tuoi = ngay.Year - NgaySinh.Year;
            if (NgaySinh.Date > ngay.Date.AddYears(-tuoi)) tuoi--;
            return tuoi;
        }

        public NhanVien SaoChep()
        {
            return (NhanVien)MemberwiseClone();
        }

        public override string ToString()
        {
            return MaNV + " - " + HoTen;
        }
    }
}
