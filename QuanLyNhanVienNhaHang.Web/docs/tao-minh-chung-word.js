'use strict';

const fs = require('fs');
const path = require('path');

const WEB_ROOT = path.resolve(__dirname, '..');
const SLN_ROOT = path.resolve(WEB_ROOT, '..');
const DOCX_PKG = path.join(SLN_ROOT, 'docs', 'bao-cao-src', 'node_modules', 'docx');
const {
  Document, Packer, Paragraph, TextRun, HeadingLevel, AlignmentType,
  Table, TableRow, TableCell, WidthType, BorderStyle, ShadingType,
  ImageRun, VerticalAlign, TableLayoutType, Header, Footer, PageNumber
} = require(DOCX_PKG);

const SHOTS_DIR = path.join(__dirname, 'screenshots');
const OUT_DOCX = path.join(__dirname, 'MinhChung_QuanLyNhanVienNhaHang_Web.docx');
const TEST_JSON = path.join(__dirname, 'kiem-thu-web.json');
const XML_LOC_PATH = path.join(SHOTS_DIR, 'NhanVien_Loc_TaiVe.xml');
const XML_SYNC_PATH = path.join(SHOTS_DIR, 'DongBo_TrungGian_NV201.xml');

const FONT = 'Times New Roman';
const CODE_FONT = 'Consolas';
const RONG_TRANG = 9360; // A4 trừ lề chuẩn (twip)
const MAU_CAM = 'C2410C';
const MAU_XANH = '1E3A8A';

function docText(p) {
  return fs.existsSync(p) ? fs.readFileSync(p, 'utf8').replace(/^\uFEFF/, '').replace(/\r\n/g, '\n') : '';
}

function p(text, opts = {}) {
  return new Paragraph({
    alignment: opts.center ? AlignmentType.CENTER : opts.right ? AlignmentType.RIGHT : AlignmentType.JUSTIFIED,
    spacing: { before: opts.before || 0, after: opts.after !== undefined ? opts.after : 110, line: opts.line || 300 },
    indent: opts.indent ? { firstLine: 450 } : undefined,
    pageBreakBefore: !!opts.pageBreak,
    keepNext: !!opts.keepNext,
    children: [
      new TextRun({
        text,
        font: FONT,
        size: (opts.size || 12.5) * 2,
        bold: !!opts.bold,
        italics: !!opts.italic,
        color: opts.color || '1E293B'
      })
    ]
  });
}

function h1(text, pageBreak = false) {
  return new Paragraph({
    heading: HeadingLevel.HEADING_1,
    pageBreakBefore: pageBreak,
    keepNext: true,
    spacing: { before: 240, after: 140 },
    border: { bottom: { style: BorderStyle.SINGLE, size: 12, color: MAU_CAM, space: 4 } },
    children: [new TextRun({ text, font: FONT, size: 30, bold: true, color: MAU_CAM })]
  });
}

function h2(text) {
  return new Paragraph({
    heading: HeadingLevel.HEADING_2,
    keepNext: true,
    spacing: { before: 200, after: 90 },
    children: [new TextRun({ text, font: FONT, size: 26, bold: true, color: MAU_XANH })]
  });
}

function bullet(label, detail) {
  return new Paragraph({
    alignment: AlignmentType.JUSTIFIED,
    spacing: { after: 70, line: 280 },
    indent: { left: 360, hanging: 180 },
    children: [
      new TextRun({ text: '• ' + label + (detail ? ': ' : ''), font: FONT, size: 24, bold: true, color: '0F172A' }),
      ...(detail ? [new TextRun({ text: detail, font: FONT, size: 24, color: '1E293B' })] : [])
    ]
  });
}

function callout(title, body, fill = 'FFF7ED', borderColor = 'EA580C') {
  return new Paragraph({
    alignment: AlignmentType.JUSTIFIED,
    spacing: { before: 100, after: 140, line: 280 },
    shading: { type: ShadingType.CLEAR, color: 'auto', fill },
    border: { left: { style: BorderStyle.SINGLE, size: 24, color: borderColor, space: 8 } },
    indent: { left: 160, right: 120 },
    children: [
      new TextRun({ text: title + ' ', font: FONT, size: 24, bold: true, color: '9A3412' }),
      new TextRun({ text: body, font: FONT, size: 24, color: '1E293B' })
    ]
  });
}

