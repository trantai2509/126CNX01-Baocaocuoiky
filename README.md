# Hệ thống Quản lý Nhân viên Nhà hàng Sen Vàng (WinForms + ASP.NET Core MVC Web + SQL Server ADO.NET + XML)

> **Học phần Công nghệ XML (`126CNX01_CS2_304`)**  
> **Trường Đại học Sư phạm Kỹ thuật – Đại học Đà Nẵng (UTE) · Khoa Công nghệ số**

Dự án xây dựng hoàn chỉnh hệ thống quản lý nhân sự nhà hàng theo quy mô vừa và nhỏ, bảo toàn 100% phiên bản **Windows Forms (.NET Framework 4.8)** lưu trữ thuần XML gốc và phát triển nâng cấp song song ứng dụng **Web ASP.NET Core MVC (.NET 10)** kết hợp **SQL Server (ADO.NET)** với đầy đủ kỹ thuật **XML, XSD, DTD, XPath 1.0, LINQ to XML, XSLT 1.0, FOR XML AUTO, DataSet.ReadXml** và **Đồng bộ 2 CSDL SQL Server qua XML trung gian**.

---

## Nhóm sinh viên thực hiện (Chia đều 3 thành viên: 33,34% / 33,33% / 33,33%)

| MSSV | Họ và tên | Vai trò | Tỉ lệ | Phần việc phụ trách chính |
|---|---|---|---|---|
| `23115053122139` | **Trần Thanh Tài** | Nhóm trưởng | **33,34%** | Kiến trúc Solution song song WinForms + Web MVC (`.NET 10`), tầng SQL Server ADO.NET 2 CSDL (`Primary`, `BranchSync`, tự mở rộng dữ liệu theo ngày); Phân hệ Nhân viên, Bộ phận, Live Search AJAX không dấu (`/NhanVien/TimKiemNhanh`), xuất XML/HTML/Excel lọc; Phân hệ Tiền lương (`LuongWebService`, khớp 10/2026 `39` NV – `288.061.412 đ`), Phiếu & Bảng lương XSLT; GitHub, đóng gói nộp bài & Video Demo HD |
| `23115141122125` | **Nguyễn Thiện Tới** | Thành viên | **33,33%** | Phân tích thiết kế hệ thống, mô hình `8 XML + 9 XSD + 8 DTD + 9 XSLT`; Phân hệ Ca làm (biểu đồ trục thời gian 24 giờ, ca qua đêm `+1`) & Phân ca tuần/hàng loạt 7 quy tắc + khóa đồng thời (`SemaphoreSlim` + `SERIALIZABLE SQL`); Phân hệ Chấm công 3 tab (`Theo ngày` + `Vào ngay`/`Ra ngay`, `Tổng hợp tháng`, `Bảng công tháng` ký hiệu) & Chương 1–3 báo cáo UTE |
| `2415053122133` | **Trần Công Sơn** | Thành viên | **33,33%** | Trung tâm XML (`XmlMirrorService`, CRUD `CaLam.xml`, Trình xem/sửa **34 tệp** kiểm tra XSD kèm Dòng/Cột, Nhập XML→SQL, `20` XPath 1.0 + Whitelist bảo mật, `FOR XML AUTO`, `DataSet.ReadXml`, Đồng bộ 2 CSDL SQL qua XML), Thống kê `LINQ to XML`, Cookie Auth RBAC HTTP `403`, Sao lưu/Phục hồi `.ZIP`, Responsive Mobile, bộ test `43/43 ĐẠT`, 20 ảnh thực tế & Chương 4–5 báo cáo UTE |

---

## Giao diện vận hành thực tế (Phiên bản Web ASP.NET Core MVC)

| Tổng quan vận hành (tự mở rộng theo ngày thực tế) | Tìm kiếm không dấu Live Search AJAX & Xuất XML lọc |
|---|---|
| ![Tổng quan Web](QuanLyNhanVienNhaHang.Web/docs/screenshots/02_tong_quan_laptop.png) | ![Live Search Nhân viên](QuanLyNhanVienNhaHang.Web/docs/screenshots/03_nhan_vien_loc_nguyen_bp01.png) |

