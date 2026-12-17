'use strict';

const fs = require('fs');
const path = require('path');

const WEB_ROOT = path.resolve(__dirname, '..');
const SLN_ROOT = path.resolve(WEB_ROOT, '..');
const DOCX_PKG = path.join(SLN_ROOT, 'docs', 'bao-cao-src', 'node_modules', 'docx');
const {
  Document, Packer, Paragraph, TextRun, AlignmentType,
  Table, TableRow, TableCell, WidthType, BorderStyle, ShadingType,
  VerticalAlign, TableLayoutType
} = require(DOCX_PKG);

const OUT_DIR = path.join(WEB_ROOT, 'GoiNopBaiCuoiKy');
const OUT_DOCX = path.join(OUT_DIR, 'PhanCongNhiemVu_InKhiBaoCao_QuanLyNhanVienNhaHang.docx');
const FONT = 'Times New Roman';
const PAGE_W = 9460;

fs.mkdirSync(OUT_DIR, { recursive: true });

function pLine(text, opts = {}) {
  return new Paragraph({
    alignment: opts.center ? AlignmentType.CENTER : opts.right ? AlignmentType.RIGHT : AlignmentType.LEFT,
    spacing: { before: opts.before || 0, after: opts.after !== undefined ? opts.after : 70, line: opts.line || 280 },
    children: [
      new TextRun({
        text,
        font: FONT,
        size: (opts.size || 12) * 2,
        bold: !!opts.bold,
        italics: !!opts.italic,
        color: opts.color || '000000'
      })
    ]
  });
}

function makeTaskCell(lines, width, opts = {}) {
  const paragraphs = lines.map((line, idx) => new Paragraph({
    alignment: opts.center ? AlignmentType.CENTER : AlignmentType.LEFT,
    spacing: { before: 0, after: idx < lines.length - 1 ? 48 : 0, line: 250 },
    children: [
      new TextRun({
        text: line,
        font: FONT,
        size: (opts.size || 11) * 2,
        bold: !!opts.bold,
        color: opts.color || '000000'
      })
    ]
  }));

  return new TableCell({
    width: { size: width, type: WidthType.DXA },
    margins: { top: 80, bottom: 80, left: 100, right: 100 },
    verticalAlign: opts.header ? VerticalAlign.CENTER : VerticalAlign.TOP,
    shading: opts.header ? { type: ShadingType.CLEAR, color: 'auto', fill: 'E2E8F0' } : undefined,
    children: paragraphs
  });
}