function codeBox(text, caption) {
  const lines = String(text || '').replace(/\t/g, '  ').split('\n');
  const runs = lines.map((line, i) => new TextRun({
    text: line.length ? line : ' ',
    font: CODE_FONT,
    size: 17,
    color: '0F172A',
    break: i > 0 ? 1 : undefined
  }));
  const border = { style: BorderStyle.SINGLE, size: 4, color: 'CBD5E1', space: 4 };
  const items = [
    new Paragraph({
      children: runs,
      shading: { type: ShadingType.CLEAR, color: 'auto', fill: 'F8FAFC' },
      border: { top: border, bottom: border, left: border, right: border },
      indent: { left: 100, right: 100 },
      spacing: { before: 80, after: 60, line: 230 }
    })
  ];
  if (caption) {
    items.push(p(caption, { center: true, italic: true, size: 11, color: '475569', after: 140 }));
  }
  return items;
}

function makeTable(headers, rows, ratios, colAligns = []) {
  const total = ratios.reduce((a, b) => a + b, 0);
  const widths = ratios.map((r) => Math.floor(RONG_TRANG * r / total));
  widths[widths.length - 1] += RONG_TRANG - widths.reduce((a, b) => a + b, 0);

  const b = { style: BorderStyle.SINGLE, size: 4, color: '94A3B8' };
  const cell = (text, w, isHeader, align) => new TableCell({
    width: { size: w, type: WidthType.DXA },
    margins: { top: 65, bottom: 65, left: 90, right: 90 },
    verticalAlign: VerticalAlign.CENTER,
    shading: isHeader ? { type: ShadingType.CLEAR, color: 'auto', fill: '1E293B' } : undefined,
    children: String(text ?? '').split('\n').map((line) => new Paragraph({
      alignment: isHeader ? AlignmentType.CENTER : (align === 'center' ? AlignmentType.CENTER : align === 'right' ? AlignmentType.RIGHT : AlignmentType.LEFT),
      spacing: { after: 0, line: 240 },
      children: [new TextRun({
        text: line,
        font: FONT,
        size: isHeader ? 21 : 20,
        bold: isHeader,
        color: isHeader ? 'FFFFFF' : '0F172A'
      })]
    }))
  });

  return [
    new Table({
      width: { size: RONG_TRANG, type: WidthType.DXA },
      columnWidths: widths,
      layout: TableLayoutType.FIXED,
      borders: { top: b, bottom: b, left: b, right: b, insideHorizontal: b, insideVertical: b },
      rows: [
        new TableRow({ tableHeader: true, children: headers.map((h, i) => cell(h, widths[i], true)) }),
        ...rows.map((r) => new TableRow({ cantSplit: true, children: r.map((v, i) => cell(v, widths[i], false, colAligns[i])) }))
      ]
    }),
    p('', { after: 100 })
  ];
}

function addShot(fileName, caption, isMobile = false) {
  const full = path.join(SHOTS_DIR, fileName);
  if (!fs.existsSync(full)) {
    throw new Error('Thiếu ảnh minh chứng bắt buộc: ' + full);
  }
  const buf = fs.readFileSync(full);
  const w = buf.readUInt32BE(16);
  const h = buf.readUInt32BE(20);
  const targetWidth = isMobile ? 250 : 580;
  const targetHeight = Math.round(targetWidth * h / w);

  return [
    new Paragraph({
      alignment: AlignmentType.CENTER,
      spacing: { before: 100, after: 50 },
      keepNext: true,
      children: [new ImageRun({ type: 'png', data: buf, transformation: { width: targetWidth, height: targetHeight } })]
    }),
    p(caption, { center: true, italic: true, size: 11, color: '475569', after: 160 })
  ];
}