| Biểu đồ Ca làm 24h & Ca qua đêm (`+1`) | Tổng hợp Chấm công tháng (3 tab đầy đủ) |
|---|---|
| ![Biểu đồ 24h Ca làm](QuanLyNhanVienNhaHang.Web/docs/screenshots/18_ca_lam_bieu_do_24h.png) | ![Tổng hợp chấm công](QuanLyNhanVienNhaHang.Web/docs/screenshots/19_cham_cong_tong_hop_thang.png) |

| Xem 34 tệp & Sửa XML kiểm tra XSD theo Dòng/Cột | Đồng bộ 2 CSDL SQL Server qua XML (`NV201` 3/3 nơi) |
|---|---|
| ![Sửa XML 34 tệp](QuanLyNhanVienNhaHang.Web/docs/screenshots/20_xml_xem_sua_33_tep_loi_xsd.png) | ![Đồng bộ 2 CSDL](QuanLyNhanVienNhaHang.Web/docs/screenshots/12_dong_bo_2_csdl_lan1_nv201.png) |

---

## Chức năng nghiệp vụ & Kỹ thuật XML đã hoàn thiện

| Phân hệ / Kỹ thuật | Mô tả triển khai xác thực |
|---|---|
| **Nhân sự & Bộ phận** | CRUD đầy đủ, kiểm tra CCCD 12 số, SĐT di động, tuổi lao động $\ge 15$, lương tối thiểu vùng 5.310.000 đ; Live Search AJAX không dấu (`/NhanVien/TimKiemNhanh`) tự đồng bộ link tải XML/HTML/Excel; chặn xóa NV đã chấm công / BP còn nhân viên |
| **Ca làm & Phân ca tuần** | Biểu đồ 24 giờ tương tác (tách 2 đoạn cho ca qua đêm `22:00–06:00`); lịch tuần & phân hàng loạt kiểm tra 7 quy tắc; khóa đồng thời `SemaphoreSlim` + `SERIALIZABLE WITH (UPDLOCK, HOLDLOCK)` chống 2 quản lý phân vượt định biên |
| **Chấm công 3 tab** | **Theo ngày** (có nút bấm nhanh *Vào ngay* / *Ra ngay* hôm nay, tự tính đi muộn, về sớm, tăng ca làm tròn 0,5h); **Tổng hợp tháng** (`DongTongHopChamCong`); **Bảng công tháng** ký hiệu `X / M / S / MS / P / K`; khóa sửa khi Kế toán hoặc kỳ lương đã chốt |
| **Tiền lương & XSLT** | Vòng đời *Tạm tính → Đã chốt → Đã thanh toán*; chỉ Quản trị được mở khóa; khớp 100% kỳ chuẩn `10/2026` (**39 NV – 288.061.412 đ**); xuất Phiếu lương, Bảng lương (nhóm Muenchian), Excel SpreadsheetML bằng `XslCompiledTransform` |
| **XML & ADO.NET chuyên sâu** | - Sửa trực tiếp `CaLam.xml` (LINQ to XML + `CaLam.xsd`, tách biệt thao tác XML với SQL)<br>- **Trình xem 34 tệp** (`8 XML · 9 XSD · 8 DTD · 9 XSLT`) & sửa trực tiếp 8 tệp XML dữ liệu kiểm tra XSD kèm **Dòng/Cột** (giữ `.bak`, tự hoàn tác nếu lỗi khóa ngoại SQL)<br>- Nhập XML → SQL báo Thêm mới / Cập nhật / Bỏ qua-lỗi; Live Search xem trước XML trích từ SQL (`/Xml/LocSqlNhanh`)<br>- **20 câu mẫu XPath 1.0**, kiểm tra 8 XSD & 8 DTD, Whitelist chặn Path Traversal, tắt DTD chống XXE<br>- `FOR XML AUTO, ELEMENTS`, `DataSet.ReadXml`, **Đồng bộ 2 CSDL SQL (`BranchSync ↔ XML ↔ Primary`)** có hậu kiểm 3 nơi, phát hiện trùng lần 2 & giả lập mất kết nối SQL |
| **Bảo mật & Phân quyền** | Cookie Authentication độc lập từng phiên (`QLNV.SenVang.WebAuth`), băm mật khẩu `PBKDF2-SHA256` kèm muối 16 byte, bộ lọc `[YeuCauQuyen]` trả mã HTTP `403` phía máy chủ |

---

