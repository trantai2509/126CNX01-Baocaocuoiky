'use strict';
module.exports = (T) => [
  T.h1x('Phụ lục'),

  T.h2x('Phụ lục A. Hướng dẫn cài đặt và chạy chương trình'),
  T.ol([
    'Cài Visual Studio 2022 (bản Community miễn phí) với workload **.NET desktop development**. Máy chạy Windows 10/11 đã có sẵn .NET Framework 4.8.',
    'Mở file `QuanLyNhanVienNhaHang.sln`, chọn cấu hình Debug và nhấn **F5** (hoặc Ctrl+F5). Khi biên dịch, các thư mục `Data`, `Schemas`, `Reports` được chép cạnh file thực thi `bin\\Debug\\QuanLyNhanVienNhaHang.exe`.',
    'Đăng nhập bằng một trong các tài khoản mẫu ở {{bang:taikhoan}}. Nếu thư mục `Data` trống, chương trình tự tạo cấu hình, tài khoản mặc định và bộ dữ liệu mẫu theo ngày hiện tại.',
    'Dữ liệu được đọc/ghi tại `bin\\Debug\\Data`. Có thể mở trực tiếp các file XML trong Visual Studio (trình soạn thảo tự nhận lược đồ XSD nhờ thuộc tính `xsi:noNamespaceSchemaLocation`) hoặc dùng màn hình Công cụ XML.',
    'Muốn đưa dữ liệu về trạng thái ban đầu: vào **Cài đặt → Sao lưu & dữ liệu → Tạo lại dữ liệu mẫu** (hệ thống tự sao lưu trước khi tạo lại).',
    'Chạy bộ kiểm thử tự động: biên dịch rồi chạy `powershell -ExecutionPolicy Bypass -File tools\\KiemThu.ps1 -AppDir <thư mục chứa file .exe>`.',
  ]),
  T.bang(['Tên đăng nhập', 'Mật khẩu', 'Vai trò', 'Được dùng'], [
    ['admin', 'admin123', 'Quản trị', 'Toàn bộ chức năng'],
    ['quanly', 'quanly123', 'Quản lý', 'Nhân viên, bộ phận, ca làm, phân ca, chấm công, thống kê, công cụ XML'],
    ['ketoan', 'ketoan123', 'Kế toán', 'Tổng quan, chấm công (xem), bảng lương, thống kê'],
  ], [2.2, 2, 2, 5.8], 'Tài khoản mẫu', 'taikhoan'),

  T.h2x('Phụ lục B. Danh sách file XML, XSD, DTD, XSLT'),
  T.bang(['Thư mục', 'File', 'Vai trò'], [
    ['Data', 'NhanVien.xml, BoPhan.xml, CaLam.xml, PhanCa.xml, ChamCong.xml, Luong.xml, TaiKhoan.xml, CauHinh.xml', 'Dữ liệu của hệ thống'],
    ['Schemas', 'KieuChung.xsd', 'Kiểu dữ liệu dùng chung (được xs:include)'],
    ['Schemas', 'NhanVien.xsd, BoPhan.xsd, CaLam.xsd, PhanCa.xsd, ChamCong.xsd, Luong.xsd, TaiKhoan.xsd, CauHinh.xsd', 'Lược đồ kiểm tra từng file dữ liệu'],
    ['Schemas\\DTD', '8 file .dtd cùng tên', 'DTD tương đương để đối chiếu, kiểm tra minh họa'],
    ['Reports', 'KieuChung.xslt, PhieuLuong.xslt, BangLuong.xslt, DanhSachNhanVien.xslt, BangChamCong.xslt, LichPhanCa.xslt, BangLuongExcel.xslt, DanhSachNhanVienExcel.xslt', 'Mẫu biến đổi XSLT cho báo cáo HTML và Excel'],
    ['tools', 'KiemTraBuild.ps1, TaoCsproj.ps1, ChupManHinh.ps1, KiemThu.ps1, XuatSoDo.ps1, TaoIcon.ps1', 'Biên dịch nhanh, sinh file dự án, chụp màn hình, kiểm thử, xuất sơ đồ, tạo biểu tượng'],
  ], [2, 6, 3], 'Các file thành phần của dự án', 'dsfile'),

  T.h2x('Phụ lục C. Lược đồ NhanVien.xsd đầy đủ'),
  T.ma(T.docFile('QuanLyNhanVienNhaHang/Schemas/NhanVien.xsd'), 'Schemas/NhanVien.xsd', 'xsdday'),
];
