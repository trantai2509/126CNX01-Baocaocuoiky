using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>Lỗi khi đọc/ghi file dữ liệu XML (file hỏng, trùng khóa, không tìm thấy bản ghi...).</summary>
    public class XmlDataException : Exception
    {
        public XmlDataException(string message) : base(message)
        {
        }

        public XmlDataException(string message, Exception inner) : base(message, inner)
        {
        }
    }

    /// <summary>
    /// Dữ liệu không thỏa lược đồ XSD nên không được ghi xuống file.
    /// Đây là "hàng rào cuối cùng" bảo vệ tính toàn vẹn dữ liệu sau các kiểm tra ở tầng BUS.
    /// </summary>
    public class XmlValidationException : XmlDataException
    {
        public XmlValidationException(string tenFile, IList<string> danhSachLoi)
            : base(TaoThongDiep(tenFile, danhSachLoi))
        {
            TenFile = tenFile;
            DanhSachLoi = new List<string>(danhSachLoi);
        }

        public string TenFile { get; private set; }
        public List<string> DanhSachLoi { get; private set; }

        private static string TaoThongDiep(string tenFile, IList<string> loi)
        {
            var dau = loi.Take(5).Select(l => "• " + l);
            string thongDiep = "Dữ liệu không hợp lệ theo lược đồ " + TepXml.TenSchema(tenFile)
                               + " nên chưa được lưu vào " + tenFile + ":\n" + string.Join("\n", dau);
            if (loi.Count > 5) thongDiep += "\n... và " + (loi.Count - 5) + " lỗi khác.";
            return thongDiep;
        }
    }
}
