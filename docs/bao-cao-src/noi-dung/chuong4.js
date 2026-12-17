'use strict';
const fs = require('fs');
const path = require('path');

module.exports = (T) => {
  const P = 'QuanLyNhanVienNhaHang/';
  const nodes = [
    T.h1('Cài đặt và kiểm thử'),

    // =====================================================================
    T.h2('Môi trường cài đặt'),
    T.bang(['Thành phần', 'Phiên bản / cấu hình'], [
      ['Hệ điều hành', 'Windows 10 / Windows 11 (64-bit)'],
      ['Nền tảng', '.NET Framework 4.8 (có sẵn trên Windows 10 bản 1903 trở lên)'],
      ['Ngôn ngữ', 'C# 7.3'],
      ['Công cụ phát triển', 'Visual Studio 2022 Community (workload .NET desktop development)'],
      ['Thư viện', 'Chỉ dùng thư viện chuẩn: System.Xml, System.Xml.Linq, System.Windows.Forms, System.Windows.Forms.DataVisualization, System.IO.Compression — không cần NuGet'],
      ['Dữ liệu', '8 file XML (UTF-8) trong thư mục Data cạnh file thực thi; 9 lược đồ XSD, 8 DTD, các file XSLT được chép kèm khi biên dịch'],
    ], [3, 8], 'Môi trường cài đặt và vận hành', 'moitruong'),

    T.h2('Cấu trúc mã nguồn'),
    T.ma([
      'QuanLyNhanVienNhaHang.sln',
      'QuanLyNhanVienNhaHang/',
      '├── DTO/          Đối tượng dữ liệu: NhanVien, BoPhan, CaLam, PhanCa, ChamCong, BangLuong, TaiKhoan, CauHinh,',
      '│                 HienThi (chữ hiển thị, định dạng tiền/ngày), lớp kết quả và thống kê',
      '├── DAL/          XmlDataContext, XmlRepository<T>, XmlHelper, TepXml, *DAL (DOM + XPath)',
      '├── BUS/          QuyTac (hàm thuần), PhienDangNhap, *BUS (nghiệp vụ, LINQ to XML, XSLT, XPath, sao lưu)',
      '├── GUI/          FrmDangNhap, FrmMain, FrmXemBaoCao, Theme, GridHelper, ChartHelper, ThongBao',
      '│   ├── Controls/ RoundedButton, CardPanel, StatCard, SidebarButton, ThanhTab, BadgeLabel, ...',
      '│   └── ManHinh/  UcTongQuan, UcNhanVien, UcBoPhan, UcCaLam, UcPhanCa, UcChamCong, UcLuong,',
      '│                 UcThongKe, UcCongCuXml, UcCaiDat và các hộp thoại',
      '├── Data/         NhanVien.xml, BoPhan.xml, CaLam.xml, PhanCa.xml, ChamCong.xml, Luong.xml, ...',
      '├── Schemas/      KieuChung.xsd + 8 lược đồ XSD; DTD/ 8 file DTD tương đương',
      '├── Reports/      PhieuLuong.xslt, BangLuong.xslt, DanhSachNhanVien.xslt, BangChamCong.xslt, ...',
      '└── Program.cs    Khởi tạo ngữ cảnh XML → kiểm tra toàn vẹn → đăng nhập → cửa sổ chính',
    ].join('\n'), 'Cấu trúc thư mục dự án', 'cautruc'),

    // =====================================================================
    T.h2('Cài đặt tầng truy cập dữ liệu XML'),
    T.h3('Ngữ cảnh dữ liệu và kiểm tra XSD trước khi ghi'),
    T.p('Lớp `XmlDataContext` quản lý toàn bộ file dữ liệu. Phương thức `TaiTaiLieu` giữ cây `XmlDocument` trong bộ đệm và tự nạp lại khi thời điểm ghi của file trên đĩa thay đổi (ví dụ khi người dùng sửa file bằng trình soạn thảo bên ngoài). Phương thức `Luu` ({{ma:luu}}) là “hàng rào cuối cùng” bảo vệ dữ liệu: cây XML được kiểm tra theo lược đồ XSD đã biên dịch; nếu có lỗi, bộ đệm bị hủy và ngoại lệ `XmlValidationException` được ném ra, file trên đĩa giữ nguyên.'),
    T.ma(T.trichMa(P + 'DAL/XmlDataContext.cs', 'public void Luu(string tenFile, XmlDocument doc)', { kemChuThich: true }), 'XmlDataContext.Luu — kiểm tra XSD trước khi ghi', 'luu'),
    T.p('Việc ghi xuống đĩa ({{ma:ghi}}) thực hiện theo kiểu “ghi file tạm rồi thay thế”: nội dung được ghi ra `*.xml.tmp`, sau đó `File.Replace` thay file chính một cách nguyên tử và giữ bản cũ thành `*.xml.bak`. Nhờ vậy sự cố giữa chừng (mất điện, lỗi ổ đĩa) không làm hỏng file đang dùng.'),
    T.ma(T.trichMa(P + 'DAL/XmlDataContext.cs', 'private static void GhiXuongDia(string duongDan, XmlDocument doc)', { kemChuThich: true }), 'Ghi file an toàn: file tạm → File.Replace → bản .bak', 'ghi'),

    T.h3('Kho dữ liệu tổng quát XmlRepository<T>'),
    T.p('Các thao tác thêm, sửa, xóa, truy vấn trên file dạng danh sách được viết một lần trong lớp trừu tượng `XmlRepository<T>`; mỗi lớp con chỉ khai báo tên file, tên phần tử, thuộc tính khóa và cách ánh xạ giữa phần tử XML với đối tượng DTO. Truy vấn nhận *vị từ XPath* nên lớp con có thể viết các truy vấn chuyên biệt rất ngắn gọn ({{ma:truyvan}}). Mọi thao tác ghi đi qua khuôn mẫu `ThucHien` ({{ma:thuchien}}).'),
    T.ma(T.trichMa(P + 'DAL/XmlRepository.cs', 'public List<T> TruyVan(string viTuXPath)', { kemChuThich: true }) + '\n\n'
      + T.trichMa(P + 'DAL/XmlRepository.cs', 'public void CapNhat(T doiTuong)', { kemChuThich: true }),
      'Truy vấn bằng vị từ XPath và cập nhật bằng ReplaceChild trong XmlRepository<T>', 'truyvan'),
    T.ma(T.trichMa(P + 'DAL/XmlRepository.cs', 'protected void ThucHien(Action<XmlDocument> thaoTac)'),
      'Khuôn mẫu ghi dữ liệu: sửa DOM → kiểm tra XSD và ghi → hủy thay đổi khi lỗi', 'thuchien'),

    T.h3('Truy vấn XPath nâng cao và chống chèn mã'),
    T.p('Lịch phân ca và chấm công thường được truy vấn theo khoảng ngày. Vì XPath 1.0 không so sánh lớn/nhỏ trên chuỗi, ngày `yyyy-MM-dd` được chuyển thành số bằng `number(translate(@Ngay,\'-\',\'\'))` ({{ma:khoangngay}}). Giá trị người dùng nhập luôn được đưa vào biểu thức qua `XmlHelper.XPathLiteral` để tránh lỗi cú pháp và chèn mã XPath khi chuỗi chứa dấu nháy.'),
    T.ma(T.trichMa(P + 'DAL/PhanCaDAL.cs', 'public List<PhanCa> LayTheoKhoang(DateTime tuNgay, DateTime denNgay)', { kemChuThich: true }) + '\n\n'
      + T.trichMa(P + 'DAL/PhanCaDAL.cs', 'internal static string DieuKienKhoang(') + '\n\n'
      + T.trichMa(P + 'DAL/XmlHelper.cs', 'public static string XPathLiteral(string giaTri)', { kemChuThich: true }),
      'Truy vấn theo khoảng ngày bằng XPath và hàm tạo hằng chuỗi XPath an toàn', 'khoangngay'),

    // =====================================================================
    T.h2('Cài đặt các quy tắc nghiệp vụ'),
    T.h3('Tính công một ca'),
    T.p('Hàm thuần `QuyTac.TinhCong` hiện thực lưu đồ {{hinh:chamcong}}: xác định khung ca thực (ca qua đêm kết thúc ngày hôm sau), quy đổi giờ vào/ra thành thời điểm cụ thể rồi tính phút muộn, phút về sớm, giờ làm trong khung ca và giờ tăng ca làm tròn xuống bội số 0,5 giờ.'),
    T.ma(T.trichMa(P + 'BUS/QuyTac.cs', 'public static KetQuaTinhCong TinhCong(', { toiDa: 58 }), 'QuyTac.TinhCong — xác định kết quả chấm công', 'tinhcong'),
    T.h3('Kiểm tra quy tắc phân ca'),
    T.p('Bộ kiểm tra phân ca giữ dữ liệu của khoảng ngày liên quan trong bộ nhớ và ghi nhận cả các ca vừa được chấp nhận trong cùng một lô, nhờ vậy phân ca hàng loạt hàng trăm ô vẫn chỉ đọc file một lần và ghi file một lần.'),
    T.ma(T.trichMa(P + 'BUS/PhanCaBUS.cs', 'public List<string> KiemTra(string maNV, string maCa, DateTime ngay)', { toiDa: 62 }), 'Kiểm tra bảy quy tắc phân ca', 'kiemtraphanca'),
    T.h3('Tính lương'),
    T.p('Hàm thuần `LuongBUS.TinhChiTiet` hiện thực công thức ở mục 3.4.3; hàm không đọc file nên được dùng chung cho chức năng tính lương và bộ sinh dữ liệu mẫu, đồng thời dễ kiểm thử bằng các ví dụ tính tay.'),
    T.ma(T.trichMa(P + 'BUS/LuongBUS.cs', 'decimal ngayCong = 0, soGioLam = 0', { soDong: 62 }), 'Trích đoạn LuongBUS.TinhChiTiet', 'tinhluongma'),
    T.h3('Bảo mật mật khẩu'),
    T.p('Mật khẩu không bao giờ được lưu dạng rõ: mỗi tài khoản có một chuỗi muối ngẫu nhiên 16 byte; mật khẩu được băm bằng PBKDF2 với SHA-256 và 10.000 vòng lặp; khi đăng nhập, chuỗi băm được so sánh theo thời gian hằng để tránh tấn công đo thời gian.'),
    T.ma(T.trichMa(P + 'BUS/TaiKhoanBUS.cs', 'public static string BamMatKhau(string matKhau, string muoi)', { kemChuThich: true }), 'Băm mật khẩu bằng PBKDF2-SHA256', 'bam'),

    T.h2('Thống kê bằng LINQ to XML'),
    T.p('Tầng thống kê đọc trực tiếp các file XML bằng `XDocument` và tổng hợp bằng truy vấn LINQ: lọc theo tháng, nhóm theo bộ phận, kết nối giữa nhiều tài liệu, tính tổng, đếm, xếp hạng ({{ma:linqtk}}).'),
    T.ma(T.trichMa(P + 'BUS/ThongKeBUS.cs', 'tk.TopDiMuon = (from c in chamCong', { soDong: 6 }) + '\n\n'
      + T.trichMa(P + 'BUS/ThongKeBUS.cs', 'var gioTheoBoPhan = (from c in chamCong', { soDong: 5 }),
      'Xếp hạng đi muộn và tổng hợp giờ làm theo bộ phận bằng LINQ to XML', 'linqtk'),
  ];

  // Phần 4.6 – 4.8 (XSLT, giao diện, kiểm thử) được nối thêm từ file riêng khi đã có ảnh chụp và kết quả kiểm thử.
  const phanSau = path.join(__dirname, 'chuong4-tiep.js');
  if (fs.existsSync(phanSau)) return nodes.concat(require(phanSau)(T));
  return nodes;
};
