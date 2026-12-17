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
      hoTen: 'Trần Thanh Tài\n(Nhóm trưởng – 50%)',
      contact: 'trantai25092005@gmail.com\n[Điền SĐT liên hệ]',
      tasks: [
        '• Thiết kế kiến trúc Solution song song (WinForms .NET 4.8 + ASP.NET Core MVC .NET 10) & tầng kết nối SQL Server ADO.NET 2 CSDL (Primary & BranchSync, tự mở rộng dữ liệu đến ngày hiện tại).',
        '• Phân hệ Quản lý Nhân viên & Bộ phận: CRUD kiểm tra CCCD/SĐT/tuổi ≥ 15/lương vùng, chuẩn hóa họ tên, Live Search AJAX tiếng Việt không dấu (/NhanVien/TimKiemNhanh), xuất danh sách đang lọc XML/HTML/Excel.',
        '• Phân hệ Tiền lương & Báo cáo XSLT: Tính lương (khớp chuẩn 10/2026: 39 NV – 288.061.412 đ), vòng đời Tạm tính → Đã chốt → Đã thanh toán, khóa dữ liệu sau chốt, Phiếu lương & Bảng lương XSLT/SpreadsheetML.',
        '• Quản trị hệ thống, Cookie Auth đa phiên, phân quyền máy chủ [YeuCauQuyen] HTTP 403, Sao lưu/Phục hồi .ZIP, thiết kế giao diện Razor Responsive (Laptop & Mobile 390×844), cấu hình GitHub & quay Video Demo HD.'
      ]
    },
    {
      mssv: '23115141122125',
      hoTen: 'Nguyễn Thiện Tới\n(Thành viên – 50%)',
      contact: '[Điền Email sinh viên]\n[Điền SĐT liên hệ]',
      tasks: [
        '• Phân tích thiết kế hệ thống, mô hình dữ liệu 8 tệp XML, 9 lược đồ XSD (KieuChung, xs:key, xs:unique), 8 tệp DTD đối chiếu và bộ 8 mẫu XSLT.',
        '• Phân hệ Ca làm (biểu đồ trục thời gian 24h hỗ trợ ca qua đêm +1) & Phân ca tuần/hàng loạt 7 quy tắc nhà hàng, khóa đồng thời SemaphoreSlim + SQL SERIALIZABLE chống vượt định biên.',
        '• Phân hệ Chấm công 3 tab: Chấm công theo ngày (tính đi muộn/về sớm/tăng ca 0,5h + nút bấm nhanh Vào ngay/Ra ngay), Tổng hợp công tháng và Bảng công tháng ký hiệu.',
        '• Trung tâm Kỹ thuật XML: XmlMirrorService, CRUD trực tiếp CaLam.xml (LINQ to XML + XSD), Trình xem 34 tệp & sửa trực tiếp kiểm tra XSD kèm dòng/cột, Nhập XML → SQL + Live Search preview, 20 mẫu XPath 1.0 + Whitelist chống Path Traversal/XXE, FOR XML AUTO, DataSet.ReadXml, Đồng bộ 2 CSDL SQL qua XML trung gian, Thống kê LINQ to XML, bộ kiểm thử tự động 43/43 & biên soạn báo cáo học thuật UTE.'
      ]
    }
  ];

  const tableRows = [
    new TableRow({
      tableHeader: true,
      children: headers.map((h, i) => makeTaskCell([h], colWidths[i], { header: true, bold: true, center: true, size: 11.5 }))
    }),
    ...members.map((m) => new TableRow({
      cantSplit: true,
      children: [
        makeTaskCell([m.mssv], colWidths[0], { center: true, size: 11 }),
        makeTaskCell(m.hoTen.split('\n'), colWidths[1], { bold: true, size: 11 }),
        makeTaskCell(m.contact.split('\n'), colWidths[2], { size: 10.5 }),
        makeTaskCell(m.tasks, colWidths[3], { size: 10.5 })
      ]
    }))
  ];

  const doc = new Document({
    creator: 'Trần Thanh Tài & Nguyễn Thiện Tới - UTE Đà Nẵng',
    title: 'Bảng phân công nhiệm vụ - Học phần Công nghệ XML (126CNX01_CS2_304)',
    sections: [{
      properties: {
        page: {
          margin: { top: 850, bottom: 850, left: 980, right: 980 }
        }
      },
      children: [
        pLine('ĐẠI HỌC ĐÀ NẴNG · TRƯỜNG ĐẠI HỌC SƯ PHẠM KỸ THUẬT · KHOA CÔNG NGHỆ SỐ', { center: true, bold: true, size: 11.5, color: '1E3A8A', after: 40 }),
        pLine('BÁO CÁO BÀI TẬP LỚN HỌC PHẦN CÔNG NGHỆ XML (LỚP: 126CNX01_CS2_304)', { center: true, bold: true, size: 13.5, after: 50 }),
        pLine('Xây dựng Hệ thống Quản lý Nhân viên Nhà hàng quy mô vừa và nhỏ (Phiên bản nâng cấp Web ASP.NET Core MVC + SQL Server ADO.NET + XML)', { center: true, bold: true, size: 12, after: 150 }),

        pLine('Nhóm sinh viên thực hiện (chia đều 50% / 50%):', { bold: true, size: 11.5, after: 50 }),
        pLine('1. Trần Thanh Tài – MSSV: 23115053122139 (Nhóm trưởng · Tỉ lệ đóng góp: 50%)', { size: 11.5, after: 35 }),
        pLine('2. Nguyễn Thiện Tới – MSSV: 23115141122125 (Thành viên · Tỉ lệ đóng góp: 50%)', { size: 11.5, after: 70 }),
        pLine('(Lưu ý trước khi in: Vui lòng bổ sung số điện thoại và email của Nguyễn Thiện Tới tại cột Liên hệ nếu cần.)', { italic: true, size: 10, color: '475569', after: 130 }),

        pLine('BẢNG TỔNG HỢP CHỨC NĂNG ĐÃ THỰC HIỆN', { center: true, bold: true, size: 12.5, after: 100 }),

        new Table({
          width: { size: PAGE_W, type: WidthType.DXA },
          columnWidths: colWidths,
          layout: TableLayoutType.FIXED,
          borders: { top: border, bottom: border, left: border, right: border, insideHorizontal: border, insideVertical: border },
          rows: tableRows
        }),

        pLine('', { after: 110 }),
        pLine('Tổng tỉ lệ phân công: 50% + 50% = 100%. Kết quả kiểm thử tự động: 43/43 kịch bản ĐẠT · Repo GitHub: https://github.com/trantai2509/126CNX01-Baocaocuoiky', { italic: true, size: 10.5, after: 150 }),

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
                    pLine('Giảng viên chấm thi / hướng dẫn', { center: true, bold: true, size: 11.5, after: 40 }),
                    pLine('(Ký và ghi rõ họ tên)', { center: true, italic: true, size: 10.5, color: '475569' })
                  ]
                }),
                new TableCell({
                  width: { size: 4730, type: WidthType.DXA },
                  children: [
                    pLine('Đà Nẵng, ngày ..... tháng 12 năm 2026', { center: true, italic: true, size: 11, after: 40 }),
                    pLine('Đại diện nhóm thực hiện', { center: true, bold: true, size: 11.5, after: 40 }),
                    pLine('(Trần Thanh Tài · Nguyễn Thiện Tới)', { center: true, italic: true, size: 10.5, color: '475569' })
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
  const docsBackup = path.join(__dirname, 'PhanCongNhiemVu_UTE_50_50.docx');
  fs.writeFileSync(docsBackup, buffer);
  try {
    fs.writeFileSync(OUT_DOCX, buffer);
    console.log('Đã xuất bảng phân công UTE 50/50:', OUT_DOCX, `(${buffer.length} bytes)`);
  } catch (err) {
    if (err && (err.code === 'EBUSY' || err.code === 'EPERM')) {
      const altOut = path.join(OUT_DIR, 'PhanCongNhiemVu_InKhiBaoCao_UTE_50_50_MoiNhat.docx');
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
