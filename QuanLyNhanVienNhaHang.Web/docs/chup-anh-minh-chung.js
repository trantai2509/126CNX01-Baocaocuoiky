'use strict';

const fs = require('fs');
const path = require('path');
const os = require('os');
const crypto = require('crypto');
const { spawn, execFileSync } = require('child_process');

const WEB_ROOT = path.resolve(__dirname, '..');
const OUT_DIR = path.join(__dirname, 'screenshots');
const BASE_URL = 'http://localhost:5188';
const CDP_PORT = 9229;
const EDGE_PATH = fs.existsSync('C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe')
  ? 'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe'
  : 'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe';

fs.mkdirSync(OUT_DIR, { recursive: true });

function sleep(ms) {
  return new Promise((r) => setTimeout(r, ms));
}

function getDbCatalogName(mdfPath) {
  const hex = crypto.createHash('md5').update(mdfPath.toLowerCase(), 'utf8').digest('hex').slice(0, 12);
  return (mdfPath.includes('BranchSync') ? 'QLNV_Web_B_' : 'QLNV_Web_P_') + hex;
}

function resetCleanAppData() {
  const appData = path.join(WEB_ROOT, 'App_Data');
  const pName = getDbCatalogName(path.join(appData, 'Database', 'QLNV_SenVang_Web_Primary.mdf'));
  const bName = getDbCatalogName(path.join(appData, 'Database', 'QLNV_SenVang_Web_BranchSync.mdf'));
  const sqlCmd = `
IF DB_ID('${pName}') IS NOT NULL BEGIN ALTER DATABASE [${pName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [${pName}]; END;
IF DB_ID('${bName}') IS NOT NULL BEGIN ALTER DATABASE [${bName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [${bName}]; END;
`;
  try {
    execFileSync('sqlcmd', ['-S', '(localdb)\\MSSQLLocalDB', '-E', '-b', '-Q', sqlCmd], { stdio: 'ignore' });
  } catch (_) {
    // sqlcmd không bắt buộc nếu chưa từng attach DB.
  }
  if (fs.existsSync(appData)) {
    fs.rmSync(appData, { recursive: true, force: true });
  }
}

async function waitForHttp(url, timeoutMs = 25000) {
  const deadline = Date.now() + timeoutMs;
  while (Date.now() < deadline) {
    try {
      const res = await fetch(url);
      if (res.ok) return true;
    } catch (_) { }
    await sleep(300);
  }
  throw new Error('Timeout chờ ' + url);
}

class CdpSession {
  constructor(wsUrl) {
    this.ws = new WebSocket(wsUrl);
    this.nextId = 1;
    this.pending = new Map();
    this.waiters = [];
    this.ready = new Promise((resolve, reject) => {
      this.ws.addEventListener('open', resolve);
      this.ws.addEventListener('error', reject);
    });
    this.ws.addEventListener('message', (evt) => {
      const msg = JSON.parse(evt.data.toString());
      if (msg.id) {
        const p = this.pending.get(msg.id);
        if (p) {
          this.pending.delete(msg.id);
          if (msg.error) p.reject(new Error(msg.error.message || JSON.stringify(msg.error)));
          else p.resolve(msg.result);
        }
      } else if (msg.method) {
        for (let i = this.waiters.length - 1; i >= 0; i--) {
          const w = this.waiters[i];
          if (w.method === msg.method) {
            this.waiters.splice(i, 1);
            w.resolve(msg.params);
          }
        }
      }
    });
  }

  async init() {
    await this.ready;
    await this.send('Page.enable');
    await this.send('Runtime.enable');
    await this.send('DOM.enable');
    await this.send('Emulation.setDeviceMetricsOverride', {
      width: 1440, height: 900, deviceScaleFactor: 1, mobile: false
    });
  }

  send(method, params = {}) {
    return new Promise((resolve, reject) => {
      const id = this.nextId++;
      this.pending.set(id, { resolve, reject });
      this.ws.send(JSON.stringify({ id, method, params }));
    });
  }

  waitEvent(method, timeoutMs = 15000) {
    return new Promise((resolve, reject) => {
      const timer = setTimeout(() => {
        const idx = this.waiters.findIndex((x) => x.resolve === wrappedResolve);
        if (idx >= 0) this.waiters.splice(idx, 1);
        reject(new Error('Timeout chờ sự kiện CDP: ' + method));
      }, timeoutMs);
      const wrappedResolve = (p) => { clearTimeout(timer); resolve(p); };
      this.waiters.push({ method, resolve: wrappedResolve });
    });
  }

  async goto(url) {
    const loadP = this.waitEvent('Page.loadEventFired');
    await this.send('Page.navigate', { url });
    await loadP;
    await this.eval('(async () => { if (document.fonts) await document.fonts.ready; })()');
    await sleep(300);
  }

