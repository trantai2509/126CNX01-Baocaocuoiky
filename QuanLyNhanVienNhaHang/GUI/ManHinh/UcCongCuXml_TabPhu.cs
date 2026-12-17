using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    // Phần bổ sung của UcCongCuXml: Tab 3 (Nhập/Xuất LINQ + Live Search),
    // Tab 4 (SQL <-> XML phân cấp + FOR XML + DataSet.ReadXml + XSLT) và Tab 5 (Đồng bộ 2 CSDL qua XML).
    public partial class UcCongCuXml
    {
        // ============================== TAB 3: NHẬP/XUẤT LINQ & LIVE SEARCH ==============================

        private Panel XayTab3NhapXuatLinq()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };

            var cardNhap = new CardPanel
            {
                Dock = DockStyle.Top,
                Height = 148,
                TieuDe = "4.1 Nhập dữ liệu nhân sự từ XML vào CSDL SQL Server & Kho XML",
                BieuTuongTieuDe = Theme.Icon.TaiLen,
                Margin = new Padding(0, 0, 0, 10)
            };

            var flpNhap = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false, BackColor = Color.White };
            btnTaoXmlMau = TaoNut("Tạo XML mẫu", KieuNut.Vien, Theme.Icon.Them, 146, btnTaoXmlMau_Click);
            btnNhapXml = TaoNut("Chọn XML & Nhập...", KieuNut.ChinhPrimary, Theme.Icon.TaiLen, 178, btnNhapXml_Click);
            chkCapNhatTrung = new CheckBox { Text = "Cập nhật nếu trùng mã nhân viên", Checked = true, AutoSize = true, Margin = new Padding(8, 8, 0, 0) };
            flpNhap.Controls.AddRange(new Control[] { btnTaoXmlMau, btnNhapXml, chkCapNhatTrung });

            txtKetQuaNhapXml = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Theme.SurfaceAlt,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Theme.FontSmall,
                Text = "Nhấn \"Tạo XML mẫu nhập\" hoặc chọn bất kỳ file XML nhân sự nào để kiểm tra cú pháp, khóa ngoại và nhập vào XML + SQL Server."
            };
            cardNhap.Controls.Add(txtKetQuaNhapXml);
            cardNhap.Controls.Add(flpNhap);

            var cardLive = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "4.2 & 4.8 Tìm kiếm trực tiếp trên SQL Server / XML (Live Search) & Xuất LINQ to XML đồng nhất",
                BieuTuongTieuDe = Theme.Icon.TimKiem,
                Margin = new Padding(0, 10, 0, 0)
            };

            var flpLive = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false, BackColor = Color.White };
            flpLive.Controls.Add(new Label { Text = "Nguồn:", AutoSize = true, Margin = new Padding(0, 9, 4, 0), Font = Theme.FontSmallBold });
            cboNguonLive = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 136, Margin = new Padding(0, 3, 6, 0) };
            cboNguonLive.Items.AddRange(new object[] { "SQL Primary (.mdf)", "SQL BranchSync (.mdf)" });
            cboNguonLive.SelectedIndex = 0;
            cboNguonLive.SelectedIndexChanged += delegate { ChayLiveSearch(); };

            txtLiveSearch = new PlaceholderTextBox { GoiY = "Gõ tên, mã NV, SĐT...", Width = 158, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 5, 6, 0) };
            txtLiveSearch.TextChanged += delegate { tmrLiveSearch.Stop(); tmrLiveSearch.Start(); };

            cboBpLive = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130, Margin = new Padding(0, 3, 6, 0) };
            cboBpLive.SelectedIndexChanged += delegate { if (!_dangNap) ChayLiveSearch(); };

            cboTrangThaiLive = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 104, Margin = new Padding(0, 3, 6, 0) };
            cboTrangThaiLive.Items.Add(new MucChon(null, "Tất cả TT"));
            foreach (TrangThaiNhanVien t in Enum.GetValues(typeof(TrangThaiNhanVien))) cboTrangThaiLive.Items.Add(new MucChon(t, t.Ten()));
            cboTrangThaiLive.SelectedIndex = 0;
            cboTrangThaiLive.SelectedIndexChanged += delegate { ChayLiveSearch(); };

            cboLoaiHinhLive = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 104, Margin = new Padding(0, 3, 6, 0) };
            cboLoaiHinhLive.Items.Add(new MucChon(null, "Tất cả loại"));
            foreach (LoaiHinhLamViec l in Enum.GetValues(typeof(LoaiHinhLamViec))) cboLoaiHinhLive.Items.Add(new MucChon(l, l.Ten()));
            cboLoaiHinhLive.SelectedIndex = 0;
            cboLoaiHinhLive.SelectedIndexChanged += delegate { ChayLiveSearch(); };

            btnXuatXmlLive = TaoNut("Xuất XML lọc", KieuNut.ChinhPrimary, Theme.Icon.Xml, 142, btnXuatXmlLive_Click);
            flpLive.Controls.AddRange(new Control[] { cboNguonLive, txtLiveSearch, cboBpLive, cboTrangThaiLive, cboLoaiHinhLive, btnXuatXmlLive });

            dgvLiveSearch = TaoLuoiDon();
            dgvLiveSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaNV", HeaderText = "Mã NV", Width = 72 });
            dgvLiveSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ tên", Width = 165 });
            dgvLiveSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenBoPhan", HeaderText = "Bộ phận", Width = 120 });
            dgvLiveSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ChucVu", HeaderText = "Chức vụ", Width = 155 });
            dgvLiveSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MucLuongHienThi", HeaderText = "Mức lương", Width = 128 });
            dgvLiveSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 92 });
            dgvLiveSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NguonDuLieu", HeaderText = "Nguồn truy vấn", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            GridHelper.ApDung(dgvLiveSearch);
            GridHelper.TrangThaiRong(dgvLiveSearch, "Không có kết quả tìm kiếm phù hợp");

            cardLive.Controls.Add(dgvLiveSearch);
            cardLive.Controls.Add(flpLive);

            pnl.Controls.Add(cardLive);
            pnl.Controls.Add(cardNhap);
            return pnl;
        }

        private void btnTaoXmlMau_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Lưu file XML mẫu nhập liệu nhân viên";
                sfd.Filter = "Tệp XML (*.xml)|*.xml";
                sfd.FileName = "MauNhapNhanVien_SenVang.xml";
                if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;
                string path = sfd.FileName;
                if (ThucHien(() => _bus.TaoFileXmlMauNhap(path), "Đã tạo XML mẫu (2 hồ sơ hợp lệ + 1 hồ sơ lỗi BP99): " + Path.GetFileName(path)))
                    txtKetQuaNhapXml.Text = "File mẫu: " + path + "\r\nHãy nhấn \"Chọn file XML & Nhập...\" và chọn file này để kiểm chứng nhập XML + báo cáo lỗi.";
            }
        }

        private void btnNhapXml_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file XML nhân viên để nhập vào CSDL & XML";
                ofd.Filter = "Tệp XML (*.xml)|*.xml";
                if (ofd.ShowDialog(FindForm()) != DialogResult.OK) return;
                KetQuaNhapXml kq = null;
                if (ThucHien(() => { kq = _bus.NhapDuLieuNhanVienTuXml(ofd.FileName, chkCapNhatTrung.Checked); }, null))
                {
                    if (kq.ThanhCong) ThongBao.ThanhCong(kq.ThongDiep);
                    else ThongBao.CanhBao(kq.ThongDiep);

                    txtKetQuaNhapXml.Text = kq.ThongDiep
                        + "\r\nĐồng bộ SQL Primary: " + (kq.DaDongBoSql ? "Đã cập nhật SQL" : "Không có bản ghi mới")
                        + (kq.ChiTietKetQua.Count > 0 ? "\r\n[+] " + string.Join(" | ", kq.ChiTietKetQua.Take(10)) : "")
                        + (kq.ChiTietLoi.Count > 0 ? "\r\n[!] " + string.Join("\r\n[!] ", kq.ChiTietLoi) : "");
                    ChayLiveSearch();
                }
            }
        }

        private void ChayLiveSearch()
        {
            try
            {
                bool chiNhanh = cboNguonLive.SelectedIndex == 1;
                MucChon mBp = cboBpLive.SelectedItem as MucChon;
                MucChon mTT = cboTrangThaiLive.SelectedItem as MucChon;
                MucChon mLH = cboLoaiHinhLive.SelectedItem as MucChon;

                string maBP = mBp != null ? mBp.GiaTri as string : null;
                TrangThaiNhanVien? tt = mTT != null && mTT.GiaTri is TrangThaiNhanVien ? (TrangThaiNhanVien?)mTT.GiaTri : null;
                LoaiHinhLamViec? lh = mLH != null && mLH.GiaTri is LoaiHinhLamViec ? (LoaiHinhLamViec?)mLH.GiaTri : null;

                _dsLiveHienTai = _bus.TimKiemNhanSuTrucTiep(txtLiveSearch.Text, maBP, tt, lh, chiNhanh);
                dgvLiveSearch.DataSource = null;
                dgvLiveSearch.DataSource = _dsLiveHienTai;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXuatXmlLive_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất kết quả tìm kiếm đang hiển thị ra file XML (LINQ to XML)";
                sfd.Filter = "Tệp XML (*.xml)|*.xml";
                sfd.FileName = "NhanSuLoc_Linq_" + DateTime.Today.ToString("yyyyMMdd") + ".xml";
                if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;
                string path = sfd.FileName;
                string dk = string.Format("Từ khóa: '{0}' | Bộ phận: {1} | Trạng thái: {2} | Loại hình: {3}",
                    txtLiveSearch.Text, cboBpLive.Text, cboTrangThaiLive.Text, cboLoaiHinhLive.Text);
                ThucHien(() => _bus.XuatXmlLinqTuDanhSach(path, _dsLiveHienTai, dk, cboNguonLive.Text),
                    "Đã xuất " + _dsLiveHienTai.Count + " bản ghi đang lọc ra " + Path.GetFileName(path));
            }
        }

        // ============================== TAB 4: SQL <-> XML & XSLT (4.5, 4.6) ==============================

        private Panel XayTab4SqlXslt()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };

            var cardTop = new CardPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(12, 10, 12, 10) };
            var flp = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Color.White };

            cboNguonSql = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140, Margin = new Padding(0, 4, 6, 0) };
            cboNguonSql.Items.AddRange(new object[] { "SQL Primary (.mdf)", "SQL BranchSync (.mdf)" });
            cboNguonSql.SelectedIndex = 0;

            cboBangForXml = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 124, Margin = new Padding(0, 4, 6, 0) };
            cboBangForXml.Items.AddRange(new object[] { "BoPhan+NhanVien", "BoPhan", "CaLam" });
            cboBangForXml.SelectedIndex = 0;

            btnXmlPhanCap = TaoNut("XML Phân cấp", KieuNut.ChinhPrimary, Theme.Icon.Xml, 134, btnXmlPhanCap_Click);
            btnSqlForXml = TaoNut("FOR XML", KieuNut.Vien, Theme.Icon.DanhSach, 108, btnSqlForXml_Click);
            btnDocDataSet = TaoNut("DataSet.ReadXml", KieuNut.Vien, Theme.Icon.TaiLen, 146, btnDocDataSet_Click);
            btnXemBaoCaoXslt = TaoNut("XSLT -> HTML", KieuNut.ThanhCong, Theme.Icon.In, 128, btnXemBaoCaoXslt_Click);
            btnLuuXmlSql = TaoNut("Lưu XML...", KieuNut.Phu, Theme.Icon.Luu, 110, btnLuuXmlSql_Click);
            foreach (RoundedButton b in new[] { btnXmlPhanCap, btnSqlForXml, btnDocDataSet, btnXemBaoCaoXslt, btnLuuXmlSql })
                b.Margin = new Padding(0, 2, 5, 0);

            flp.Controls.AddRange(new Control[] { cboNguonSql, cboBangForXml, btnXmlPhanCap, btnSqlForXml, btnDocDataSet, btnXemBaoCaoXslt, btnLuuXmlSql });
            cardTop.Controls.Add(flp);

            var tlpBody = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 10, 0, 0) };
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var cardXml = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Cây XML phân cấp / Kết quả SQL FOR XML AUTO", BieuTuongTieuDe = Theme.Icon.Xml, Margin = new Padding(0, 0, 10, 0) };
            txtXmlSqlPreview = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 9.25F),
                BackColor = Theme.SurfaceAlt,
                BorderStyle = BorderStyle.FixedSingle
            };
            cardXml.Controls.Add(txtXmlSqlPreview);

            var cardDs = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Xem bảng quan hệ đọc bằng DataSet.ReadXml", BieuTuongTieuDe = Theme.Icon.BoPhan };
            var pnlDsTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, WrapContents = false, BackColor = Color.White };
            cboBangDataSet = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180, Margin = new Padding(0, 2, 10, 0) };
            cboBangDataSet.SelectedIndexChanged += delegate
            {
                if (_dsHienTai == null || cboBangDataSet.SelectedItem == null) return;
                string tenBang = cboBangDataSet.SelectedItem.ToString();
                if (_dsHienTai.Tables.Contains(tenBang)) dgvDataSet.DataSource = _dsHienTai.Tables[tenBang];
            };
            lblTomTatDataSet = new Label { AutoSize = true, Margin = new Padding(0, 7, 0, 0), ForeColor = Theme.TextSecondary, Font = Theme.FontSmall };
            pnlDsTop.Controls.AddRange(new Control[] { cboBangDataSet, lblTomTatDataSet });

            dgvDataSet = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            };
            GridHelper.ApDung(dgvDataSet);

            cardDs.Controls.Add(dgvDataSet);
            cardDs.Controls.Add(pnlDsTop);

            tlpBody.Controls.Add(cardXml, 0, 0);
            tlpBody.Controls.Add(cardDs, 1, 0);

            pnl.Controls.Add(tlpBody);
            pnl.Controls.Add(cardTop);
            return pnl;
        }

        private void btnXmlPhanCap_Click(object sender, EventArgs e)
        {
            bool chiNhanh = cboNguonSql.SelectedIndex == 1;
            ThucHien(() => { txtXmlSqlPreview.Text = _bus.TaoXmlPhanCapTuSqlVaXml(chiNhanh); }, "Đã tạo XML phân cấp 3 tầng từ CSDL.");
        }

        private void btnSqlForXml_Click(object sender, EventArgs e)
        {
            bool chiNhanh = cboNguonSql.SelectedIndex == 1;
            string bang = Convert.ToString(cboBangForXml.SelectedItem) ?? "BoPhan+NhanVien";
            ThucHien(() => { txtXmlSqlPreview.Text = _bus.XuatForXmlTuSqlServer(bang, chiNhanh); }, "Đã thực thi SQL FOR XML AUTO.");
        }

        private void btnDocDataSet_Click(object sender, EventArgs e)
        {
            try
            {
                string tempXml = Path.Combine(Path.GetTempPath(), "SenVang_DataSetPreview.xml");
                if (string.IsNullOrWhiteSpace(txtXmlSqlPreview.Text))
                    txtXmlSqlPreview.Text = _bus.TaoXmlPhanCapTuSqlVaXml(cboNguonSql.SelectedIndex == 1);
                File.WriteAllText(tempXml, txtXmlSqlPreview.Text, new System.Text.UTF8Encoding(false));

                KetQuaDataSetXml kq = _bus.DocQuaDataSetReadXml(tempXml);
                _dsHienTai = kq.DuLieuSet;
                cboBangDataSet.Items.Clear();
                int idxMacDinh = 0;
                int maxDong = -1;
                foreach (DataTable t in _dsHienTai.Tables)
                {
                    int idx = cboBangDataSet.Items.Add(t.TableName);
                    if (t.TableName == "NhanVien" || (t.Rows.Count > maxDong && maxDong < 2))
                    {
                        maxDong = t.Rows.Count;
                        idxMacDinh = idx;
                    }
                }
                if (cboBangDataSet.Items.Count > 0)
                {
                    cboBangDataSet.SelectedIndex = idxMacDinh;
                    string bangChon = cboBangDataSet.Items[idxMacDinh].ToString();
                    dgvDataSet.AutoGenerateColumns = true;
                    dgvDataSet.DataSource = null;
                    dgvDataSet.DataSource = _dsHienTai.Tables[bangChon];
                }
                lblTomTatDataSet.Text = _dsHienTai.Tables.Count + " bảng";
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void btnXemBaoCaoXslt_Click(object sender, EventArgs e)
        {
            bool chiNhanh = cboNguonSql.SelectedIndex == 1;
            try
            {
                string html = _bus.BienDoiXmlPhanCapSangHtml(chiNhanh);
                using (var f = new FrmXemBaoCao("Báo cáo nhân sự phân cấp (BaoCaoNhanSuPhanCap.xslt)", html))
                {
                    f.ShowDialog(FindForm());
                }
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void btnLuuXmlSql_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtXmlSqlPreview.Text)) return;
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Lưu nội dung XML phân cấp / FOR XML";
                sfd.Filter = "Tệp XML (*.xml)|*.xml";
                sfd.FileName = "NhaHangSenVang_PhanCap.xml";
                if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;
                File.WriteAllText(sfd.FileName, txtXmlSqlPreview.Text, new System.Text.UTF8Encoding(false));
                ThongBao.ThanhCong("Đã lưu file XML: " + Path.GetFileName(sfd.FileName));
            }
        }

        // ============================== TAB 5: ĐỒNG BỘ 2 CSDL QUA XML (4.7) ==============================

        private Panel XayTab5DongBo2Csdl()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };

            var tlpTop = new TableLayoutPanel { Dock = DockStyle.Top, Height = 104, ColumnCount = 2, RowCount = 1 };
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            scDbChinh = new StatCard
            {
                Dock = DockStyle.Fill,
                TieuDe = "CSDL Chính — QLNV_SenVang_Primary (.mdf)",
                GiaTri = "...",
                MoTa = "Đang kiểm tra kết nối LocalDB",
                BieuTuong = Theme.Icon.BoPhan,
                MauNhan = Theme.Primary,
                Margin = new Padding(0, 0, 8, 0)
            };
            scDbChiNhanh = new StatCard
            {
                Dock = DockStyle.Fill,
                TieuDe = "CSDL Chi nhánh 2 — QLNV_SenVang_BranchSync (.mdf)",
                GiaTri = "...",
                MoTa = "Chứa nhân sự riêng Quận 3 để đối chiếu đồng bộ",
                BieuTuong = Theme.Icon.Xml,
                MauNhan = Theme.Info,
                Margin = new Padding(4, 0, 0, 0)
            };
            tlpTop.Controls.Add(scDbChinh, 0, 0);
            tlpTop.Controls.Add(scDbChiNhanh, 1, 0);

            var cardNut = new CardPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(12, 10, 12, 10), Margin = new Padding(0, 8, 0, 8) };
            var flp = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Color.White };
            btnSyncChinhSangChiNhanh = TaoNut("Chính -> Chi nhánh 2", KieuNut.ChinhPrimary, Theme.Icon.TaiXuong, 200, delegate { ThucHienDongBo(true); });
            btnSyncChiNhanhSangChinh = TaoNut("Chi nhánh 2 -> Chính", KieuNut.ThanhCong, Theme.Icon.TaiLen, 200, delegate { ThucHienDongBo(false); });
            btnLamMoiSql = TaoNut("Làm mới 2 CSDL", KieuNut.Phu, Theme.Icon.LamMoi, 152, delegate { NapThongTinDongBo(); });
            btnXemGoiXmlSync = TaoNut("Xem XML trung gian", KieuNut.Vien, Theme.Icon.Xml, 180, btnXemGoiXmlSync_Click);
            flp.Controls.AddRange(new Control[] { btnSyncChinhSangChiNhanh, btnSyncChiNhanhSangChinh, btnLamMoiSql, btnXemGoiXmlSync });
            cardNut.Controls.Add(flp);

            var tlpBody = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Padding = new Padding(0, 8, 0, 0) };
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var cardP = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Nhân sự SQL Primary", BieuTuongTieuDe = Theme.Icon.NhanVien, Margin = new Padding(0, 0, 8, 0) };
            dgvSqlChinh = TaoLuoiDon();
            dgvSqlChinh.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaNV", HeaderText = "Mã", Width = 66 });
            dgvSqlChinh.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ tên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvSqlChinh.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaBP", HeaderText = "BP", Width = 54 });
            GridHelper.ApDung(dgvSqlChinh);
            cardP.Controls.Add(dgvSqlChinh);

            var cardB = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Nhân sự SQL BranchSync", BieuTuongTieuDe = Theme.Icon.NhanVien, Margin = new Padding(0, 0, 8, 0) };
            dgvSqlChiNhanh = TaoLuoiDon();
            dgvSqlChiNhanh.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaNV", HeaderText = "Mã", Width = 66 });
            dgvSqlChiNhanh.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ tên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvSqlChiNhanh.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaBP", HeaderText = "BP", Width = 54 });
            GridHelper.ApDung(dgvSqlChiNhanh);
            cardB.Controls.Add(dgvSqlChiNhanh);

            var cardLog = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Nhật ký đồng bộ & XML trung gian", BieuTuongTieuDe = Theme.Icon.LichSu };
            var tlpRight = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            dgvLichSuDongBo = TaoLuoiDon();
            dgvLichSuDongBo.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThoiGian", HeaderText = "Giờ", Width = 110 });
            dgvLichSuDongBo.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ChieuDongBo", HeaderText = "Chiều đồng bộ", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvLichSuDongBo.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoNhanVien", HeaderText = "NV", Width = 44 });
            GridHelper.ApDung(dgvLichSuDongBo);

            txtLogDongBo = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Theme.SurfaceAlt,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 8.75F)
            };

            tlpRight.Controls.Add(dgvLichSuDongBo, 0, 0);
            tlpRight.Controls.Add(txtLogDongBo, 0, 1);
            cardLog.Controls.Add(tlpRight);

            tlpBody.Controls.Add(cardP, 0, 0);
            tlpBody.Controls.Add(cardB, 1, 0);
            tlpBody.Controls.Add(cardLog, 2, 0);

            pnl.Controls.Add(tlpBody);
            pnl.Controls.Add(cardNut);
            pnl.Controls.Add(tlpTop);
            return pnl;
        }

        private void NapThongTinDongBo()
        {
            try
            {
                ThongTinKetNoiSql info = _bus.LayThongTinKetNoiSql();
                scDbChinh.GiaTri = info.SoNhanVienChinh + " NV · " + info.SoBoPhanChinh + " BP · " + info.SoCaLamChinh + " Ca";
                scDbChinh.MoTa = info.SqlServerKhaDung ? info.TenMayChu + " · " + Path.GetFileName(info.DuongDanDbChinh) : info.MoTaTrangThai;

                scDbChiNhanh.GiaTri = info.SoNhanVienChiNhanh + " NV · " + info.SoBoPhanChiNhanh + " BP · " + info.SoCaLamChiNhanh + " Ca";
                scDbChiNhanh.MoTa = info.SqlServerKhaDung ? Path.GetFileName(info.DuongDanDbChiNhanh) : "Kho XML BranchSync dự phòng";

                dgvSqlChinh.DataSource = null;
                dgvSqlChinh.DataSource = _bus.TimKiemNhanSuTrucTiep(null, null, null, null, false);

                dgvSqlChiNhanh.DataSource = null;
                dgvSqlChiNhanh.DataSource = _bus.TimKiemNhanSuTrucTiep(null, null, null, null, true);

                dgvLichSuDongBo.DataSource = null;
                dgvLichSuDongBo.DataSource = _bus.LayLichSuDongBoSql();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void ThucHienDongBo(bool chinhSangChiNhanh)
        {
            KetQuaDongBoCsdl kq = null;
            if (ThucHien(() => { kq = _bus.DongBoHaiCsdl(chinhSangChiNhanh); }, null))
            {
                _duongDanGoiXmlGanNhat = kq.DuongDanXmlTrungGian;
                ThongBao.ThanhCong(kq.ThongDiep);
                txtLogDongBo.Text = string.Format(
                    "[{0:HH:mm:ss}] {1}\r\n" +
                    "XML trung gian: {2}\r\n" +
                    "Kết quả: {3} BP, {4} Ca, +{5} NV mới, ~{6} NV cập nhật.\r\n" +
                    "Primary sau: {7} NV | BranchSync sau: {8} NV",
                    kq.ThoiGian, kq.ChieuDongBo, Path.GetFileName(kq.DuongDanXmlTrungGian),
                    kq.SoBoPhanDongBo, kq.SoCaLamDongBo, kq.SoNhanVienThemMoi, kq.SoNhanVienCapNhat,
                    kq.SauDongBo.SoNhanVienChinh, kq.SauDongBo.SoNhanVienChiNhanh);
                NapThongTinDongBo();
            }
        }

        private void btnXemGoiXmlSync_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_duongDanGoiXmlGanNhat) || !File.Exists(_duongDanGoiXmlGanNhat))
            {
                ThongBao.CanhBao("Hãy thực hiện đồng bộ giữa 2 CSDL trước để xem file XML trung gian.");
                return;
            }
            txtXmlSqlPreview.Text = File.ReadAllText(_duongDanGoiXmlGanNhat);
            tabChinh.ChiSoChon = 4;
        }
    }
}