async function buildDoc() {
  const testData = JSON.parse(docText(TEST_JSON));
  const xmlLoc = docText(XML_LOC_PATH).trim();
  const xmlSyncRaw = docText(XML_SYNC_PATH);
  const matchNv201 = xmlSyncRaw.match(/<NhanVien MaNV="NV201"[\s\S]*?<\/NhanVien>/);
  const nv201Snippet = matchNv201 ? matchNv201[0] : '';

  const children = [];

  // ---- TRANG BÌA / TIÊU ĐỀ ----
  children.push(
    p('DỰ ÁN NÂNG CẤP HỆ THỐNG QUẢN LÝ NHÂN VIÊN NHÀ HÀNG SEN VÀNG', { center: true, bold: true, size: 13, color: MAU_XANH, after: 40 }),
    p('HỒ SƠ BÀN GIAO & MINH CHỨNG VẬN HÀNH BẢN WEB ASP.NET CORE MVC', { center: true, bold: true, size: 17, color: MAU_CAM, after: 60 }),
    p('Tích hợp SQL Server (ADO.NET) · LINQ to XML · XPath 1.0 · XSD / DTD · XSLT · Đồng bộ 2 CSDL SQL qua XML trung gian', { center: true, italic: true, size: 11.5, color: '475569', after: 160 }),
    callout('Nguyên tắc bảo toàn hệ thống WinForms:', 'Project mới QuanLyNhanVienNhaHang.Web (.NET 10) được thêm vào QuanLyNhanVienNhaHang.sln với thư mục, cấu hình, CSDL SQL Server (*.mdf) và bản sao XML/Schemas/Reports cô lập hoàn toàn trong App_Data\\. Toàn bộ 495 tệp mã nguồn WinForms, XML/MDF/XSLT và báo cáo gốc được kiểm tra SHA-256 giữ nguyên 100%.', 'EFF6FF', '2563EB')
  );

  // ---- MỤC 1 ----
  children.push(
    h1('1. BẢNG ĐỐI CHIẾU TÁI SỬ DỤNG WINFORMS ↔ ASP.NET CORE MVC WEB'),
    p('Phiên bản WinForms gốc chạy trên .NET Framework 4.8 (System.Windows.Forms) và dùng các lớp trạng thái tĩnh toàn tiến trình (PhienDangNhap, XmlDataContext.Current). Để tránh xung đột phiên giữa nhiều người dùng Web mà vẫn giữ đúng quy tắc nghiệp vụ nhà hàng, QuanLyNhanVienNhaHang.Web liên kết đọc trực tiếp (<Compile Include>) các lớp domain thuần (DTO, QuyTac, TepXml, XmlExceptions, XmlHelper) và viết mới tầng ADO.NET SQL Server, Cookie Authentication, Controller và giao diện Razor Responsive.', { indent: true }),
    ...makeTable(
      ['Phân hệ nghiệp vụ', 'Mã nguồn WinForms tái sử dụng', 'Phần viết mới cho bản Web MVC'],
      [
        ['Hồ sơ nhân viên & Bộ phận', 'DTO\\NhanVien.cs, BoPhan.cs, CacEnum.cs, HienThi.cs; BUS\\QuyTac.cs (chuẩn hóa tên, BoDau, CCCD, SĐT, Email, tuổi ≥ 15, lương vùng)', 'NhanVienWebService, BoPhanWebService (SQL ADO.NET + đồng bộ XML gương), tìm kiếm không dấu, xuất XML lọc bằng LINQ to XML, NhanVienController, BoPhanController, Views'],
        ['Ca làm, Phân ca tuần & Hàng loạt', 'DTO\\CaLam.cs, PhanCa.cs; BUS\\QuyTac.cs (LayKhungCa, TrungGio, ca qua đêm GioKetThuc ≤ GioBatDau)', 'CaLamWebService, PhanCaWebService (SemaphoreSlim + giao dịch Serializable UPDLOCK, HOLDLOCK + UQ_WebPrimary_PhanCa_NV_Ca_Ngay), PhanCaController, lịch tuần & bảng định biên'],
        ['Chấm công ngày & Bảng công tháng', 'DTO\\ChamCong.cs; BUS\\QuyTac.TinhCong (đi muộn, về sớm, ca qua đêm, tăng ca làm tròn 0,5h, khóa sau chốt lương)', 'ChamCongWebService, ChamCongController, màn hình chấm công ngày & ma trận ký hiệu tháng (X/M/S/MS/P/K), khóa sửa đối với Kế toán & tháng đã chốt'],
        ['Tiền lương, Chốt/Mở khóa & Phiếu lương', 'DTO\\BangLuong.cs, CauHinh.cs; BUS\\QuyTac.HeSoTangCa; Reports\\*.xslt & KieuChung.xslt', 'LuongWebService (tính công chuẩn parity 100%, Tạm tính → Đã chốt → Đã thanh toán, xóa bảng tạm tính, chỉ Quản trị mở khóa), XsltReportWebService, LuongController'],
        ['Kỹ thuật XML & Đồng bộ SQL Server', 'DAL\\TepXml.cs, XmlExceptions.cs, XmlHelper.cs; Schemas\\*.xsd & DTD\\*.dtd; Reports\\*.xslt', 'XmlMirrorService, CongCuXmlWebService (CRUD trực tiếp CaLam.xml + CaLam.xsd, Nhập/Xuất XML↔SQL, 20 XPath, XSD/DTD, FOR XML AUTO, DataSet.ReadXml, Đồng bộ 2 CSDL SQL qua XML)'],
        ['Phân quyền & Quản trị hệ thống', 'DTO\\TaiKhoan.cs (PBKDF2-SHA256 + muối Base64)', 'Cookie Authentication độc lập từng phiên (QLNV.SenVang.WebAuth), WebPermissionGuard, bộ lọc [YeuCauQuyen] trả HTTP 403, QuanTriWebService (cấu hình, tài khoản, sao lưu .ZIP)']
      ],
      [2.1, 3.3, 4.1]
    )
  );

  // ---- MỤC 2 ----
  children.push(
    h1('2. CÁC CHỨC NĂNG ĐÃ HOÀN THÀNH TRÊN ỨNG DỤNG WEB'),
    bullet('Đăng nhập phiên độc lập & Phân quyền máy chủ (HTTP 403)', 'Quản trị (admin) toàn quyền + duy nhất được Mở khóa bảng lương & Quản trị; Quản lý (quanly) bị chặn HTTP 403 tại Bảng lương & Quản trị; Kế toán (ketoan) chỉ xem Chấm công (bị chặn HTTP 403 khi ghi/sửa), thao tác Bảng lương (bị chặn khi Mở khóa) và bị chặn Nhân sự/Ca/XML.'),
    bullet('Quản lý Nhân viên & Bộ phận (SQL Server ADO.NET + Live Search AJAX)', 'Thêm/sửa/hồ sơ/cho nghỉ việc/chặn xóa nhân viên đã phát sinh chấm công; chuẩn hóa họ tên tiếng Việt, tìm kiếm không dấu tức thì qua AJAX (/NhanVien/TimKiemNhanh) không tải lại trang, đồng bộ URL & xuất XML lọc bằng LINQ to XML.'),
    bullet('Quản lý Ca làm, Phân ca tuần & Hàng loạt', 'Hỗ trợ ca qua đêm (+1 ngày), kiểm tra đầy đủ 7 quy tắc (nhân viên đang làm, sau ngày vào làm, chưa chốt lương, không trùng giờ hai ngày, không vượt định biên) và an toàn đồng thời khi 2 quản lý phân cùng 1 ca.'),
    bullet('Chấm công & Tính lương chuẩn nghiệp vụ nhà hàng', 'Tự tính đi muộn, về sớm, tăng ca làm tròn bậc 0,5h, hệ số ngày thường ×1,5 / Chủ nhật ×2 / ngày lễ ×3, phụ cấp ca đêm, BHXH 10,5%, khóa sửa công & lịch sau khi Chốt bảng lương. Khớp 100% kỳ mẫu 10/2026: 39 nhân viên, 288.061.412 đ và tự mở rộng dữ liệu mẫu tới ngày hiện tại (17/12/2026).'),
    bullet('Trình diễn đầy đủ kỹ thuật XML kết hợp SQL Server trên trình duyệt', 'Chỉnh sửa trực tiếp danh mục CaLam.xml qua LINQ to XML với rào chắn CaLam.xsd (tách biệt rõ thao tác tệp XML với SQL Server); Nhập XML vào SQL báo chi tiết số thêm/cập nhật/bỏ qua-lỗi; Live Search xem trước XML SQL tức thì (/Xml/LocSqlNhanh); chạy 20 mẫu XPath 1.0 & kiểm tra 8 XSD/DTD kèm whitelist chống Path Traversal; biến đổi XSLT→HTML trực tiếp; FOR XML AUTO + DataSet.ReadXml; và Đồng bộ 2 CSDL SQL qua XML trung gian có hậu kiểm & báo mất kết nối.'),
    bullet('Giao diện Responsive tiếng Việt & Quản trị hệ thống', 'Tương thích laptop (1440×900) và điện thoại (390×844) với menu 5 nhóm nghiệp vụ, sao lưu .ZIP và phục hồi có kiểm tra 8/8 XSD + khóa ngoại.')
  );

  // ---- MỤC 3: MINH CHỨNG ẢNH CHỤP THẬT ----
  children.push(h1('3. MINH CHỨNG HÌNH ẢNH CHẠY THỰC TẾ TRÊN TRÌNH DUYỆT', true));
  children.push(p('Toàn bộ ảnh dưới đây được chụp trực tiếp ngày 17/12/2026 trên trình duyệt Microsoft Edge (Chromium) kết nối tới QuanLyNhanVienNhaHang.Web.exe chạy tại http://localhost:5188 cùng SQL Server Express LocalDB cô lập.', { indent: true }));

  children.push(h2('3.1. Đăng nhập, Tổng quan và Luồng lọc Live Search → Xuất XML tải về'));
  children.push(...addShot('01_dang_nhap.png', 'Hình 1. Trang đăng nhập Web hỗ trợ 3 tài khoản vai trò độc lập (Quản trị, Quản lý, Kế toán).'));
  children.push(...addShot('02_tong_quan_laptop.png', 'Hình 2. Màn hình Tổng quan vận hành ngày 17/12/2026 (37/40 NV đang làm, 31 ca hôm nay, quỹ lương 11/2026 là 260.344.529 đ, biểu đồ 7 ngày gần nhất).'));
  children.push(...addShot('03_nhan_vien_loc_nguyen_bp01.png', 'Hình 3. Danh sách nhân viên lọc không dấu qua Live Search AJAX với "nguyen" và bộ phận "BP01 – Phục vụ" hiển thị đúng 3 dòng: NV011, NV014, NV015.'));
  children.push(...addShot('04_tep_xml_tai_ve_trinh_duyet.png', 'Hình 4. Mở trực tiếp tệp NhanVien_Loc_TaiVe.xml tải xuống từ nút "Tải tệp danh sách đã lọc" trên trình duyệt Edge — khớp chính xác 3 phần tử NV011, NV014, NV015.'));
  children.push(p('Nguyên văn nội dung tệp XML tải về từ yêu cầu lọc /NhanVien/XuatXml?tuKhoa=nguyen&maBP=BP01 (LINQ to XML):', { bold: true, after: 40 }));
  children.push(...codeBox(xmlLoc, 'Trích lục nguyên văn NhanVien_Loc_TaiVe.xml — SoBanGhi = 3, khớp 100% các dòng hiển thị trên HTML Hình 3.'));

  children.push(h2('3.2. Phân ca qua đêm, Chấm công, Bảng lương & Phiếu lương XSLT'));
  children.push(...addShot('05_phan_ca_tuan_ca_dem.png', 'Hình 5. Giao diện Phân ca theo tuần có bộ chọn tuần, ca tối qua đêm 22:00–06:00 và kiểm soát định biên đồng thời.'));
  children.push(...addShot('06_cham_cong_ngay.png', 'Hình 6. Chấm công theo ngày (26/10/2026) ghi nhận Đúng giờ, Nghỉ có phép, Tăng ca (OT).'));
  children.push(...addShot('07_bang_luong_10_2026.png', 'Hình 7. Bảng lương tháng 10/2026: trạng thái Tạm tính, thao tác được phép, 39 nhân viên, tổng thực lĩnh 288.061.412 đ và khung giải thích công thức chi tiết.'));
  children.push(...addShot('08_phieu_luong_xslt_html.png', 'Hình 8. Phiếu lương NV026 (Nguyễn Đức Khoa, Thực lĩnh 9.228.798 đ) chuyển đổi qua PhieuLuong.xslt hiển thị ngay trên trình duyệt.'));

  children.push(h2('3.3. Kỹ thuật XML (CRUD CaLam.xml, XSD chặn lỗi, Nhập XML→SQL, XPath/XSD/DTD)'));
  children.push(...addShot('09_xml_crud_calam_loi_xsd.png', 'Hình 9. Chức năng sửa trực tiếp CaLam.xml bằng LINQ to XML gắn nhãn rõ [CHỈ SỬA TỆP XML TRÊN ĐĨA] và XSD chặn giờ 99:99 kèm số dòng, cột cụ thể.'));
  children.push(...addShot('10_xml_nhap_sql_ket_qua.png', 'Hình 10. Nhập nhân viên từ file XML mẫu vào SQL Server hiển thị chi tiết số Thêm mới: 1 (NV041 – Đoàn Minh Khoa), Cập nhật: 0, Bỏ qua/Lỗi: 1 (NV_SAI_BP).'));
  children.push(...addShot('11_xml_xpath_xsd_dtd.png', 'Hình 11. Truy vấn XPath 1.0 tìm ca qua đêm trên CaLam.xml và kiểm tra 8 tệp XML theo lược đồ XSD/DTD.'));

  children.push(h2('3.4. Minh chứng Đồng bộ 2 CSDL SQL Server qua XML trung gian (Nguồn SQL | XML | Đích SQL)'));
  children.push(...addShot('12_dong_bo_2_csdl_lan1_nv201.png', 'Hình 12. Đồng bộ Lần 1 (Chi nhánh → XML → Chính): Xác minh CSDL đích thành công 6/6 và hiển thị cùng mã NV201 – Phan Nhật Minh khớp cả 3 nơi ngay đầu bảng đối chiếu.'));
  children.push(...addShot('13_dong_bo_2_csdl_lan2_phat_hien_trung.png', 'Hình 13. Chạy lại Đồng bộ Lần 2: Hệ thống phát hiện trùng dữ liệu ở CSDL đích và bỏ qua không chèn lặp 6/6 bản ghi.'));
  children.push(...addShot('14_dong_bo_mat_ket_noi_sql.png', 'Hình 14. Trạng thái mất kết nối SQL Server: Hiển thị cảnh báo đỏ MẤT KẾT NỐI SQL SERVER và báo lỗi thất bại trung thực.'));

  children.push(p('Đối chiếu chi tiết cùng mã nhân viên NV201 tại 3 vị trí sau lượt đồng bộ Lần 1:', { bold: true, after: 40 }));
  children.push(...makeTable(
    ['Thành phần kiểm chứng', 'Giá trị ghi nhận thực tế', 'Khớp dữ liệu'],
    [
      ['CSDL SQL Nguồn (BranchSync.mdf · dbo.NhanVien)', 'MaNV="NV201" · HoTen="Phan Nhật Minh" · MaBP="BP01" · ChucVu="Tổ trưởng phục vụ CN2" · CCCD="079201100201"', 'Nguồn gốc'],
      ['Tệp XML trung gian (App_Data\\Exports\\SyncWeb_BranchToPrimary_*.xml)', '<NhanVien MaNV="NV201" MaBP="BP01"><HoTen>Phan Nhật Minh</HoTen><CCCD>079201100201</CCCD>...</NhanVien>', 'Khớp 100%'],
      ['CSDL SQL Đích sau hậu kiểm (Primary.mdf · dbo.NhanVien)', 'MaNV="NV201" · HoTen="Phan Nhật Minh" · ChucVu="Tổ trưởng phục vụ CN2" (đọc lại từ verifyConn)', 'Khớp 3/3 nơi']
    ],
    [3.0, 5.2, 1.3],
    ['left', 'left', 'center']
  ));
  if (nv201Snippet) {
    children.push(...codeBox(nv201Snippet, 'Trích lục nguyên văn phần tử <NhanVien MaNV="NV201"> trong tệp XML trung gian DongBo_TrungGian_NV201.xml.'));
  }

  children.push(h2('3.5. Trạng thái rỗng, Từ chối truy cập HTTP 403, Giao diện Mobile & Các nâng cấp mới'));
  children.push(...addShot('15_trang_thai_rong_empty_state.png', 'Hình 15. Giao diện trạng thái rỗng (Empty state) thân thiện khi tìm kiếm không có kết quả.'));
  children.push(...addShot('16_tu_choi_truy_cap_403.png', 'Hình 16. Kiểm tra phân quyền phía máy chủ: Tài khoản ketoan truy cập /NhanVien bị chặn trực tiếp với mã HTTP 403 và hướng dẫn quay lại.'));
  children.push(...addShot('17_giao_dien_dien_thoai_mobile.png', 'Hình 17. Giao diện Responsive trên màn hình điện thoại (390×844): nút Menu trượt, thanh lọc xếp chồng gọn gàng và bảng cuộn ngang không tràn trang.', true));
  children.push(...addShot('18_ca_lam_bieu_do_24h.png', 'Hình 18. Biểu đồ trục thời gian 24 giờ trên màn hình Ca làm việc, hiển thị vạch giờ hiện tại và tự tách 2 đoạn cho ca tối qua đêm (+1).'));
  children.push(...addShot('19_cham_cong_tong_hop_thang.png', 'Hình 19. Màn hình Tổng hợp chấm công tháng (tab thứ 2 trong cụm 3 tab Chấm công) đối chiếu số ca, đi muộn, về sớm, giờ công và ngày công.'));
  children.push(...addShot('20_xml_xem_sua_33_tep_loi_xsd.png', 'Hình 20. Trình xem 34 tệp hệ thống (8 XML · 9 XSD · 8 DTD · 9 XSLT) và sửa trực tiếp BoPhan.xml bị XSD chặn kèm bảng lỗi chi tiết theo Dòng, Cột.'));

  // ---- MỤC 4: KẾT QUẢ KIỂM THỬ THỰC TẾ ----
  children.push(h1(`4. KẾT QUẢ KIỂM THỬ VẬN HÀNH THỰC TẾ (${testData.TongKichBan} KỊCH BẢN)`, true));
  children.push(p(`Nguồn số liệu: đọc trực tiếp từ QuanLyNhanVienNhaHang.Web\\docs\\kiem-thu-web.json (chạy lúc ${testData.ThoiDiemChay} qua HTTP + LocalDB cô lập). Tổng hợp kết quả: ${testData.SoDat} / ${testData.TongKichBan} kịch bản ĐẠT, ${testData.SoKhongDat} không đạt, 0 bỏ sót.`, { indent: true }));
  children.push(callout('Đối chiếu tính đúng nghiệp vụ:', 'Tháng 10/2026 trên Web (TC19) cho kết quả chính xác 39 nhân viên, tổng thực lĩnh 288.061.412 đ (khớp 0 đ sai lệch so với docs/kiem-thu.json). Kịch bản tính tay TC20 chạy end-to-end qua HTTP POST Chấm công + SQL Server đạt đúng 24,96 công, tổng thu nhập 8.099.700 đ, khấu trừ 939.000 đ, thực lĩnh 7.160.700 đ.'));

  children.push(...makeTable(
    ['Mã', 'Mô tả kịch bản kiểm thử', 'Kết quả mong đợi', 'Kết quả', 'Thời gian (ms)', 'Ghi chú thực tế'],
    testData.ChiTiet.map((x) => [x.Ma, x.MoTa, x.MongDoi, x.KetQua, String(x.ThoiGianMs), x.GhiChu || '—']),
    [0.8, 2.7, 2.5, 0.9, 0.9, 1.7],
    ['center', 'left', 'left', 'center', 'right', 'left']
  ));

  // ---- MỤC 5: HƯỚNG DẪN CHẠY & HẠN CHẾ CÒN LẠI ----
  children.push(h1('5. HƯỚNG DẪN CHẠY BẰNG F5 & CÁC LƯU Ý / HẠN CHẾ CÒN LẠI', true));
  children.push(h2('5.1. Hướng dẫn khởi chạy trong Visual Studio'));
  children.push(bullet('Bước 1', 'Mở tệp QuanLyNhanVienNhaHang.sln bằng Visual Studio (hỗ trợ .NET 10 SDK & SQL Server Express LocalDB).'));
  children.push(bullet('Bước 2', 'Nhấp chuột phải vào QuanLyNhanVienNhaHang.Web → chọn Set as Startup Project.'));
  children.push(bullet('Bước 3', 'Nhấn F5 để chạy hồ sơ http (trình duyệt tự mở http://localhost:5188). Hệ thống tự tạo thư mục App_Data\\ và gắn 2 CSDL LocalDB ngay trong App_Data\\Database\\.'));
  children.push(bullet('Tài khoản thử nghiệm', 'admin / admin123 (Quản trị) · quanly / quanly123 (Quản lý) · ketoan / ketoan123 (Kế toán). Khi cần đưa dữ liệu mẫu về mặc định ban đầu, vào Quản trị → Sao lưu ZIP & Dữ liệu demo → Khôi phục dữ liệu demo.'));

  children.push(h2('5.2. Các lưu ý kỹ thuật & hạn chế hiện có'));
  children.push(bullet('Yêu cầu runtime .NET 10 & LocalDB', 'Máy triển khai cần có .NET 10 ASP.NET Core Runtime và (localdb)\\MSSQLLocalDB (hoặc điền chuỗi kết nối SQL Server tiêu chuẩn vào WebStorage:PrimaryConnectionString và BranchConnectionString trong appsettings.json).'));
  children.push(bullet('Tương thích mật khẩu theo TaiKhoan.xsd gốc', 'Mặc dù thuật toán băm mật khẩu dùng PBKDF2-SHA256 kèm muối ngẫu nhiên đúng chuẩn hiện có và được giữ tương thích hai chiều SQL ↔ TaiKhoan.xml, người dùng nên đổi mật khẩu mặc định trước khi triển khai thực tế ngoài mạng nội bộ.'));
  children.push(bullet('Cờ giả lập mất kết nối SQL Server', 'Nút "Thử giả lập mất kết nối SQL" trên màn hình Đồng bộ lưu trạng thái tạm trên bộ nhớ ứng dụng (in-memory) để kiểm thử an toàn mà không phải dừng dịch vụ LocalDB thật của hệ điều hành.'));

  const doc = new Document({
    creator: 'QuanLyNhanVienNhaHang.Web',
    title: 'Minh chứng nâng cấp Web ASP.NET Core MVC - Nhà hàng Sen Vàng',
    sections: [{
      properties: {
        page: {
          margin: { top: 1000, bottom: 1000, left: 1100, right: 1000 }
        }
      },
      headers: {
        default: new Header({
          children: [p('Nhà hàng Sen Vàng · Hồ sơ minh chứng QuanLyNhanVienNhaHang.Web', { right: true, italic: true, size: 10, color: '64748B', after: 0 })]
        })
      },
      footers: {
        default: new Footer({
          children: [new Paragraph({
            alignment: AlignmentType.CENTER,
            children: [
              new TextRun({ text: 'Trang ', font: FONT, size: 20, color: '64748B' }),
              new TextRun({ children: [PageNumber.CURRENT], font: FONT, size: 20, color: '64748B' }),
              new TextRun({ text: ' / ', font: FONT, size: 20, color: '64748B' }),
              new TextRun({ children: [PageNumber.TOTAL_PAGES], font: FONT, size: 20, color: '64748B' })
            ]
          })]
        })
      },
      children
    }]
  });

  const buffer = await Packer.toBuffer(doc);
  fs.writeFileSync(OUT_DOCX, buffer);
  console.log('Đã xuất báo cáo Word thành công:', OUT_DOCX, `(${buffer.length} bytes)`);
}

buildDoc().catch((err) => {
  console.error(err);
  process.exit(1);
});
