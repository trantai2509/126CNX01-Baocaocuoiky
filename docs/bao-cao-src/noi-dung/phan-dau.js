// Phần đầu báo cáo: lời cảm ơn, trang nhận xét, danh mục từ viết tắt.
'use strict';
module.exports = (T) => ({
  loiCamOn: [
    T.p('Lời đầu tiên, chúng em xin gửi lời cảm ơn chân thành đến quý Thầy, Cô Khoa Công nghệ Thông tin đã tận tình truyền đạt kiến thức nền tảng trong suốt quá trình học tập, đặc biệt là những kiến thức về ngôn ngữ XML và các công nghệ liên quan như XML Schema, XPath và XSLT — nền tảng trực tiếp để chúng em thực hiện đồ án này.'),
    T.p('Chúng em xin bày tỏ lòng biết ơn sâu sắc đến Thầy/Cô hướng dẫn đã định hướng đề tài, góp ý về cách phân tích nghiệp vụ và thiết kế dữ liệu, giúp chúng em hoàn thiện sản phẩm theo hướng thực tế và bài bản hơn.'),
    T.p('Trong quá trình khảo sát nghiệp vụ, chúng em cũng nhận được nhiều chia sẻ hữu ích về cách sắp xếp ca làm, chấm công và tính lương tại các nhà hàng quy mô vừa và nhỏ; những thông tin đó giúp hệ thống bám sát nhu cầu sử dụng thực tế.'),
    T.p('Mặc dù đã cố gắng hoàn thành đồ án với tất cả sự nỗ lực, báo cáo khó tránh khỏi những thiếu sót. Chúng em rất mong nhận được sự góp ý của quý Thầy, Cô để đề tài được hoàn thiện hơn.'),
    T.p('Chúng em xin chân thành cảm ơn!'),
    T.p('*Nhóm sinh viên thực hiện*', { canh: 'phai' }),
  ],
  nhanXet: true,
  vietTat: [
    ['XML', 'eXtensible Markup Language — ngôn ngữ đánh dấu mở rộng'],
    ['XSD', 'XML Schema Definition — ngôn ngữ định nghĩa lược đồ XML'],
    ['DTD', 'Document Type Definition — định nghĩa kiểu tài liệu'],
    ['XPath', 'XML Path Language — ngôn ngữ định vị nút trong tài liệu XML'],
    ['XSLT', 'eXtensible Stylesheet Language Transformations — ngôn ngữ biến đổi XML'],
    ['DOM', 'Document Object Model — mô hình đối tượng tài liệu'],
    ['LINQ', 'Language-Integrated Query — truy vấn tích hợp ngôn ngữ của .NET'],
    ['GUI', 'Graphical User Interface — tầng giao diện'],
    ['BUS', 'Business Logic Layer — tầng xử lý nghiệp vụ'],
    ['DAL', 'Data Access Layer — tầng truy cập dữ liệu'],
    ['DTO', 'Data Transfer Object — đối tượng truyền dữ liệu giữa các tầng'],
    ['CRUD', 'Create, Read, Update, Delete — thêm, đọc, sửa, xóa'],
    ['PK / FK', 'Primary Key / Foreign Key — khóa chính / khóa ngoại (tham chiếu)'],
    ['BHXH, BHYT, BHTN', 'Bảo hiểm xã hội, bảo hiểm y tế, bảo hiểm thất nghiệp'],
    ['CCCD', 'Căn cước công dân'],
    ['NV, BP, PC, CC', 'Tiền tố mã: nhân viên, bộ phận, phân ca, chấm công'],
    ['PBKDF2', 'Password-Based Key Derivation Function 2 — hàm băm mật khẩu có muối'],
  ],
});