async function run() {
  const colWidths = [1350, 1650, 2160, 4300];
  const border = { style: BorderStyle.SINGLE, size: 6, color: '334155' };

  const headers = ['MSSV', 'Họ tên', 'Email + Điện thoại', 'Số chức năng thực hiện'];
  const members = [
    {
      mssv: '23115053122139',
      hoTen: 'Trần Thanh Tài\n(Nhóm trưởng – 33,34%)',
      contact: 'trantai25092005@gmail.com\n[Điền SĐT liên hệ]',
      tasks: [
        '• Thiết kế kiến trúc Solution song song (WinForms .NET 4.8 + ASP.NET Core MVC .NET 10) & tầng kết nối SQL Server ADO.NET 2 CSDL (Primary & BranchSync, tự mở rộng dữ liệu mẫu đến ngày hiện tại).',
        '• Phân hệ Quản lý Nhân viên & Bộ phận: CRUD kiểm tra CCCD/SĐT/tuổi ≥ 15/lương tối thiểu vùng, chuẩn hóa họ tên, Live Search AJAX tiếng Việt không dấu (/NhanVien/TimKiemNhanh), xuất XML lọc (LINQ to XML), HTML/Excel.',
        '• Phân hệ Tiền lương & Báo cáo XSLT: Tính lương khớp chuẩn 10/2026 (39 NV – 288.061.412 đ), vòng đời Tạm tính → Đã chốt → Đã thanh toán, khóa chấm công sau chốt, Phiếu lương & Bảng lương XSLT/SpreadsheetML.',
        '• Quản lý kho GitHub (main & final-web-xml-hoan-thien), đóng gói sản phẩm nộp cuối kỳ & quay Video Demo HD thực tế.'
      ]
    },
    {
      mssv: '23115141122125',
      hoTen: 'Nguyễn Thiện Tới\n(Thành viên – 33,33%)',
      contact: '[Điền Email sinh viên]\n[Điền SĐT liên hệ]',
      tasks: [
        '• Phân tích thiết kế hệ thống, mô hình dữ liệu 8 tệp XML, 9 lược đồ XSD (KieuChung, xs:key, xs:unique), 8 tệp DTD đối chiếu và bộ 9 mẫu XSLT.',
        '• Phân hệ Ca làm: thiết kế Biểu đồ trục thời gian 24 giờ hỗ trợ ca tối qua đêm (+1) và CRUD định biên/hệ số ca.',
        '• Phân hệ Phân ca tuần & Phân ca hàng loạt: triển khai đủ 7 quy tắc đặc thù nhà hàng, khóa đồng thời SemaphoreSlim + giao dịch SQL SERIALIZABLE WITH (UPDLOCK, HOLDLOCK) chống phân vượt định biên.',
        '• Phân hệ Chấm công 3 tab (Theo ngày kèm nút Vào ngay/Ra ngay + tính đi muộn/về sớm/tăng ca 0,5h; Tổng hợp tháng; Bảng công tháng ký hiệu X/M/S/MS/P/K) & biên soạn Chương 1–3 báo cáo UTE.'
      ]
    },
    {
      mssv: '2415053122133',
      hoTen: 'Trần Công Sơn\n(Thành viên – 33,33%)',
      contact: '[Điền Email sinh viên]\n[Điền SĐT liên hệ]',
      tasks: [
        '• Trung tâm Công nghệ XML: XmlMirrorService (ghi nguyên tử .bak, chống XXE), CRUD trực tiếp CaLam.xml (LINQ to XML + XSD), Trình xem 34 tệp & sửa trực tiếp 8 XML dữ liệu kiểm tra XSD kèm Dòng/Cột + hoàn tác SQL khi lỗi khóa ngoại.',
        '• Nhập XML → SQL & Live Search preview (/Xml/LocSqlNhanh), 20 mẫu XPath 1.0 + Whitelist chặn Path Traversal, FOR XML AUTO (ExecuteXmlReader), DataSet.ReadXml & Đồng bộ 2 CSDL SQL qua XML (hậu kiểm 3 nơi, phát hiện trùng lần 2, giả lập mất kết nối SQL).',
        '• Phân hệ Thống kê tổng hợp (LINQ to XML), Quản trị hệ thống (Cookie Auth đa phiên, phân quyền máy chủ [YeuCauQuyen] HTTP 403, Sao lưu/Phục hồi .ZIP) & giao diện Responsive (Laptop & Mobile 390×844).',
        '• Xây dựng & chạy bộ kiểm thử tự động 43/43 kịch bản (ChayKiemThuWeb.ps1), chụp 20 ảnh minh chứng thực tế & biên soạn Chương 4–5 báo cáo UTE.'
      ]
    }
  ];

  const tableRows = [
    new TableRow({
      tableHeader: true,
      children: headers.map((h, i) => makeTaskCell([h], colWidths[i], { header: true, bold: true, center: true, size: 11 }))
    }),
    ...members.map((m) => new TableRow({
      cantSplit: true,
      children: [
        makeTaskCell([m.mssv], colWidths[0], { center: true, size: 10 }),
        makeTaskCell(m.hoTen.split('\n'), colWidths[1], { bold: true, size: 10 }),
        makeTaskCell(m.contact.split('\n'), colWidths[2], { size: 9.5 }),
        makeTaskCell(m.tasks, colWidths[3], { size: 9.5 })
      ]
    }))
  ];

  const doc = new Document({
    creator: 'Trần Thanh Tài, Nguyễn Thiện Tới & Trần Công Sơn - UTE Đà Nẵng',
    title: 'Bảng phân công nhiệm vụ - Học phần Công nghệ XML (126CNX01_CS2_304)',
    sections: [{
      properties: {
        page: {
          margin: { top: 720, bottom: 720, left: 900, right: 900 }
        }
      },
      children: [
        pLine('ĐẠI HỌC ĐÀ NẴNG · TRƯỜNG ĐẠI HỌC SƯ PHẠM KỸ THUẬT · KHOA CÔNG NGHỆ SỐ', { center: true, bold: true, size: 11.5, color: '1E3A8A', after: 35 }),
        pLine('BÁO CÁO BÀI TẬP LỚN HỌC PHẦN CÔNG NGHỆ XML (LỚP: 126CNX01_CS2_304 · GVHD: Lê Quân)', { center: true, bold: true, size: 13, after: 45 }),
        pLine('Xây dựng Hệ thống Quản lý Nhân viên Nhà hàng quy mô vừa và nhỏ (Phiên bản nâng cấp Web ASP.NET Core MVC + SQL Server ADO.NET + XML)', { center: true, bold: true, size: 11.5, after: 120 }),

        pLine('Nhóm sinh viên thực hiện (chia đều 3 thành viên: 33,34% / 33,33% / 33,33%):', { bold: true, size: 11, after: 40 }),
        pLine('1. Trần Thanh Tài – MSSV: 23115053122139 (Nhóm trưởng · Tỉ lệ đóng góp: 33,34%)', { size: 11, after: 25 }),
        pLine('2. Nguyễn Thiện Tới – MSSV: 23115141122125 (Thành viên · Tỉ lệ đóng góp: 33,33%)', { size: 11, after: 25 }),
        pLine('3. Trần Công Sơn – MSSV: 2415053122133 (Thành viên · Tỉ lệ đóng góp: 33,33%)', { size: 11, after: 55 }),
        pLine('(Lưu ý trước khi in: Vui lòng bổ sung Email và SĐT của từng thành viên tại cột Liên hệ nếu cần.)', { italic: true, size: 9.5, color: '475569', after: 100 }),

        pLine('BẢNG TỔNG HỢP CHỨC NĂNG ĐÃ THỰC HIỆN', { center: true, bold: true, size: 12, after: 80 }),

        new Table({
          width: { size: PAGE_W, type: WidthType.DXA },
          columnWidths: colWidths,
          layout: TableLayoutType.FIXED,
          borders: { top: border, bottom: border, left: border, right: border, insideHorizontal: border, insideVertical: border },
          rows: tableRows
        }),

        pLine('', { after: 80 }),
        pLine('Tổng tỉ lệ phân công: 33,34% + 33,33% + 33,33% = 100%. Kết quả kiểm thử tự động: 43/43 kịch bản ĐẠT · Repo GitHub: https://github.com/trantai2509/126CNX01-Baocaocuoiky', { italic: true, size: 10, after: 120 }),

        new Table({
          width: { size: PAGE_W, type: WidthType.DXA },
          columnWidths: [4730, 4730],
          layout: TableLayoutType.FIXED,
          borders: {
            top: { style: BorderStyle.NONE },
            bottom: { style: BorderStyle.NONE },
            left: { style: BorderStyle.NONE },
            right: { style: BorderStyle.NONE },
            insideHorizontal: { style: BorderStyle.NONE },
            insideVertical: { style: BorderStyle.NONE }
          },
          rows: [
            new TableRow({
              children: [
                new TableCell({
                  width: { size: 4730, type: WidthType.DXA },
                  children: [
                    pLine('Giảng viên chấm thi / hướng dẫn', { center: true, bold: true, size: 11, after: 35 }),
                    pLine('(ThS. Lê Quân — Ký và ghi rõ họ tên)', { center: true, italic: true, size: 10, color: '475569' })
                  ]
                }),
                new TableCell({
                  width: { size: 4730, type: WidthType.DXA },
                  children: [
                    pLine('Đà Nẵng, ngày ..... tháng 12 năm 2026', { center: true, italic: true, size: 10.5, after: 35 }),
                    pLine('Đại diện nhóm thực hiện', { center: true, bold: true, size: 11, after: 35 }),
                    pLine('(Trần Thanh Tài · Nguyễn Thiện Tới · Trần Công Sơn)', { center: true, italic: true, size: 10, color: '475569' })
                  ]
                })
              ]
            })
          ]
        })
      ]
    }]
  });

  const buffer = await Packer.toBuffer(doc);
  const docsBackup = path.join(__dirname, 'PhanCongNhiemVu_UTE_3ThanhVien.docx');
  fs.writeFileSync(docsBackup, buffer);
  try {
    fs.writeFileSync(OUT_DOCX, buffer);
    console.log('Đã xuất bảng phân công UTE 3 thành viên:', OUT_DOCX, `(${buffer.length} bytes)`);
  } catch (err) {
    if (err && (err.code === 'EBUSY' || err.code === 'EPERM')) {
      const altOut = path.join(OUT_DIR, 'PhanCongNhiemVu_InKhiBaoCao_UTE_3ThanhVien_MoiNhat.docx');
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
