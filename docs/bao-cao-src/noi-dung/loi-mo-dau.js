'use strict';
module.exports = (T) => [
  T.h1x('Lời mở đầu'),
  T.p('Ngành dịch vụ ăn uống là một trong những lĩnh vực sử dụng nhiều lao động nhất. Một nhà hàng quy mô vừa và nhỏ thường có từ vài chục đến khoảng một trăm nhân viên thuộc nhiều bộ phận như phục vụ, bếp, thu ngân, pha chế, bảo vệ, tạp vụ; làm việc theo nhiều ca xoay vòng, có cả nhân viên toàn thời gian lẫn bán thời gian. Việc sắp xếp ca, theo dõi giờ vào – giờ ra và tính lương hằng tháng vì vậy phát sinh khối lượng dữ liệu lớn, dễ sai sót nếu vẫn quản lý thủ công bằng sổ sách hoặc các bảng tính rời rạc.'),
  T.p('Bên cạnh đó, các nhà hàng nhỏ thường không có đội ngũ kỹ thuật để vận hành một hệ quản trị cơ sở dữ liệu. Ngôn ngữ **XML** với ưu điểm tự mô tả, độc lập nền tảng, dễ đọc, dễ sao lưu và đi kèm hệ sinh thái chuẩn của W3C (XML Schema để ràng buộc dữ liệu, XPath để truy vấn, XSLT để biến đổi và trình bày) là một lựa chọn phù hợp để lưu trữ dữ liệu cho các ứng dụng có quy mô như vậy.'),
  T.p('Xuất phát từ thực tế đó, nhóm thực hiện đề tài **“Xây dựng hệ thống quản lý nhân viên nhà hàng quy mô vừa và nhỏ”**, sử dụng XML làm phương tiện lưu trữ chính. Hệ thống được xây dựng bằng ngôn ngữ C# trên nền tảng Windows Forms (.NET Framework 4.8), bám theo luồng nghiệp vụ: *Nhân viên → Phân ca → Chấm công → Tính lương → Thống kê → Lưu trữ bằng XML*. Toàn bộ thao tác thêm, sửa, xóa đều đọc và ghi trực tiếp trên các file XML; mọi dữ liệu trước khi ghi đều được kiểm tra theo lược đồ XSD để bảo đảm tính hợp lệ.'),
  T.p('Báo cáo gồm năm chương:'),
  T.ul([
    '**Chương 1 – Tổng quan đề tài:** lý do chọn đề tài, mục tiêu, phạm vi, công nghệ sử dụng.',
    '**Chương 2 – Cơ sở lý thuyết:** XML, DTD, XML Schema, XPath, XSLT, các mô hình xử lý XML trong .NET và mô hình 3 lớp; một số quy định về chấm công, tiền lương được áp dụng.',
    '**Chương 3 – Phân tích và thiết kế hệ thống:** khảo sát nghiệp vụ, yêu cầu, use case, thiết kế dữ liệu XML và lược đồ XSD, thiết kế xử lý (phân ca, chấm công, tính lương) và kiến trúc phần mềm.',
    '**Chương 4 – Cài đặt và kiểm thử:** các kỹ thuật XML đã cài đặt, giao diện chương trình và kết quả kiểm thử.',
    '**Chương 5 – Kết luận và hướng phát triển.**',
  ]),
];
