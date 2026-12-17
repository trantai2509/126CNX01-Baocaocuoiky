'use strict';
// Phần 4.6 – 4.8 của Chương 4: báo cáo XSLT, giao diện chương trình, kiểm thử.
const fs = require('fs');
const path = require('path');

module.exports = (T) => {
  const P = 'QuanLyNhanVienNhaHang/';
  const MH = 'docs/hinh/man-hinh/';
  const BC = 'docs/hinh/bao-cao/';

  // Bảng kiểm thử lấy trực tiếp từ kết quả chạy tools\KiemThu.ps1 (docs\kiem-thu.json)
  const fileKt = path.join(T.ROOT, 'docs', 'kiem-thu.json');
  let kiemThu = [];
  if (fs.existsSync(fileKt)) kiemThu = JSON.parse(fs.readFileSync(fileKt, 'utf8').replace(/^﻿/, ''));
  const soDat = kiemThu.filter((k) => k.KetQua === 'Đạt').length;

  const xsltMuenchian = (() => {
    try { return T.trichDong(P + 'Reports/BangLuong.xslt', 1, 40); } catch (e) { return ''; }
  })();

  return [
    // =====================================================================
    T.h2('Báo cáo bằng XSLT'),
    T.p('Lớp `BaoCaoBUS` biên dịch các file `.xslt` trong thư mục `Reports` bằng `XslCompiledTransform` (lưu bộ đệm theo đường dẫn, cho phép hàm `document()`, tắt script), truyền tham số qua `XsltArgumentList` (tháng, năm, mã nhân viên, tên và địa chỉ nhà hàng, ngày in, đường dẫn thư mục dữ liệu) rồi ghi kết quả ra file HTML trong thư mục tạm để hiển thị trong cửa sổ xem báo cáo (in, xem trước khi in, lưu, mở bằng trình duyệt). Riêng số tiền bằng chữ được tính bằng C# (`DocSoThanhChu`) và gắn vào bản sao “làm giàu” của bảng lương trước khi biến đổi.'),
    T.bang(['Mẫu XSLT', 'Nguồn dữ liệu', 'Kỹ thuật nổi bật', 'Kết quả'], [
      ['PhieuLuong.xslt', 'BangLuong của tháng (Luong.xml)', 'Tham số maNV; một phiếu mỗi trang in; bảng thu nhập – khấu trừ', 'HTML'],
      ['BangLuong.xslt', 'BangLuong của tháng', 'Nhóm Muenchian theo bộ phận, dòng cộng nhóm, tổng cộng', 'HTML (khổ ngang)'],
      ['DanhSachNhanVien.xslt', 'NhanVien.xml', 'document() đọc BoPhan.xml, nhóm theo bộ phận', 'HTML'],
      ['BangChamCong.xslt', 'XML trung gian từ ChamCongBUS', 'Ma trận nhân viên × ngày, tô màu ký hiệu, chú giải', 'HTML'],
      ['LichPhanCa.xslt', 'PhanCa.xml', 'Lọc khoảng ngày bằng number(translate()), document() đọc NhanVien.xml, CaLam.xml', 'HTML'],
      ['BangLuongExcel.xslt', 'Luong.xml', 'method="xml", SpreadsheetML 2003, công thức SUM, cố định dòng tiêu đề', 'Excel (.xml)'],
      ['DanhSachNhanVienExcel.xslt', 'NhanVien.xml', 'SpreadsheetML 2003, document() đọc BoPhan.xml', 'Excel (.xml)'],
    ], [4.3, 2.7, 4.0, 1.6], 'Các mẫu báo cáo XSLT', 'xslt'),
    T.ma(xsltMuenchian || '(xem Reports/BangLuong.xslt)', 'Phần đầu Reports/BangLuong.xslt: khai báo tham số, định dạng số kiểu Việt Nam và khóa nhóm', 'xsltbangluong'),
    T.hinh(BC + '1_PhieuLuong.png', 13, 'Phiếu lương sinh bằng XSLT từ Luong.xml', 'hinhphieuluong'),
    T.hinh(BC + '2_BangLuong.png', 16, 'Bảng lương tháng nhóm theo bộ phận (phương pháp Muenchian)', 'hinhbangluong'),
    T.hinh(BC + '4_BangChamCong.png', 16, 'Bảng chấm công tháng dạng ký hiệu', 'hinhbangchamcong'),

    // =====================================================================
    T.h2('Giao diện chương trình'),
    T.p('Phần này trình bày các màn hình chính theo đúng luồng sử dụng. Ảnh chụp được tạo tự động bằng công cụ `tools\\ChupManHinh.ps1` trên bộ dữ liệu mẫu (32 nhân viên, 7 bộ phận, dữ liệu tháng 8 – 11/2026).'),
    T.h3('Đăng nhập và màn hình tổng quan'),
    T.p('Màn hình đăng nhập kiểm tra tài khoản trong `TaiKhoan.xml` (mật khẩu băm PBKDF2). Sau khi đăng nhập, thanh điều hướng chỉ hiển thị các chức năng phù hợp với vai trò; thanh trạng thái phía dưới cho biết thư mục dữ liệu và số file XML hợp lệ theo XSD. Màn hình Tổng quan tổng hợp tình hình trong ngày và cho phép đi nhanh theo luồng nghiệp vụ.'),
    T.hinh(MH + 'dang-nhap.png', 13, 'Màn hình đăng nhập', 'mhdangnhap'),
    T.hinh(MH + 'tong-quan.png', 16, 'Màn hình Tổng quan', 'mhtongquan'),
    T.h3('Quản lý nhân viên và bộ phận'),
    T.p('Màn hình Nhân viên hỗ trợ tìm kiếm không dấu ngay khi gõ, lọc theo bộ phận, trạng thái, loại hình; bảng danh sách có nhãn trạng thái màu; khung bên phải hiển thị hồ sơ, tình hình chấm công tháng và lương gần đây. Hộp thoại hồ sơ kiểm tra dữ liệu và hiển thị lỗi ngay trên form. Màn hình Bộ phận có thẻ số liệu cho từng bộ phận, danh sách nhân viên thuộc bộ phận và chọn trưởng bộ phận.'),
    T.hinh(MH + 'nhan-vien.png', 16, 'Màn hình Quản lý nhân viên', 'mhnhanvien'),
    T.hinh(MH + 'nhan-vien-chi-tiet.png', 13, 'Hộp thoại cập nhật hồ sơ nhân viên', 'mhnvct'),
    T.hinh(MH + 'bo-phan.png', 16, 'Màn hình Quản lý bộ phận', 'mhbophan'),
    T.h3('Ca làm việc và phân ca'),
    T.p('Biểu đồ 24 giờ thể hiện trực quan khung giờ của từng ca, kể cả ca tối qua đêm. Màn hình Phân ca hiển thị lịch tuần dạng lưới nhân viên × ngày: mỗi ca là một ô màu, ca đã chấm công có dấu ✓; bấm vào ô để phân hoặc hủy ca; bảng định biên bên dưới cảnh báo ca sắp đủ hoặc đã đủ người. Hộp thoại Phân ca hàng loạt cho phép chọn nhiều nhân viên, nhiều ca, khoảng ngày và các thứ trong tuần.'),
    T.hinh(MH + 'ca-lam.png', 16, 'Màn hình Ca làm việc với biểu đồ 24 giờ', 'mhcalam'),
    T.hinh(MH + 'phan-ca.png', 16, 'Màn hình Phân ca — lịch tuần và định biên', 'mhphanca'),
    T.hinh(MH + 'phan-ca-hang-loat.png', 13, 'Hộp thoại Phân ca hàng loạt', 'mhphancahl'),
    T.h3('Chấm công'),
    T.p('Tab “Theo ngày” liệt kê các ca đã phân trong ngày kèm trạng thái chấm công; khung bên phải cho phép chấm giờ vào/ra theo giờ hiện tại hoặc nhập tay, chọn nghỉ có phép/không phép và xem trước kết quả tính công trước khi lưu. Tab “Tổng hợp tháng” và “Bảng chấm công tháng” tổng hợp số liệu từng nhân viên và in bảng chấm công dạng ký hiệu.'),
    T.hinh(MH + 'cham-cong.png', 16, 'Màn hình Chấm công theo ngày', 'mhchamcong'),
    T.hinh(MH + 'cham-cong-thang.png', 16, 'Bảng chấm công tháng trên giao diện', 'mhchamcongthang'),
    T.h3('Bảng lương'),
    T.p('Màn hình Bảng lương cho chọn kỳ lương, tính hoặc tính lại, chốt, mở khóa (Quản trị), đánh dấu đã thanh toán; bảng chi tiết từng nhân viên; khung bên phải hiển thị từng khoản thu nhập, khấu trừ, thực lĩnh bằng số và bằng chữ, phần giải thích cách tính và ô điều chỉnh thưởng, khấu trừ khác.'),
    T.hinh(MH + 'luong.png', 16, 'Màn hình Bảng lương', 'mhluong'),
    T.h3('Thống kê'),
    T.p('Màn hình Thống kê gồm ba nhóm: nhân sự (số lượng theo bộ phận, tình trạng, giới tính, loại hình, độ tuổi, thâm niên), chấm công – giờ công (tỷ lệ đúng giờ, giờ làm theo bộ phận và theo ngày, xếp hạng đi muộn) và lương (quỹ lương theo bộ phận, cơ cấu thu nhập, xu hướng sáu tháng). Số liệu được tính bằng LINQ to XML trực tiếp trên các file XML.'),
    T.hinh(MH + 'thong-ke.png', 16, 'Màn hình Thống kê', 'mhthongke'),
    T.h3('Công cụ XML và Cài đặt'),
    T.p('Màn hình Công cụ XML là nơi trình diễn các kỹ thuật XML của đề tài: xem nội dung file có tô màu cú pháp, sửa trực tiếp với kiểm tra XSD trước khi lưu, chạy biểu thức XPath (kèm 20 câu mẫu), kiểm tra hợp lệ theo XSD hoặc DTD với số dòng, cột của lỗi, và áp dụng XSLT bất kỳ lên file XML. Màn hình Cài đặt quản lý thông tin nhà hàng, quy định chấm công – lương, ngày lễ, tài khoản và sao lưu – phục hồi.'),
    T.hinh(MH + 'cong-cu-xml.png', 16, 'Màn hình Công cụ XML — truy vấn XPath', 'mhcongcu'),
    T.hinh(MH + 'cai-dat.png', 16, 'Màn hình Cài đặt', 'mhcaidat'),

    // =====================================================================
    T.h2('Kiểm thử'),
    T.p('Ngoài kiểm thử thủ công trên giao diện, đề tài xây dựng bộ kiểm thử tự động `tools\\KiemThu.ps1`: bộ kiểm thử nạp trực tiếp file thực thi, tạo bản sao dữ liệu mẫu trong thư mục tạm và gọi các lớp nghiệp vụ để kiểm tra từng tình huống, gồm cả các trường hợp dữ liệu sai phải bị từ chối. Kết quả lần chạy gần nhất: **' + soDat + '/' + kiemThu.length + ' tình huống đạt** ({{bang:kiemthu}}).'),
    T.bang(['Mã', 'Tình huống kiểm thử', 'Kết quả mong đợi', 'Kết quả'],
      kiemThu.map((k) => [k.Ma, k.MoTa, k.MongDoi, k.KetQua]),
      [1.1, 4.6, 4.2, 1.6], 'Kết quả kiểm thử tự động', 'kiemthu', { canh: ['giua', 'trai', 'trai', 'giua'] }),
    T.p('Một số thông điệp thực tế hệ thống trả về trong các tình huống bị từ chối: ' + kiemThu.filter((k) => ['TC03', 'TC05', 'TC12', 'TC13', 'TC21'].indexOf(k.Ma) >= 0 && k.GhiChu)
      .map((k) => k.Ma + ': *“' + String(k.GhiChu).replace(/\*/g, '') + '”*').join('; ') + '.'),
  ];
};
