# QuanLyNhanVienNhaHang.Web — Ứng dụng Web ASP.NET Core MVC (SQL Server ADO.NET + XML)

Phiên bản Web (`QuanLyNhanVienNhaHang.Web`, `.NET 10`) chạy song song trong cùng solution `QuanLyNhanVienNhaHang.sln` với ứng dụng Windows Forms gốc (`.NET Framework 4.8`). Toàn bộ mã nguồn Web, cấu hình, CSDL SQL Server (`App_Data\Database\*.mdf`), dữ liệu XML (`App_Data\Xml\*.xml`), tài liệu và ảnh minh chứng được cô lập hoàn toàn bên trong thư mục `QuanLyNhanVienNhaHang.Web\`. **Mã nguồn WinForms, dữ liệu gốc (`Data\`, `Database\`, `Schemas\`, `Reports\`) và báo cáo gốc không bị chỉnh sửa.**

---

## 1. Bảng đối chiếu tái sử dụng WinForms ↔ ASP.NET Core MVC Web

| Chức năng nghiệp vụ | Thành phần WinForms tái sử dụng | Phần triển khai mới cho Web |
|---|---|---|
| **Hồ sơ nhân viên & Bộ phận** | `DTO\NhanVien.cs`, `DTO\BoPhan.cs`, `DTO\CacEnum.cs`, `DTO\HienThi.cs`, `BUS\QuyTac.cs` (chuẩn hóa, `BoDau`, SĐT/CCCD/Email, tuổi ≥ 15, lương vùng) | `NhanVienWebService`, `BoPhanWebService` (ADO.NET `dbo.NhanVien`, `dbo.BoPhan`), tìm kiếm tiếng Việt không dấu, xuất XML lọc bằng `LINQ to XML`, `NhanVienController`, `BoPhanController`, các View Razor |
| **Ca làm, Phân ca tuần & Hàng loạt** | `DTO\CaLam.cs`, `DTO\PhanCa.cs`, `BUS\QuyTac.cs` (`TrungGio`, `LayKhungCa`, ca qua đêm `GioKetThuc <= GioBatDau`) | `CaLamWebService`, `PhanCaWebService` (khóa `SemaphoreSlim` + giao dịch SQL `Serializable` `UPDLOCK, HOLDLOCK` + ràng buộc `UQ_WebPrimary_PhanCa_NV_Ca_Ngay` chống hai quản lý phân trùng hoặc vượt định biên), `PhanCaController` |
| **Chấm công ngày & Bảng công tháng** | `DTO\ChamCong.cs`, `BUS\QuyTac.TinhCong` (đi muộn, về sớm, ca qua đêm, OT làm tròn bậc `0,5h`, khóa tháng đã chốt lương) | `ChamCongWebService`, `ChamCongController`, giao diện chấm công ngày & ma trận ký hiệu tháng (`X/M/S/MS/P/K`) kèm banner khóa công |
| **Tính lương, Chốt/Mở khóa & Phiếu lương** | `DTO\BangLuong.cs`, `DTO\CauHinh.cs`, `BUS\QuyTac.HeSoTangCa`, `Reports\*.xslt`, `Reports\KieuChung.xslt` | `LuongWebService` (tính công thức đối chiếu `100%` bản gốc: `10/2026 = 39 NV, 288.061.412 đ`; vòng đời `Tạm tính → Đã chốt → Đã thanh toán`, xóa bảng tạm tính, chỉ `Quản trị` được mở khóa), `XsltReportWebService`, `LuongController` |
| **Thống kê tổng hợp** | `DTO\KetQuaThongKe.cs` | `ThongKeWebService` (SQL Server ADO.NET + xu hướng quỹ lương 6 tháng + xuất `ThongKe_*.xml` qua `LINQ to XML`), `ThongKeController` |
| **Kỹ thuật XML & Đồng bộ SQL Server** | `DAL\TepXml.cs`, `DAL\XmlExceptions.cs`, `DAL\XmlHelper.cs`, bộ `Schemas\*.xsd` (`KieuChung.xsd`), `Schemas\DTD\*.dtd`, `Reports\*.xslt` | `XmlMirrorService` (chống XXE, ghi nguyên tử `File.Replace`), `CongCuXmlWebService`: (1) CRUD trực tiếp `CaLam.xml` bằng `LINQ to XML` + chặn `CaLam.xsd`, (2) Nhập nhân viên XML vào SQL + Xuất lọc SQL ra XML, (3) 20 câu `XPath 1.0` & kiểm tra `XSD`/`DTD`, (4) `FOR XML AUTO, ELEMENTS` (`ExecuteXmlReader`), XML phân cấp, `DataSet.ReadXml`, (5) Đồng bộ 2 chiều 2 CSDL SQL Server (`Primary.mdf` ↔ `BranchSync.mdf`) qua XML trung gian có phát hiện trùng lần 2, hậu kiểm đích và báo trạng thái mất kết nối |
| **Xác thực, Phân quyền & Quản trị** | `DTO\TaiKhoan.cs` (PBKDF2-SHA256 kèm muối Base64) | ASP.NET Core Cookie Authentication độc lập cho từng phiên trình duyệt (`QLNV.SenVang.WebAuth`), `WebPermissionGuard`, bộ lọc `[YeuCauQuyen]` kiểm tra vai trò & trạng thái hoạt động ngay trong SQL Server và trả HTTP `403`, `QuanTriWebService` (cấu hình, ngày lễ, tài khoản, sao lưu/phục hồi `.zip`) |

> **Lưu ý tương thích .NET Framework 4.8 → .NET 10:** Project WinForms dùng `System.Windows.Forms` (`net48`) và trạng thái tĩnh toàn tiến trình (`PhienDangNhap`, `XmlDataContext.Current`) không phù hợp môi trường Web đa người dùng. Vì vậy `QuanLyNhanVienNhaHang.Web.csproj` liên kết đọc trực tiếp (`<Compile Include>`) các tệp C# thuần ở `DTO\`, `DAL\TepXml.cs`, `DAL\XmlExceptions.cs`, `DAL\XmlHelper.cs`, `BUS\QuyTac.cs` và sao chép 1 chiều tài nguyên gốc sang `App_Data\` để giữ nguyên quy tắc nghiệp vụ mà không sửa bản WinForms.

---

## 2. Hướng dẫn khởi chạy nhanh (F5 trên Visual Studio)

### Yêu cầu môi trường
- **SDK:** `.NET 10 SDK` (`Microsoft.AspNetCore.App 10.x`).
- **SQL Server:** SQL Server Express LocalDB (`(localdb)\MSSQLLocalDB`, cài sẵn cùng Visual Studio 2022/2026) hoặc SQL Server Express / Standard bất kỳ.
- **Visual Studio:** Visual Studio hỗ trợ `.NET 10` (mở tệp `QuanLyNhanVienNhaHang.sln`).

### Chạy từ Visual Studio bằng phím F5
1. Mở solution `QuanLyNhanVienNhaHang.sln` tại thư mục gốc.
2. Trong cửa sổ **Solution Explorer**, nhấp chuột phải vào project **`QuanLyNhanVienNhaHang.Web`** → chọn **Set as Startup Project**.
3. Nhấn **F5** (hoặc chọn profile `http` trên thanh toolbar — mặc định mở `http://localhost:5188` theo `Properties\launchSettings.json`).

