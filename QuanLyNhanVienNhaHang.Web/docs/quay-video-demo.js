'use strict';

const fs = require('fs');
const path = require('path');
const os = require('os');
const crypto = require('crypto');
const { spawn, execFileSync } = require('child_process');

const WEB_ROOT = path.resolve(__dirname, '..');
const OUT_DIR = path.join(WEB_ROOT, 'GoiNopBaiCuoiKy');
const OUT_MP4 = path.join(OUT_DIR, 'VideoDemo_QuanLyNhanVienNhaHang_Web.mp4');
const BASE_URL = 'http://localhost:5189';
const CDP_MAIN_PORT = 9231;
const CDP_REC_PORT = 9232;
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
  } catch (_) { }
  if (fs.existsSync(appData)) {
    fs.rmSync(appData, { recursive: true, force: true });
  }
}

async function waitForHttp(url, timeoutMs = 30000) {
  const deadline = Date.now() + timeoutMs;
  while (Date.now() < deadline) {
    try {
      const res = await fetch(url);
      if (res.ok) return true;
    } catch (_) { }
    await sleep(300);
  }
  throw new Error('Timeout waiting for ' + url);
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
          clearTimeout(p.timer);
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

  async init(width = 1280, height = 720) {
    await this.ready;
    await this.send('Page.enable');
    await this.send('Runtime.enable');
    await this.send('Emulation.setDeviceMetricsOverride', {
      width, height, deviceScaleFactor: 1, mobile: false
    });
  }

  send(method, params = {}, timeoutMs = 15000) {
    return new Promise((resolve, reject) => {
      const id = this.nextId++;
      const timer = setTimeout(() => {
        if (this.pending.has(id)) {
          this.pending.delete(id);
          reject(new Error('CDP command timeout (' + timeoutMs + 'ms): ' + method));
        }
      }, timeoutMs);
      this.pending.set(id, { resolve, reject, timer });
      this.ws.send(JSON.stringify({ id, method, params }));
    });
  }

  waitForEvent(method, timeoutMs = 15000) {
    return new Promise((resolve, reject) => {
      const timer = setTimeout(() => reject(new Error('Timeout event ' + method)), timeoutMs);
      this.waiters.push({
        method,
        resolve: (params) => { clearTimeout(timer); resolve(params); }
      });
    });
  }

  async eval(expr, timeoutMs = 20000) {
    const res = await this.send('Runtime.evaluate', {
      expression: expr,
      awaitPromise: true,
      returnByValue: true
    }, timeoutMs);
    if (res.exceptionDetails) {
      throw new Error('JS Eval error: ' + JSON.stringify(res.exceptionDetails));
    }
    return res.result ? res.result.value : undefined;
  }

  async goto(url) {
    const loaded = this.waitForEvent('Page.loadEventFired');
    await this.send('Page.navigate', { url });
    await loaded;
    await sleep(300);
  }

  async clickAndWaitNav(selector) {
    const loaded = this.waitForEvent('Page.loadEventFired');
    await this.eval(`(() => {
      const el = document.querySelector(${JSON.stringify(selector)});
      if (!el) throw new Error('Không thấy phần tử: ' + ${JSON.stringify(selector)});
      el.scrollIntoView({ behavior: 'instant', block: 'center' });
      el.click();
    })()`);
    await loaded;
    await sleep(300);
  }

  close() {
    try { this.ws.close(); } catch (_) { }
  }
}

async function launchSingleTabEdge(port, profileDir) {
  const proc = spawn(EDGE_PATH, [
    '--headless=new',
    `--remote-debugging-port=${port}`,
    '--remote-allow-origins=*',
    `--user-data-dir=${profileDir}`,
    '--no-first-run',
    '--no-default-browser-check',
    '--disable-background-timer-throttling',
    '--disable-renderer-backgrounding',
    '--disable-gpu',
    '--window-size=1280,720',
    'about:blank'
  ], { stdio: 'ignore' });
  await waitForHttp(`http://127.0.0.1:${port}/json/version`, 15000);
  const listRes = await fetch(`http://127.0.0.1:${port}/json/list`);
  const targets = await listRes.json();
  const pageTarget = targets.find((t) => t.type === 'page') || targets[0];
  if (!pageTarget || !pageTarget.webSocketDebuggerUrl) {
    throw new Error('Không tìm thấy page target từ Edge port ' + port);
  }
  const cdp = new CdpSession(pageTarget.webSocketDebuggerUrl);
  await cdp.init(1280, 720);
  return { proc, cdp };
}

