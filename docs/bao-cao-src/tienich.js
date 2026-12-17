// Bộ tiện ích dựng nội dung báo cáo.
// Nội dung các chương được viết dưới dạng "nút" (object thuần) để đánh số tự động:
//   chương, mục 1.1, 1.1.1, Hình/Bảng/Đoạn mã theo chương, và thay tham chiếu {{hinh:khoa}} trong văn bản.
// Cú pháp chữ trong đoạn văn: **đậm**, *nghiêng*, `mã`, {{hinh:khoa}} / {{bang:khoa}} / {{ma:khoa}}.
'use strict';
const fs = require('fs');
const path = require('path');

const ROOT = path.resolve(__dirname, '..', '..');

// ------------------------------------------------------------------ tạo nút
const h1 = (text) => ({ t: 'h1', text });
const h2 = (text) => ({ t: 'h2', text });
const h3 = (text) => ({ t: 'h3', text });
/** Tiêu đề cấp 1 không đánh số chương (Lời mở đầu, Tài liệu tham khảo, Phụ lục). */
const h1x = (text) => ({ t: 'h1', text, khongSo: true });
/** Tiêu đề cấp 2 không đánh số (dùng trong phụ lục). */
const h2x = (text) => ({ t: 'h2', text, khongSo: true });
/** Đoạn văn chuẩn (thụt đầu dòng, canh đều). opts: { canh: 'giua'|'trai'|'phai', khongThut: true, coChu: 12 } */
const p = (text, opts) => ({ t: 'p', text, opts: opts || {} });
/** Danh sách gạch đầu dòng; mỗi phần tử là chuỗi (hỗ trợ **đậm**...) hoặc [chuỗi, [mục con...]]. */
const ul = (items) => ({ t: 'ul', items });
/** Danh sách đánh số 1., 2., 3. */
const ol = (items) => ({ t: 'ol', items });
/** Hình: file tương đối với thư mục gốc dự án; rong = bề rộng (cm, tối đa 16). */
const hinh = (file, rong, chuThich, khoa) => ({ t: 'hinh', file, rong, chuThich, khoa });
/** Bảng: cot = tiêu đề cột, dong = mảng các hàng, rong = tỉ lệ bề rộng từng cột (tổng tùy ý). */
const bang = (cot, dong, rong, chuThich, khoa, opts) => ({ t: 'bang', cot, dong, rong, chuThich, khoa, opts: opts || {} });
/** Đoạn mã nguồn trong khung, có chú thích "Đoạn mã x.y. ...". */
const ma = (code, chuThich, khoa) => ({ t: 'ma', code, chuThich, khoa });
/** Khung ghi chú nổi bật (nền nhạt). */
const ghiChu = (text, tieuDe) => ({ t: 'ghichu', text, tieuDe });
/** Ngắt trang. */
const ngat = () => ({ t: 'ngat' });

// ------------------------------------------------------------------ đọc mã nguồn thật
/** Đọc nguyên file (đường dẫn tương đối thư mục gốc dự án). */
function docFile(rel) {
  return fs.readFileSync(path.join(ROOT, rel), 'utf8').replace(/^﻿/, '').replace(/\r\n/g, '\n');
}

/**
 * Trích một khối mã bắt đầu từ dòng chứa `batDau` đến dấu } (hoặc thẻ đóng) cân bằng.
 * Tự bỏ phần thụt lề chung. kemTruoc = số dòng chú thích /// phía trên cũng lấy kèm.
 */
function trichMa(rel, batDau, opts) {
  opts = opts || {};
  const lines = docFile(rel).split('\n');
  let i = lines.findIndex((l) => l.includes(batDau));
  if (i < 0) throw new Error('Không tìm thấy "' + batDau + '" trong ' + rel);
  let dau = i;
  if (opts.kemChuThich) {
    while (dau > 0 && /^\s*(\/\/\/|\[)/.test(lines[dau - 1])) dau--;
  }
  let ket = i;
  if (opts.soDong) {
    ket = Math.min(lines.length - 1, i + opts.soDong - 1);
  } else {
    let can = 0, daMo = false;
    for (let k = i; k < lines.length; k++) {
      for (const ch of lines[k]) {
        if (ch === '{') { can++; daMo = true; }
        else if (ch === '}') can--;
      }
      if (daMo && can <= 0) { ket = k; break; }
      if (!daMo && /;\s*$/.test(lines[k])) { ket = k; break; }
      ket = k;
    }
  }
  let khoi = lines.slice(dau, ket + 1);
  const thut = Math.min(...khoi.filter((l) => l.trim()).map((l) => l.match(/^\s*/)[0].length));
  khoi = khoi.map((l) => l.slice(thut));
  if (opts.toiDa && khoi.length > opts.toiDa) {
    khoi = khoi.slice(0, opts.toiDa).concat(['// ... (lược bớt)']);
  }
  return khoi.join('\n');
}

/** Lấy các dòng [tu, den] (đánh số từ 1) của một file. */
function trichDong(rel, tu, den) {
  const lines = docFile(rel).split('\n');
  return lines.slice(tu - 1, den).join('\n');
}

module.exports = { ROOT, h1, h2, h3, h1x, h2x, p, ul, ol, hinh, bang, ma, ghiChu, ngat, docFile, trichMa, trichDong };
