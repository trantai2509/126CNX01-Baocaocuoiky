# Quản lý nhân viên nhà hàng quy mô vừa và nhỏ

Ứng dụng Windows Forms (C#, .NET Framework 4.8) quản lý nhân sự cho một nhà hàng: nhân viên, bộ phận, ca làm, phân ca, chấm công, tính lương và thống kê. **Toàn bộ dữ liệu lưu trong các file XML**; mọi thao tác thêm, sửa, xóa, tìm kiếm thực hiện trực tiếp trên XML (DOM + XPath) và luôn được kiểm tra bằng lược đồ XSD trước khi ghi.

Luồng nghiệp vụ: **Nhân viên → Phân ca → Chấm công → Tính lương → Thống kê → Lưu trữ XML**.

![Màn hình tổng quan](docs/hinh/man-hinh/tong-quan.png)

## Chức năng

| Phân hệ | Nội dung |
|---|---|
| Nhân viên | Thêm, sửa, xóa, xem hồ sơ; tìm kiếm không dấu khi gõ; lọc theo bộ phận, trạng thái, loại hình; kiểm tra CCCD, số điện thoại, email, tuổi lao động, lương tối thiểu vùng; xuất danh sách ra HTML/Excel |
| Bộ phận | Phục vụ, Bếp, Thu ngân, Bảo vệ, Tạp vụ, Pha chế, Quản lý; chọn trưởng bộ phận; chặn xóa bộ phận còn nhân viên |
| Ca làm | Ca sáng, chiều, tối (có ca qua đêm), định biên tối đa, hệ số phụ cấp ca đêm, biểu đồ 24 giờ |
| Phân ca | Lịch tuần dạng lưới nhân viên × ngày, phân ca từng ô hoặc hàng loạt; 7 quy tắc kiểm tra (nhân viên phải đang làm, ca tồn tại, không trước ngày vào làm, tháng chưa chốt lương, không phân trùng ca, không trùng giờ kể cả ca qua đêm, không vượt định biên) |
| Chấm công | Giờ vào/ra, tự xác định đi muộn, về sớm, tăng ca (làm tròn 0,5 giờ), nghỉ có phép/không phép; xem trước kết quả trước khi lưu; tổng hợp và bảng chấm công tháng dạng ký hiệu |
| Tính lương | Ngày công, tăng ca (×1,5 ngày thường, ×2 Chủ nhật, ×3 ngày lễ), phụ cấp, phụ cấp ca đêm, thưởng chuyên cần, phạt, bảo hiểm 10,5%; vòng đời Tạm tính → Đã chốt → Đã thanh toán; giải thích cách tính từng nhân viên; phiếu lương, bảng lương HTML/Excel |
| Thống kê | Số lượng nhân viên theo bộ phận/tình trạng/giới tính/loại hình/độ tuổi; tình hình đi làm; tổng giờ làm; quỹ lương và xu hướng 6 tháng (LINQ to XML) |
| Công cụ XML | Xem/sửa file XML có tô màu và kiểm tra XSD trước khi lưu; chạy XPath (20 câu mẫu); kiểm tra hợp lệ theo XSD hoặc DTD (báo dòng, cột); áp dụng XSLT |
| Cài đặt | Thông tin nhà hàng, quy định chấm công – lương, ngày lễ, tài khoản và phân quyền, sao lưu – phục hồi, tạo lại dữ liệu mẫu |

## Kỹ thuật XML

- **DOM + XPath** (`XmlDocument`, `SelectNodes`) cho CRUD qua lớp tổng quát `XmlRepository<T>`; truy vấn khoảng ngày bằng `number(translate(@Ngay,'-',''))`, chống chèn XPath bằng `concat()`.
- **XSD**: 8 lược đồ + `KieuChung.xsd` dùng chung (`xs:include`), ràng buộc `xs:pattern`, `xs:enumeration`, `xs:key`, `xs:unique` (kể cả khóa ghép `MaNV + MaCa + Ngay`). Mọi lần ghi đều kiểm tra lược đồ; dữ liệu sai bị từ chối và file không đổi.
- **DTD** tương đương cho từng file (`Schemas\DTD`) để đối chiếu và kiểm tra minh họa.
- **Ghi an toàn**: ghi file tạm → `File.Replace` (giữ `.bak`) → không bao giờ để file XML dở dang; bộ đệm tự nạp lại khi file bị sửa từ bên ngoài.
- **LINQ to XML** (`XDocument`) cho thống kê.
- **XSLT 1.0** (`XslCompiledTransform`): phiếu lương, bảng lương (nhóm Muenchian), danh sách nhân viên (`document()`), bảng chấm công, lịch phân ca, xuất Excel SpreadsheetML.

## Cài đặt và chạy

1. Visual Studio 2022 với workload **.NET desktop development** (Windows 10/11 đã có .NET Framework 4.8).
2. Mở `QuanLyNhanVienNhaHang.sln`, nhấn **F5**. Các thư mục `Data`, `Schemas`, `Reports` được chép cạnh file `.exe`.
3. Đăng nhập bằng tài khoản mẫu:

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `admin123` | Quản trị – toàn quyền |
| `quanly` | `quanly123` | Quản lý – nhân sự, ca, chấm công, thống kê, công cụ XML |
| `ketoan` | `ketoan123` | Kế toán – bảng lương, thống kê, xem chấm công |

Dữ liệu mẫu (32 nhân viên, 7 bộ phận, 3 ca, chấm công và lương 3 tháng gần nhất) được sinh theo ngày hiện tại. Khi chạy chương trình vào thời điểm sau đó, vào **Cài đặt → Sao lưu & dữ liệu → Tạo lại dữ liệu mẫu** để có lịch phân ca, chấm công đến đúng ngày hôm nay (hệ thống sao lưu trước khi tạo lại). Nếu thư mục `Data` trống, chương trình tự tạo dữ liệu mẫu khi khởi động.

## Cấu trúc thư mục

```
QuanLyNhanVienNhaHang.sln
QuanLyNhanVienNhaHang/
├── DTO/        Lớp dữ liệu, enum, view model
├── DAL/        XmlDataContext (nạp, kiểm tra XSD, ghi an toàn), XmlRepository<T>, các DAL theo file
├── BUS/        Quy tắc nghiệp vụ: nhân viên, phân ca, chấm công, lương, thống kê, báo cáo, sao lưu, công cụ XML
├── GUI/        FrmMain, đăng nhập, hộp thoại, theme; Controls/ (nút bo góc, thẻ số liệu, thanh tab...); ManHinh/ (10 màn hình)
├── Data/       NhanVien.xml, BoPhan.xml, CaLam.xml, PhanCa.xml, ChamCong.xml, Luong.xml, TaiKhoan.xml, CauHinh.xml
├── Schemas/    *.xsd (+ DTD/*.dtd)
└── Reports/    *.xslt (báo cáo HTML và Excel)
tools/          KiemTraBuild.ps1, TaoCsproj.ps1, KiemThu.ps1, ChupManHinh.ps1, XuatSoDo.ps1, TaoIcon.ps1
docs/           Báo cáo Word/PDF, sơ đồ, ảnh màn hình, kết quả kiểm thử
```

## Kiểm thử

`tools\KiemThu.ps1` chạy 30 tình huống trên một bản sao dữ liệu mẫu (thêm/sửa/xóa, dữ liệu sai bị XSD hoặc nghiệp vụ chặn, phân ca trùng giờ, ca qua đêm, tính lương đối chiếu số tính tay, khóa tháng, sao lưu – phục hồi, XPath, XSLT, DTD):

```bash
powershell -ExecutionPolicy Bypass -File tools\KiemThu.ps1 -AppDir QuanLyNhanVienNhaHang\bin\Debug
```

Kết quả được ghi vào `docs\kiem-thu.json` và đưa vào chương 4 của báo cáo.

## Báo cáo

`docs\BaoCao_QuanLyNhanVienNhaHang.docx` (và bản `.pdf`): cơ sở lý thuyết XML, phân tích – thiết kế (sơ đồ luồng, kiến trúc, mô hình dữ liệu, cây XML, lược đồ XSD), cài đặt, giao diện, kiểm thử. Bộ sinh báo cáo nằm trong `docs\bao-cao-src` (`node tao-bao-cao.js`).