  async eval(expression) {
    const r = await this.send('Runtime.evaluate', {
      expression,
      awaitPromise: true,
      returnByValue: true
    });
    if (r.exceptionDetails) {
      throw new Error('JS Error: ' + (r.exceptionDetails.text || JSON.stringify(r.exceptionDetails)));
    }
    return r.result ? r.result.value : undefined;
  }

  async clickAndWaitNav(selector) {
    const loadP = this.waitEvent('Page.loadEventFired');
    const ok = await this.eval(`(() => {
      const el = document.querySelector(${JSON.stringify(selector)});
      if (!el) return false;
      el.click();
      return true;
    })()`);
    if (!ok) throw new Error('Không tìm thấy selector: ' + selector);
    await loadP;
    await this.eval('(async () => { if (document.fonts) await document.fonts.ready; })()');
    await sleep(350);
  }

  async shot(fileName) {
    await sleep(200);
    const res = await this.send('Page.captureScreenshot', { format: 'png' });
    const full = path.join(OUT_DIR, fileName);
    fs.writeFileSync(full, Buffer.from(res.data, 'base64'));
    console.log('Saved:', fileName);
  }

  close() {
    try { this.ws.close(); } catch (_) { }
  }
}

async function login(cdp, user, pass) {
  await cdp.goto(`${BASE_URL}/TaiKhoan/DangNhap`);
  await cdp.eval(`(() => {
    document.querySelector('input[name="TenDangNhap"]').value = ${JSON.stringify(user)};
    document.querySelector('input[name="MatKhau"]').value = ${JSON.stringify(pass)};
  })()`);
  await cdp.clickAndWaitNav('button[type="submit"]');
}

