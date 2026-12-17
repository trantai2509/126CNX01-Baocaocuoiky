using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Quản lý bộ phận — dải thẻ thống kê (mỗi bộ phận một thẻ), lưới danh sách bộ phận,
    /// thẻ chỉnh sửa bên phải (mã, tên, trưởng bộ phận, mô tả) và danh sách nhân viên thuộc bộ phận đang chọn.
    /// </summary>
    public partial class UcBoPhan : UcBase
    {
        private const int KhoangThe = 12;
        private const int CaoThe = 92;
        private const int RongTheToiThieu = 136;

        private readonly List<StatCard> _the = new List<StatCard>();
        private List<BoPhan> _ds = new List<BoPhan>();
        private bool _dangNap;
        private bool _dangThemMoi;
        private bool _duocSua;

        /// <summary>Khởi tạo màn hình (dữ liệu được nạp trong TaiDuLieu).</summary>
        public UcBoPhan()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;

            GridHelper.ApDung(dgvBoPhan);
            GridHelper.ApDung(dgvThanhVien);
            dgvBoPhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThanhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            GridHelper.CanGiua(colSoNhanVien);
            GridHelper.ChipCot(dgvThanhVien, colTvTrangThai.Name, UcNhanVien_TienIch.MauChipTrangThai);
            GridHelper.TrangThaiRong(dgvBoPhan, "Chưa có bộ phận nào");
            GridHelper.TrangThaiRong(dgvThanhVien, "Bộ phận chưa có nhân viên");
            GridHelper.BatVeDemDoi(flpThe);

            cardDanhSach.BieuTuongTieuDe = Theme.Icon.DanhSach;
            cardThanhVien.BieuTuongTieuDe = Theme.Icon.NhanVien;
            cardChinhSua.BieuTuongTieuDe = Theme.Icon.BoPhan;
            btnThemMoi.BieuTuong = Theme.Icon.Them;
            btnXoa.BieuTuong = Theme.Icon.Xoa;
            btnLuu.BieuTuong = Theme.Icon.Luu;
        }

        /// <summary>Tiêu đề màn hình.</summary>
        public override string TieuDe
        {
            get { return "Quản lý bộ phận"; }
        }

        /// <summary>Mô tả ngắn của màn hình.</summary>
        public override string MoTa
        {
            get { return "Phục vụ, bếp, thu ngân, bảo vệ, tạp vụ..."; }
        }

        /// <summary>Nạp lại danh sách bộ phận và thẻ thống kê; giữ bộ phận đang chọn.</summary>
        public override void TaiDuLieu()
        {
            NapLai(_dangThemMoi ? null : MaDangChon());
        }

        private void NapLai(string maChon)
        {
            _duocSua = DuocSua(ChucNang.BoPhan);
            try
            {
                _ds = new BoPhanBUS().LayTatCa() ?? new List<BoPhan>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                _ds = new List<BoPhan>();
            }
            VeTheThongKe();

            _dangNap = true;
            try
            {
                dgvBoPhan.DataSource = _ds;
                if (!ChonBoPhan(maChon))
                {
                    if (_ds.Count > 0) ChonBoPhan(_ds[0].MaBP);
                    else dgvBoPhan.ClearSelection();
                }
            }
            finally
            {
                _dangNap = false;
            }
            _dangThemMoi = false;
            HienThiBoPhanChon();
            CapNhatQuyen();
        }

        private BoPhan BoPhanDangChon()
        {
            return UcNhanVien_TienIch.DongDangChon(dgvBoPhan) as BoPhan;
        }

        private string MaDangChon()
        {
            BoPhan bp = BoPhanDangChon();
            return bp == null ? null : bp.MaBP;
        }

        private bool ChonBoPhan(string ma)
        {
            if (string.IsNullOrEmpty(ma)) return false;
            return UcNhanVien_TienIch.ChonDong(dgvBoPhan,
                o => o is BoPhan && string.Equals(((BoPhan)o).MaBP, ma, StringComparison.OrdinalIgnoreCase));
        }

        private void CapNhatQuyen()
        {
            btnThemMoi.Visible = _duocSua;
            btnLuu.Visible = _duocSua;
            btnXoa.Visible = _duocSua;
            txtTen.ReadOnly = !_duocSua;
            txtMoTa.ReadOnly = !_duocSua;
            cboTruong.Enabled = _duocSua;
            btnXoa.Enabled = !_dangThemMoi && BoPhanDangChon() != null;
            if (!_duocSua) cardChinhSua.MoTaTieuDe = "Chỉ xem";
        }

        #region Thẻ thống kê

        private void VeTheThongKe()
        {
            flpThe.SuspendLayout();
            try
            {
                foreach (StatCard c in _the)
                {
                    c.Click -= TheThongKe_Click;
                    flpThe.Controls.Remove(c);
                    c.Dispose();
                }
                _the.Clear();
                Color[] bangMau = Theme.BangMauBieuDo;
                for (int i = 0; i < _ds.Count; i++)
                {
                    BoPhan bp = _ds[i];
                    StatCard c = new StatCard();
                    c.TieuDe = bp.TenBoPhan;
                    c.GiaTri = Convert.ToString(bp.SoNhanVien);
                    c.MoTa = "Trưởng: " + (string.IsNullOrWhiteSpace(bp.TenTruongBoPhan) ? "chưa có" : bp.TenTruongBoPhan);
                    c.BieuTuong = Theme.Icon.BoPhan;
                    c.MauNhan = bangMau != null && bangMau.Length > 0 ? bangMau[i % bangMau.Length] : Theme.Primary;
                    c.Cursor = Cursors.Hand;
                    c.Tag = bp.MaBP;
                    c.Margin = new Padding(0);
                    c.Click += TheThongKe_Click;
                    _the.Add(c);
                    flpThe.Controls.Add(c);
                }
            }
            finally
            {
                flpThe.ResumeLayout(false);
            }
            CanChinhThe();
        }

        /// <summary>Chia đều độ rộng các thẻ; quá hẹp thì xuống hàng và cân số thẻ mỗi hàng.</summary>
        private void CanChinhThe()
        {
            int n = _the.Count;
            if (n == 0)
            {
                flpThe.Height = 0;
                return;
            }
            int w = flpThe.ClientSize.Width;
            if (w <= 0) return;
            int moiHang = Math.Max(1, Math.Min(n, (w + KhoangThe) / (RongTheToiThieu + KhoangThe)));
            int soHang = (n + moiHang - 1) / moiHang;
            moiHang = (n + soHang - 1) / soHang;
            int rong = (w - (moiHang - 1) * KhoangThe) / moiHang;
            bool hep = rong < 180;
            flpThe.SuspendLayout();
            for (int i = 0; i < n; i++)
            {
                bool cuoiHang = i % moiHang == moiHang - 1;
                bool hangCuoi = i / moiHang == soHang - 1;
                _the[i].Size = new Size(rong, CaoThe);
                _the[i].Margin = new Padding(0, 0, cuoiHang ? 0 : KhoangThe, hangCuoi ? 0 : KhoangThe);
                // Thẻ hẹp: bỏ biểu tượng và rút gọn tên trưởng bộ phận để chữ không bị cắt.
                string truong = i < _ds.Count ? _ds[i].TenTruongBoPhan : null;
                _the[i].BieuTuong = hep ? "" : Theme.Icon.BoPhan;
                _the[i].MoTa = "Trưởng: " + (string.IsNullOrWhiteSpace(truong) ? "chưa có" : (hep ? TenNgan(truong) : truong.Trim()));
            }
            flpThe.ResumeLayout(true);
            flpThe.Height = soHang * CaoThe + (soHang - 1) * KhoangThe;
        }

        /// <summary>Tên gọi ngắn: hai chữ cuối của họ tên (ví dụ "Đỗ Khánh Hương" → "Khánh Hương").</summary>
        private static string TenNgan(string hoTen)
        {
            string[] tu = hoTen.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return tu.Length <= 2 ? hoTen.Trim() : tu[tu.Length - 2] + " " + tu[tu.Length - 1];
        }

        private void TheThongKe_Click(object sender, EventArgs e)
        {
            Control c = sender as Control;
            if (c != null) ChonBoPhan(c.Tag as string);
        }

        #endregion

        #region Thẻ chỉnh sửa và danh sách nhân viên

        private void HienThiBoPhanChon()
        {
            BoPhan bp = BoPhanDangChon();
            khungTen.CoLoi = false;
            if (bp == null)
            {
                txtMa.Text = "";
                txtTen.Text = "";
                txtMoTa.Text = "";
                NapTruongBoPhan(null, null);
                NapThanhVien(null);
                cardChinhSua.MoTaTieuDe = "Chưa chọn bộ phận";
                btnXoa.Enabled = false;
                return;
            }
            txtMa.Text = bp.MaBP;
            txtTen.Text = bp.TenBoPhan;
            txtMoTa.Text = bp.MoTa;
            NapTruongBoPhan(bp.MaBP, bp.MaTruongBoPhan);
            NapThanhVien(bp);
            cardChinhSua.MoTaTieuDe = _duocSua ? bp.MaBP : "Chỉ xem";
            btnXoa.Enabled = true;
            for (int i = 0; i < _the.Count; i++)
            {
                _the[i].MauMoTa = string.Equals(_the[i].Tag as string, bp.MaBP, StringComparison.OrdinalIgnoreCase)
                    ? Theme.Primary : Theme.TextSecondary;
            }
        }

        private void NapTruongBoPhan(string maBP, string maTruong)
        {
            cboTruong.BeginUpdate();
            try
            {
                cboTruong.Items.Clear();
                cboTruong.Items.Add(new UcNhanVien_MucChon(null, "(Chưa có)"));
                if (!string.IsNullOrEmpty(maBP))
                {
                    foreach (NhanVien nv in new NhanVienBUS().TimKiem("", maBP))
                    {
                        bool laTruong = string.Equals(nv.MaNV, maTruong, StringComparison.OrdinalIgnoreCase);
                        if (nv.TrangThai == TrangThaiNhanVien.DangLam || laTruong)
                            cboTruong.Items.Add(new UcNhanVien_MucChon(nv.MaNV, nv.HoTen + " · " + nv.ChucVu));
                    }
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                cboTruong.EndUpdate();
            }
            UcNhanVien_TienIch.ChonGiaTri(cboTruong, string.IsNullOrEmpty(maTruong) ? null : maTruong);
        }

        private void NapThanhVien(BoPhan bp)
        {
            List<NhanVien> ds = new List<NhanVien>();
            if (bp != null)
            {
                try
                {
                    ds = new NhanVienBUS().TimKiem("", bp.MaBP) ?? new List<NhanVien>();
                }
                catch (Exception ex)
                {
                    ThongBao.Loi(ex);
                }
            }
            dgvThanhVien.DataSource = ds;
            dgvThanhVien.ClearSelection();
            int dangLam = ds.Count(x => x.TrangThai == TrangThaiNhanVien.DangLam);
            cardThanhVien.MoTaTieuDe = bp == null ? "" : dangLam + "/" + ds.Count + " đang làm";
            Luoi_SizeChanged(null, EventArgs.Empty);
        }

        private void BatDauThemMoi()
        {
            if (!_duocSua) return;
            _dangThemMoi = true;
            _dangNap = true;
            try
            {
                dgvBoPhan.ClearSelection();
            }
            finally
            {
                _dangNap = false;
            }
            try
            {
                txtMa.Text = new BoPhanBUS().TaoMaMoi();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            txtTen.Text = "";
            txtMoTa.Text = "";
            khungTen.CoLoi = false;
            NapTruongBoPhan(null, null);
            NapThanhVien(null);
            cardChinhSua.MoTaTieuDe = "Thêm mới";
            btnXoa.Enabled = false;
            txtTen.Focus();
        }

        private void LuuBoPhan()
        {
            if (!_duocSua) return;
            string ten = txtTen.Text.Trim();
            if (ten.Length == 0)
            {
                khungTen.CoLoi = true;
                txtTen.Focus();
                ThongBao.CanhBao("Vui lòng nhập tên bộ phận.");
                return;
            }
            if (!_dangThemMoi && BoPhanDangChon() == null) return;
            BoPhan bp = new BoPhan();
            bp.MaBP = txtMa.Text.Trim();
            bp.TenBoPhan = ten;
            bp.MoTa = txtMoTa.Text.Trim();
            bp.MaTruongBoPhan = UcNhanVien_TienIch.GiaTriChon(cboTruong) as string;
            bool them = _dangThemMoi;
            string thongBao = them ? "Đã thêm bộ phận " + ten + "." : "Đã lưu thay đổi bộ phận " + ten + ".";
            if (ThucHien(() =>
                {
                    BoPhanBUS bus = new BoPhanBUS();
                    if (them) bus.Them(bp);
                    else bus.CapNhat(bp);
                }, thongBao))
            {
                _dangThemMoi = false;
                NapLai(bp.MaBP);
            }
        }

        private void XoaBoPhan()
        {
            BoPhan bp = BoPhanDangChon();
            if (bp == null || !_duocSua || _dangThemMoi) return;
            string lyDo;
            try
            {
                lyDo = new BoPhanBUS().KiemTraXoa(bp.MaBP);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }
            if (!string.IsNullOrEmpty(lyDo))
            {
                ThongBao.CanhBao(lyDo);
                return;
            }
            if (!ThongBao.XacNhan("Xóa bộ phận \"" + bp.TenBoPhan + "\" (" + bp.MaBP + ")?\nThao tác này không thể hoàn tác.",
                    "Xóa bộ phận", "Xóa", true)) return;
            int viTri = dgvBoPhan.SelectedRows.Count > 0 ? dgvBoPhan.SelectedRows[0].Index : 0;
            if (ThucHien(() => new BoPhanBUS().Xoa(bp.MaBP), "Đã xóa bộ phận " + bp.TenBoPhan + "."))
            {
                string maKe = null;
                if (_ds.Count > 1)
                {
                    List<BoPhan> conLai = _ds.Where(x => x.MaBP != bp.MaBP).ToList();
                    maKe = conLai[Math.Min(viTri, conLai.Count - 1)].MaBP;
                }
                NapLai(maKe);
            }
        }

        #endregion

        #region Sự kiện

        private void UcBoPhan_SizeChanged(object sender, EventArgs e)
        {
            if (tlpNoiDung.ColumnStyles.Count > 2)
                tlpNoiDung.ColumnStyles[2].Width = Width >= 1500 ? 376F : 336F;
        }

        private void flpThe_SizeChanged(object sender, EventArgs e)
        {
            CanChinhThe();
        }

        /// <summary>Ẩn bớt cột phụ khi lưới hẹp để không có thanh cuộn ngang.</summary>
        private void Luoi_SizeChanged(object sender, EventArgs e)
        {
            int w = dgvBoPhan.DisplayRectangle.Width;
            if (w > 0)
            {
                colTruongBoPhan.Visible = w >= 460;
                colMoTa.Visible = w >= 570;
            }
            w = dgvThanhVien.DisplayRectangle.Width;
            if (w > 0) colTvChucVu.Visible = w >= 440;
        }

        private void txtTen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            LuuBoPhan();
        }

        private void dgvBoPhan_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            if (BoPhanDangChon() == null) return;
            _dangThemMoi = false;
            HienThiBoPhanChon();
        }

        private void dgvBoPhan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !_duocSua) return;
            txtTen.Focus();
            txtTen.SelectAll();
        }

        private void dgvBoPhan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && _duocSua)
            {
                e.Handled = true;
                XoaBoPhan();
            }
        }

        private void dgvBoPhan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colTruongBoPhan.Index) return;
            if (string.IsNullOrWhiteSpace(Convert.ToString(e.Value)))
            {
                e.Value = "Chưa có";
                e.CellStyle.ForeColor = Theme.TextMuted;
                e.FormattingApplied = true;
            }
        }

        private void txtTen_TextChanged(object sender, EventArgs e)
        {
            if (khungTen.CoLoi) khungTen.CoLoi = false;
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            BatDauThemMoi();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            LuuBoPhan();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            XoaBoPhan();
        }

        #endregion
    }
}
