using System;
using System.Collections.Generic;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>Thông tin một file thuộc hệ thống XML (dữ liệu, lược đồ XSD, DTD, XSLT).</summary>
    public class ThongTinFileXml
    {
        /// <summary>Tên file, ví dụ NhanVien.xml.</summary>
        public string Ten { get; set; }

        public string DuongDan { get; set; }

        /// <summary>"Dữ liệu XML" | "Lược đồ XSD" | "DTD" | "XSLT".</summary>
        public string Loai { get; set; }

        public string MoTa { get; set; }
        public long KichThuoc { get; set; }
        public DateTime NgaySua { get; set; }

        /// <summary>Số phần tử bản ghi (chỉ với file dữ liệu; -1 nếu không áp dụng).</summary>
        public int SoBanGhi { get; set; }

        /// <summary>Kết quả kiểm tra XSD (chỉ với file dữ liệu; null nếu chưa kiểm tra / không áp dụng).</summary>
        public bool? HopLe { get; set; }

        public string SoBanGhiHienThi
        {
            get { return SoBanGhi >= 0 ? SoBanGhi.ToString() : "—"; }
        }

        public string TrangThai
        {
            get { return !HopLe.HasValue ? "Tài nguyên" : (HopLe.Value ? "Hợp lệ XSD" : "Lỗi XSD"); }
        }
    }

    /// <summary>Một lỗi/cảnh báo khi kiểm tra XML theo XSD/DTD hoặc khi phân tích cú pháp.</summary>
    public class LoiXml
    {
        public int Dong { get; set; }
        public int Cot { get; set; }

        /// <summary>"Lỗi" | "Cảnh báo" | "Lỗi cú pháp".</summary>
        public string MucDo { get; set; }

        public string NoiDung { get; set; }

        public override string ToString()
        {
            return (Dong > 0 ? "Dòng " + Dong + ", cột " + Cot + ": " : "") + NoiDung;
        }
    }

    /// <summary>Kết quả thực thi một biểu thức XPath.</summary>
    public class KetQuaXPath
    {
        public KetQuaXPath()
        {
            CacNut = new List<DongKetQuaXPath>();
        }

        /// <summary>true khi biểu thức trả về một giá trị đơn (số, chuỗi, logic) thay vì tập nút.</summary>
        public bool LaGiaTriDon { get; set; }

        /// <summary>Giá trị đơn (khi LaGiaTriDon = true).</summary>
        public string GiaTriDon { get; set; }

        /// <summary>"Số" | "Chuỗi" | "Logic" | "Tập nút".</summary>
        public string KieuKetQua { get; set; }

        public List<DongKetQuaXPath> CacNut { get; set; }
        public double ThoiGianMs { get; set; }
    }

    /// <summary>Một nút trong kết quả XPath.</summary>
    public class DongKetQuaXPath
    {
        public int STT { get; set; }

        /// <summary>"Phần tử" | "Thuộc tính" | "Văn bản" | ...</summary>
        public string LoaiNut { get; set; }

        public string Ten { get; set; }

        /// <summary>Giá trị chuỗi của nút (rút gọn nếu quá dài).</summary>
        public string GiaTri { get; set; }

        /// <summary>Mã XML đầy đủ của nút.</summary>
        public string XmlNgoai { get; set; }
    }

    /// <summary>Một câu XPath mẫu để minh họa trên màn hình Công cụ XML.</summary>
    public class CauXPathMau
    {
        public string MoTa { get; set; }
        public string TenFile { get; set; }
        public string BieuThuc { get; set; }

        public override string ToString()
        {
            return MoTa;
        }
    }

    /// <summary>Thông tin một bản sao lưu (.zip).</summary>
    public class ThongTinSaoLuu
    {
        public string TenFile { get; set; }
        public string DuongDan { get; set; }
        public DateTime ThoiGian { get; set; }
        public long KichThuoc { get; set; }
        public int SoFile { get; set; }
    }
}
