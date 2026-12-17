using System;
using System.Collections.Generic;
using System.Globalization;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>Một mục chọn cho ComboBox/ListBox: giá trị thật + chữ hiển thị.</summary>
    public class MucChon
    {
        public MucChon(object giaTri, string ten)
        {
            GiaTri = giaTri;
            Ten = ten;
        }

        public object GiaTri { get; private set; }
        public string Ten { get; private set; }

        public override string ToString()
        {
            return Ten;
        }
    }

    /// <summary>Chuyển các mã enum lưu trong XML sang chữ tiếng Việt để hiển thị.</summary>
    public static class HienThi
    {
        public static string Ten(this GioiTinh g)
        {
            return g == GioiTinh.Nam ? "Nam" : "Nữ";
        }

        public static string Ten(this LoaiHinhLamViec l)
        {
            return l == LoaiHinhLamViec.ToanThoiGian ? "Toàn thời gian" : "Bán thời gian";
        }

        public static string Ten(this TrangThaiNhanVien t)
        {
            switch (t)
            {
                case TrangThaiNhanVien.DangLam: return "Đang làm";
                case TrangThaiNhanVien.TamNghi: return "Tạm nghỉ";
                default: return "Đã nghỉ việc";
            }
        }

        public static string Ten(this TrangThaiChamCong t)
        {
            switch (t)
            {
                case TrangThaiChamCong.DungGio: return "Đúng giờ";
                case TrangThaiChamCong.DiMuon: return "Đi muộn";
                case TrangThaiChamCong.VeSom: return "Về sớm";
                case TrangThaiChamCong.DiMuonVeSom: return "Muộn & về sớm";
                case TrangThaiChamCong.NghiCoPhep: return "Nghỉ có phép";
                default: return "Nghỉ không phép";
            }
        }

        /// <summary>Ký hiệu dùng trên bảng chấm công tháng (X, M, S, MS, P, K).</summary>
        public static string KyHieu(this TrangThaiChamCong t)
        {
            switch (t)
            {
                case TrangThaiChamCong.DungGio: return "X";
                case TrangThaiChamCong.DiMuon: return "M";
                case TrangThaiChamCong.VeSom: return "S";
                case TrangThaiChamCong.DiMuonVeSom: return "MS";
                case TrangThaiChamCong.NghiCoPhep: return "P";
                default: return "K";
            }
        }

        public static string Ten(this TrangThaiBangLuong t)
        {
            switch (t)
            {
                case TrangThaiBangLuong.TamTinh: return "Tạm tính";
                case TrangThaiBangLuong.DaChot: return "Đã chốt";
                default: return "Đã thanh toán";
            }
        }

        public static string Ten(this VaiTro v)
        {
            switch (v)
            {
                case VaiTro.QuanTri: return "Quản trị";
                case VaiTro.QuanLy: return "Quản lý";
                default: return "Kế toán";
            }
        }

        /// <summary>Có mặt đi làm (không phải nghỉ).</summary>
        public static bool LaCoMat(this TrangThaiChamCong t)
        {
            return t != TrangThaiChamCong.NghiCoPhep && t != TrangThaiChamCong.NghiKhongPhep;
        }

        public static bool LaDiMuon(this TrangThaiChamCong t)
        {
            return t == TrangThaiChamCong.DiMuon || t == TrangThaiChamCong.DiMuonVeSom;
        }

        public static bool LaVeSom(this TrangThaiChamCong t)
        {
            return t == TrangThaiChamCong.VeSom || t == TrangThaiChamCong.DiMuonVeSom;
        }

        /// <summary>Tên thứ đầy đủ: Thứ 2 ... Chủ nhật.</summary>
        public static string TenThu(DayOfWeek d)
        {
            return d == DayOfWeek.Sunday ? "Chủ nhật" : "Thứ " + ((int)d + 1);
        }

        /// <summary>Tên thứ viết tắt: T2 ... T7, CN.</summary>
        public static string TenThuNgan(DayOfWeek d)
        {
            return d == DayOfWeek.Sunday ? "CN" : "T" + ((int)d + 1);
        }

        // ---------- Danh sách mục chọn cho ComboBox (mục "Tất cả" có GiaTri = null) ----------

        public static List<MucChon> DanhSachGioiTinh()
        {
            return new List<MucChon> { new MucChon(GioiTinh.Nam, "Nam"), new MucChon(GioiTinh.Nu, "Nữ") };
        }

        public static List<MucChon> DanhSachLoaiHinh(bool coTatCa = false)
        {
            var ds = new List<MucChon>();
            if (coTatCa) ds.Add(new MucChon(null, "Tất cả loại hình"));
            foreach (LoaiHinhLamViec l in Enum.GetValues(typeof(LoaiHinhLamViec))) ds.Add(new MucChon(l, l.Ten()));
            return ds;
        }

        public static List<MucChon> DanhSachTrangThaiNhanVien(bool coTatCa = false)
        {
            var ds = new List<MucChon>();
            if (coTatCa) ds.Add(new MucChon(null, "Tất cả trạng thái"));
            foreach (TrangThaiNhanVien t in Enum.GetValues(typeof(TrangThaiNhanVien))) ds.Add(new MucChon(t, t.Ten()));
            return ds;
        }

        public static List<MucChon> DanhSachTrangThaiChamCong(bool coTatCa = false)
        {
            var ds = new List<MucChon>();
            if (coTatCa) ds.Add(new MucChon(null, "Tất cả"));
            foreach (TrangThaiChamCong t in Enum.GetValues(typeof(TrangThaiChamCong))) ds.Add(new MucChon(t, t.Ten()));
            return ds;
        }

        public static List<MucChon> DanhSachVaiTro()
        {
            var ds = new List<MucChon>();
            foreach (VaiTro v in Enum.GetValues(typeof(VaiTro))) ds.Add(new MucChon(v, v.Ten()));
            return ds;
        }
    }

    /// <summary>Định dạng số, tiền, ngày giờ theo kiểu Việt Nam để hiển thị trên giao diện.</summary>
    public static class DinhDang
    {
        public static readonly CultureInfo VanHoa = CultureInfo.GetCultureInfo("vi-VN");

        /// <summary>7500000 → "7.500.000 đ"</summary>
        public static string Tien(decimal so)
        {
            return so.ToString("#,##0", VanHoa) + " đ";
        }

        /// <summary>7500000 → "7.500.000" (không kèm đơn vị)</summary>
        public static string So(decimal so)
        {
            return so.ToString("#,##0.##", VanHoa);
        }

        public static string Ngay(DateTime d)
        {
            return d.ToString("dd/MM/yyyy", VanHoa);
        }

        public static string Ngay(DateTime? d)
        {
            return d.HasValue ? Ngay(d.Value) : "";
        }

        public static string NgayGio(DateTime d)
        {
            return d.ToString("dd/MM/yyyy HH:mm", VanHoa);
        }

        public static string Gio(TimeSpan t)
        {
            return t.ToString(@"hh\:mm", VanHoa);
        }

        public static string Gio(TimeSpan? t)
        {
            return t.HasValue ? Gio(t.Value) : "";
        }

        public static string SoGio(decimal gio)
        {
            return gio.ToString("0.##", VanHoa) + " giờ";
        }

        public static string ThangNam(int thang, int nam)
        {
            return "Tháng " + thang.ToString("00") + "/" + nam;
        }
    }
}