## Cấu trúc thư mục Solution

```text
QuanLyNhanVienNhaHang.sln
├── QuanLyNhanVienNhaHang/              # Bản WinForms (.NET Framework 4.8) nguyên vẹn
│   ├── DTO/ BUS/ DAL/ GUI/             # Tái sử dụng DTO, QuyTac, TepXml sang bản Web
│   ├── Data/                           # 8 tệp XML mẫu gốc
│   ├── Schemas/                        # KieuChung.xsd + 8 XSD + DTD/*.dtd
│   └── Reports/                        # Bộ *.xslt
├── QuanLyNhanVienNhaHang.Web/          # Bản Web ASP.NET Core MVC (.NET 10) hoàn thiện
│   ├── Controllers/ Services/ Models/  # Cookie Auth, ADO.NET SQL, LINQ to XML, XSLT, XPath
│   ├── Data/                           # SqlConnectionFactory, WebDatabaseInitializer, WebStoragePaths
│   ├── Views/ wwwroot/                 # Razor Responsive UI + Live Search AJAX (site.js)
│   ├── App_Data/                       # Bản sao cô lập XML/XSD/DTD/XSLT & 2 CSDL LocalDB tự khởi tạo
│   ├── tests/ChayKiemThuWeb.ps1        # Bộ kiểm thử tự động 43 kịch bản HTTP + LocalDB cô lập
│   └── docs/                           # Báo cáo chuẩn UTE (.docx), bảng phân công 50/50, 20 ảnh & video script
├── Database/                           # Script SQL & LocalDB mẫu WinForms
├── docs/ & tools/                      # Báo cáo & công cụ kiểm thử WinForms
└── README.md & .gitignore
```

---

## Cài đặt, Chạy chương trình (F5) & Kiểm thử

### 1. Chạy ứng dụng Web (Khuyến nghị)
1. Mở `QuanLyNhanVienNhaHang.sln` bằng **Visual Studio 2022/2026** (có sẵn **.NET 10 SDK** và **SQL Server Express LocalDB**).
2. Nhấp chuột phải vào **`QuanLyNhanVienNhaHang.Web`** → chọn **Set as Startup Project** → chọn hồ sơ **`http`**.
3. Nhấn **F5** để khởi chạy tại `http://localhost:5188`. Hệ thống tự động tạo `App_Data\`, gắn 2 CSDL LocalDB, mở rộng dữ liệu mẫu đến đúng ngày hiện tại mà giữ nguyên mốc `10/2026`.

| Tài khoản mẫu | Mật khẩu | Vai trò & Quyền hạn |
|---|---|---|
| `admin` | `admin123` | Quản trị viên — toàn quyền, mở khóa kỳ lương, quản lý tài khoản & sao lưu `.ZIP` |
| `quanly` | `quanly123` | Quản lý nhà hàng — nhân sự, bộ phận, ca làm, phân ca, chấm công, công cụ XML (chặn HTTP 403 Lương/Quản trị) |
| `ketoan` | `ketoan123` | Kế toán — tính/chốt/thanh toán bảng lương, thống kê, chỉ xem chấm công (chặn HTTP 403 khi ghi công/Nhân sự/XML) |

### 2. Chạy bộ kiểm thử tự động (43 / 43 kịch bản ĐẠT)
```powershell
powershell -ExecutionPolicy Bypass -File .\QuanLyNhanVienNhaHang.Web\tests\ChayKiemThuWeb.ps1
```
Kết quả mới nhất được xuất ra `QuanLyNhanVienNhaHang.Web/docs/kiem-thu-web.json` (**43 / 43 kịch bản ĐẠT** gồm `TC01..TC30` và `WEB01..WEB13`).

---

## Cấu trúc nhánh Git của kho lưu trữ

- **`main`**: Nhánh chính đã tích hợp đầy đủ bản nâng cấp **Web ASP.NET Core MVC + SQL Server ADO.NET + XML chuyên sâu** (giữ nguyên song song mã nguồn WinForms gốc không thay đổi), kèm bộ kiểm thử `43/43`, `20` ảnh thực tế, Báo cáo chuẩn UTE & Bảng phân công 3 thành viên chia đều.
- **`final-web-xml-hoan-thien`**: Nhánh phát triển hoàn thiện trước khi merge chính thức vào `main`.
