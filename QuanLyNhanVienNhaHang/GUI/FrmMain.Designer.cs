namespace QuanLyNhanVienNhaHang.GUI
{
    partial class FrmMain
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNhomNghiepVu = new System.Windows.Forms.Label();
            this.btnTongQuan = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.btnNhanVien = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.btnBoPhan = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.btnCaLam = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.btnPhanCa = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.btnChamCong = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.btnLuong = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.btnThongKe = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.lblNhomHeThong = new System.Windows.Forms.Label();
            this.btnCongCuXml = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.btnCaiDat = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.pnlNguoiDung = new System.Windows.Forms.Panel();
            this.avtNguoiDung = new QuanLyNhanVienNhaHang.GUI.Controls.AvatarBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.btnDangXuat = new QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton();
            this.pnlThuongHieu = new System.Windows.Forms.Panel();
            this.logo = new QuanLyNhanVienNhaHang.GUI.Controls.LogoBox();
            this.lblTenNhaHang = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.pnlPhai = new System.Windows.Forms.Panel();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.pnlTrangThai = new System.Windows.Forms.Panel();
            this.lblThuMuc = new System.Windows.Forms.Label();
            this.lblXml = new System.Windows.Forms.Label();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.pnlTieuDeTrai = new System.Windows.Forms.Panel();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlTieuDePhai = new System.Windows.Forms.Panel();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.btnDoiMatKhau = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.tmrDongHo = new System.Windows.Forms.Timer(this.components);
            this.ttGoiY = new System.Windows.Forms.ToolTip(this.components);
            this.pnlSidebar.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlNguoiDung.SuspendLayout();
            this.pnlThuongHieu.SuspendLayout();
            this.pnlPhai.SuspendLayout();
            this.pnlTrangThai.SuspendLayout();
            this.pnlTieuDe.SuspendLayout();
            this.pnlTieuDeTrai.SuspendLayout();
            this.pnlTieuDePhai.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlSidebar
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlSidebar.Controls.Add(this.pnlMenu);
            this.pnlSidebar.Controls.Add(this.pnlNguoiDung);
            this.pnlSidebar.Controls.Add(this.pnlThuongHieu);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(240, 729);
            this.pnlSidebar.TabIndex = 0;
            //
            // pnlMenu
            //
            this.pnlMenu.AutoScroll = true;
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlMenu.Controls.Add(this.lblNhomNghiepVu);
            this.pnlMenu.Controls.Add(this.btnTongQuan);
            this.pnlMenu.Controls.Add(this.btnNhanVien);
            this.pnlMenu.Controls.Add(this.btnBoPhan);
            this.pnlMenu.Controls.Add(this.btnCaLam);
            this.pnlMenu.Controls.Add(this.btnPhanCa);
            this.pnlMenu.Controls.Add(this.btnChamCong);
            this.pnlMenu.Controls.Add(this.btnLuong);
            this.pnlMenu.Controls.Add(this.btnThongKe);
            this.pnlMenu.Controls.Add(this.lblNhomHeThong);
            this.pnlMenu.Controls.Add(this.btnCongCuXml);
            this.pnlMenu.Controls.Add(this.btnCaiDat);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlMenu.Location = new System.Drawing.Point(0, 76);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(12, 4, 12, 8);
            this.pnlMenu.Size = new System.Drawing.Size(240, 573);
            this.pnlMenu.TabIndex = 1;
            this.pnlMenu.WrapContents = false;
            //
            // lblNhomNghiepVu
            //
            this.lblNhomNghiepVu.AutoSize = true;
            this.lblNhomNghiepVu.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhomNghiepVu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhomNghiepVu.Location = new System.Drawing.Point(26, 12);
            this.lblNhomNghiepVu.Margin = new System.Windows.Forms.Padding(14, 8, 3, 8);
            this.lblNhomNghiepVu.Name = "lblNhomNghiepVu";
            this.lblNhomNghiepVu.Size = new System.Drawing.Size(64, 13);
            this.lblNhomNghiepVu.TabIndex = 0;
            this.lblNhomNghiepVu.Text = "NGHIỆP VỤ";
            //
            // btnTongQuan
            //
            this.btnTongQuan.BieuTuong = "";
            this.btnTongQuan.Location = new System.Drawing.Point(12, 33);
            this.btnTongQuan.MaChucNang = "TongQuan";
            this.btnTongQuan.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnTongQuan.Name = "btnTongQuan";
            this.btnTongQuan.Size = new System.Drawing.Size(216, 42);
            this.btnTongQuan.TabIndex = 1;
            this.btnTongQuan.Text = "Tổng quan";
            this.btnTongQuan.Click += new System.EventHandler(this.menu_Click);
            //
            // btnNhanVien
            //
            this.btnNhanVien.BieuTuong = "";
            this.btnNhanVien.Location = new System.Drawing.Point(12, 77);
            this.btnNhanVien.MaChucNang = "NhanVien";
            this.btnNhanVien.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnNhanVien.Name = "btnNhanVien";
            this.btnNhanVien.Size = new System.Drawing.Size(216, 42);
            this.btnNhanVien.TabIndex = 2;
            this.btnNhanVien.Text = "Nhân viên";
            this.btnNhanVien.Click += new System.EventHandler(this.menu_Click);
            //
            // btnBoPhan
            //
            this.btnBoPhan.BieuTuong = "";
            this.btnBoPhan.Location = new System.Drawing.Point(12, 121);
            this.btnBoPhan.MaChucNang = "BoPhan";
            this.btnBoPhan.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnBoPhan.Name = "btnBoPhan";
            this.btnBoPhan.Size = new System.Drawing.Size(216, 42);
            this.btnBoPhan.TabIndex = 3;
            this.btnBoPhan.Text = "Bộ phận";
            this.btnBoPhan.Click += new System.EventHandler(this.menu_Click);
            //
            // btnCaLam
            //
            this.btnCaLam.BieuTuong = "";
            this.btnCaLam.Location = new System.Drawing.Point(12, 165);
            this.btnCaLam.MaChucNang = "CaLam";
            this.btnCaLam.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnCaLam.Name = "btnCaLam";
            this.btnCaLam.Size = new System.Drawing.Size(216, 42);
            this.btnCaLam.TabIndex = 4;
            this.btnCaLam.Text = "Ca làm việc";
            this.btnCaLam.Click += new System.EventHandler(this.menu_Click);
            //
            // btnPhanCa
            //
            this.btnPhanCa.BieuTuong = "";
            this.btnPhanCa.Location = new System.Drawing.Point(12, 209);
            this.btnPhanCa.MaChucNang = "PhanCa";
            this.btnPhanCa.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnPhanCa.Name = "btnPhanCa";
            this.btnPhanCa.Size = new System.Drawing.Size(216, 42);
            this.btnPhanCa.TabIndex = 5;
            this.btnPhanCa.Text = "Phân ca";
            this.btnPhanCa.Click += new System.EventHandler(this.menu_Click);
            //
            // btnChamCong
            //
            this.btnChamCong.BieuTuong = "";
            this.btnChamCong.Location = new System.Drawing.Point(12, 253);
            this.btnChamCong.MaChucNang = "ChamCong";
            this.btnChamCong.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnChamCong.Name = "btnChamCong";
            this.btnChamCong.Size = new System.Drawing.Size(216, 42);
            this.btnChamCong.TabIndex = 6;
            this.btnChamCong.Text = "Chấm công";
            this.btnChamCong.Click += new System.EventHandler(this.menu_Click);
            //
            // btnLuong
            //
            this.btnLuong.BieuTuong = "";
            this.btnLuong.Location = new System.Drawing.Point(12, 297);
            this.btnLuong.MaChucNang = "Luong";
            this.btnLuong.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnLuong.Name = "btnLuong";
            this.btnLuong.Size = new System.Drawing.Size(216, 42);
            this.btnLuong.TabIndex = 7;
            this.btnLuong.Text = "Bảng lương";
            this.btnLuong.Click += new System.EventHandler(this.menu_Click);
            //
            // btnThongKe
            //
            this.btnThongKe.BieuTuong = "";
            this.btnThongKe.Location = new System.Drawing.Point(12, 341);
            this.btnThongKe.MaChucNang = "ThongKe";
            this.btnThongKe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(216, 42);
            this.btnThongKe.TabIndex = 8;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.Click += new System.EventHandler(this.menu_Click);
            //
            // lblNhomHeThong
            //
            this.lblNhomHeThong.AutoSize = true;
            this.lblNhomHeThong.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhomHeThong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhomHeThong.Location = new System.Drawing.Point(26, 399);
            this.lblNhomHeThong.Margin = new System.Windows.Forms.Padding(14, 14, 3, 8);
            this.lblNhomHeThong.Name = "lblNhomHeThong";
            this.lblNhomHeThong.Size = new System.Drawing.Size(60, 13);
            this.lblNhomHeThong.TabIndex = 9;
            this.lblNhomHeThong.Text = "HỆ THỐNG";
            //
            // btnCongCuXml
            //
            this.btnCongCuXml.BieuTuong = "";
            this.btnCongCuXml.Location = new System.Drawing.Point(12, 420);
            this.btnCongCuXml.MaChucNang = "CongCuXml";
            this.btnCongCuXml.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnCongCuXml.Name = "btnCongCuXml";
            this.btnCongCuXml.Size = new System.Drawing.Size(216, 42);
            this.btnCongCuXml.TabIndex = 10;
            this.btnCongCuXml.Text = "Công cụ XML";
            this.btnCongCuXml.Click += new System.EventHandler(this.menu_Click);
            //
            // btnCaiDat
            //
            this.btnCaiDat.BieuTuong = "";
            this.btnCaiDat.Location = new System.Drawing.Point(12, 464);
            this.btnCaiDat.MaChucNang = "CaiDat";
            this.btnCaiDat.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnCaiDat.Name = "btnCaiDat";
            this.btnCaiDat.Size = new System.Drawing.Size(216, 42);
            this.btnCaiDat.TabIndex = 11;
            this.btnCaiDat.Text = "Cài đặt";
            this.btnCaiDat.Click += new System.EventHandler(this.menu_Click);
            //
            // pnlNguoiDung
            //
            this.pnlNguoiDung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlNguoiDung.Controls.Add(this.btnDangXuat);
            this.pnlNguoiDung.Controls.Add(this.lblVaiTro);
            this.pnlNguoiDung.Controls.Add(this.lblHoTen);
            this.pnlNguoiDung.Controls.Add(this.avtNguoiDung);
            this.pnlNguoiDung.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNguoiDung.Location = new System.Drawing.Point(0, 649);
            this.pnlNguoiDung.Name = "pnlNguoiDung";
            this.pnlNguoiDung.Size = new System.Drawing.Size(240, 80);
            this.pnlNguoiDung.TabIndex = 2;
            this.pnlNguoiDung.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlNguoiDung_Paint);
            //
            // avtNguoiDung
            //
            this.avtNguoiDung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.avtNguoiDung.Location = new System.Drawing.Point(24, 22);
            this.avtNguoiDung.Name = "avtNguoiDung";
            this.avtNguoiDung.Size = new System.Drawing.Size(36, 36);
            this.avtNguoiDung.TabIndex = 0;
            //
            // lblHoTen
            //
            this.lblHoTen.AutoEllipsis = true;
            this.lblHoTen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoTen.ForeColor = System.Drawing.Color.White;
            this.lblHoTen.Location = new System.Drawing.Point(68, 20);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(108, 20);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Người dùng";
            this.lblHoTen.UseMnemonic = false;
            //
            // lblVaiTro
            //
            this.lblVaiTro.AutoEllipsis = true;
            this.lblVaiTro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblVaiTro.Location = new System.Drawing.Point(68, 41);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(108, 18);
            this.lblVaiTro.TabIndex = 2;
            this.lblVaiTro.Text = "Vai trò";
            this.lblVaiTro.UseMnemonic = false;
            //
            // btnDangXuat
            //
            this.btnDangXuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnDangXuat.BieuTuong = "";
            this.btnDangXuat.ChiBieuTuong = true;
            this.btnDangXuat.Location = new System.Drawing.Point(182, 22);
            this.btnDangXuat.MauNenHover = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(36, 36);
            this.btnDangXuat.TabIndex = 3;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            //
            // pnlThuongHieu
            //
            this.pnlThuongHieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlThuongHieu.Controls.Add(this.lblPhuDe);
            this.pnlThuongHieu.Controls.Add(this.lblTenNhaHang);
            this.pnlThuongHieu.Controls.Add(this.logo);
            this.pnlThuongHieu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThuongHieu.Location = new System.Drawing.Point(0, 0);
            this.pnlThuongHieu.Name = "pnlThuongHieu";
            this.pnlThuongHieu.Size = new System.Drawing.Size(240, 76);
            this.pnlThuongHieu.TabIndex = 0;
            //
            // logo
            //
            this.logo.Location = new System.Drawing.Point(20, 18);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(40, 40);
            this.logo.TabIndex = 0;
            //
            // lblTenNhaHang
            //
            this.lblTenNhaHang.AutoEllipsis = true;
            this.lblTenNhaHang.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenNhaHang.ForeColor = System.Drawing.Color.White;
            this.lblTenNhaHang.Location = new System.Drawing.Point(70, 16);
            this.lblTenNhaHang.Name = "lblTenNhaHang";
            this.lblTenNhaHang.Size = new System.Drawing.Size(162, 24);
            this.lblTenNhaHang.TabIndex = 1;
            this.lblTenNhaHang.Text = "Nhà hàng";
            this.lblTenNhaHang.UseMnemonic = false;
            //
            // lblPhuDe
            //
            this.lblPhuDe.AutoEllipsis = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPhuDe.Location = new System.Drawing.Point(70, 40);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(162, 18);
            this.lblPhuDe.TabIndex = 2;
            this.lblPhuDe.Text = "Quản lý nhân sự";
            //
            // pnlPhai
            //
            this.pnlPhai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlPhai.Controls.Add(this.pnlNoiDung);
            this.pnlPhai.Controls.Add(this.pnlTrangThai);
            this.pnlPhai.Controls.Add(this.pnlTieuDe);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhai.Location = new System.Drawing.Point(240, 0);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(1110, 729);
            this.pnlPhai.TabIndex = 1;
            //
            // pnlNoiDung
            //
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(0, 72);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Padding = new System.Windows.Forms.Padding(20);
            this.pnlNoiDung.Size = new System.Drawing.Size(1110, 627);
            this.pnlNoiDung.TabIndex = 1;
            //
            // pnlTrangThai
            //
            this.pnlTrangThai.BackColor = System.Drawing.Color.White;
            this.pnlTrangThai.Controls.Add(this.lblThuMuc);
            this.pnlTrangThai.Controls.Add(this.lblXml);
            this.pnlTrangThai.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTrangThai.Location = new System.Drawing.Point(0, 699);
            this.pnlTrangThai.Name = "pnlTrangThai";
            this.pnlTrangThai.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.pnlTrangThai.Size = new System.Drawing.Size(1110, 30);
            this.pnlTrangThai.TabIndex = 2;
            this.pnlTrangThai.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTrangThai_Paint);
            //
            // lblThuMuc
            //
            this.lblThuMuc.AutoEllipsis = true;
            this.lblThuMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThuMuc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThuMuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblThuMuc.Location = new System.Drawing.Point(0, 0);
            this.lblThuMuc.Name = "lblThuMuc";
            this.lblThuMuc.Padding = new System.Windows.Forms.Padding(20, 1, 0, 0);
            this.lblThuMuc.Size = new System.Drawing.Size(770, 30);
            this.lblThuMuc.TabIndex = 0;
            this.lblThuMuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThuMuc.UseMnemonic = false;
            //
            // lblXml
            //
            this.lblXml.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblXml.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXml.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblXml.Location = new System.Drawing.Point(770, 0);
            this.lblXml.Name = "lblXml";
            this.lblXml.Padding = new System.Windows.Forms.Padding(0, 1, 20, 0);
            this.lblXml.Size = new System.Drawing.Size(340, 30);
            this.lblXml.TabIndex = 1;
            this.lblXml.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.BackColor = System.Drawing.Color.White;
            this.pnlTieuDe.Controls.Add(this.pnlTieuDeTrai);
            this.pnlTieuDe.Controls.Add(this.pnlTieuDePhai);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Padding = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.pnlTieuDe.Size = new System.Drawing.Size(1110, 72);
            this.pnlTieuDe.TabIndex = 0;
            this.pnlTieuDe.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTieuDe_Paint);
            //
            // pnlTieuDeTrai
            //
            this.pnlTieuDeTrai.Controls.Add(this.lblMoTa);
            this.pnlTieuDeTrai.Controls.Add(this.lblTieuDe);
            this.pnlTieuDeTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTieuDeTrai.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDeTrai.Name = "pnlTieuDeTrai";
            this.pnlTieuDeTrai.Padding = new System.Windows.Forms.Padding(24, 9, 8, 0);
            this.pnlTieuDeTrai.Size = new System.Drawing.Size(680, 71);
            this.pnlTieuDeTrai.TabIndex = 0;
            //
            // lblMoTa
            //
            this.lblMoTa.AutoEllipsis = true;
            this.lblMoTa.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblMoTa.Location = new System.Drawing.Point(24, 43);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(648, 20);
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.UseMnemonic = false;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDe.Location = new System.Drawing.Point(24, 9);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(648, 34);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Tổng quan";
            this.lblTieuDe.UseMnemonic = false;
            //
            // pnlTieuDePhai
            //
            this.pnlTieuDePhai.Controls.Add(this.lblThoiGian);
            this.pnlTieuDePhai.Controls.Add(this.btnDoiMatKhau);
            this.pnlTieuDePhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlTieuDePhai.Location = new System.Drawing.Point(680, 0);
            this.pnlTieuDePhai.Name = "pnlTieuDePhai";
            this.pnlTieuDePhai.Size = new System.Drawing.Size(430, 71);
            this.pnlTieuDePhai.TabIndex = 1;
            //
            // lblThoiGian
            //
            this.lblThoiGian.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblThoiGian.Location = new System.Drawing.Point(0, 16);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Size = new System.Drawing.Size(244, 40);
            this.lblThoiGian.TabIndex = 0;
            this.lblThoiGian.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnDoiMatKhau
            //
            this.btnDoiMatKhau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDoiMatKhau.BieuTuong = "";
            this.btnDoiMatKhau.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoiMatKhau.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnDoiMatKhau.Location = new System.Drawing.Point(260, 16);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(146, 40);
            this.btnDoiMatKhau.TabIndex = 1;
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.Click += new System.EventHandler(this.btnDoiMatKhau_Click);
            //
            // tmrDongHo
            //
            this.tmrDongHo.Interval = 1000;
            this.tmrDongHo.Tick += new System.EventHandler(this.tmrDongHo_Tick);
            //
            // FrmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1350, 729);
            this.Controls.Add(this.pnlPhai);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1280, 720);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý nhân viên";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlNguoiDung.ResumeLayout(false);
            this.pnlThuongHieu.ResumeLayout(false);
            this.pnlPhai.ResumeLayout(false);
            this.pnlTrangThai.ResumeLayout(false);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDeTrai.ResumeLayout(false);
            this.pnlTieuDePhai.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.FlowLayoutPanel pnlMenu;
        private System.Windows.Forms.Label lblNhomNghiepVu;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnTongQuan;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnNhanVien;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnBoPhan;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnCaLam;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnPhanCa;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnChamCong;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnLuong;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnThongKe;
        private System.Windows.Forms.Label lblNhomHeThong;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnCongCuXml;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnCaiDat;
        private System.Windows.Forms.Panel pnlNguoiDung;
        private QuanLyNhanVienNhaHang.GUI.Controls.AvatarBox avtNguoiDung;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblVaiTro;
        private QuanLyNhanVienNhaHang.GUI.Controls.SidebarButton btnDangXuat;
        private System.Windows.Forms.Panel pnlThuongHieu;
        private QuanLyNhanVienNhaHang.GUI.Controls.LogoBox logo;
        private System.Windows.Forms.Label lblTenNhaHang;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Panel pnlTrangThai;
        private System.Windows.Forms.Label lblThuMuc;
        private System.Windows.Forms.Label lblXml;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Panel pnlTieuDeTrai;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlTieuDePhai;
        private System.Windows.Forms.Label lblThoiGian;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnDoiMatKhau;
        private System.Windows.Forms.Timer tmrDongHo;
        private System.Windows.Forms.ToolTip ttGoiY;
    }
}
