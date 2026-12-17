(function () {
    const toggleBtn = document.getElementById('btnToggleMenu');
    const sidebar = document.getElementById('appSidebar');
    const backdrop = document.getElementById('drawerBackdrop');

    function closeDrawer() {
        if (sidebar) sidebar.classList.remove('open');
        if (backdrop) backdrop.classList.remove('open');
    }

    if (toggleBtn && sidebar && backdrop) {
        toggleBtn.addEventListener('click', function () {
            sidebar.classList.toggle('open');
            backdrop.classList.toggle('open');
        });
        backdrop.addEventListener('click', closeDrawer);
    }

    // Tự ẩn thông báo thành công sau 8 giây trên trình duyệt thật (vẫn giữ ngay khi tải trang)
    const autoAlert = document.querySelector('[data-autohide="true"]');
    if (autoAlert) {
        setTimeout(function () {
            autoAlert.style.opacity = '0.92';
        }, 8000);
    }

    function debounce(fn, delayMs) {
        let timer = null;
        return function () {
            const args = arguments;
            clearTimeout(timer);
            timer = setTimeout(function () { fn.apply(null, args); }, delayMs);
        };
    }

    function buildQueryString(params) {
        const sp = new URLSearchParams();
        Object.keys(params).forEach(function (k) {
            const v = (params[k] || '').trim();
            if (v) sp.set(k, v);
        });
        return sp.toString();
    }

    function updateLinkQuery(el, baseHref, qs) {
        if (!el || !baseHref) return;
        el.href = qs ? baseHref + '?' + qs : baseHref;
    }

    function elWithText(tag, text, cls) {
        const node = document.createElement(tag);
        if (cls) node.className = cls;
        node.textContent = text || '';
        return node;
    }

    // Live Search danh sách nhân viên không reload trang
    const nvForm = document.getElementById('nvFilterForm');
    const nvBody = document.getElementById('nvTableBody');
    if (nvForm && nvBody) {
        const nvTuKhoa = document.getElementById('nvTuKhoaInput');
        const nvMaBp = document.getElementById('nvMaBpSelect');
        const nvTrangThai = document.getElementById('nvTrangThaiSelect');
        const nvLoaiHinh = document.getElementById('nvLoaiHinhSelect');
        const nvCountInfo = document.getElementById('nvCountInfo');
        const nvTableContainer = document.getElementById('nvTableContainer');
        const nvEmptyState = document.getElementById('nvEmptyState');
        const btnXml = document.getElementById('btnNvXuatXml');
        const btnHtml = document.getElementById('btnNvXuatHtml');
        const btnExcel = document.getElementById('btnNvXuatExcel');

        const xmlBase = btnXml ? btnXml.getAttribute('href').split('?')[0] : '/NhanVien/XuatXml';
        const htmlBase = btnHtml ? btnHtml.getAttribute('href').split('?')[0] : '/NhanVien/XuatHtml';
        const excelBase = btnExcel ? btnExcel.getAttribute('href').split('?')[0] : '/NhanVien/XuatExcel';
        let activeAbort = null;

        async function runNvLiveSearch() {
            const qs = buildQueryString({
                tuKhoa: nvTuKhoa ? nvTuKhoa.value : '',
                maBP: nvMaBp ? nvMaBp.value : '',
                trangThai: nvTrangThai ? nvTrangThai.value : '',
                loaiHinh: nvLoaiHinh ? nvLoaiHinh.value : ''
            });
            updateLinkQuery(btnXml, xmlBase, qs);
            updateLinkQuery(btnHtml, htmlBase, qs);
            updateLinkQuery(btnExcel, excelBase, qs);
            if (window.history && window.history.replaceState) {
                window.history.replaceState(null, '', qs ? '/NhanVien?' + qs : '/NhanVien');
            }
            if (activeAbort) activeAbort.abort();
            activeAbort = new AbortController();
            try {
                const resp = await fetch('/NhanVien/TimKiemNhanh' + (qs ? '?' + qs : ''), {
                    headers: { 'Accept': 'application/json' },
                    signal: activeAbort.signal
                });
                if (!resp.ok) return;
                const data = await resp.json();
                if (nvCountInfo) {
                    nvCountInfo.textContent = '';
                    nvCountInfo.appendChild(document.createTextNode('Đang hiển thị '));
                    nvCountInfo.appendChild(elWithText('strong', String(data.tongHienThi)));
                    nvCountInfo.appendChild(document.createTextNode(' / ' + data.tongHeThong + ' nhân viên'));
                }
                nvBody.textContent = '';
                const items = Array.isArray(data.items) ? data.items : [];
                if (items.length === 0) {
                    if (nvTableContainer) nvTableContainer.style.display = 'none';
                    if (nvEmptyState) nvEmptyState.style.display = '';
                    return;
                }
                if (nvTableContainer) nvTableContainer.style.display = '';
                if (nvEmptyState) nvEmptyState.style.display = 'none';

                items.forEach(function (nv) {
                    const tr = document.createElement('tr');

                    const tdMa = document.createElement('td');
                    tdMa.appendChild(elWithText('strong', nv.maNV));
                    tr.appendChild(tdMa);

                    const tdTen = document.createElement('td');
                    const divTen = elWithText('div', nv.hoTen);
                    divTen.style.fontWeight = '600';
                    const divSub = elWithText('div', nv.gioiTinh + ' · ' + nv.tuoi + ' tuổi');
                    divSub.style.fontSize = '11.5px';
                    divSub.style.color = 'var(--text-muted)';
                    tdTen.appendChild(divTen);
                    tdTen.appendChild(divSub);
                    tr.appendChild(tdTen);

                    const tdBp = document.createElement('td');
                    tdBp.appendChild(elWithText('span', nv.tenBoPhan, 'badge badge-slate'));
                    tr.appendChild(tdBp);

                    tr.appendChild(elWithText('td', nv.chucVu));
                    tr.appendChild(elWithText('td', nv.tenLoaiHinh));
                    tr.appendChild(elWithText('td', nv.soDienThoai));
                    tr.appendChild(elWithText('td', nv.mucLuongHienThi, 'num'));

                    const tdTt = document.createElement('td');
                    tdTt.appendChild(elWithText('span', nv.tenTrangThai, 'badge ' + nv.badgeCls));
                    tr.appendChild(tdTt);

                    const tdAct = document.createElement('td');
                    const grp = document.createElement('div');
                    grp.className = 'btn-group';
                    const aHoSo = elWithText('a', 'Hồ sơ', 'btn btn-sm btn-secondary');
                    aHoSo.href = '/NhanVien/HoSo/' + encodeURIComponent(nv.maNV);
                    grp.appendChild(aHoSo);
                    if (data.coQuyenSua) {
                        const aSua = elWithText('a', 'Sửa', 'btn btn-sm btn-primary');
                        aSua.href = '/NhanVien/Sua/' + encodeURIComponent(nv.maNV);
                        grp.appendChild(aSua);
                    }
                    tdAct.appendChild(grp);
                    tr.appendChild(tdAct);
                    nvBody.appendChild(tr);
                });
            } catch (err) {
                if (err && err.name !== 'AbortError') { /* giữ bảng hiện tại nếu lỗi mạng tạm thời */ }
            }
        }

        const debouncedNv = debounce(runNvLiveSearch, 180);
        if (nvTuKhoa) nvTuKhoa.addEventListener('input', debouncedNv);
        [nvMaBp, nvTrangThai, nvLoaiHinh].forEach(function (sel) {
            if (sel) sel.addEventListener('change', runNvLiveSearch);
        });
        nvForm.addEventListener('submit', function (e) {
            e.preventDefault();
            runNvLiveSearch();
        });
    }

    // Live Search & xem trước XML tức thì trên Nhập / Xuất SQL
    const sqlForm = document.getElementById('sqlFilterForm');
    const sqlPreview = document.getElementById('sqlXmlPreview');
    if (sqlForm && sqlPreview) {
        const sqlTuKhoa = document.getElementById('sqlTuKhoaInput');
        const sqlMaBp = document.getElementById('sqlMaBpSelect');
        const sqlCountInfo = document.getElementById('sqlCountInfo');
        const btnSqlXml = document.getElementById('btnSqlXuatXml');
        const sqlXmlBase = btnSqlXml ? btnSqlXml.getAttribute('href').split('?')[0] : '/Xml/XuatXmlDaLoc';
        let sqlAbort = null;

        async function runSqlLiveSearch() {
            const qs = buildQueryString({
                tuKhoa: sqlTuKhoa ? sqlTuKhoa.value : '',
                maBP: sqlMaBp ? sqlMaBp.value : ''
            });
            updateLinkQuery(btnSqlXml, sqlXmlBase, qs);
            if (sqlAbort) sqlAbort.abort();
            sqlAbort = new AbortController();
            try {
                const resp = await fetch('/Xml/LocSqlNhanh' + (qs ? '?' + qs : ''), {
                    headers: { 'Accept': 'application/json' },
                    signal: sqlAbort.signal
                });
                if (!resp.ok) return;
                const data = await resp.json();
                if (sqlCountInfo) {
                    sqlCountInfo.textContent = '';
                    sqlCountInfo.appendChild(document.createTextNode('Khớp '));
                    sqlCountInfo.appendChild(elWithText('strong', String(data.soDong)));
                    sqlCountInfo.appendChild(document.createTextNode(' dòng từ SQL Server · Xem trước cây XML sẽ tải về:'));
                }
                sqlPreview.textContent = data.xmlPreview || '';
            } catch (err) {
                if (err && err.name !== 'AbortError') { /* giữ xem trước hiện tại */ }
            }
        }

        const debouncedSql = debounce(runSqlLiveSearch, 180);
        if (sqlTuKhoa) sqlTuKhoa.addEventListener('input', debouncedSql);
        if (sqlMaBp) sqlMaBp.addEventListener('change', runSqlLiveSearch);
        sqlForm.addEventListener('submit', function (e) {
            e.preventDefault();
            runSqlLiveSearch();
        });
    }
})();
