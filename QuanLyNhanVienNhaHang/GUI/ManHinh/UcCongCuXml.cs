using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình hợp nhất toàn bộ kỹ thuật XML &amp; ADO.NET (mục 4.1 đến 4.8):
    /// Kho XML &amp; XSD/DTD, CRUD trực tiếp DOM/LINQ, XPath, Nhập/Xuất LINQ + Live Search,
    /// SQL &lt;-&gt; XML phân cấp + FOR XML + DataSet.ReadXml + XSLT, và Đồng bộ 2 CSDL qua XML.
    /// </summary>
    public partial class UcCongCuXml : UcBase
    {
        private readonly CongCuXmlBUS _xmlTool = new CongCuXmlBUS();
        private readonly TichHopXmlBUS _bus = new TichHopXmlBUS();
        private readonly BoPhanBUS _bpBus = new BoPhanBUS();

        private ThanhTab tabChinh;
        private Panel pnlTab0, pnlTab1, pnlTab2, pnlTab3, pnlTab4, pnlTab5;

        // Tab 0: Kho XML & XSD/DTD
        private DataGridView dgvTepXml;
        private TextBox txtNoiDungTep;
        private Label lblTepChon, lblKetQuaKiemTra;
        private RoundedButton btnKiemTraXsd, btnKiemTraDtd, btnKiemTraTatCa, btnDinhDangXml, btnLuuTepXml;

        // Tab 1: CRUD XML trực tiếp (4.3)
        private ComboBox cboFileCrud, cboApiCrud;
        private TextBox txtTimCrud, txtMaCrud, txtTenCrud, txtPhu1Crud, txtPhu2Crud, txtProofCrud;
        private DataGridView dgvCrudXml;
        private RoundedButton btnThemCrud, btnSuaCrud, btnXoaCrud, btnNapCrud;

        // Tab 2: Truy vấn XPath (4.4)
        private ComboBox cboFileXPath, cboMauXPath;
        private TextBox txtBieuThucXPath, txtXmlNutChon;
        private Label lblKetQuaXPath;
        private DataGridView dgvKetQuaXPath;
        private RoundedButton btnChayXPath;

        // Tab 3: Nhập/Xuất XML (LINQ) + Live Search (4.1, 4.2, 4.8)
        private CheckBox chkCapNhatTrung;
        private TextBox txtKetQuaNhapXml, txtLiveSearch;
        private ComboBox cboNguonLive, cboBpLive, cboTrangThaiLive, cboLoaiHinhLive;
        private DataGridView dgvLiveSearch;
        private RoundedButton btnTaoXmlMau, btnNhapXml, btnXuatXmlLive;
        private Timer tmrLiveSearch;
        private List<DongNhanSuSql> _dsLiveHienTai = new List<DongNhanSuSql>();

        // Tab 4: SQL <-> XML & XSLT (4.5, 4.6)
        private ComboBox cboNguonSql, cboBangForXml, cboBangDataSet;
        private TextBox txtXmlSqlPreview;
        private DataGridView dgvDataSet;
        private Label lblTomTatDataSet;
        private RoundedButton btnXmlPhanCap, btnSqlForXml, btnDocDataSet, btnXemBaoCaoXslt, btnLuuXmlSql;
        private DataSet _dsHienTai;

        // Tab 5: Đồng bộ 2 CSDL qua XML (4.7)
        private StatCard scDbChinh, scDbChiNhanh;
        private RoundedButton btnSyncChinhSangChiNhanh, btnSyncChiNhanhSangChinh, btnLamMoiSql, btnXemGoiXmlSync;
        private DataGridView dgvSqlChinh, dgvSqlChiNhanh, dgvLichSuDongBo;
        private TextBox txtLogDongBo;
        private string _duongDanGoiXmlGanNhat = "";

        private bool _duocSua;
        private bool _dangNap;
        private ThongTinFileXml _tepDangChon;

        public UcCongCuXml()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;
            KhoiTaoGiaoDien();
        }

        public override string TieuDe
        {
            get { return "Công cụ XML & Tích hợp SQL"; }
        }

        public override string MoTa
        {
            get { return "XSD/DTD, CRUD trực tiếp trên XML (DOM/LINQ), XPath, Nhập/Xuất LINQ, FOR XML / DataSet, XSLT & Đồng bộ 2 CSDL"; }
        }

        private void KhoiTaoGiaoDien()
        {
            SuspendLayout();
            BackColor = Theme.Background;

            var cardDau = new CardPanel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(10, 8, 10, 8) };
            tabChinh = new ThanhTab
            {
                Dock = DockStyle.Fill,
                CacMuc = new[]
                {
                    "1. Kho XML & XSD/DTD",
                    "2. CRUD XML trực tiếp",
                    "3. Truy vấn XPath",
                    "4. Nhập/Xuất LINQ",
                    "5. SQL <-> XML & XSLT",
                    "6. Đồng bộ 2 CSDL"
                }
            };
            tabChinh.ChiSoChonThayDoi += tabChinh_ChiSoChonThayDoi;
            cardDau.Controls.Add(tabChinh);

            var pnlNoiDung = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            pnlTab0 = XayTab0KhoXml();
            pnlTab1 = XayTab1CrudTrucTiep();
            pnlTab2 = XayTab2XPath();
            pnlTab3 = XayTab3NhapXuatLinq();
            pnlTab4 = XayTab4SqlXslt();
            pnlTab5 = XayTab5DongBo2Csdl();

            pnlTab1.Visible = false;
            pnlTab2.Visible = false;
            pnlTab3.Visible = false;
            pnlTab4.Visible = false;
            pnlTab5.Visible = false;

            pnlNoiDung.Controls.AddRange(new Control[] { pnlTab0, pnlTab1, pnlTab2, pnlTab3, pnlTab4, pnlTab5 });
            Controls.Add(pnlNoiDung);
            Controls.Add(cardDau);

            tmrLiveSearch = new Timer { Interval = 180 };
            tmrLiveSearch.Tick += delegate { tmrLiveSearch.Stop(); ChayLiveSearch(); };

            ResumeLayout(true);
        }

        private void tabChinh_ChiSoChonThayDoi(object sender, EventArgs e)
        {
            int idx = tabChinh.ChiSoChon;
            pnlTab0.Visible = idx == 0;
            pnlTab1.Visible = idx == 1;
            pnlTab2.Visible = idx == 2;
            pnlTab3.Visible = idx == 3;
            pnlTab4.Visible = idx == 4;
            pnlTab5.Visible = idx == 5;
            if (idx == 5) NapThongTinDongBo();
            else if (idx == 3 && _dsLiveHienTai.Count == 0) ChayLiveSearch();
        }

        // ============================== TAB 0: KHO XML & XSD/DTD ==============================

        private Panel XayTab0KhoXml()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };
            var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var cardTrai = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Danh mục tệp XML, XSD, DTD & XSLT", BieuTuongTieuDe = Theme.Icon.DanhSach, Margin = new Padding(0, 0, 10, 0) };
            dgvTepXml = TaoLuoiDon();
            dgvTepXml.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ten", HeaderText = "Tên tệp", Width = 128 });
            dgvTepXml.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Loai", HeaderText = "Loại", Width = 92 });
            dgvTepXml.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBanGhi", DataPropertyName = "SoBanGhiHienThi", HeaderText = "Mục", Width = 54 });
            dgvTepXml.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHopLe", DataPropertyName = "TrangThai", HeaderText = "Trạng thái", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            GridHelper.ApDung(dgvTepXml);
            GridHelper.ChipCot(dgvTepXml, "colHopLe", v => Convert.ToString(v) == "Hợp lệ XSD" ? Theme.ChipThanhCong : (Convert.ToString(v) == "Lỗi XSD" ? Theme.ChipNguy : Theme.ChipXam));
            dgvTepXml.SelectionChanged += dgvTepXml_SelectionChanged;

            lblKetQuaKiemTra = new Label { Dock = DockStyle.Bottom, Height = 54, ForeColor = Theme.TextSecondary, Font = Theme.FontSmall, Text = "Chọn một tệp XML để xem hoặc kiểm tra." };
            cardTrai.Controls.Add(dgvTepXml);
            cardTrai.Controls.Add(lblKetQuaKiemTra);

            var cardPhai = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Nội dung XML & Kiểm tra XSD / DTD", BieuTuongTieuDe = Theme.Icon.Xml };
            var pnlNut = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false, BackColor = Color.White };
            btnKiemTraXsd = TaoNut("KT XSD", KieuNut.Vien, Theme.Icon.Dung, 94, btnKiemTraXsd_Click);
            btnKiemTraDtd = TaoNut("KT DTD", KieuNut.Vien, Theme.Icon.BaoCao, 94, btnKiemTraDtd_Click);
            btnKiemTraTatCa = TaoNut("Quét 8 tệp", KieuNut.Phu, Theme.Icon.DanhSach, 114, btnKiemTraTatCa_Click);
            btnDinhDangXml = TaoNut("Định dạng", KieuNut.Vien, Theme.Icon.Sua, 108, btnDinhDangXml_Click);
            btnLuuTepXml = TaoNut("Lưu tệp", KieuNut.ChinhPrimary, Theme.Icon.Luu, 110, btnLuuTepXml_Click);
            foreach (RoundedButton b in new[] { btnKiemTraXsd, btnKiemTraDtd, btnKiemTraTatCa, btnDinhDangXml, btnLuuTepXml })
                b.Margin = new Padding(0, 2, 5, 0);
            pnlNut.Controls.AddRange(new Control[] { btnKiemTraXsd, btnKiemTraDtd, btnKiemTraTatCa, btnDinhDangXml, btnLuuTepXml });

            lblTepChon = new Label { Dock = DockStyle.Top, Height = 22, ForeColor = Theme.TextSecondary, Font = Theme.FontSmall };
            txtNoiDungTep = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 9.5F),
                BackColor = Theme.SurfaceAlt,
                BorderStyle = BorderStyle.FixedSingle
            };

            cardPhai.Controls.Add(txtNoiDungTep);
            cardPhai.Controls.Add(lblTepChon);
            cardPhai.Controls.Add(pnlNut);

            tlp.Controls.Add(cardTrai, 0, 0);
            tlp.Controls.Add(cardPhai, 1, 0);
            pnl.Controls.Add(tlp);
            return pnl;
        }

        // ============================== TAB 1: CRUD TRỰC TIẾP XML (4.3) ==============================

        private Panel XayTab1CrudTrucTiep()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };

            var cardTop = new CardPanel { Dock = DockStyle.Top, Height = 156, Padding = new Padding(12, 10, 12, 10) };
            var flp1 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, WrapContents = false, BackColor = Color.White };
            flp1.Controls.Add(new Label { Text = "File XML:", AutoSize = true, Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Margin = new Padding(0, 8, 4, 0) });
            cboFileCrud = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 144, Margin = new Padding(0, 2, 10, 0) };
            cboFileCrud.Items.AddRange(new object[] { TepXml.BoPhan, TepXml.CaLam });
            cboFileCrud.SelectedIndex = 0;
            cboFileCrud.SelectedIndexChanged += delegate { CapNhatNhanCrud(); NapLuoiCrud(); };

            flp1.Controls.Add(new Label { Text = "Kỹ thuật:", AutoSize = true, Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Margin = new Padding(0, 8, 4, 0) });
            cboApiCrud = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190, Margin = new Padding(0, 2, 10, 0) };
            cboApiCrud.Items.AddRange(new object[] { "XmlDocument (DOM API)", "XDocument (LINQ to XML)" });
            cboApiCrud.SelectedIndex = 0;

            flp1.Controls.Add(new Label { Text = "Tìm:", AutoSize = true, Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Margin = new Padding(0, 8, 4, 0) });
            txtTimCrud = new TextBox { Width = 175, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 4, 8, 0) };
            txtTimCrud.TextChanged += delegate { if (!_dangNap) NapLuoiCrud(); };
            btnNapCrud = TaoNut("Tải lại XML", KieuNut.Phu, Theme.Icon.LamMoi, 114, delegate { NapLuoiCrud(); });
            flp1.Controls.AddRange(new Control[] { cboFileCrud, cboApiCrud, txtTimCrud, btnNapCrud });

            var flp2 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false, BackColor = Color.White, Padding = new Padding(0, 6, 0, 0) };
            flp2.Controls.Add(new Label { Text = "Mã:", AutoSize = true, Margin = new Padding(0, 7, 4, 0), Font = Theme.FontSmallBold });
            txtMaCrud = new TextBox { Width = 78, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 4, 8, 0) };
            flp2.Controls.Add(new Label { Text = "Tên:", AutoSize = true, Margin = new Padding(0, 7, 4, 0), Font = Theme.FontSmallBold });
            txtTenCrud = new TextBox { Width = 195, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 4, 8, 0) };
            flp2.Controls.Add(new Label { Text = "Mô tả / Giờ:", AutoSize = true, Margin = new Padding(0, 7, 4, 0), Font = Theme.FontSmallBold });
            txtPhu1Crud = new TextBox { Width = 240, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 4, 8, 0) };
            flp2.Controls.Add(new Label { Text = "Trưởng BP / Hệ số:", AutoSize = true, Margin = new Padding(0, 7, 4, 0), Font = Theme.FontSmallBold });
            txtPhu2Crud = new TextBox { Width = 96, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 4, 0, 0) };
            flp2.Controls.AddRange(new Control[] { txtMaCrud, txtTenCrud, txtPhu1Crud, txtPhu2Crud });

            var flp3 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Color.White, Padding = new Padding(0, 6, 0, 0) };
            btnThemCrud = TaoNut("Thêm vào XML", KieuNut.ChinhPrimary, Theme.Icon.Them, 138, btnThemCrud_Click);
            btnSuaCrud = TaoNut("Sửa trên XML", KieuNut.ThanhCong, Theme.Icon.Sua, 134, btnSuaCrud_Click);
            btnXoaCrud = TaoNut("Xóa khỏi XML", KieuNut.Nguy, Theme.Icon.Xoa, 132, btnXoaCrud_Click);
            flp3.Controls.AddRange(new Control[] { btnThemCrud, btnSuaCrud, btnXoaCrud });

            cardTop.Controls.Add(flp3);
            cardTop.Controls.Add(flp2);
            cardTop.Controls.Add(flp1);

            var tlpBody = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 10, 0, 0) };
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var cardGrid = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Phần tử hiện có trực tiếp trong tệp XML", BieuTuongTieuDe = Theme.Icon.DanhSach, Margin = new Padding(0, 0, 10, 0) };
            dgvCrudXml = TaoLuoiDon();
            dgvCrudXml.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ma", HeaderText = "Mã", Width = 78 });
            dgvCrudXml.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ten", HeaderText = "Tên phần tử", Width = 155 });
            dgvCrudXml.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThuocTinhPhu", HeaderText = "Thuộc tính phụ", Width = 112 });
            dgvCrudXml.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ChiTiet", HeaderText = "Chi tiết", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            GridHelper.ApDung(dgvCrudXml);
            dgvCrudXml.SelectionChanged += dgvCrudXml_SelectionChanged;
            cardGrid.Controls.Add(dgvCrudXml);

            var cardProof = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Bằng chứng thay đổi trực tiếp tệp XML trên đĩa (SHA-256 & Nội dung)", BieuTuongTieuDe = Theme.Icon.Xml };
            txtProofCrud = new TextBox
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
            cardProof.Controls.Add(txtProofCrud);

            tlpBody.Controls.Add(cardGrid, 0, 0);
            tlpBody.Controls.Add(cardProof, 1, 0);

            pnl.Controls.Add(tlpBody);
            pnl.Controls.Add(cardTop);
            return pnl;
        }

        // ============================== TAB 2: TRUY VẤN XPATH (4.4) ==============================

        private Panel XayTab2XPath()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };

            var cardTop = new CardPanel { Dock = DockStyle.Top, Height = 104, Padding = new Padding(12, 10, 12, 10) };
            var flp1 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38, WrapContents = false, BackColor = Color.White };
            flp1.Controls.Add(new Label { Text = "Tệp dữ liệu:", AutoSize = true, Margin = new Padding(0, 8, 6, 0), Font = Theme.FontSmallBold });
            cboFileXPath = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150, Margin = new Padding(0, 2, 12, 0) };
            foreach (string f in TepXml.TatCa) cboFileXPath.Items.Add(f);
            cboFileXPath.SelectedIndex = 0;

            flp1.Controls.Add(new Label { Text = "20 câu XPath mẫu:", AutoSize = true, Margin = new Padding(0, 8, 6, 0), Font = Theme.FontSmallBold });
            cboMauXPath = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 440, Margin = new Padding(0, 2, 10, 0) };
            cboMauXPath.SelectedIndexChanged += cboMauXPath_SelectedIndexChanged;
            btnChayXPath = TaoNut("Thực thi XPath", KieuNut.ChinhPrimary, Theme.Icon.TimKiem, 146, btnChayXPath_Click);
            flp1.Controls.AddRange(new Control[] { cboFileXPath, cboMauXPath, btnChayXPath });

            var pnlBt = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0), BackColor = Color.White };
            txtBieuThucXPath = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "/DanhSachNhanVien/NhanVien[TrangThai='DangLam']"
            };
            txtBieuThucXPath.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ThucThiXPath(); }
            };
            pnlBt.Controls.Add(txtBieuThucXPath);

            cardTop.Controls.Add(pnlBt);
            cardTop.Controls.Add(flp1);

            var tlpBody = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 10, 0, 0) };
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var cardKq = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Kết quả truy vấn XPath 1.0", BieuTuongTieuDe = Theme.Icon.DanhSach, Margin = new Padding(0, 0, 10, 0) };
            dgvKetQuaXPath = TaoLuoiDon();
            dgvKetQuaXPath.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "STT", HeaderText = "#", Width = 50 });
            dgvKetQuaXPath.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiNut", HeaderText = "Loại nút", Width = 92 });
            dgvKetQuaXPath.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ten", HeaderText = "Tên nút", Width = 110 });
            dgvKetQuaXPath.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GiaTri", HeaderText = "Giá trị", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            GridHelper.ApDung(dgvKetQuaXPath);
            dgvKetQuaXPath.SelectionChanged += delegate
            {
                DongKetQuaXPath dong = UcNhanVien_TienIch.DongDangChon(dgvKetQuaXPath) as DongKetQuaXPath;
                if (dong != null) txtXmlNutChon.Text = dong.XmlNgoai;
            };

            lblKetQuaXPath = new Label { Dock = DockStyle.Top, Height = 26, ForeColor = Theme.Primary, Font = Theme.FontSmallBold };
            cardKq.Controls.Add(dgvKetQuaXPath);
            cardKq.Controls.Add(lblKetQuaXPath);

            var cardXml = new CardPanel { Dock = DockStyle.Fill, TieuDe = "OuterXml của nút đang chọn", BieuTuongTieuDe = Theme.Icon.Xml };
            txtXmlNutChon = new TextBox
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
            cardXml.Controls.Add(txtXmlNutChon);

            tlpBody.Controls.Add(cardKq, 0, 0);
            tlpBody.Controls.Add(cardXml, 1, 0);

            pnl.Controls.Add(tlpBody);
            pnl.Controls.Add(cardTop);
            return pnl;
        }

        // ============================== HÀM CHUNG & SỰ KIỆN TAB 0, 1, 2 ==============================

        private static DataGridView TaoLuoiDon()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
        }

        private static RoundedButton TaoNut(string text, KieuNut kieu, string icon, int width, EventHandler onClick)
        {
            var b = new RoundedButton
            {
                Text = text,
                UseMnemonic = false,
                Kieu = kieu,
                BieuTuong = icon,
                Size = new Size(width, 32),
                Margin = new Padding(0, 2, 8, 0)
            };
            b.Click += onClick;
            return b;
        }

        public override void TaiDuLieu()
        {
            if (LaCheDoThietKe) return;
            _duocSua = DuocSua(ChucNang.CongCuXml);
            _dangNap = true;
            try
            {
                List<ThongTinFileXml> files = _xmlTool.LayDanhSachFile();
                dgvTepXml.DataSource = null;
                dgvTepXml.DataSource = files;
                if (files.Count > 0 && dgvTepXml.Rows.Count > 0) dgvTepXml.Rows[0].Selected = true;

                cboMauXPath.Items.Clear();
                foreach (CauXPathMau m in _xmlTool.LayCauXPathMau()) cboMauXPath.Items.Add(m);
                if (cboMauXPath.Items.Count > 0) cboMauXPath.SelectedIndex = 0;

                cboBpLive.Items.Clear();
                cboBpLive.Items.Add(new MucChon(null, "Tất cả bộ phận"));
                foreach (BoPhan bp in _bpBus.LayTatCa())
                    cboBpLive.Items.Add(new MucChon(bp.MaBP, bp.TenBoPhan));
                cboBpLive.SelectedIndex = 0;

                NapLuoiCrud();
                CapNhatNhanCrud();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                _dangNap = false;
            }
            CapNhatQuyen();
            HienThiTepChon();
        }

        private void CapNhatQuyen()
        {
            btnLuuTepXml.Enabled = _duocSua && _tepDangChon != null && _tepDangChon.Loai == "Dữ liệu XML";
            btnThemCrud.Enabled = _duocSua;
            btnSuaCrud.Enabled = _duocSua;
            btnXoaCrud.Enabled = _duocSua;
            btnNhapXml.Enabled = _duocSua;
            btnSyncChinhSangChiNhanh.Enabled = _duocSua;
            btnSyncChiNhanhSangChinh.Enabled = _duocSua;
        }

        private void dgvTepXml_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            HienThiTepChon();
        }

        private void HienThiTepChon()
        {
            _tepDangChon = UcNhanVien_TienIch.DongDangChon(dgvTepXml) as ThongTinFileXml;
            if (_tepDangChon == null) return;
            lblTepChon.Text = _tepDangChon.DuongDan;
            bool laDuLieu = _tepDangChon.Loai == "Dữ liệu XML";
            btnKiemTraXsd.Enabled = laDuLieu;
            btnKiemTraDtd.Enabled = laDuLieu;
            btnLuuTepXml.Enabled = _duocSua && laDuLieu;
            txtNoiDungTep.ReadOnly = !laDuLieu || !_duocSua;
            try
            {
                txtNoiDungTep.Text = _xmlTool.DocNoiDung(_tepDangChon.DuongDan);
            }
            catch (Exception ex)
            {
                txtNoiDungTep.Text = ex.Message;
            }
        }

        private void btnKiemTraXsd_Click(object sender, EventArgs e)
        {
            if (_tepDangChon == null || _tepDangChon.Loai != "Dữ liệu XML") return;
            try
            {
                List<LoiXml> loi = _xmlTool.KiemTraXsdNoiDung(_tepDangChon.Ten, txtNoiDungTep.Text);
                lblKetQuaKiemTra.Text = loi.Count == 0
                    ? "✓ " + _tepDangChon.Ten + " hợp lệ theo lược đồ XSD."
                    : "✗ " + loi.Count + " lỗi XSD: " + loi[0];
                lblKetQuaKiemTra.ForeColor = loi.Count == 0 ? Theme.Success : Theme.Danger;
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void btnKiemTraDtd_Click(object sender, EventArgs e)
        {
            if (_tepDangChon == null || _tepDangChon.Loai != "Dữ liệu XML") return;
            try
            {
                List<LoiXml> loi = _xmlTool.KiemTraDtd(_tepDangChon.Ten);
                lblKetQuaKiemTra.Text = loi.Count == 0
                    ? "✓ " + _tepDangChon.Ten + " hợp lệ theo DTD (XmlSafeResolver)."
                    : "✗ " + loi.Count + " lỗi DTD: " + loi[0];
                lblKetQuaKiemTra.ForeColor = loi.Count == 0 ? Theme.Success : Theme.Danger;
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void btnKiemTraTatCa_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, List<LoiXml>> kq = XmlDataContext.Current.KiemTraToanBo();
                int soLoi = kq != null ? kq.Count(kv => kv.Value != null && kv.Value.Count > 0) : 0;
                lblKetQuaKiemTra.Text = soLoi == 0
                    ? "✓ Cả 8/8 file dữ liệu XML đều đạt chuẩn XSD."
                    : "✗ Có " + soLoi + " tệp chưa đạt chuẩn XSD.";
                lblKetQuaKiemTra.ForeColor = soLoi == 0 ? Theme.Success : Theme.Danger;
                TaiDuLieu();
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void btnDinhDangXml_Click(object sender, EventArgs e)
        {
            try
            {
                txtNoiDungTep.Text = _xmlTool.DinhDangLai(txtNoiDungTep.Text);
            }
            catch (Exception ex) { ThongBao.Loi(ex); }
        }

        private void btnLuuTepXml_Click(object sender, EventArgs e)
        {
            if (_tepDangChon == null || _tepDangChon.Loai != "Dữ liệu XML") return;
            string ten = _tepDangChon.Ten;
            if (ThucHien(() => _xmlTool.LuuNoiDung(ten, txtNoiDungTep.Text), "Đã kiểm tra XSD và lưu " + ten))
                TaiDuLieu();
        }

        private void CapNhatNhanCrud()
        {
            bool laBP = Convert.ToString(cboFileCrud.SelectedItem) == TepXml.BoPhan;
            if (string.IsNullOrWhiteSpace(txtMaCrud.Text))
            {
                txtMaCrud.Text = laBP ? "BP10" : "CA05";
                txtTenCrud.Text = laBP ? "Tổ Giao hàng & Mang đi" : "Ca hỗ trợ trưa";
                txtPhu1Crud.Text = laBP ? "Đóng gói đơn hàng và giao tận nơi" : "10:30-14:30";
                txtPhu2Crud.Text = laBP ? "" : "1.1";
            }
        }

        private void NapLuoiCrud()
        {
            string tep = Convert.ToString(cboFileCrud.SelectedItem) ?? TepXml.BoPhan;
            List<PhanTuXmlItem> ds = _bus.DocDanhSachTrucTiep(tep, txtTimCrud.Text);
            dgvCrudXml.DataSource = null;
            dgvCrudXml.DataSource = ds;
            string path = XmlDataContext.Current.DuongDan(tep);
            if (File.Exists(path) && string.IsNullOrWhiteSpace(txtProofCrud.Text))
                txtProofCrud.Text = File.ReadAllText(path);
        }

        private void dgvCrudXml_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            PhanTuXmlItem item = UcNhanVien_TienIch.DongDangChon(dgvCrudXml) as PhanTuXmlItem;
            if (item == null) return;
            txtMaCrud.Text = item.Ma;
            txtTenCrud.Text = item.Ten;
            if (item.LoaiBanGhi == "CaLam")
            {
                txtPhu1Crud.Text = (item.ThuocTinhPhu ?? "08:00 - 12:00").Replace(" ", "");
                txtPhu2Crud.Text = "1.1";
            }
            else
            {
                txtPhu1Crud.Text = item.ChiTiet;
                txtPhu2Crud.Text = item.ThuocTinhPhu == "(Chưa gán)" ? "" : item.ThuocTinhPhu;
            }
        }

        private void btnThemCrud_Click(object sender, EventArgs e)
        {
            bool dom = cboApiCrud.SelectedIndex == 0;
            string tep = Convert.ToString(cboFileCrud.SelectedItem) ?? TepXml.BoPhan;
            KetQuaThaoTacXml kq = null;
            if (ThucHien(() => { kq = _bus.ThemPhanTuTrucTiep(tep, dom, txtMaCrud.Text, txtTenCrud.Text, txtPhu1Crud.Text, txtPhu2Crud.Text); }, null))
            {
                HienThiBangChungCrud(kq);
                NapLuoiCrud();
            }
        }

        private void btnSuaCrud_Click(object sender, EventArgs e)
        {
            bool dom = cboApiCrud.SelectedIndex == 0;
            string tep = Convert.ToString(cboFileCrud.SelectedItem) ?? TepXml.BoPhan;
            KetQuaThaoTacXml kq = null;
            if (ThucHien(() => { kq = _bus.SuaPhanTuTrucTiep(tep, dom, txtMaCrud.Text, txtTenCrud.Text, txtPhu1Crud.Text, txtPhu2Crud.Text); }, null))
            {
                HienThiBangChungCrud(kq);
                NapLuoiCrud();
            }
        }

        private void btnXoaCrud_Click(object sender, EventArgs e)
        {
            bool dom = cboApiCrud.SelectedIndex == 0;
            string tep = Convert.ToString(cboFileCrud.SelectedItem) ?? TepXml.BoPhan;
            if (!ThongBao.XacNhan("Xóa trực tiếp phần tử '" + txtMaCrud.Text + "' khỏi file " + tep + "?", "Xóa phần tử XML", "Xóa", true)) return;
            KetQuaThaoTacXml kq = null;
            if (ThucHien(() => { kq = _bus.XoaPhanTuTrucTiep(tep, dom, txtMaCrud.Text); }, null))
            {
                HienThiBangChungCrud(kq);
                NapLuoiCrud();
            }
        }

        private void HienThiBangChungCrud(KetQuaThaoTacXml kq)
        {
            if (kq == null) return;
            ThongBao.ThanhCong(kq.ThongDiep);
            txtProofCrud.Text = string.Format(
                "Kỹ thuật   : {0}\r\n" +
                "File đĩa   : {1}\r\n" +
                "SHA-256 cũ : {2}\r\n" +
                "SHA-256 mới: {3}\r\n" +
                "Thay đổi?  : {4} ({5} bytes · {6:HH:mm:ss dd/MM/yyyy})\r\n" +
                "-----------------------------------------------------------------\r\n{7}",
                kq.PhuongThuc, kq.DuongDanFile, kq.HashTruoc, kq.HashSau,
                kq.DaThayDoiTrenDia ? "ĐÃ GHI THỰC TẾ TRÊN ĐĨA" : "Không đổi",
                kq.KichThuocBytes, kq.ThoiGianSuaFile, kq.NoiDungXml);
        }

        private void cboMauXPath_SelectedIndexChanged(object sender, EventArgs e)
        {
            CauXPathMau m = cboMauXPath.SelectedItem as CauXPathMau;
            if (m == null) return;
            cboFileXPath.SelectedItem = m.TenFile;
            txtBieuThucXPath.Text = m.BieuThuc;
            if (!_dangNap) ThucThiXPath();
        }

        private void btnChayXPath_Click(object sender, EventArgs e)
        {
            ThucThiXPath();
        }

        private void ThucThiXPath()
        {
            string tep = Convert.ToString(cboFileXPath.SelectedItem) ?? TepXml.NhanVien;
            try
            {
                KetQuaXPath kq = _xmlTool.ThucThiXPath(tep, txtBieuThucXPath.Text);
                dgvKetQuaXPath.DataSource = null;
                dgvKetQuaXPath.DataSource = kq.CacNut;
                if (kq.LaGiaTriDon)
                {
                    lblKetQuaXPath.Text = string.Format("Giá trị đơn ({0}): {1}  ·  {2:0.##} ms", kq.KieuKetQua, kq.GiaTriDon, kq.ThoiGianMs);
                    txtXmlNutChon.Text = kq.GiaTriDon;
                }
                else
                {
                    lblKetQuaXPath.Text = string.Format("Tìm thấy {0} nút ({1})  ·  {2:0.##} ms", kq.CacNut.Count, kq.KieuKetQua, kq.ThoiGianMs);
                    txtXmlNutChon.Text = kq.CacNut.Count > 0 ? kq.CacNut[0].XmlNgoai : "(Không tìm thấy nút phù hợp)";
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }
    }
}
