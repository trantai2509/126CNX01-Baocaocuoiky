'use strict';
module.exports = (T) => [
  T.h1('Tổng quan đề tài'),

  T.h2('Lý do chọn đề tài'),
  T.p('Tại phần lớn nhà hàng quy mô vừa và nhỏ, công tác quản lý nhân sự vẫn được thực hiện bằng sổ tay, máy chấm công độc lập và các bảng tính Excel do quản lý tự lập. Cách làm này bộc lộ nhiều hạn chế:'),
  T.ul([
    'Lịch ca làm thay đổi theo tuần, có nhân viên bán thời gian và ca qua đêm, nên việc phân ca bằng tay dễ trùng giờ hoặc thiếu người ở giờ cao điểm.',
    'Dữ liệu giờ vào – giờ ra, đi muộn, nghỉ có phép hay không phép nằm rải rác, cuối tháng phải tổng hợp thủ công nên tốn thời gian và dễ sai.',
    'Cách tính lương gồm nhiều khoản (ngày công, tăng ca theo hệ số, phụ cấp ca đêm, thưởng chuyên cần, phạt, bảo hiểm) nhưng thường không được ghi lại công thức, khó giải thích cho nhân viên khi có thắc mắc.',
    'Không có báo cáo tổng hợp kịp thời về số lượng nhân viên, tình hình chuyên cần và quỹ lương để chủ nhà hàng ra quyết định.',
  ]),
  T.p('Trong khi đó, các phần mềm quản lý nhân sự thương mại thường đòi hỏi máy chủ cơ sở dữ liệu, chi phí bản quyền và nhân sự kỹ thuật để vận hành — vượt quá nhu cầu của một nhà hàng nhỏ. Một ứng dụng desktop gọn nhẹ, lưu dữ liệu bằng các file **XML** có cấu trúc chặt chẽ (được ràng buộc bởi **XML Schema**), dễ sao lưu, dễ đọc và dễ trao đổi với hệ thống khác là giải pháp hợp lý. Đề tài đồng thời là cơ hội để vận dụng đầy đủ các công nghệ XML đã học vào một bài toán nghiệp vụ thực tế.'),

  T.h2('Mục tiêu của đề tài'),
  T.p('Đề tài hướng tới xây dựng một hệ thống hoàn chỉnh, có thể sử dụng ngay, với các mục tiêu cụ thể:'),
  T.ul([
    'Quản lý thông tin nhân viên và bộ phận: thêm, sửa, xóa, tìm kiếm (không phân biệt dấu tiếng Việt), xem hồ sơ chi tiết.',
    'Quản lý ca làm (sáng, chiều, tối, hỗ trợ ca qua đêm) và phân nhân viên vào từng ca theo lịch tuần, tự động ngăn trùng giờ và vượt định biên.',
    'Chấm công: ghi nhận giờ vào, giờ ra; tự xác định đi muộn, về sớm, nghỉ có phép, nghỉ không phép, số giờ làm và giờ tăng ca.',
    'Tính lương tháng dựa trên ngày công, tăng ca, phụ cấp, thưởng và các khoản khấu trừ; quản lý vòng đời bảng lương (tạm tính → đã chốt → đã thanh toán); in phiếu lương.',
    'Thống kê số lượng nhân viên, tình trạng làm việc, giờ công và tổng lương bằng bảng và biểu đồ.',
    'Lưu trữ toàn bộ dữ liệu bằng XML; kiểm tra dữ liệu bằng XSD (kèm DTD tương đương), truy vấn bằng XPath, tổng hợp bằng LINQ to XML và lập báo cáo bằng XSLT.',
  ]),

  T.h2('Đối tượng và phạm vi'),
  T.h3('Đối tượng sử dụng'),
  T.ul([
    '**Quản trị viên:** toàn quyền, quản lý tài khoản, cấu hình quy định lương – chấm công, sao lưu và phục hồi dữ liệu.',
    '**Quản lý nhà hàng:** quản lý nhân viên, bộ phận, ca làm, phân ca, chấm công; xem thống kê; sử dụng công cụ XML.',
    '**Kế toán:** xem chấm công, tính lương, chốt và thanh toán bảng lương, in phiếu lương, xem thống kê.',
  ]),
  T.h3('Phạm vi'),
  T.p('Hệ thống phục vụ một nhà hàng (một chi nhánh) có khoảng 20 đến 100 nhân viên, làm việc theo ca. Dữ liệu được lưu trên máy tính chạy chương trình, trong thư mục `Data` cạnh file thực thi. Đề tài không bao gồm các nghiệp vụ bán hàng (POS), kho nguyên liệu, kết nối máy chấm công vân tay hay tính thuế thu nhập cá nhân; đây là các hướng mở rộng được đề xuất ở Chương 5.'),

  T.h2('Các chức năng chính'),
  T.p('Các chức năng được tổ chức thành những phân hệ bám theo luồng hoạt động của nhà hàng như {{hinh:luong}}; mỗi phân hệ làm việc với một hoặc vài file XML như {{bang:chucnang}}.'),
  T.hinh('docs/hinh/01-luong-nghiep-vu.png', 16, 'Luồng hoạt động tổng quát của hệ thống', 'luong'),
  T.bang(['Phân hệ', 'Chức năng chính', 'File XML'], [
    ['Nhân viên', 'Thêm, sửa, xóa, tìm kiếm, xem hồ sơ; cho nghỉ việc; xuất danh sách HTML/Excel', 'NhanVien.xml'],
    ['Bộ phận', 'Quản lý bộ phận phục vụ, bếp, thu ngân, bảo vệ, tạp vụ…; chọn trưởng bộ phận', 'BoPhan.xml'],
    ['Ca làm', 'Tạo ca sáng, chiều, tối; giờ bắt đầu – kết thúc, hệ số lương, định biên', 'CaLam.xml'],
    ['Phân ca', 'Lịch tuần; phân từng ô hoặc hàng loạt; sao chép tuần; kiểm tra trùng giờ, định biên', 'PhanCa.xml'],
    ['Chấm công', 'Giờ vào, giờ ra, đi muộn, về sớm, nghỉ; tổng hợp và bảng chấm công tháng', 'ChamCong.xml'],
    ['Tiền lương', 'Tính lương theo ngày công, tăng ca, thưởng, khấu trừ; chốt; phiếu lương; xuất Excel', 'Luong.xml, CauHinh.xml'],
    ['Thống kê', 'Nhân sự, tình trạng làm việc, giờ công, quỹ lương; biểu đồ; báo cáo in', 'Tất cả (LINQ to XML)'],
    ['Công cụ XML', 'Xem file, kiểm tra XSD/DTD, chạy XPath, biến đổi XSLT, sửa trực tiếp có kiểm tra', 'Tất cả'],
    ['Hệ thống', 'Đăng nhập, phân quyền, đổi mật khẩu, cấu hình, sao lưu – phục hồi', 'TaiKhoan.xml, CauHinh.xml'],
  ], [2.2, 6, 2.6], 'Các phân hệ chức năng và file XML tương ứng', 'chucnang'),

  T.h2('Công nghệ và công cụ sử dụng'),
  T.bang(['Thành phần', 'Lựa chọn', 'Vai trò trong đề tài'], [
    ['Ngôn ngữ, nền tảng', 'C# 7.3, .NET Framework 4.8', 'Ngôn ngữ lập trình và thư viện chuẩn có sẵn trên Windows 10/11'],
    ['Giao diện', 'Windows Forms, Chart (DataVisualization)', 'Ứng dụng desktop, biểu đồ thống kê'],
    ['Lưu trữ', 'XML 1.0, mã hóa UTF-8', '8 file dữ liệu trong thư mục Data'],
    ['Ràng buộc dữ liệu', 'XML Schema (XSD) 1.0, DTD', 'Kiểm tra kiểu, mẫu, miền giá trị, khóa, tính duy nhất'],
    ['Truy cập dữ liệu', 'DOM — XmlDocument, XPath 1.0', 'Đọc, thêm, sửa, xóa trực tiếp trên cây XML'],
    ['Tổng hợp', 'LINQ to XML — XDocument, XElement', 'Truy vấn thống kê, nhóm và tính tổng'],
    ['Báo cáo', 'XSLT 1.0 — XslCompiledTransform', 'Phiếu lương, bảng lương, danh sách nhân viên (HTML), xuất Excel (SpreadsheetML)'],
    ['Bảo mật', 'PBKDF2-SHA256 có muối', 'Băm mật khẩu tài khoản đăng nhập'],
    ['Công cụ', 'Visual Studio 2022 Community', 'Viết mã, thiết kế giao diện (Designer), biên dịch và gỡ lỗi'],
  ], [2.4, 3.6, 5], 'Công nghệ và công cụ sử dụng', 'congnghe'),

  T.h2('Điểm nổi bật của giải pháp'),
  T.ul([
    '**Dữ liệu luôn hợp lệ:** mọi lần ghi đều kiểm tra cây XML theo lược đồ XSD trước; dữ liệu sai không bao giờ được ghi xuống đĩa.',
    '**Ghi file an toàn:** ghi ra file tạm rồi thay thế, luôn giữ bản `.bak` của lần ghi trước; có chức năng sao lưu – phục hồi dạng `.zip` kèm kiểm tra XSD trước khi phục hồi.',
    '**Nghiệp vụ sát thực tế:** xử lý ca qua đêm, hệ số tăng ca 150% – 200% – 300%, phụ cấp ca đêm 30%, bảo hiểm 10,5%, thưởng chuyên cần, lương tối thiểu vùng.',
    '**Khai thác đầy đủ công nghệ XML:** DOM + XPath cho thao tác dữ liệu, LINQ to XML cho thống kê, XSLT cho báo cáo và xuất Excel, XSD lẫn DTD cho kiểm tra hợp lệ, màn hình “Công cụ XML” để trình diễn trực quan.',
    '**Kiến trúc 3 lớp rõ ràng** (GUI – BUS – DAL – DTO), giao diện hiện đại, phân quyền theo vai trò, mật khẩu được băm.',
  ]),
];
