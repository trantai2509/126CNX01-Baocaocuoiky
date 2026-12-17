'use strict';
module.exports = (T) => [
  T.h1('Kết luận và hướng phát triển'),

  T.h2('Kết quả đạt được'),
  T.p('Đề tài đã xây dựng hoàn chỉnh hệ thống quản lý nhân viên cho nhà hàng quy mô vừa và nhỏ, đáp ứng đầy đủ các yêu cầu đặt ra và đi theo đúng luồng nghiệp vụ *Nhân viên → Phân ca → Chấm công → Tính lương → Thống kê → Lưu trữ bằng XML*. Cụ thể:'),
  T.ul([
    '**Về chức năng:** quản lý nhân viên và bộ phận; quản lý ca làm (kể cả ca qua đêm) và phân ca theo lịch tuần, phân hàng loạt, sao chép tuần với kiểm tra trùng giờ và định biên; chấm công tự xác định đi muộn, về sớm, nghỉ, giờ làm, tăng ca; tính lương theo ngày công, tăng ca, phụ cấp, thưởng và khấu trừ với vòng đời tạm tính – chốt – thanh toán; thống kê bằng thẻ số liệu và biểu đồ; phân quyền ba vai trò; sao lưu và phục hồi.',
    '**Về công nghệ XML:** toàn bộ dữ liệu lưu trong 8 file XML được ràng buộc bởi 9 lược đồ XSD (dùng chung kiểu qua `xs:include`, ràng buộc khóa và duy nhất, kể cả khóa ghép) cùng 8 DTD tương đương; thao tác dữ liệu bằng DOM và XPath; thống kê bằng LINQ to XML; báo cáo và xuất Excel bằng XSLT (nhóm Muenchian, hàm `document()`); màn hình Công cụ XML cho phép trình diễn trực tiếp các kỹ thuật trên.',
    '**Về chất lượng:** dữ liệu luôn hợp lệ nhờ kiểm tra XSD trước mỗi lần ghi; ghi file an toàn có bản dự phòng; mật khẩu băm PBKDF2-SHA256; mã nguồn tổ chức theo mô hình ba lớp, các quy tắc tính công và tính lương là hàm thuần có thể kiểm thử độc lập; bộ dữ liệu mẫu tất định giúp trình diễn đầy đủ tình huống.',
  ]),

  T.h2('Hạn chế'),
  T.ul([
    'Ứng dụng phục vụ một người dùng tại một máy; chưa hỗ trợ nhiều người cùng chỉnh sửa dữ liệu qua mạng.',
    'Lưu trữ bằng file XML phù hợp với quy mô vài chục nhân viên và vài nghìn bản ghi mỗi quý; với dữ liệu lớn hơn nhiều năm, tốc độ nạp và ghi file sẽ giảm.',
    'Chưa tính thuế thu nhập cá nhân, chưa quản lý đơn xin nghỉ có quy trình duyệt, chưa kết nối máy chấm công vân tay hay khuôn mặt.',
    'Quy định lương được mô phỏng ở mức phổ biến; các trường hợp đặc thù (làm thêm vào ban đêm, lương ngày nghỉ hưởng lương…) cần điều chỉnh thêm khi áp dụng thực tế.',
  ]),

  T.h2('Hướng phát triển'),
  T.ul([
    'Tách tầng DAL theo giao diện (interface) để có thể chuyển sang SQL Server hoặc SQLite mà không thay đổi tầng nghiệp vụ và giao diện.',
    'Xây dựng ứng dụng di động hoặc web cho nhân viên tự chấm công bằng mã QR kèm vị trí, xem lịch ca và phiếu lương cá nhân.',
    'Nhập dữ liệu chấm công từ máy chấm công (định dạng CSV/XML) và kiểm tra bằng XSD trước khi nhập.',
    'Bổ sung quản lý đơn nghỉ phép có quy trình duyệt, theo dõi số ngày phép năm còn lại.',
    'Tính thuế thu nhập cá nhân theo biểu lũy tiến, cấu hình bằng XML để dễ cập nhật khi chính sách thay đổi.',
    'Hỗ trợ nhiều chi nhánh và đồng bộ dữ liệu giữa các chi nhánh qua dịch vụ web trao đổi XML.',
  ]),
];