### Hoặc chạy từ dòng lệnh (.NET CLI)
```powershell
dotnet run --project QuanLyNhanVienNhaHang.Web\QuanLyNhanVienNhaHang.Web.csproj --launch-profile http
```
Trình duyệt truy cập tại: **`http://localhost:5188`**

---

## 3. Cấu hình SQL Server & Dữ liệu Demo cô lập

Cấu hình nằm trong [`appsettings.json`](appsettings.json):

```json
"WebStorage": {
  "AppDataFolderName": "App_Data",
  "SeedSourceRelativePath": "..\\QuanLyNhanVienNhaHang",
  "SqlServerInstances": [
    "(localdb)\\MSSQLLocalDB",
    "(localdb)\\ProjectModels",
    "localhost\\SQLEXPRESS",
    ".\\SQLEXPRESS"
  ],
  "PrimaryConnectionString": "",
  "BranchConnectionString": ""
}
```

- Khi khởi động lần đầu (nếu `App_Data\Xml` hoặc `App_Data\Database` chưa tồn tại), `WebDatabaseInitializer` tự động:
  1. Sao chép bộ mẫu `Data\*.xml`, `Schemas\*.xsd`, `Schemas\DTD\*.dtd`, `Reports\*.xslt` vào `QuanLyNhanVienNhaHang.Web\App_Data\`.
  2. Tự động tạo và gắn 2 CSDL SQL Server riêng cho Web tại `App_Data\Database\`:
     - **CSDL Chính:** `QLNV_SenVang_Web_Primary.mdf` (`40` nhân viên `NV001..NV040`, `8` bộ phận, `4` ca làm, `4.060+` dòng phân ca, `3.656+` dòng chấm công, bảng lương `08/2026`, `09/2026`, `10/2026`).
     - **CSDL Chi nhánh:** `QLNV_SenVang_Web_BranchSync.mdf` (`6` nhân viên chi nhánh `NV201..NV206` dùng cho kịch bản đồng bộ 2 CSDL SQL qua XML trung gian).
- Nếu máy chạy sử dụng SQL Server độc lập thay vì LocalDB, điền trực tiếp chuỗi kết nối vào `PrimaryConnectionString` và `BranchConnectionString` trong `appsettings.json` (nhớ giữ `Encrypt=False;TrustServerCertificate=True` nếu SQL Server chưa cấu hình SSL).
- Để đưa toàn bộ dữ liệu demo Web về trạng thái ban đầu bất kỳ lúc nào: đăng nhập quyền `admin` → vào **Quản trị → Sao lưu ZIP & Dữ liệu demo → Khôi phục dữ liệu demo**.

---

## 4. Tài khoản đăng nhập & Phân quyền phía máy chủ

| Tài khoản | Mật khẩu | Vai trò | Phạm vi quyền được phép (kiểm tra trên Server) |
|---|---|---|---|
| `admin` | `admin123` | **Quản trị** | Toàn quyền mọi phân hệ; **duy nhất** được mở khóa bảng lương `Đã chốt` và truy cập **Quản trị** |
| `quanly` | `quanly123` | **Quản lý** | Nhân viên, Bộ phận, Ca làm, Phân ca, Chấm công, Thống kê (bị chặn HTTP `403` với Bảng lương, Công cụ XML và Quản trị) |
| `ketoan` | `ketoan123` | **Kế toán** | Tổng quan, **Chỉ xem Chấm công** (HTTP `403` khi thêm/sửa/xóa chấm công), thao tác Bảng lương (trừ Mở khóa kỳ lương — HTTP `403`), Thống kê (HTTP `403` với Nhân viên, Bộ phận, Ca làm, XML, Quản trị) |

---

## 5. Kiểm thử & Tài liệu minh chứng

Chạy lại bộ kiểm thử vận hành thực tế gồm **43 kịch bản** (`TC01..TC30` đối chiếu WinForms + `WEB01..WEB13` kiểm thử E2E/đồng thời/XML/Đồng bộ 2 CSDL trên môi trường cô lập `%TEMP%`):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File QuanLyNhanVienNhaHang.Web\tests\ChayKiemThuWeb.ps1
```

- Kết quả kiểm thử JSON: [`docs\kiem-thu-web.json`](docs/kiem-thu-web.json)
- Báo cáo minh chứng Word (kèm ảnh chụp màn hình thật Laptop & Mobile): [`docs\MinhChung_QuanLyNhanVienNhaHang_Web.docx`](docs/MinhChung_QuanLyNhanVienNhaHang_Web.docx)
- Báo cáo cuối kỳ chuẩn UTE & Phân công 3 thành viên chia đều: [`docs\BaoCao_NopCuoiKy_UTE_Chuan.docx`](docs/BaoCao_NopCuoiKy_UTE_Chuan.docx), [`docs\PhanCongNhiemVu_UTE_3ThanhVien.docx`](docs/PhanCongNhiemVu_UTE_3ThanhVien.docx)
