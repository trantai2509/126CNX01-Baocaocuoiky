'use strict';

const fs = require('fs');
const path = require('path');

const WEB_ROOT = path.resolve(__dirname, '..');
const SLN_ROOT = path.resolve(WEB_ROOT, '..');
const DOCX_PKG = path.join(SLN_ROOT, 'docs', 'bao-cao-src', 'node_modules', 'docx');
const {
  Document, Packer, Paragraph, TextRun, HeadingLevel, AlignmentType,
  TableOfContents, Table, TableRow, TableCell, WidthType, BorderStyle,
  ShadingType, ImageRun, VerticalAlign, TableLayoutType, Header, Footer,
  PageNumber, NumberFormat, PageBorderDisplay, PageBorderOffsetFrom
} = require(DOCX_PKG);

const SHOTS_DIR = path.join(__dirname, 'screenshots');
const HINH_DIR = path.join(SLN_ROOT, 'docs', 'hinh');
const LOGO_UTE = path.join(__dirname, 'assets', 'logo-ute.png');
const OUT_DIR = path.join(WEB_ROOT, 'GoiNopBaiCuoiKy');
const OUT_DOCX = path.join(OUT_DIR, 'BaoCao_NopCuoiKy_QuanLyNhanVienNhaHang_Web.docx');
const TEST_JSON = path.join(__dirname, 'kiem-thu-web.json');
const XML_LOC_PATH = path.join(SHOTS_DIR, 'NhanVien_Loc_TaiVe.xml');
const XML_SYNC_PATH = path.join(SHOTS_DIR, 'DongBo_TrungGian_NV201.xml');
const XSD_NV_PATH = path.join(SLN_ROOT, 'QuanLyNhanVienNhaHang', 'Schemas', 'NhanVien.xsd');

fs.mkdirSync(OUT_DIR, { recursive: true });

const FONT = 'Times New Roman';
const CODE_FONT = 'Consolas';
const RONG_TRANG = 9180; // A4 (11906 - lề trái 1580 - lề phải 1146)
const MAU_UTE = '1F3864';
const MAU_CAM = 'C2410C';

function docText(filePath) {
  return fs.existsSync(filePath)
    ? fs.readFileSync(filePath, 'utf8').replace(/^\uFEFF/, '').replace(/\r\n/g, '\n')
    : '';
}

function p(text, opts = {}) {
  return new Paragraph({
    alignment: opts.center ? AlignmentType.CENTER : opts.right ? AlignmentType.RIGHT : opts.left ? AlignmentType.LEFT : AlignmentType.JUSTIFIED,
    spacing: { before: opts.before || 0, after: opts.after !== undefined ? opts.after : 100, line: opts.line || 300 },
    indent: opts.indent ? { firstLine: 450 } : undefined,
    pageBreakBefore: !!opts.pageBreak,
    keepNext: !!opts.keepNext,
    children: [
      new TextRun({
        text: String(text ?? ''),
        font: FONT,
        size: (opts.size || 13) * 2,
        bold: !!opts.bold,
        italics: !!opts.italic,
        color: opts.color || '1E293B'
      })
    ]
  });
}

function h1(text, pageBreak = true) {
  return new Paragraph({
    heading: HeadingLevel.HEADING_1,
    pageBreakBefore: pageBreak,
    keepNext: true,
    spacing: { before: 140, after: 160 },
    border: { bottom: { style: BorderStyle.SINGLE, size: 12, color: MAU_UTE, space: 4 } },
    children: [new TextRun({ text, font: FONT, size: 30, bold: true, color: MAU_UTE })]
  });
}

function h2(text) {
  return new Paragraph({
    heading: HeadingLevel.HEADING_2,
    keepNext: true,
    spacing: { before: 200, after: 90 },
    children: [new TextRun({ text, font: FONT, size: 26, bold: true, color: MAU_CAM })]
  });
}

function h3(text) {
  return new Paragraph({
    heading: HeadingLevel.HEADING_3,
    keepNext: true,
    spacing: { before: 140, after: 65 },
    children: [new TextRun({ text, font: FONT, size: 24, bold: true, italics: true, color: '0F172A' })]
  });
}

function bullet(label, detail) {
  return new Paragraph({
    alignment: AlignmentType.JUSTIFIED,
    spacing: { after: 70, line: 280 },
    indent: { left: 360, hanging: 180 },
    children: [
      new TextRun({ text: '– ' + label + (detail ? ': ' : ''), font: FONT, size: 24, bold: true, color: '0F172A' }),
      ...(detail ? [new TextRun({ text: detail, font: FONT, size: 24, color: '1E293B' })] : [])
    ]
  });
}

function callout(title, body, fill = 'EFF6FF', borderColor = '2563EB') {
  return new Paragraph({
    alignment: AlignmentType.JUSTIFIED,
    spacing: { before: 100, after: 140, line: 280 },
    shading: { type: ShadingType.CLEAR, color: 'auto', fill },
    border: { left: { style: BorderStyle.SINGLE, size: 24, color: borderColor, space: 8 } },
    indent: { left: 150, right: 110 },
    children: [
      new TextRun({ text: title + ' ', font: FONT, size: 24, bold: true, color: MAU_UTE }),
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
      indent: { left: 90, right: 90 },
      spacing: { before: 70, after: 55, line: 225 }
    })
  ];
  if (caption) {
    items.push(p(caption, { center: true, italic: true, size: 11, color: '475569', after: 130 }));
  }
  return items;
}