async function login(cdp, user, pass) {
  await cdp.goto(`${BASE_URL}/TaiKhoan/DangNhap`);
  await sleep(500);
  await cdp.eval(`(() => {
    document.querySelector('input[name="TenDangNhap"]').value = ${JSON.stringify(user)};
    document.querySelector('input[name="MatKhau"]').value = ${JSON.stringify(pass)};
  })()`);
  await sleep(350);
  await cdp.clickAndWaitNav('button[type="submit"]');
}

async function smoothScroll(cdp, targetY, waitMs = 1100) {
  await cdp.eval(`window.scrollTo({ top: ${targetY}, behavior: 'smooth' })`);
  await sleep(waitMs);
}

async function run() {
  console.log('1. Khôi phục App_Data sạch trước khi quay video...');
  resetCleanAppData();

  let exePath = path.join(WEB_ROOT, 'bin', 'Release', 'net10.0', 'QuanLyNhanVienNhaHang.Web.exe');
  if (!fs.existsSync(exePath)) {
    exePath = path.join(WEB_ROOT, 'bin', 'Debug', 'net10.0', 'QuanLyNhanVienNhaHang.Web.exe');
  }
  if (!fs.existsSync(exePath)) throw new Error('Chưa tìm thấy QuanLyNhanVienNhaHang.Web.exe');

  const webProc = spawn(exePath, ['--urls', BASE_URL], {
    cwd: WEB_ROOT,
    stdio: ['ignore', 'pipe', 'pipe']
  });

  const mainProfile = fs.mkdtempSync(path.join(os.tmpdir(), 'qlnv_edge_main_'));
  const recProfile = fs.mkdtempSync(path.join(os.tmpdir(), 'qlnv_edge_rec_'));
  let edgeMain = null;
  let edgeRec = null;

  try {
    await waitForHttp(`${BASE_URL}/TaiKhoan/DangNhap`, 35000);
    console.log('2. Web đã sẵn sàng tại ' + BASE_URL);

    edgeMain = await launchSingleTabEdge(CDP_MAIN_PORT, mainProfile);
    edgeRec = await launchSingleTabEdge(CDP_REC_PORT, recProfile);
    const cdpMain = edgeMain.cdp;
    const cdpRec = edgeRec.cdp;

    const recSetup = await cdpRec.eval(`(() => {
      document.body.style.margin = '0';
      const canvas = document.createElement('canvas');
      canvas.width = 1280;
      canvas.height = 720;
      document.body.appendChild(canvas);
      const ctx = canvas.getContext('2d');
      ctx.fillStyle = '#0F172A';
      ctx.fillRect(0, 0, 1280, 720);

      let lastImg = null;
      let caption = 'Nhà hàng Sen Vàng · ASP.NET Core MVC + SQL Server + XML';

      function paint() {
        if (lastImg) {
          ctx.drawImage(lastImg, 0, 0, 1280, 686);
        }
        ctx.fillStyle = '#0F172A';
        ctx.fillRect(0, 686, 1280, 34);
        ctx.fillStyle = '#F97316';
        ctx.fillRect(0, 684, 1280, 2);
        ctx.font = 'bold 15px "Segoe UI", Arial, sans-serif';
        ctx.fillStyle = '#F8FAFC';
        ctx.textBaseline = 'middle';
        ctx.fillText(caption, 18, 703);
        ctx.font = '13px "Segoe UI", Arial, sans-serif';
        ctx.fillStyle = '#94A3B8';
        ctx.textAlign = 'right';
        ctx.fillText('QuanLyNhanVienNhaHang.Web (.NET 10)', 1262, 703);
        ctx.textAlign = 'left';
      }

      const timer = setInterval(paint, 100);

      window.__pushFrame = (b64, nextCaption) => new Promise((resolve) => {
        if (nextCaption) caption = nextCaption;
        const img = new Image();
        img.onload = () => { lastImg = img; paint(); resolve(true); };
        img.onerror = () => resolve(false);
        img.src = 'data:image/jpeg;base64,' + b64;
      });

      const mime = MediaRecorder.isTypeSupported('video/mp4;codecs=avc1.42E01E')
        ? 'video/mp4;codecs=avc1.42E01E'
        : (MediaRecorder.isTypeSupported('video/mp4') ? 'video/mp4' : 'video/webm;codecs=vp9');
      const stream = canvas.captureStream(10);
      const chunks = [];
      const rec = new MediaRecorder(stream, { mimeType: mime, videoBitsPerSecond: 2200000 });
      rec.ondataavailable = (e) => { if (e.data && e.data.size > 0) chunks.push(e.data); };

      window.__stopRecorder = () => new Promise((resolve) => {
        rec.onstop = async () => {
          clearInterval(timer);
          const blob = new Blob(chunks, { type: mime });
          const ab = await blob.arrayBuffer();
          window.__videoBytes = new Uint8Array(ab);
          resolve({ size: window.__videoBytes.length, mime });
        };
        rec.stop();
      });

      rec.start(500);
      return { ok: true, mime };
    })()`);
    console.log('3. Đã bật MediaRecorder:', recSetup);

    let currentCaption = 'Cảnh 1/10 · Đăng nhập Quản trị viên (admin / admin123) & Tổng quan hệ thống';
    let pumpRunning = true;
    const pumpPromise = (async () => {
      while (pumpRunning) {
        try {
          const shot = await cdpMain.send('Page.captureScreenshot', { format: 'jpeg', quality: 82 }, 4000);
          if (shot && shot.data) {
            await cdpRec.eval(`window.__pushFrame(${JSON.stringify(shot.data)}, ${JSON.stringify(currentCaption)})`, 4000);
          }
        } catch (_) { }
        await sleep(110);
      }
    })();

    // Cảnh 1: Đăng nhập & Tổng quan
    console.log('-> Cảnh 1/10: Đăng nhập & Tổng quan');
    await login(cdpMain, 'admin', 'admin123');
    await sleep(2800);
    await smoothScroll(cdpMain, 260, 1200);
    await smoothScroll(cdpMain, 0, 800);

    // Cảnh 2: Nhân viên - Live Search AJAX từng chữ 'nguyen' + BP01 -> Mở XML tải về
    console.log('-> Cảnh 2/10: Live Search AJAX & Xuất XML đã lọc');
    currentCaption = 'Cảnh 2/10 · Live Search tiếng Việt không dấu "nguyen" + bộ phận BP01 (không reload)';
    await cdpMain.goto(`${BASE_URL}/NhanVien`);
    await sleep(1000);
    const word = 'nguyen';
    for (let idx = 1; idx <= word.length; idx++) {
      const sub = word.slice(0, idx);
      await cdpMain.eval(`(() => {
        const inp = document.querySelector('#nvTuKhoaInput');
        inp.focus();
        inp.value = ${JSON.stringify(sub)};
        inp.dispatchEvent(new Event('input', { bubbles: true }));
      })()`);
      await sleep(320);
    }
    await cdpMain.eval(`(() => {
      const sel = document.querySelector('#nvMaBpSelect');
      sel.value = 'BP01';
      sel.dispatchEvent(new Event('change', { bubbles: true }));
    })()`);
    await sleep(2400);

    currentCaption = 'Cảnh 2/10 · Mở tệp XML tải từ nút xuất đã lọc — khớp 100% 3 nhân viên NV011, NV014, NV015';
    const xmlFiltered = await cdpMain.eval(`(async () => {
      const href = document.querySelector('#btnNvXuatXml').getAttribute('href');
      const r = await fetch(href);
      return await r.text();
    })()`);
    const tmpXmlLoc = path.join(mainProfile, 'NhanVien_Filtered_Demo.xml');
    fs.writeFileSync(tmpXmlLoc, xmlFiltered, 'utf8');
    await cdpMain.goto('file:///' + tmpXmlLoc.replace(/\\/g, '/'));
    await sleep(2600);

    // Cảnh 3: Ca làm 24h & Phân ca tuần có ca qua đêm
    console.log('-> Cảnh 3/10: Ca làm 24h & Phân ca tuần');
    currentCaption = 'Cảnh 3/10 · Biểu đồ Ca làm 24h (ca qua đêm) & Lịch phân ca tuần (chống chồng giờ)';
    await cdpMain.goto(`${BASE_URL}/CaLam`);
    await sleep(1600);
    await cdpMain.goto(`${BASE_URL}/PhanCa`);
    await sleep(1800);
    await smoothScroll(cdpMain, 300, 1000);

    // Cảnh 4: Chấm công ngày & Tổng hợp tháng
    console.log('-> Cảnh 4/10: Chấm công 3 tab (Ngày & Tổng hợp tháng)');
    currentCaption = 'Cảnh 4/10 · Chấm công ngày (nút Vào ngay/Ra ngay) & Tổng hợp công tháng';
    await cdpMain.goto(`${BASE_URL}/ChamCong`);
    await sleep(1500);
    await cdpMain.goto(`${BASE_URL}/ChamCong/TongHopThang?thang=10&nam=2026`);
    await sleep(2000);

    // Cảnh 5: Bảng lương 10/2026 & Phiếu lương XSLT
    console.log('-> Cảnh 5/10: Bảng lương & XSLT Phiếu lương');
    currentCaption = 'Cảnh 5/10 · Bảng lương tháng 10/2026 (39 nhân viên, tổng thực lĩnh 288.061.412 đ)';
    await cdpMain.goto(`${BASE_URL}/Luong?thang=10&nam=2026&maNV=NV026`);
    await sleep(2200);
    await smoothScroll(cdpMain, 300, 1200);

    currentCaption = 'Cảnh 5/10 · Kết xuất Phiếu lương trực tiếp sang HTML bằng XSLT (PhieuLuong.xslt)';
    await cdpMain.goto(`${BASE_URL}/Luong/PhieuLuong?thang=10&nam=2026&maNV=NV026`);
    await sleep(2400);

    // Cảnh 6: Xem 34 tệp & Sửa trực tiếp XML (chặn XSD dòng/cột) + CRUD CaLam.xml
    console.log('-> Cảnh 6/10: Trình xem 34 tệp XML & CRUD CaLam.xml XSD');
    currentCaption = 'Cảnh 6/10 · Trình xem 34 tệp XML/XSD/DTD/XSLT & sửa BoPhan.xml bị XSD chặn theo dòng/cột';
    await cdpMain.goto(`${BASE_URL}/Xml/XemSuaXml?nhom=XML&tenFile=BoPhan.xml`);
    await sleep(1200);
    await cdpMain.eval(`(() => {
      const chk = document.querySelector('#chkChoPhepSuaXml');
      if (chk && !chk.checked) chk.click();
      const txt = document.querySelector('#txtNoiDungXml');
      txt.value = txt.value.replace('</BoPhan>', '  <PhanTuLa>1</PhanTuLa>\\n  </BoPhan>');
    })()`);
    await sleep(700);
    await cdpMain.clickAndWaitNav('#btnLuuXmlTrucTiep');
    await sleep(2000);

    currentCaption = 'Cảnh 6/10 · CRUD trực tiếp trên CaLam.xml (LINQ to XML) — XSD chặn giờ 99:99';
    await cdpMain.goto(`${BASE_URL}/Xml/DanhMucXml`);
    await sleep(1200);
    await cdpMain.eval(`(() => {
      document.querySelector('input[name="MaCa"]').value = 'CA09';
      document.querySelector('input[name="TenCa"]').value = 'Ca thử XSD';
      document.querySelector('input[name="GioBatDau"]').value = '99:99';
      document.querySelector('input[name="GioKetThuc"]').value = '14:00';
      document.querySelector('input[name="HeSoLuong"]').value = '1';
      document.querySelector('input[name="SoNguoiToiDa"]').value = '5';
      document.querySelector('input[name="MauHienThi"]').value = '#0891B2';
    })()`);
    await sleep(700);
    await cdpMain.clickAndWaitNav('button[name="thaoTac"][value="Them"]');
    await sleep(2000);

    // Cảnh 7: Nhập XML -> SQL & Live Search SQL Preview
    console.log('-> Cảnh 7/10: Nhập XML->SQL & Live Search');
    currentCaption = 'Cảnh 7/10 · Nhập XML vào SQL Server & Live Search xem trước XML trích từ SQL';
    await cdpMain.goto(`${BASE_URL}/Xml/NhapXuatSql`);
    await sleep(1000);
    await cdpMain.clickAndWaitNav('button[name="suDungMau"][value="true"]');
    await sleep(2000);
    await cdpMain.eval(`(() => {
      const inp = document.querySelector('#sqlTuKhoaInput');
      if (inp) { inp.value = 'nguyen'; inp.dispatchEvent(new Event('input', { bubbles: true })); }
    })()`);
    await smoothScroll(cdpMain, 420, 2000);

    // Cảnh 8: XPath 1.0 + XSD/DTD + Chặn Path Traversal
    console.log('-> Cảnh 8/10: XPath 1.0, XSD & Path Traversal');
    currentCaption = 'Cảnh 8/10 · Truy vấn XPath 1.0 (ca qua đêm), kiểm tra XSD & chặn Path Traversal';
    const xpathExpr = encodeURIComponent("/DanhSachCaLam/CaLam[number(translate(GioKetThuc,':','')) <= number(translate(GioBatDau,':',''))]");
    await cdpMain.goto(`${BASE_URL}/Xml/XPathVaKiemTra?tenFile=CaLam.xml&bieuThuc=${xpathExpr}&cheDo=XSD&chayXPath=true&kiemTra=true`);
    await sleep(2200);
    await cdpMain.goto(`${BASE_URL}/Xml/XPathVaKiemTra?tenFile=..%5C..%5Cappsettings.json&chayXPath=true`);
    await sleep(2000);

    // Cảnh 9: Đồng bộ 2 CSDL SQL Server qua XML trung gian
    console.log('-> Cảnh 9/10: Đồng bộ 2 CSDL SQL');
    currentCaption = 'Cảnh 9/10 · Đồng bộ 2 CSDL SQL Server qua XML trung gian — Xác minh NV201 khớp 3/3 nơi';
    await cdpMain.goto(`${BASE_URL}/Xml/DongBo`);
    await sleep(1000);
    await cdpMain.clickAndWaitNav('form[action*="ThucHienDongBo"] button[type="submit"]');
    await sleep(2200);
    await smoothScroll(cdpMain, 380, 1200);
    await smoothScroll(cdpMain, 0, 700);

    currentCaption = 'Cảnh 9/10 · Đồng bộ Lần 2 phát hiện trùng 6 bản ghi & giả lập Mất kết nối SQL';
    await cdpMain.clickAndWaitNav('form[action*="ThucHienDongBo"] button[type="submit"]');
    await sleep(1800);
    await cdpMain.clickAndWaitNav('form[action*="CheDoMatKetNoiSql"] button[type="submit"]');
    await cdpMain.clickAndWaitNav('form[action*="ThucHienDongBo"] button[type="submit"]');
    await sleep(2200);
    await cdpMain.clickAndWaitNav('form[action*="CheDoMatKetNoiSql"] button[type="submit"]');

    // Cảnh 10: Phân quyền HTTP 403 cho Kế toán
    console.log('-> Cảnh 10/10: Kiểm tra phân quyền HTTP 403');
    currentCaption = 'Cảnh 10/10 · Kiểm tra phân quyền máy chủ: Kế toán truy cập Nhân sự bị chặn HTTP 403';
    await cdpMain.clickAndWaitNav('form[action*="DangXuat"] button[type="submit"]');
    await login(cdpMain, 'ketoan', 'ketoan123');
    await cdpMain.goto(`${BASE_URL}/NhanVien`);
    await sleep(2600);

    pumpRunning = false;
    await pumpPromise;
    const recResult = await cdpRec.eval(`window.__stopRecorder()`, 30000);
    console.log('4. Kết thúc ghi hình:', recResult);

    const chunkSize = 1500000;
    const buffers = [];
    for (let offset = 0; offset < recResult.size; offset += chunkSize) {
      const end = Math.min(offset + chunkSize, recResult.size);
      const b64 = await cdpRec.eval(`(() => {
        const slice = window.__videoBytes.subarray(${offset}, ${end});
        let bin = '';
        for (let i = 0; i < slice.length; i++) bin += String.fromCharCode(slice[i]);
        return btoa(bin);
      })()`, 30000);
      buffers.push(Buffer.from(b64, 'base64'));
    }
    const finalBuf = Buffer.concat(buffers);
    fs.writeFileSync(OUT_MP4, finalBuf);
    console.log('5. Đã lưu video demo:', OUT_MP4, `(${finalBuf.length} bytes, header=${finalBuf.subarray(4, 8).toString('ascii')})`);

    // Khôi phục dữ liệu demo chuẩn
    await cdpMain.clickAndWaitNav('form[action*="DangXuat"] button[type="submit"]');
    await login(cdpMain, 'admin', 'admin123');
    await cdpMain.goto(`${BASE_URL}/QuanTri?tab=saoluu`);
    await cdpMain.eval(`(() => {
      const f = document.querySelector('form[action*="KhoiPhucDemo"]');
      if (f) f.onsubmit = null;
    })()`);
    await cdpMain.clickAndWaitNav('form[action*="KhoiPhucDemo"] button[type="submit"]');
    console.log('6. Đã khôi phục dữ liệu demo sạch sẽ.');
  } finally {
    if (edgeRec) {
      edgeRec.cdp.close();
      try { edgeRec.proc.kill('SIGKILL'); } catch (_) { }
    }
    if (edgeMain) {
      edgeMain.cdp.close();
      try { edgeMain.proc.kill('SIGKILL'); } catch (_) { }
    }
    try { webProc.kill('SIGKILL'); } catch (_) { }
    await sleep(600);
    try { fs.rmSync(mainProfile, { recursive: true, force: true }); } catch (_) { }
    try { fs.rmSync(recProfile, { recursive: true, force: true }); } catch (_) { }
  }
}

run().catch((err) => {
  console.error(err);
  process.exit(1);
});