async function run() {
  console.log('1. Khôi phục App_Data sạch trước khi chạy demo...');
  resetCleanAppData();

  const exePath = path.join(WEB_ROOT, 'bin', 'Debug', 'net10.0', 'QuanLyNhanVienNhaHang.Web.exe');
  if (!fs.existsSync(exePath)) throw new Error('Chưa có exe: ' + exePath);

  const webProc = spawn(exePath, ['--urls', BASE_URL], {
    cwd: WEB_ROOT,
    stdio: ['ignore', 'pipe', 'pipe']
  });

  const edgeProfile = fs.mkdtempSync(path.join(os.tmpdir(), 'qlnv_edge_cdp_'));
  let edgeProc = null;
  let cdp = null;

  try {
    await waitForHttp(`${BASE_URL}/TaiKhoan/DangNhap`, 35000);
    console.log('2. Web đã sẵn sàng tại ' + BASE_URL);

    edgeProc = spawn(EDGE_PATH, [
      '--headless=new',
      `--remote-debugging-port=${CDP_PORT}`,
      '--remote-allow-origins=*',
      `--user-data-dir=${edgeProfile}`,
      '--no-first-run',
      '--no-default-browser-check',
      '--disable-gpu',
      '--window-size=1440,900',
      'about:blank'
    ], { stdio: 'ignore' });

    await waitForHttp(`http://127.0.0.1:${CDP_PORT}/json/version`, 15000);
    const targetsRes = await fetch(`http://127.0.0.1:${CDP_PORT}/json/list`);
    const targets = await targetsRes.json();
    const pageTarget = targets.find((t) => t.type === 'page') || targets[0];
    if (!pageTarget || !pageTarget.webSocketDebuggerUrl) {
      throw new Error('Không tìm thấy page target từ Edge CDP.');
    }

    cdp = new CdpSession(pageTarget.webSocketDebuggerUrl);
    await cdp.init();

    // 01. Trang đăng nhập
    await cdp.goto(`${BASE_URL}/TaiKhoan/DangNhap`);
    await cdp.shot('01_dang_nhap.png');

    // Đăng nhập admin
    await login(cdp, 'admin', 'admin123');

    // 02. Tổng quan
    await cdp.shot('02_tong_quan_laptop.png');

    // 03. Nhân viên lọc không dấu 'nguyen' + bộ phận 'BP01' qua Live Search AJAX (không reload trang)
    await cdp.goto(`${BASE_URL}/NhanVien`);
    await cdp.eval(`(() => {
      const inp = document.querySelector('#nvTuKhoaInput');
      const sel = document.querySelector('#nvMaBpSelect');
      inp.value = 'nguyen';
      inp.dispatchEvent(new Event('input', { bubbles: true }));
      sel.value = 'BP01';
      sel.dispatchEvent(new Event('change', { bubbles: true }));
    })()`);
    for (let i = 0; i < 40; i++) {
      const readyFilter = await cdp.eval(`(() => {
        const href = document.querySelector('#btnNvXuatXml')?.getAttribute('href') || '';
        const cnt = document.querySelector('#nvCountInfo')?.textContent || '';
        return href.includes('tuKhoa=nguyen') && href.includes('maBP=BP01') && /^\\D*3\\b/.test(cnt.replace('Đang hiển thị ', '').trim());
      })()`);
      if (readyFilter) break;
      await sleep(100);
    }
    await sleep(150);
    await cdp.shot('03_nhan_vien_loc_nguyen_bp01.png');

    // 04. Tải tệp XML lọc từ chính nút #btnNvXuatXml đang hiển thị trên trình duyệt
    const xmlText = await cdp.eval(`(async () => {
      const href = document.querySelector('#btnNvXuatXml').getAttribute('href');
      const r = await fetch(href);
      return await r.text();
    })()`);
    const xmlFileOut = path.join(OUT_DIR, 'NhanVien_Loc_TaiVe.xml');
    fs.writeFileSync(xmlFileOut, xmlText, 'utf8');
    await cdp.goto('file:///' + xmlFileOut.replace(/\\/g, '/'));
    await cdp.shot('04_tep_xml_tai_ve_trinh_duyet.png');

    // 05. Phân ca tuần (có ca qua đêm)
    await cdp.goto(`${BASE_URL}/PhanCa`);
    await cdp.shot('05_phan_ca_tuan_ca_dem.png');

    // 06. Chấm công theo ngày (ngày 26/10/2026 có dữ liệu Đúng giờ / Đi muộn / Tăng ca)
    await cdp.goto(`${BASE_URL}/ChamCong?ngay=2026-10-26`);
    await cdp.shot('06_cham_cong_ngay.png');

    // 07. Bảng lương 10/2026 (39 NV, 288.061.412 đ)
    await cdp.goto(`${BASE_URL}/Luong?thang=10&nam=2026&maNV=NV026`);
    await cdp.shot('07_bang_luong_10_2026.png');

    // 08. Phiếu lương XSLT HTML
    await cdp.goto(`${BASE_URL}/Luong/PhieuLuong?thang=10&nam=2026&maNV=NV026`);
    await cdp.shot('08_phieu_luong_xslt_html.png');

    // 09. CRUD XML trực tiếp (nhập sai XSD GioBatDau=99:99 để chứng minh XSD chặn)
    await cdp.goto(`${BASE_URL}/Xml/DanhMucXml`);
    await cdp.eval(`(() => {
      document.querySelector('input[name="MaCa"]').value = 'CA09';
      document.querySelector('input[name="TenCa"]').value = 'Ca thử XSD';
      document.querySelector('input[name="GioBatDau"]').value = '99:99';
      document.querySelector('input[name="GioKetThuc"]').value = '14:00';
      document.querySelector('input[name="HeSoLuong"]').value = '1';
      document.querySelector('input[name="SoNguoiToiDa"]').value = '5';
      document.querySelector('input[name="MauHienThi"]').value = '#0891B2';
    })()`);
    await cdp.clickAndWaitNav('button[name="thaoTac"][value="Them"]');
    await cdp.shot('09_xml_crud_calam_loi_xsd.png');

    // 10. Nhập nhân viên từ XML vào SQL Server (bấm nhập mẫu)
    await cdp.goto(`${BASE_URL}/Xml/NhapXuatSql`);
    await cdp.clickAndWaitNav('button[name="suDungMau"][value="true"]');
    await cdp.shot('10_xml_nhap_sql_ket_qua.png');

    // 11. XPath & XSD/DTD
    const xpathExpr = encodeURIComponent("/DanhSachCaLam/CaLam[number(translate(GioKetThuc,':','')) <= number(translate(GioBatDau,':',''))]");
    await cdp.goto(`${BASE_URL}/Xml/XPathVaKiemTra?tenFile=CaLam.xml&bieuThuc=${xpathExpr}&cheDo=XSD&chayXPath=true&kiemTra=true`);
    await cdp.shot('11_xml_xpath_xsd_dtd.png');

    // 12. Đồng bộ 2 CSDL Lần 1 (Chi nhánh -> XML -> Chính, highlight NV201 tại 3 nơi)
    await cdp.goto(`${BASE_URL}/Xml/DongBo`);
    await cdp.clickAndWaitNav('form[action*="ThucHienDongBo"] button[type="submit"]');
    await cdp.shot('12_dong_bo_2_csdl_lan1_nv201.png');

    // Lưu bản sao tệp XML trung gian gần nhất để nhúng trích lục vào Word
    const exportsDir = path.join(WEB_ROOT, 'App_Data', 'Exports');
    if (fs.existsSync(exportsDir)) {
      const syncFiles = fs.readdirSync(exportsDir).filter((f) => f.startsWith('SyncWeb_') && f.endsWith('.xml')).sort();
      if (syncFiles.length > 0) {
        fs.copyFileSync(path.join(exportsDir, syncFiles[syncFiles.length - 1]), path.join(OUT_DIR, 'DongBo_TrungGian_NV201.xml'));
      }
    }

    // 13. Đồng bộ Lần 2 phát hiện trùng
    await cdp.clickAndWaitNav('form[action*="ThucHienDongBo"] button[type="submit"]');
    await cdp.shot('13_dong_bo_2_csdl_lan2_phat_hien_trung.png');

    // 14. Mô phỏng mất kết nối SQL Server
    await cdp.clickAndWaitNav('form[action*="CheDoMatKetNoiSql"] button[type="submit"]');
    await cdp.clickAndWaitNav('form[action*="ThucHienDongBo"] button[type="submit"]');
    await cdp.shot('14_dong_bo_mat_ket_noi_sql.png');
    await cdp.clickAndWaitNav('form[action*="CheDoMatKetNoiSql"] button[type="submit"]');

    // 15. Trạng thái rỗng (Empty state)
    await cdp.goto(`${BASE_URL}/NhanVien?tuKhoa=khong_tim_thay_xyz`);
    await cdp.shot('15_trang_thai_rong_empty_state.png');

    // 16. Từ chối truy cập HTTP 403 với tài khoản Kế toán
    await cdp.clickAndWaitNav('form[action*="DangXuat"] button[type="submit"]');
    await login(cdp, 'ketoan', 'ketoan123');
    await cdp.goto(`${BASE_URL}/NhanVien`);
    await cdp.shot('16_tu_choi_truy_cap_403.png');

    // 17. Responsive điện thoại 390x844
    await cdp.clickAndWaitNav('form[action*="DangXuat"] button[type="submit"]');
    await cdp.send('Emulation.setDeviceMetricsOverride', {
      width: 390, height: 844, deviceScaleFactor: 2, mobile: true
    });
    await login(cdp, 'admin', 'admin123');
    await cdp.goto(`${BASE_URL}/NhanVien?tuKhoa=nguyen&maBP=BP01`);
    await cdp.shot('17_giao_dien_dien_thoai_mobile.png');

    // Khôi phục kích thước Desktop 1440x900 cho 3 ảnh nâng cấp mới (18, 19, 20)
    await cdp.send('Emulation.setDeviceMetricsOverride', {
      width: 1440, height: 900, deviceScaleFactor: 1, mobile: false
    });

    // 18. Biểu đồ trục thời gian 24h trên màn hình Ca làm việc
    await cdp.goto(`${BASE_URL}/CaLam`);
    await cdp.shot('18_ca_lam_bieu_do_24h.png');

    // 19. Tổng hợp chấm công tháng 10/2026
    await cdp.goto(`${BASE_URL}/ChamCong/TongHopThang?thang=10&nam=2026`);
    await cdp.shot('19_cham_cong_tong_hop_thang.png');

    // 20. Trình xem 34 tệp hệ thống & Sửa trực tiếp BoPhan.xml bị XSD chặn kèm dòng/cột
    await cdp.goto(`${BASE_URL}/Xml/XemSuaXml?nhom=XML&tenFile=BoPhan.xml`);
    await cdp.eval(`(() => {
      const chk = document.querySelector('#chkChoPhepSuaXml');
      if (chk && !chk.checked) chk.click();
      const txt = document.querySelector('#txtNoiDungXml');
      txt.value = txt.value.replace('</BoPhan>', '  <PhanTuLa>1</PhanTuLa>\\n  </BoPhan>');
    })()`);
    await cdp.clickAndWaitNav('#btnLuuXmlTrucTiep');
    await cdp.shot('20_xml_xem_sua_33_tep_loi_xsd.png');

    // Khôi phục dữ liệu demo chuẩn để bàn giao sạch sẽ cho F5
    await cdp.goto(`${BASE_URL}/QuanTri?tab=saoluu`);
    await cdp.eval(`(() => {
      const f = document.querySelector('form[action*="KhoiPhucDemo"]');
      if (f) f.onsubmit = null;
    })()`);
    await cdp.clickAndWaitNav('form[action*="KhoiPhucDemo"] button[type="submit"]');

    console.log('Hoàn tất chụp 20 ảnh minh chứng & khôi phục dữ liệu demo.');
  } finally {
    if (cdp) cdp.close();
    if (edgeProc) {
      try { edgeProc.kill('SIGKILL'); } catch (_) { }
    }
    try { webProc.kill('SIGKILL'); } catch (_) { }
    await sleep(600);
    try { fs.rmSync(edgeProfile, { recursive: true, force: true }); } catch (_) { }
  }
}

run().catch((err) => {
  console.error(err);
  process.exit(1);
});