function makeTable(headers, rows, ratios, colAligns = [], headerFill = '1F3864') {
  const total = ratios.reduce((a, b) => a + b, 0);
  const widths = ratios.map((r) => Math.floor(RONG_TRANG * r / total));
  widths[widths.length - 1] += RONG_TRANG - widths.reduce((a, b) => a + b, 0);

  const b = { style: BorderStyle.SINGLE, size: 4, color: '94A3B8' };
  const cell = (text, w, isHeader, align) => new TableCell({
    width: { size: w, type: WidthType.DXA },
    margins: { top: 60, bottom: 60, left: 85, right: 85 },
    verticalAlign: isHeader ? VerticalAlign.CENTER : VerticalAlign.TOP,
    shading: isHeader ? { type: ShadingType.CLEAR, color: 'auto', fill: headerFill } : undefined,
    children: String(text ?? '').split('\n').map((line) => new Paragraph({
      alignment: isHeader ? AlignmentType.CENTER : (align === 'center' ? AlignmentType.CENTER : align === 'right' ? AlignmentType.RIGHT : AlignmentType.LEFT),
      spacing: { after: 25, line: 235 },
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
    p('', { after: 90 })
  ];
}

function addImg(fullPath, caption, targetWidth = 560) {
  if (!fs.existsSync(fullPath)) {
    throw new Error('Thiếu ảnh bắt buộc: ' + fullPath);
  }
  const buf = fs.readFileSync(fullPath);
  const w = buf.readUInt32BE(16);
  const h = buf.readUInt32BE(20);
  const targetHeight = Math.round(targetWidth * h / w);

  return [
    new Paragraph({
      alignment: AlignmentType.CENTER,
      spacing: { before: 90, after: 45 },
      keepNext: true,
      children: [new ImageRun({ type: 'png', data: buf, transformation: { width: targetWidth, height: targetHeight } })]
    }),
    p(caption, { center: true, italic: true, size: 11, color: '475569', after: 150 })
  ];
}

function borderlessPairRow(leftText, rightText, boldRight = false) {
  const noBorder = { style: BorderStyle.NONE, size: 0, color: 'auto' };
  return new TableRow({
    children: [
      new TableCell({
        width: { size: 3200, type: WidthType.DXA },
        borders: { top: noBorder, bottom: noBorder, left: noBorder, right: noBorder },
        margins: { top: 40, bottom: 40, left: 60, right: 60 },
        children: [p(leftText, { left: true, size: 12.5, after: 0 })]
      }),
      new TableCell({
        width: { size: 5980, type: WidthType.DXA },
        borders: { top: noBorder, bottom: noBorder, left: noBorder, right: noBorder },
        margins: { top: 40, bottom: 40, left: 60, right: 60 },
        children: rightText.split('\n').map((line) => p(line, { left: true, bold: boldRight, size: 12.5, after: 30 }))
      })
    ]
  });
}

async function run() {
  const testData = JSON.parse(docText(TEST_JSON));
  const xmlLoc = docText(XML_LOC_PATH).trim();
  const xmlSyncRaw = docText(XML_SYNC_PATH);
  const matchNv201 = xmlSyncRaw.match(/<NhanVien MaNV="NV201"[\s\S]*?<\/NhanVien>/);
  const nv201Snippet = matchNv201 ? matchNv201[0] : '';
  const nhatKyXsdNv = docText(XSD_NV_PATH).trim();

  // ========== PHẦN 1: TRANG BÌA CHUẨN UTE ==========
  const logoBuf = fs.readFileSync(LOGO_UTE);
  const trangBia = [
    p('ĐẠI HỌC ĐÀ NẴNG', { center: true, bold: true, size: 14, color: MAU_UTE, before: 80, after: 20 }),
    p('TRƯỜNG ĐẠI HỌC SƯ PHẠM KỸ THUẬT', { center: true, bold: true, size: 14, color: MAU_UTE, after: 20 }),
    p('KHOA CÔNG NGHỆ SỐ', { center: true, bold: true, size: 13.5, color: MAU_UTE, after: 180 }),
    new Paragraph({
      alignment: AlignmentType.CENTER,
      spacing: { before: 80, after: 180 },
      children: [new ImageRun({ type: 'png', data: logoBuf, transformation: { width: 125, height: 125 } })]
    }),
    p('BÁO CÁO HỌC PHẦN', { center: true, bold: true, size: 15, color: '0F172A', before: 120, after: 30 }),
    p('CÔNG NGHỆ XML', { center: true, bold: true, size: 18, color: MAU_UTE, after: 220 }),
    p('ĐỀ TÀI', { center: true, bold: true, size: 14, color: MAU_CAM, after: 60 }),
    p('XÂY DỰNG HỆ THỐNG', { center: true, bold: true, size: 16, color: MAU_UTE, after: 30 }),
    p('QUẢN LÝ NHÂN VIÊN NHÀ HÀNG QUY MÔ VỪA VÀ NHỎ', { center: true, bold: true, size: 16, color: MAU_UTE, after: 90 }),
    p('Phiên bản hoàn thiện nâng cấp: Web ASP.NET Core MVC (.NET 10) · SQL Server ADO.NET · LINQ to XML · XSD · DTD · XPath · XSLT · Đồng bộ 2 CSDL SQL', {
      center: true, italic: true, size: 12, color: '475569', after: 340
    }),
    new Table({
      width: { size: RONG_TRANG, type: WidthType.DXA },
      columnWidths: [3200, 5980],
      layout: TableLayoutType.FIXED,
      borders: {
        top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE },
        left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE },
        insideHorizontal: { style: BorderStyle.NONE }, insideVertical: { style: BorderStyle.NONE }
      },
      rows: [
        borderlessPairRow('Giảng viên hướng dẫn:', 'Lê Quân', true),
        borderlessPairRow('Lớp học phần:', '126CNX01_CS2_304', true),
        borderlessPairRow('Sinh viên thực hiện:', 'Trần Thanh Tài   – 23115053122139 (Nhóm trưởng · 33,34%)\nNguyễn Thiện Tới – 23115141122125 (Thành viên · 33,33%)\nTrần Công Sơn    – 2415053122133  (Thành viên · 33,33%)', true)
      ]
    }),
    p('Đà Nẵng, tháng 12 năm 2026', { center: true, bold: true, size: 13, color: MAU_UTE, before: 460, after: 0 })
  ];

  // ========== PHẦN 2: THÔNG TIN NỘP BÀI, LỜI CẢM ƠN, MỤC LỤC, VIẾT TẮT ==========
  const phanDau = [
    h1('THÔNG TIN NỘP BÀI TRỰC TUYẾN & PHÂN CÔNG NHIỆM VỤ (3 THÀNH VIÊN – CHIA ĐỀU)', false),
    callout(
      'LIÊN KẾT NỘP BÀI CUỐI KỲ:',
      'Mã nguồn hoàn thiện nhất đã được đẩy lên kho GitHub nhóm ở nhánh final-web-xml-hoan-thien (tạo từ main để nhóm trưởng kiểm tra và merge). Vui lòng tải VideoDemo_QuanLyNhanVienNhaHang_Web.mp4 lên Google Drive (Anyone with the link – Viewer) và dán URL vào bảng dưới trước khi nộp file Word này lên form.',
      'FFF7ED',
      'EA580C'
    ),
    ...makeTable(
      ['Hạng mục nộp theo yêu cầu', 'Đường dẫn / Thông tin xác nhận', 'Ghi chú kiểm chứng'],
      [
        ['Link GitHub Source Code', 'https://github.com/trantai2509/126CNX01-Baocaocuoiky\n(Nhánh: final-web-xml-hoan-thien → main)', 'Bao gồm WinForms + Web ASP.NET Core MVC + README + .gitignore'],
        ['Link Google Drive Video Demo (.mp4)', '[DÁN_LINK_GOOGLE_DRIVE_VIDEO_DEMO_TẠI_ĐÂY]', 'Nguồn file: GoiNopBaiCuoiKy/VideoDemo_QuanLyNhanVienNhaHang_Web.mp4 (HD 1280×720)'],
        ['Kết quả kiểm thử tự động', `${testData.SoDat} / ${testData.TongKichBan} kịch bản ĐẠT (${testData.ThoiDiemChay})`, 'Tệp chứng thực: QuanLyNhanVienNhaHang.Web\\docs\\kiem-thu-web.json']
      ],
      [2.6, 4.1, 2.5]
    ),
    h2('Bảng phân công nhiệm vụ đồng đều giữa 3 thành viên (33,34% / 33,33% / 33,33%)'),
    ...makeTable(
      ['MSSV · Họ tên', 'Email + Điện thoại', 'Tỉ lệ', 'Nội dung chức năng thực hiện'],
      [
        [
          '23115053122139\nTrần Thanh Tài\n(Nhóm trưởng)',
          'trantai25092005@gmail.com\n[Điền SĐT]',
          '33,34%',
          '• Kiến trúc Solution song song WinForms (.NET 4.8) & Web ASP.NET Core MVC (.NET 10); tầng kết nối SQL Server ADO.NET 2 CSDL (Primary & BranchSync, tự động mở rộng dữ liệu mẫu đến ngày hiện tại).\n• Phân hệ Quản lý Nhân viên & Bộ phận: CRUD kiểm tra CCCD/SĐT/tuổi ≥ 15/lương tối thiểu vùng, chuẩn hóa họ tên, Live Search AJAX không dấu (/NhanVien/TimKiemNhanh), xuất XML lọc (LINQ to XML), HTML/Excel.\n• Phân hệ Tiền lương & Báo cáo XSLT: Tính lương khớp 10/2026 (39 NV – 288.061.412 đ), Tạm tính → Đã chốt → Đã thanh toán, khóa chấm công sau chốt, Phiếu lương & Bảng lương XSLT.\n• Quản lý kho GitHub (main & final-web-xml-hoan-thien), đóng gói nộp cuối kỳ & quay Video Demo HD.'
        ],
        [
          '23115141122125\nNguyễn Thiện Tới\n(Thành viên)',
          '[Điền Email]\n[Điền SĐT]',
          '33,33%',
          '• Phân tích thiết kế hệ thống, mô hình dữ liệu 8 tệp XML, 9 lược đồ XSD (KieuChung, xs:key, xs:unique), 8 tệp DTD đối chiếu và bộ 9 mẫu XSLT.\n• Phân hệ Ca làm: Biểu đồ trục thời gian 24 giờ hỗ trợ ca tối qua đêm (+1) và CRUD định biên/hệ số ca.\n• Phân hệ Phân ca tuần & Phân ca hàng loạt: 7 quy tắc đặc thù nhà hàng, khóa đồng thời SemaphoreSlim + SQL SERIALIZABLE WITH (UPDLOCK, HOLDLOCK).\n• Phân hệ Chấm công 3 tab (Theo ngày + nút Vào ngay/Ra ngay + đi muộn/tăng ca 0,5h; Tổng hợp tháng; Bảng công tháng ký hiệu X/M/S/MS/P/K) & biên soạn Chương 1–3 báo cáo UTE.'
        ],
        [
          '2415053122133\nTrần Công Sơn\n(Thành viên)',
          '[Điền Email]\n[Điền SĐT]',
          '33,33%',
          '• Trung tâm Công nghệ XML: XmlMirrorService (ghi nguyên tử .bak, chống XXE), CRUD trực tiếp CaLam.xml (LINQ to XML + XSD), Trình xem 34 tệp & sửa trực tiếp 8 XML kiểm tra XSD kèm Dòng/Cột + hoàn tác SQL khi lỗi khóa ngoại.\n• Nhập XML → SQL & Live Search SQL preview (/Xml/LocSqlNhanh), 20 XPath 1.0 + Whitelist chặn Path Traversal, FOR XML AUTO (ExecuteXmlReader), DataSet.ReadXml & Đồng bộ 2 CSDL SQL qua XML.\n• Phân hệ Thống kê (LINQ to XML), Quản trị hệ thống (Cookie Auth, [YeuCauQuyen] HTTP 403, Sao lưu/Phục hồi .ZIP) & Responsive Mobile 390×844.\n• Bộ kiểm thử tự động 43/43 (ChayKiemThuWeb.ps1), 20 ảnh minh chứng thực tế & biên soạn Chương 4–5 báo cáo UTE.'
        ]
      ],
      [1.8, 1.7, 0.7, 5.0],
      ['left', 'left', 'center', 'left']
    ),

    h1('LỜI CẢM ƠN', true),
    p('Lời đầu tiên, nhóm sinh viên thực hiện xin gửi lời cảm ơn chân thành đến quý Thầy, Cô Khoa Công nghệ số, Trường Đại học Sư phạm Kỹ thuật – Đại học Đà Nẵng đã tận tình giảng dạy và trang bị kiến thức nền tảng vững chắc về công nghệ XML (XML Schema, XPath, XSLT, DOM, LINQ to XML) cùng kỹ năng phân tích, thiết kế phần mềm.', { indent: true }),
    p('Nhóm xin trân trọng cảm ơn Thầy Lê Quân — Giảng viên hướng dẫn học phần Công nghệ XML (Lớp 126CNX01_CS2_304) đã định hướng bài toán, góp ý chuẩn hóa nghiệp vụ nhà hàng cũng như yêu cầu mở rộng từ ứng dụng desktop đơn máy sang ứng dụng Web ASP.NET Core MVC kết hợp SQL Server ADO.NET và đồng bộ nhiều CSDL qua XML trung gian.', { indent: true }),
    p('Mặc dù đã nỗ lực xây dựng, kiểm thử kỹ lưỡng và đối chiếu số liệu thực tế, sản phẩm và báo cáo khó tránh khỏi những thiếu sót nhất định. Nhóm rất mong nhận được sự đóng góp quý báu từ quý Thầy, Cô để tiếp tục hoàn thiện đề tài.', { indent: true }),
    p('Chúng em xin chân thành cảm ơn!', { indent: true, after: 180 }),
    p('Đà Nẵng, tháng 12 năm 2026', { right: true, italic: true, after: 40 }),
    p('Nhóm sinh viên thực hiện: Trần Thanh Tài – Nguyễn Thiện Tới – Trần Công Sơn', { right: true, bold: true }),

    h1('MỤC LỤC', true),
    p('(Trong Microsoft Word, nhấn chuột phải vào vùng mục lục hoặc bấm Ctrl+A rồi F9 để cập nhật số trang tự động nếu có chỉnh sửa thêm.)', { italic: true, size: 11, color: '64748B', after: 100 }),
    new TableOfContents('MỤC LỤC', { hyperlink: true, headingStyleRange: '1-3' }),

    h1('DANH MỤC TỪ VIẾT TẮT', true),
    ...makeTable(
      ['Từ viết tắt', 'Ý nghĩa đầy đủ'],
      [
        ['XML', 'eXtensible Markup Language — ngôn ngữ đánh dấu mở rộng'],
        ['XSD', 'XML Schema Definition — ngôn ngữ định nghĩa lược đồ XML (ràng buộc kiểu, pattern, xs:key, xs:unique)'],
        ['DTD', 'Document Type Definition — định nghĩa kiểu tài liệu dùng để đối chiếu cấu trúc XML'],
        ['XPath', 'XML Path Language 1.0 — ngôn ngữ định vị nút và tính toán tổng hợp trên cây XML'],
        ['XSLT', 'eXtensible Stylesheet Language Transformations — ngôn ngữ biến đổi XML thành HTML / SpreadsheetML'],
        ['DOM', 'Document Object Model — mô hình đối tượng tài liệu (XmlDocument) đọc/ghi trực tiếp trên cây XML'],
        ['LINQ', 'Language-Integrated Query — truy vấn khai báo trên XML (XDocument, XElement) trong .NET'],
        ['ASP.NET Core MVC', 'Kiến trúc Model–View–Controller đa nền tảng trên .NET 10 phục vụ trình duyệt Web'],
        ['ADO.NET', 'Tầng truy xuất SQL Server tốc độ cao (SqlConnection, SqlCommand có tham số, SqlBulkCopy, DataSet)'],
        ['AJAX', 'Asynchronous JavaScript and XML/JSON — cập nhật tìm kiếm Live Search không tải lại trang'],
        ['RBAC', 'Role-Based Access Control — phân quyền máy chủ theo vai trò (Quản trị, Quản lý, Kế toán)'],
        ['XXE / Path Traversal', 'Hai lỗ hổng bảo mật XML External Entity và truy cập vượt thư mục cho phép được chặn triệt để'],
        ['DTO / BUS / DAL / GUI', 'Đối tượng truyền dữ liệu / Nghiệp vụ / Truy cập dữ liệu / Giao diện'],
        ['BHXH, BHYT, BHTN', 'Bảo hiểm xã hội (8%), Bảo hiểm y tế (1,5%), Bảo hiểm thất nghiệp (1%) — tổng 10,5%'],
        ['PBKDF2', 'Password-Based Key Derivation Function 2 — hàm băm mật khẩu SHA-256 kèm muối 16 byte']
      ],
      [2.2, 6.9]
    )
  ];

  // ========== PHẦN 3: NỘI DUNG 5 CHƯƠNG + TÀI LIỆU + PHỤ LỤC ==========
  const thanBai = [];

  // ---- CHƯƠNG 1 ----
  thanBai.push(
    h1('CHƯƠNG 1. TỔNG QUAN ĐỀ TÀI', false),
    h2('1.1. Lý do chọn đề tài và nhu cầu nâng cấp lên nền tảng Web'),
    p('Ngành dịch vụ ăn uống sử dụng nhiều lao động làm việc xoay ca (ca sáng, ca chiều, ca tối qua đêm) với hai nhóm nhân sự toàn thời gian và bán thời gian. Cách quản lý truyền thống bằng sổ tay và bảng tính Excel rời rạc dễ gây trùng giờ liên ngày, vượt định biên ca, sai sót khi tính phạt đi muộn, tăng ca theo hệ số ngày thường/Chủ nhật/Lễ và khó giải thích công thức lương cho nhân viên.', { indent: true }),
    p('Ở giai đoạn đầu, nhóm xây dựng ứng dụng Windows Forms (.NET Framework 4.8) lưu trữ hoàn toàn trên 8 tệp XML kết hợp XSD, DTD, XPath, XSLT và đã kiểm chứng đạt 30/30 tình huống nghiệp vụ. Tuy nhiên, như đã phân tích ở mục hạn chế của bản desktop, ứng dụng WinForms chỉ chạy đơn máy, chưa hỗ trợ nhiều người truy cập đồng thời (Quản lý phân ca và Kế toán tính lương cùng lúc trên trình duyệt), chưa dùng hệ quản trị CSDL quan hệ cho giao dịch nhiều người dùng và chưa trình diễn được bài toán đồng bộ hai cơ sở dữ liệu chi nhánh qua XML trung gian.', { indent: true }),
    p('Vì vậy, nhóm tiếp tục nâng cấp dự án thành hệ thống song song: bảo toàn 100% dự án WinForms gốc và phát triển ứng dụng Web ASP.NET Core MVC (.NET 10) mang tên QuanLyNhanVienNhaHang.Web ngay trong cùng Solution QuanLyNhanVienNhaHang.sln, kết hợp SQL Server qua ADO.NET với toàn bộ công nghệ XML cốt lõi.', { indent: true }),

    h2('1.2. Mục tiêu, đối tượng sử dụng và phạm vi hệ thống'),
    bullet('Quản lý nhân sự và bộ phận', 'Thêm, sửa, xóa (chặn xóa khi đã phát sinh chấm công), cho nghỉ việc tự hủy ca tương lai, tìm kiếm không dấu thời gian thực (Live Search AJAX), xuất XML/HTML/Excel theo bộ lọc.'),
    bullet('Ca làm, phân ca tuần và chống tranh chấp đồng thời', 'Biểu đồ trục thời gian 24 giờ cho ca sáng/chiều/ca tối qua đêm (+1); lịch tuần và phân ca hàng loạt kiểm tra đủ 7 quy tắc nhà hàng; khóa đồng thời tránh 2 quản lý xếp vượt định biên cùng 1 ca.'),
    bullet('Chấm công 3 chế độ & tính lương chính xác tuyệt đối', 'Chấm công theo ngày (gồm nút Vào ngay/Ra ngay), Tổng hợp công tháng, Bảng công tháng ký hiệu X/M/S/MS/P/K; tính lương tự động khớp tuyệt đối kỳ chuẩn 10/2026 (39 nhân viên – 288.061.412 đ) cùng vòng đời Tạm tính → Đã chốt → Đã thanh toán.'),
    bullet('Trình diễn toàn diện kỹ thuật XML của học phần', 'Sửa trực tiếp danh mục CaLam.xml (LINQ to XML + XSD), Trình xem 34 tệp XML/XSD/DTD/XSLT & sửa trực tiếp 8 tệp dữ liệu kiểm tra XSD kèm số Dòng/Cột, Nhập XML→SQL & Live Search SQL preview, 20 mẫu XPath 1.0 + Whitelist bảo mật, XSLT→HTML/Excel, FOR XML AUTO, DataSet.ReadXml và Đồng bộ 2 CSDL SQL qua XML trung gian có hậu kiểm & báo mất kết nối.'),

    h2('1.3. Luồng nghiệp vụ tổng quát và bảng đối chiếu tái sử dụng WinForms ↔ Web MVC'),
    ...addImg(path.join(HINH_DIR, '01-luong-nghiep-vu.png'), 'Hình 1.1. Luồng hoạt động nghiệp vụ tổng quát của hệ thống Quản lý Nhân viên Nhà hàng Sen Vàng.', 550),
    ...makeTable(
      ['Phân hệ nghiệp vụ', 'Mã nguồn WinForms tái sử dụng (<Compile Include>)', 'Phần triển khai mới & nâng cấp trên Web ASP.NET Core MVC'],
      [
        ['Nhân sự & Bộ phận', 'DTO\\NhanVien.cs, BoPhan.cs, CacEnum.cs, HienThi.cs; BUS\\QuyTac.cs (BoDau, CCCD, SĐT, Email, tuổi ≥ 15, lương vùng)', 'NhanVienWebService, BoPhanWebService (SQL ADO.NET + XML gương), Live Search AJAX (/NhanVien/TimKiemNhanh), xuất XML/HTML/Excel đang lọc'],
        ['Ca làm & Phân ca', 'DTO\\CaLam.cs, PhanCa.cs; BUS\\QuyTac.cs (LayKhungCa, TrungGio liên ngày ca qua đêm)', 'CaLamWebService, Biểu đồ 24h (/CaLam), PhanCaWebService (SemaphoreSlim + SERIALIZABLE UPDLOCK + UQ SQL), lịch tuần & phân hàng loạt'],
        ['Chấm công & Tính lương', 'DTO\\ChamCong.cs, BangLuong.cs, CauHinh.cs, ViewModels.cs; BUS\\QuyTac.TinhCong, HeSoTangCa; Reports\\*.xslt', 'ChamCongWebService (Theo ngày + Vào/Ra ngay + Tổng hợp tháng + Bảng công tháng), LuongWebService (parity 10/2026), XsltReportWebService'],
        ['Công nghệ XML & SQL Sync', 'DAL\\TepXml.cs, XmlExceptions.cs; Schemas\\*.xsd, DTD\\*.dtd; Reports\\*.xslt', 'XmlMirrorService, CongCuXmlWebService (CRUD CaLam.xml, Xem/Sửa 34 tệp kiểm tra XSD dòng/cột, Nhập/Xuất XML↔SQL, 20 XPath, Whitelist, FOR XML AUTO, Đồng bộ 2 CSDL)'],
        ['Bảo mật & Quản trị', 'DTO\\TaiKhoan.cs (PBKDF2-SHA256 kèm muối 16 byte)', 'Cookie Auth đa phiên độc lập, WebPermissionGuard, [YeuCauQuyen] trả HTTP 403, QuanTriWebService (cấu hình, tài khoản, sao lưu .ZIP)']
      ],
      [2.0, 3.2, 4.0]
    )
  );

  // ---- CHƯƠNG 2 ----
  thanBai.push(
    h1('CHƯƠNG 2. CƠ SỞ LÝ THUYẾT', true),
    h2('2.1. Ngôn ngữ đánh dấu mở rộng XML 1.0 và quy ước thiết kế'),
    p('XML (eXtensible Markup Language) do W3C khuyến nghị cho phép tự định nghĩa thẻ mang ngữ nghĩa nghiệp vụ (<NhanVien>, <BangLuong>, <ChamCong>) ở dạng văn bản Unicode UTF-8. Tài liệu XML bắt buộc đạt hai mức: hợp khuôn dạng (well-formed — có đúng 1 phần tử gốc, đóng thẻ đầy đủ, không chồng chéo, thoát ký tự &lt; &amp;) và hợp lệ (valid — thỏa mãn chặt chẽ lược đồ XSD hoặc DTD).', { indent: true }),
    p('Hệ thống thống nhất dùng thuộc tính cho khóa chính/khóa tham chiếu/khóa định danh ngắn (<NhanVien MaNV="NV001" MaBP="BP07">, <PhanCa ... Ngay="2026-10-01">), phần tử con cho dữ liệu nghiệp vụ và cấu trúc lồng nhiều cấp cho quan hệ cha–con (<BangLuong> chứa nhiều <ChiTietLuong>).', { indent: true }),

    h2('2.2. DTD và XML Schema (XSD 1.0)'),
    p('DTD sử dụng cú pháp <!ELEMENT> và <!ATTLIST> gọn nhẹ nhưng không hỗ trợ kiểu dữ liệu số/ngày, không có regex pattern và không ràng buộc khóa ghép theo phạm vi. Đề tài dùng DTD cho cả 8 tệp trong Schemas\\DTD\\ để kiểm tra đối chiếu trực quan trên trình duyệt, còn lớp bảo vệ dữ liệu thực tế dùng XML Schema (XSD) với KieuChung.xsd dùng chung qua <xs:include>:', { indent: true }),
    ...makeTable(
      ['Kỹ thuật XSD', 'Vai trò áp dụng trong QuanLyNhanVienNhaHang'],
      [
        ['xs:pattern (Regex)', 'Chuẩn hóa mã NV/BP/CA/PC/CC, giờ HH:mm (([01][0-9]|2[0-3]):[0-5][0-9]), CCCD 12 số, SĐT di động, màu #RRGGBB'],
        ['xs:enumeration', 'Giới hạn miền trạng thái (DangLam/TamNghi/DaNghiViec, DungGio/DiMuon/VeSom/..., QuanTri/QuanLy/KeToan)'],
        ['xs:minInclusive / fractionDigits', 'Đảm bảo tiền không âm số nguyên (fractionDigits="0"), giờ làm 0–24 tối đa 2 chữ số lẻ'],
        ['xs:key / xs:unique (khóa ghép)', 'Chống trùng MaNV, CCCD, SĐT; cấm phân trùng 3 trường (@MaNV, @MaCa, @Ngay); mỗi tháng 1 @Thang+@Nam duy nhất']
      ],
      [2.6, 6.5]
    ),

    h2('2.3. Ngôn ngữ truy vấn XPath 1.0 và bảo mật đầu vào'),
    p('XPath 1.0 định vị tập nút hoặc tính toán tổng hợp (count(), sum(), starts-with(), contains(), translate()) trên cây XML. Do XPath 1.0 chưa có kiểu ngày Date và hàm max(), hệ thống chuyển ngày yyyy-MM-dd sang số nguyên yyyyMMdd bằng number(translate(@Ngay,\'-\',\'\')) để lọc khoảng tuần phân ca, và dùng ChiTietLuong[not(ThucLinh < ../ChiTietLuong/ThucLinh)] để tìm nhân viên thực lĩnh cao nhất.', { indent: true }),
    p('Trên bản Web, mọi biểu thức từ người dùng đều kiểm tra qua Whitelist 8 tệp XML hệ thống (TepXml.TatCa) nhằm chặn lỗ hổng Path Traversal (như ..\\..\\appsettings.json) và chống XPath Injection qua hàm nối chuỗi an toàn concat().', { indent: true }),

    h2('2.4. Ngôn ngữ biến đổi XSLT 1.0 và kết xuất đa định dạng'),
    p('XSLT 1.0 dùng XslCompiledTransform kết hợp XsltArgumentList để biến đổi trực tiếp cây XML thành báo cáo HTML xem/in trên trình duyệt và tệp Excel SpreadsheetML 2003 (method="xml", phần tử gốc Workbook). Hai kỹ thuật XSLT trọng tâm gồm: nhóm dữ liệu theo bộ phận bằng xsl:key (phương pháp Muenchian với generate-id()) và kết hợp đa tài liệu XML bằng hàm document().', { indent: true }),

    h2('2.5. Kết hợp ADO.NET SQL Server và các mô hình xử lý XML trong .NET'),
    p('Hệ thống tận dụng đúng thế mạnh của từng API chuẩn trong .NET 10 kết hợp ADO.NET: XmlReader + XmlSchemaSet kiểm tra XSD kèm số dòng/cột (tắt DTD Prohibit để phòng chống XXE), LINQ to XML (XDocument/XElement) thống kê và đọc/sửa/xuất lọc theo bộ điều kiện, SQL Server ADO.NET thực thi giao dịch SERIALIZABLE an toàn đa người dùng, SqlCommand.ExecuteXmlReader() đọc kết quả FOR XML AUTO, ELEMENTS và DataSet.ReadXml() ánh xạ cấu trúc phân cấp SQL → XML thành bảng quan hệ.', { indent: true }),

    h2('2.6. Cơ sở pháp lý chấm công và tiền lương áp dụng'),
    p('Các quy tắc lưu trong CauHinh.xml (và bảng dbo.CauHinh) tham chiếu Bộ luật Lao động 2019 (tuổi tối thiểu 15 tại Điều 143, làm thêm giờ 150%–200%–300% và làm đêm +30% tại Điều 98, 11 ngày lễ tại Điều 112), Luật BHXH 41/2024/QH15 (10,5% người lao động khi đạt ≥ 14 ngày công) và Nghị định 293/2025/NĐ-CP (lương tối thiểu vùng I = 5.310.000 đồng/tháng).', { indent: true })
  );

  // ---- CHƯƠNG 3 ----
  thanBai.push(
    h1('CHƯƠNG 3. PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG', true),
    h2('3.1. Phân tích tác nhân, Use Case và ma trận phân quyền'),
    p('Hệ thống phục vụ 3 vai trò độc lập qua phiên xác thực Cookie (QLNV.SenVang.WebAuth): Quản trị viên (admin), Quản lý nhà hàng (quanly) và Kế toán (ketoan). Mọi đường dẫn Controller được bảo vệ phía máy chủ bằng bộ lọc [YeuCauQuyen] trả về HTTP 403 khi truy cập trái phép (không chỉ ẩn nút ở giao diện).', { indent: true }),
    ...addImg(path.join(HINH_DIR, '08-use-case.png'), 'Hình 3.1. Sơ đồ Use Case tổng quát và ma trận phân quyền ba vai trò (Quản trị, Quản lý, Kế toán).', 550),

    h2('3.2. Thiết kế dữ liệu XML và mô hình quan hệ 2 CSDL SQL Server'),
    p('Trên bản Web, 8 tệp XML (trong App_Data\\Xml\\) và 11 bảng SQL Server (trong CSDL Primary: BoPhan, CaLam, NhanVien, PhanCa, ChamCong, BangLuong, ChiTietLuong, TaiKhoan, CauHinh, NgayNghiLe, LichSuDongBo) luôn được đồng bộ nhất quán qua XmlMirrorService. Ngoài ra, CSDL phụ BranchSync (chứa nhân sự chi nhánh Quận 3 NV201..NV206) đóng vai trò đối tác trao đổi dữ liệu hai chiều qua tệp XML trung gian.', { indent: true }),
    ...addImg(path.join(HINH_DIR, '03-mo-hinh-du-lieu.png'), 'Hình 3.2. Mô hình dữ liệu 8 tệp XML, khóa chính (xs:key), duy nhất (xs:unique) và khóa tham chiếu giữa các bảng.', 550),
    ...addImg(path.join(HINH_DIR, '07-cay-xml.png'), 'Hình 3.3. Cấu trúc cây tiêu biểu của tài liệu danh sách phẳng (NhanVien.xml) và tài liệu lồng hai cấp (Luong.xml).', 550),

    h2('3.3. Thuật toán phân ca, chấm công ca qua đêm và công thức tính lương'),
    p('Mọi yêu cầu phân ca phải qua đủ 7 quy tắc nghiệp vụ: nhân viên đang làm, ca tồn tại, ngày phân ≥ ngày vào làm, tháng chưa chốt lương, chưa phân ca đó trong ngày, không trùng giờ liên ngày qua đêm (QuyTac.TrungGio), và không vượt định biên tối đa. Khi 2 quản lý gửi phân ca đồng thời trên Web, khóa bộ nhớ SemaphoreSlim kết hợp giao dịch SQL SERIALIZABLE WITH (UPDLOCK, HOLDLOCK) bảo đảm không bao giờ vượt định biên.', { indent: true }),
    ...addImg(path.join(HINH_DIR, '06-cham-cong.png'), 'Hình 3.4. Lưu đồ thuật toán xác định trạng thái đi muộn, về sớm, ca qua đêm và làm tròn giờ tăng ca (bội số 0,5h).', 530),
    ...addImg(path.join(HINH_DIR, '05-tinh-luong.png'), 'Hình 3.5. Quy trình tính lương tháng chi tiết từ chấm công đến vòng đời Tạm tính → Đã chốt → Đã thanh toán.', 550),

    h2('3.4. Thiết kế kiến trúc 3 lớp mở rộng và quy trình ghi an toàn'),
    ...addImg(path.join(HINH_DIR, '02-kien-truc.png'), 'Hình 3.6. Kiến trúc phân tầng nền tảng WinForms (DTO, BUS dùng chung cho bản Web ASP.NET Core MVC + ADO.NET).', 550),
    ...addImg(path.join(HINH_DIR, '04-ghi-du-lieu-an-toan.png'), 'Hình 3.7. Quy trình ghi tệp XML an toàn (kiểm tra XSD → file .tmp → File.Replace giữ bản .bak).', 550)
  );

  // ---- CHƯƠNG 4 ----
  thanBai.push(
    h1('CHƯƠNG 4. CÀI ĐẶT, GIAO DIỆN THỰC TẾ VÀ KIỂM THỬ HỆ THỐNG', true),
    h2('4.1. Môi trường cài đặt và cấu trúc mã nguồn Web nâng cấp'),
    ...makeTable(
      ['Thành phần', 'Thông số kỹ thuật triển khai'],
      [
        ['Nền tảng Web', 'ASP.NET Core MVC (.NET 10), Visual Studio 2022/2026, MSBuild 18'],
        ['Nền tảng WinForms gốc', 'C# 7.3, .NET Framework 4.8 (liên kết chéo DTO, QuyTac, TepXml, XmlExceptions sang Web)'],
        ['CSDL Quan hệ', 'SQL Server Express LocalDB ((localdb)\\MSSQLLocalDB) qua Microsoft.Data.SqlClient (ADO.NET 100%)'],
        ['Thư viện XML', 'System.Xml (XmlDocument, XmlReader, XmlSchemaSet, XPathDocument, XslCompiledTransform), System.Xml.Linq (XDocument)'],
        ['Kiểm thử & Giao diện', 'Responsive CSS (Laptop 1440×900 & Mobile 390×844), Live Search AJAX, PowerShell HTTP Client + Edge CDP']
      ],
      [2.6, 6.5]
    ),
    h2('4.2. Cài đặt các điểm nâng cấp kỹ thuật nổi bật'),
    bullet('Tự động mở rộng dữ liệu demo theo ngày thực tế (WebDatabaseInitializer.ExtendDemoDataToTodayIfNeeded)', 'Khi khởi chạy bằng F5 vào bất kỳ ngày nào trong tương lai, ứng dụng tự kéo dài lịch phân ca tới hôm nay +13 ngày (đủ cả ngày hôm nay chưa chấm công), mở rộng chấm công tới hôm qua, tính bảng lương tháng trước Tạm tính và đồng bộ ngược XML mà giữ nguyên mốc dữ liệu kiểm chứng 08/2026–10/2026.'),
    bullet('Live Search AJAX tiếng Việt không dấu (NhanVienController.TimKiemNhanh & site.js)', 'Gõ từng ký tự hoặc chọn bộ lọc làm mới bảng nhân sự và cập nhật động tham số truy vấn cho các nút xuất XML / HTML / Excel mà không tải lại toàn bộ trang.'),
    bullet('Biểu đồ trục thời gian 24h (Views/CaLam/Index.cshtml) & Chấm công 3 tab (Views/ChamCong/)', 'Hiển thị trực quan vạch giờ hiện tại, tự tách ca tối qua đêm thành 2 đoạn (00:00–06:00 & 22:00–24:00); bổ sung đầy đủ tab Tổng hợp tháng (LayTongHopThang) và nút bấm nhanh Vào ngay / Ra ngay.'),
    bullet('Trình xem 34 tệp hệ thống & Sửa trực tiếp 8 tệp XML (CongCuXmlWebService.LuuNoiDungXmlTrucTiep)', 'Hiển thị danh sách đủ 8 XML, 9 XSD, 8 DTD, 9 XSLT qua whitelist nghiêm ngặt; kiểm tra XSD kèm số Dòng/Cột trước khi lưu, giữ bản .bak và tự hoàn tác XML nếu vi phạm khóa ngoại SQL Server.'),

    h2('4.3. Minh chứng 20 ảnh giao diện Web chạy thực tế (17/12/2026)'),
    p('Toàn bộ 20 ảnh dưới đây được chụp trực tiếp trên Microsoft Edge chạy thực tế QuanLyNhanVienNhaHang.Web.exe với dữ liệu SQL Server LocalDB và XML thật vào ngày 17/12/2026:', { indent: true }),
    ...addImg(path.join(SHOTS_DIR, '01_dang_nhap.png'), 'Hình 4.1. Trang đăng nhập Web hỗ trợ 3 vai trò độc lập (Quản trị, Quản lý, Kế toán).'),
    ...addImg(path.join(SHOTS_DIR, '02_tong_quan_laptop.png'), 'Hình 4.2. Tổng quan vận hành ngày 17/12/2026: 37/40 NV đang làm, 31 ca hôm nay, quỹ lương 11/2026 là 260.344.529 đ.'),
    ...addImg(path.join(SHOTS_DIR, '03_nhan_vien_loc_nguyen_bp01.png'), 'Hình 4.3. Live Search AJAX lọc không dấu "nguyen" + "BP01 – Phục vụ" hiển thị đúng 3 nhân viên (NV011, NV014, NV015).'),
    ...addImg(path.join(SHOTS_DIR, '04_tep_xml_tai_ve_trinh_duyet.png'), 'Hình 4.4. Tệp NhanVien_Loc_TaiVe.xml tải xuống từ nút lọc mở trực tiếp trên Edge — khớp 100% 3 dòng HTML Hình 4.3.'),
    ...codeBox(xmlLoc, 'Đoạn mã 4.1. Nguyên văn nội dung NhanVien_Loc_TaiVe.xml tải về từ truy vấn SQL + LINQ to XML.'),
    ...addImg(path.join(SHOTS_DIR, '18_ca_lam_bieu_do_24h.png'), 'Hình 4.5. Màn hình Ca làm việc sau nâng cấp với Biểu đồ trục thời gian 24 giờ, vạch giờ hiện tại và ca qua đêm (+1).'),
    ...addImg(path.join(SHOTS_DIR, '05_phan_ca_tuan_ca_dem.png'), 'Hình 4.6. Lịch phân ca tuần có ca tối qua đêm (22:00–06:00) và bảng kiểm soát định biên nhân sự.'),
    ...addImg(path.join(SHOTS_DIR, '06_cham_cong_ngay.png'), 'Hình 4.7. Chấm công theo ngày (kèm nút Vào ngay / Ra ngay cho ca hôm nay) với kết quả tự động Đúng giờ, Nghỉ có phép, Tăng ca.'),
    ...addImg(path.join(SHOTS_DIR, '19_cham_cong_tong_hop_thang.png'), 'Hình 4.8. Màn hình Tổng hợp chấm công tháng 10/2026 (tab thứ 2 trong cụm 3 tab Chấm công) với KPI và bảng chi tiết.'),
    ...addImg(path.join(SHOTS_DIR, '07_bang_luong_10_2026.png'), 'Hình 4.9. Bảng lương tháng 10/2026: 39 nhân viên, tổng thực lĩnh 288.061.412 đ (khớp 0 đ sai lệch so với WinForms).'),
    ...addImg(path.join(SHOTS_DIR, '08_phieu_luong_xslt_html.png'), 'Hình 4.10. Phiếu lương NV026 (Nguyễn Đức Khoa) kết xuất HTML bằng XSLT (PhieuLuong.xslt).'),
    ...addImg(path.join(SHOTS_DIR, '09_xml_crud_calam_loi_xsd.png'), 'Hình 4.11. Sửa trực tiếp CaLam.xml bằng LINQ to XML — nhập giờ sai 99:99 bị CaLam.xsd chặn lưu ngay.'),
    ...addImg(path.join(SHOTS_DIR, '20_xml_xem_sua_33_tep_loi_xsd.png'), 'Hình 4.12. Trình xem 34 tệp hệ thống (8 XML · 9 XSD · 8 DTD · 9 XSLT) & sửa trực tiếp BoPhan.xml bị XSD chặn kèm bảng lỗi Dòng/Cột.'),
    ...addImg(path.join(SHOTS_DIR, '10_xml_nhap_sql_ket_qua.png'), 'Hình 4.13. Nhập nhân viên từ file XML vào SQL Server báo Thêm mới: 1, Cập nhật: 0, Bỏ qua/Lỗi: 1.'),
    ...addImg(path.join(SHOTS_DIR, '11_xml_xpath_xsd_dtd.png'), 'Hình 4.14. Thực thi biểu thức XPath 1.0 tìm ca qua đêm trên CaLam.xml và kiểm tra lược đồ XSD/DTD.'),
    ...addImg(path.join(SHOTS_DIR, '12_dong_bo_2_csdl_lan1_nv201.png'), 'Hình 4.15. Đồng bộ 2 CSDL SQL Server Lần 1: xác minh NV201 – Phan Nhật Minh khớp 3/3 nơi (Nguồn SQL | XML trung gian | Đích SQL).'),
    ...addImg(path.join(SHOTS_DIR, '13_dong_bo_2_csdl_lan2_phat_hien_trung.png'), 'Hình 4.16. Chạy đồng bộ Lần 2: tự động phát hiện trùng 6/6 bản ghi ở CSDL đích và bỏ qua không chèn lặp.'),
    ...addImg(path.join(SHOTS_DIR, '14_dong_bo_mat_ket_noi_sql.png'), 'Hình 4.17. Trạng thái mất kết nối SQL Server Chi nhánh: cảnh báo đỏ rõ ràng, không báo thành công giả.'),
    ...(nv201Snippet ? codeBox(nv201Snippet, 'Đoạn mã 4.2. Trích lục phần tử <NhanVien MaNV="NV201"> trong tệp XML trung gian DongBo_TrungGian_NV201.xml.') : []),
    ...addImg(path.join(SHOTS_DIR, '15_trang_thai_rong_empty_state.png'), 'Hình 4.18. Trạng thái rỗng (Empty state) thân thiện khi tìm kiếm không có nhân viên phù hợp.'),
    ...addImg(path.join(SHOTS_DIR, '16_tu_choi_truy_cap_403.png'), 'Hình 4.19. Kiểm tra phân quyền máy chủ: tài khoản Kế toán vào /NhanVien bị chặn HTTP 403.'),
    ...addImg(path.join(SHOTS_DIR, '17_giao_dien_dien_thoai_mobile.png'), 'Hình 4.20. Giao diện Responsive trên màn hình điện thoại (390×844) có menu trượt và bảng cuộn ngang.', 250),

    h2(`4.4. Kết quả kiểm thử tự động (${testData.SoDat} / ${testData.TongKichBan} kịch bản ĐẠT)`),
    p(`Bộ kiểm thử tự động QuanLyNhanVienNhaHang.Web\\tests\\ChayKiemThuWeb.ps1 khởi chạy Web thực tế kết hợp LocalDB cô lập qua HTTP Client (chạy lúc ${testData.ThoiDiemChay}). Kết quả: ${testData.SoDat} / ${testData.TongKichBan} kịch bản ĐẠT (${testData.SoKhongDat} không đạt), bao gồm cả 30 tình huống gốc WinForms (TC01–TC30) và 13 tình huống chuyên biệt Web & XML nâng cao (WEB01–WEB13).`, { indent: true }),
    ...makeTable(
      ['Mã', 'Mô tả kịch bản kiểm thử', 'Kết quả mong đợi', 'Kết quả', 'TG (ms)', 'Ghi chú thực tế'],
      testData.ChiTiet.map((x) => [x.Ma, x.MoTa, x.MongDoi, x.KetQua, String(x.ThoiGianMs), x.GhiChu || '—']),
      [0.8, 2.7, 2.5, 0.8, 0.8, 1.6],
      ['center', 'left', 'left', 'center', 'right', 'left']
    )
  );

  // ---- CHƯƠNG 5 ----
  thanBai.push(
    h1('CHƯƠNG 5. KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN', true),
    h2('5.1. Đánh giá đối chiếu trước và sau nâng cấp'),
    ...makeTable(
      ['Tiêu chí đánh giá', 'Bản WinForms gốc (.NET 4.8)', 'Bản hoàn thiện song song Web MVC (.NET 10)'],
      [
        ['Môi trường chạy & đa người dùng', 'Đơn máy desktop, 1 phiên đăng nhập tại một thời điểm', 'Trình duyệt Web đa người dùng đồng thời, Cookie Auth độc lập + khóa đồng thời phân ca'],
        ['Lưu trữ dữ liệu & Giao dịch', 'Chỉ 8 file XML trên đĩa, giới hạn khi dữ liệu nhiều năm', 'SQL Server ADO.NET (2 CSDL 11 bảng, SqlBulkCopy, SERIALIZABLE) đồng bộ 2 chiều với 8 XML + XSD'],
        ['Kỹ thuật XML học phần', 'DOM, XSD, DTD, XPath, LINQ to XML, XSLT, công cụ 34 tệp', 'Đầy đủ kỹ thuật cũ + Sửa trực tiếp CaLam.xml + Trình sửa 34 tệp XSD dòng/cột + Nhập/Xuất XML lọc + FOR XML AUTO + DataSet.ReadXml + Đồng bộ 2 SQL qua XML'],
        ['Tìm kiếm & Chấm công / Ca làm', 'Live Search WinForms, Biểu đồ 24h, Chấm công 3 tab + Vào/Ra nhanh', 'Đầy đủ cả Live Search AJAX không reload, Biểu đồ 24h ca đêm, Chấm công 3 tab + Vào/Ra ngay + Giao diện Mobile 390×844'],
        ['Độ phủ kiểm thử tự động', '30 / 30 tình huống nghiệp vụ (WinForms BUS/XML)', '43 / 43 kịch bản end-to-end qua HTTP thật + LocalDB + Edge CDP + Video Demo HD']
      ],
      [2.2, 3.3, 3.7]
    ),
    h2('5.2. Kết quả đạt được, hạn chế và hướng phát triển'),
    bullet('Kết quả nổi bật', 'Hoàn thành đồng thời cả phiên bản WinForms gốc không lỗi lẫn ứng dụng Web ASP.NET Core MVC hoàn chỉnh 100% chức năng nghiệp vụ và kỹ thuật XML, kèm bảng phân công công bằng cho 3 thành viên (33,34% / 33,33% / 33,33%) và kho mã nguồn chuẩn hóa trên GitHub.'),
    bullet('Hạn chế hiện có', 'Chưa tính thuế thu nhập cá nhân lũy tiến, chưa kết nối phần cứng máy chấm công vân tay/khuôn mặt theo thời gian thực; cờ giả lập mất kết nối SQL Server trên trang Đồng bộ lưu trong bộ nhớ ứng dụng để kiểm thử an toàn.'),
    bullet('Hướng phát triển', 'Kết nối thiết bị chấm công QR/GPS qua API REST, bổ sung quy trình duyệt đơn nghỉ phép trực tuyến, tích hợp phần mềm bán hàng (POS) để gợi ý định biên ca theo doanh thu khung giờ.'),

    h1('TÀI LIỆU THAM KHẢO', true),
    p('[1] W3C, Extensible Markup Language (XML) 1.0 (Fifth Edition), W3C Recommendation, 2008.', { after: 65 }),
    p('[2] W3C, XML Schema Part 1: Structures & Part 2: Datatypes (Second Edition), W3C Recommendation, 2004.', { after: 65 }),
    p('[3] W3C, XML Path Language (XPath) Version 1.0 & XSL Transformations (XSLT) Version 1.0, W3C Recommendation, 1999.', { after: 65 }),
    p('[4] Microsoft Learn, ASP.NET Core MVC & System.Xml (XmlDocument, XmlReader, XmlSchemaSet, XslCompiledTransform, LINQ to XML), .NET 10 Documentation.', { after: 65 }),
    p('[5] Microsoft Learn, Microsoft.Data.SqlClient, SqlBulkCopy & FOR XML AUTO in SQL Server, 2025.', { after: 65 }),
    p('[6] Quốc hội, Bộ luật Lao động số 45/2019/QH14 (2019) & Luật Bảo hiểm xã hội số 41/2024/QH15 (2024).', { after: 65 }),
    p('[7] Chính phủ, Nghị định 293/2025/NĐ-CP quy định mức lương tối thiểu vùng, 2025.', { after: 140 }),

    h1('PHỤ LỤC', true),
    h2('Phụ lục A. Hướng dẫn cài đặt, cấu hình và chạy bằng F5 trong Visual Studio'),
    bullet('Môi trường yêu cầu', 'Windows 10/11, Visual Studio 2022/2026 (.NET desktop development + ASP.NET and web development), .NET 10 SDK và SQL Server Express LocalDB ((localdb)\\MSSQLLocalDB).'),
    bullet('Khởi chạy Web (Khuyến nghị)', 'Mở QuanLyNhanVienNhaHang.sln → chuột phải QuanLyNhanVienNhaHang.Web → Set as Startup Project → chọn hồ sơ http → nhấn F5 (tự tạo App_Data\\, gắn 2 CSDL LocalDB và mở http://localhost:5188).'),
    bullet('Tài khoản thử nghiệm', 'Quản trị: admin / admin123 · Quản lý: quanly / quanly123 · Kế toán: ketoan / ketoan123.'),
    bullet('Chạy bộ kiểm thử tự động', 'powershell -ExecutionPolicy Bypass -File QuanLyNhanVienNhaHang.Web\\tests\\ChayKiemThuWeb.ps1 (43 kịch bản HTTP + SQL cô lập).'),

    h2('Phụ lục B. Danh sách 34 tệp XML / XSD / DTD / XSLT của hệ thống'),
    ...makeTable(
      ['Nhóm tệp', 'Số lượng', 'Danh sách chi tiết trong App_Data\\'],
      [
        ['Dữ liệu XML (cho phép sửa)', '8', 'NhanVien.xml, BoPhan.xml, CaLam.xml, PhanCa.xml, ChamCong.xml, Luong.xml, TaiKhoan.xml, CauHinh.xml'],
        ['Lược đồ XSD', '9', 'KieuChung.xsd + NhanVien.xsd, BoPhan.xsd, CaLam.xsd, PhanCa.xsd, ChamCong.xsd, Luong.xsd, TaiKhoan.xsd, CauHinh.xsd'],
        ['Khuôn dạng DTD', '8', 'NhanVien.dtd, BoPhan.dtd, CaLam.dtd, PhanCa.dtd, ChamCong.dtd, Luong.dtd, TaiKhoan.dtd, CauHinh.dtd'],
        ['Biểu định kiểu XSLT', '9', 'KieuChung.xslt, PhieuLuong.xslt, BangLuong.xslt, DanhSachNhanVien.xslt, BangChamCong.xslt, LichPhanCa.xslt, BangLuongExcel.xslt, DanhSachNhanVienExcel.xslt, BaoCaoNhanSuPhanCap.xslt']
      ],
      [2.2, 1.0, 5.9],
      ['left', 'center', 'left']
    ),

    h2('Phụ lục C. Toàn văn lược đồ Schemas/NhanVien.xsd'),
    ...codeBox(nhatKyXsdNv, 'Đoạn mã PL.1. Toàn văn tệp Schemas/NhanVien.xsd với khóa chính @MaNV và ràng buộc duy nhất CCCD, Số điện thoại.')
  );

  const doc = new Document({
    creator: 'Trần Thanh Tài · Nguyễn Thiện Tới · Trần Công Sơn (UTE Đà Nẵng)',
    title: 'Báo cáo Học phần Công nghệ XML - Quản lý Nhân viên Nhà hàng Sen Vàng (Web MVC)',
    features: { updateFields: true },
    styles: {
      default: { document: { run: { font: FONT, size: 26 }, paragraph: { spacing: { line: 300 } } } },
      paragraphStyles: [
        { id: 'Heading1', name: 'Heading 1', basedOn: 'Normal', next: 'Normal', quickFormat: true,
          run: { font: FONT, size: 30, bold: true, color: MAU_UTE },
          paragraph: { outlineLevel: 0 } },
        { id: 'Heading2', name: 'Heading 2', basedOn: 'Normal', next: 'Normal', quickFormat: true,
          run: { font: FONT, size: 26, bold: true, color: MAU_CAM },
          paragraph: { outlineLevel: 1 } },
        { id: 'Heading3', name: 'Heading 3', basedOn: 'Normal', next: 'Normal', quickFormat: true,
          run: { font: FONT, size: 24, bold: true, italics: true, color: '0F172A' },
          paragraph: { outlineLevel: 2 } }
      ]
    },
    sections: [
      {
        properties: {
          page: {
            size: { width: 11906, height: 16838 },
            margin: { top: 1134, bottom: 1134, left: 1580, right: 1146 },
            borders: {
              pageBorders: { display: PageBorderDisplay.ALL_PAGES, offsetFrom: PageBorderOffsetFrom.TEXT },
              pageBorderTop: { style: BorderStyle.THICK_THIN_MEDIUM_GAP, size: 24, color: MAU_UTE, space: 24 },
              pageBorderBottom: { style: BorderStyle.THIN_THICK_MEDIUM_GAP, size: 24, color: MAU_UTE, space: 24 },
              pageBorderLeft: { style: BorderStyle.THICK_THIN_MEDIUM_GAP, size: 24, color: MAU_UTE, space: 24 },
              pageBorderRight: { style: BorderStyle.THIN_THICK_MEDIUM_GAP, size: 24, color: MAU_UTE, space: 24 }
            }
          }
        },
        children: trangBia
      },
      {
        properties: {
          page: {
            size: { width: 11906, height: 16838 },
            margin: { top: 1134, bottom: 1134, left: 1580, right: 1146 },
            pageNumbers: { start: 1, formatType: NumberFormat.LOWER_ROMAN }
          }
        },
        footers: {
          default: new Footer({
            children: [new Paragraph({
              alignment: AlignmentType.CENTER,
              children: [new TextRun({ children: [PageNumber.CURRENT], font: FONT, size: 22, color: '64748B' })]
            })]
          })
        },
        children: phanDau
      },
      {
        properties: {
          page: {
            size: { width: 11906, height: 16838 },
            margin: { top: 1134, bottom: 1134, left: 1580, right: 1146, header: 567, footer: 567 },
            pageNumbers: { start: 1, formatType: NumberFormat.DECIMAL }
          }
        },
        headers: {
          default: new Header({
            children: [new Paragraph({
              alignment: AlignmentType.RIGHT,
              border: { bottom: { style: BorderStyle.SINGLE, size: 4, color: 'A6A6A6', space: 2 } },
              children: [new TextRun({
                text: 'Học phần Công nghệ XML (126CNX01_CS2_304) · Trần Thanh Tài – Nguyễn Thiện Tới – Trần Công Sơn',
                font: FONT, size: 19, italics: true, color: '64748B'
              })]
            })]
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
        children: thanBai
      }
    ]
  });

  const buffer = await Packer.toBuffer(doc);
  const docsBackup = path.join(__dirname, 'BaoCao_NopCuoiKy_UTE_Chuan.docx');
  fs.writeFileSync(docsBackup, buffer);
  try {
    fs.writeFileSync(OUT_DOCX, buffer);
    console.log('Đã xuất báo cáo nộp cuối kỳ chuẩn UTE:', OUT_DOCX, `(${buffer.length} bytes)`);
  } catch (err) {
    if (err && (err.code === 'EBUSY' || err.code === 'EPERM')) {
      const altOut = path.join(OUT_DIR, 'BaoCao_NopCuoiKy_QuanLyNhanVienNhaHang_Web_UTE_MoiNhat.docx');
      fs.writeFileSync(altOut, buffer);
      console.warn('Tệp cũ đang mở trong Word nên đã xuất bản mới:', altOut, `(${buffer.length} bytes)`);
    } else {
      throw err;
    }
  }
}

run().catch((err) => {
  console.error(err);
  process.exit(1);
});
