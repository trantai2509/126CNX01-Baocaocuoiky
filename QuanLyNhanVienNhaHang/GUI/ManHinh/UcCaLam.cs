using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Ca làm việc — biểu đồ 24 giờ của các ca, lưới danh mục ca và thẻ chỉnh sửa bên phải
    /// (tên ca, giờ bắt đầu/kết thúc, hệ số lương, định biên, màu hiển thị, mô tả) với thông tin ca qua đêm/thời lượng.
    /// </summary>
    public partial class UcCaLam : UcBase
    {
        private List<CaLam> _ds = new List<CaLam>();
        private string _maMau = "#2563EB";
        private bool _dangNap;
        private bool _dangThemMoi;
        private bool _duocSua;

        /// <summary>Khởi tạo màn hình (dữ liệu được nạp trong TaiDuLieu).</summary>
        public UcCaLam()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;

            GridHelper.ApDung(dgvCa);
            dgvCa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            GridHelper.CanGiua(colBatDau);
            GridHelper.CanGiua(colKetThuc);
            GridHelper.CanGiua(colThoiLuong);
            GridHelper.CanGiua(colHeSo);
            GridHelper.CanGiua(colDinhBien);
            GridHelper.TrangThaiRong(dgvCa, "Chưa có ca làm việc nào");

            cardBieuDo.BieuTuongTieuDe = Theme.Icon.LichGio;
            cardDanhSach.BieuTuongTieuDe = Theme.Icon.DanhSach;
            cardChinhSua.BieuTuongTieuDe = Theme.Icon.CaLam;
            btnThemMoi.BieuTuong = Theme.Icon.Them;
            btnXoa.BieuTuong = Theme.Icon.Xoa;
            btnLuu.BieuTuong = Theme.Icon.Luu;
            dtpBatDau.Value = DateTime.Today.AddHours(8);
            dtpKetThuc.Value = DateTime.Today.AddHours(16);
        }

        /// <summary>Tiêu đề màn hình.</summary>
        public override string TieuDe
        {
            get { return "Ca làm việc"; }
        }

        /// <summary>Mô tả ngắn của màn hình.</summary>
        public override string MoTa
        {
            get { return "Danh mục ca sáng, chiều, tối và quy định giờ làm"; }
        }

        /// <summary>Nạp lại danh mục ca; giữ ca đang chọn.</summary>
        public override void TaiDuLieu()
        {
            NapLai(_dangThemMoi ? null : MaDangChon());
        }

        private void NapLai(string maChon)
        {
            _duocSua = DuocSua(ChucNang.CaLam);
            try
            {
                _ds = new CaLamBUS().LayTatCa() ?? new List<CaLam>();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                _ds = new List<CaLam>();
            }
            thanhThoiGian.DatDuLieu(_ds);
            CanChinhBoCuc();

            _dangNap = true;
            try
            {
                dgvCa.DataSource = _ds;
                dgvCa_SizeChanged(null, EventArgs.Empty);
                if (!ChonCa(maChon))
                {
                    if (_ds.Count > 0) ChonCa(_ds[0].MaCa);
                    else dgvCa.ClearSelection();
                }
            }
            finally
            {
                _dangNap = false;
            }
            _dangThemMoi = false;
            HienThiCaChon();
            CapNhatQuyen();
        }

        private CaLam CaDangChon()
        {
            return UcNhanVien_TienIch.DongDangChon(dgvCa) as CaLam;
        }

        private string MaDangChon()
        {
            CaLam ca = CaDangChon();
            return ca == null ? null : ca.MaCa;
        }

        private bool ChonCa(string ma)
        {
            if (string.IsNullOrEmpty(ma)) return false;
            return UcNhanVien_TienIch.ChonDong(dgvCa,
                o => o is CaLam && string.Equals(((CaLam)o).MaCa, ma, StringComparison.OrdinalIgnoreCase));
        }

        private void CapNhatQuyen()
        {
            btnThemMoi.Visible = _duocSua;
            btnLuu.Visible = _duocSua;
            btnXoa.Visible = _duocSua;
            btnChonMau.Enabled = _duocSua;
            txtTen.ReadOnly = !_duocSua;
            txtMoTa.ReadOnly = !_duocSua;
            dtpBatDau.Enabled = _duocSua;
            dtpKetThuc.Enabled = _duocSua;
            nudHeSo.Enabled = _duocSua;
            nudSoNguoi.Enabled = _duocSua;
            btnXoa.Enabled = !_dangThemMoi && CaDangChon() != null;
            if (!_duocSua) cardChinhSua.MoTaTieuDe = "Chỉ xem";
        }

        /// <summary>Chiều cao biểu đồ theo số ca; thẻ chỉnh sửa rộng hơn trên màn hình lớn.</summary>
        private void CanChinhBoCuc()
        {
            if (tlpNoiDung.ColumnStyles.Count > 1)
                tlpNoiDung.ColumnStyles[1].Width = Width >= 1500 ? 396F : 356F;
            thanhThoiGian.ChieuCaoHang = Height >= 820 ? 52 : 44;
            int caoThe = thanhThoiGian.ChieuCaoMongMuon + cardBieuDo.ChieuCaoTieuDe + 34;
            int toiDa = Math.Max(180, (Height - 16) / 2);
            if (tlpNoiDung.RowStyles.Count > 0)
                tlpNoiDung.RowStyles[0].Height = Math.Min(toiDa, caoThe) + 16;
        }

        #region Thẻ chỉnh sửa

        private void HienThiCaChon()
        {
            CaLam ca = CaDangChon();
            thanhThoiGian.MaCaChon = ca == null ? null : ca.MaCa;
            khungTen.CoLoi = false;
            if (ca == null)
            {
                DatForm(null, "", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), 1m, 5, "#2563EB", "");
                cardChinhSua.MoTaTieuDe = "Chưa chọn ca";
                btnXoa.Enabled = false;
                return;
            }
            DatForm(ca.MaCa, ca.TenCa, ca.GioBatDau, ca.GioKetThuc, ca.HeSoLuong, ca.SoNguoiToiDa, ca.MauHienThi, ca.MoTa);
            cardChinhSua.MoTaTieuDe = _duocSua ? ca.MaCa : "Chỉ xem";
            btnXoa.Enabled = true;
        }

        private void DatForm(string ma, string ten, TimeSpan batDau, TimeSpan ketThuc, decimal heSo, int soNguoi, string mau, string moTa)
        {
            txtMa.Text = ma ?? "";
            txtTen.Text = ten ?? "";
            dtpBatDau.Value = DateTime.Today.Add(new TimeSpan(batDau.Hours, batDau.Minutes, 0));
            dtpKetThuc.Value = DateTime.Today.Add(new TimeSpan(ketThuc.Hours, ketThuc.Minutes, 0));
            nudHeSo.Value = UcNhanVien_TienIch.KepGiaTri(nudHeSo, heSo);
            nudSoNguoi.Value = UcNhanVien_TienIch.KepGiaTri(nudSoNguoi, soNguoi);
            DatMau(mau);
            txtMoTa.Text = moTa ?? "";
            CapNhatThongTinCa();
        }

        private void DatMau(string hex)
        {
            Color c = Theme.MauTuHex(hex, Theme.Primary);
            _maMau = UcNhanVien_TienIch.MaHex(c);
            lblMaMau.Text = _maMau;
            pnlMau.Invalidate();
        }

        private static TimeSpan LayGio(DateTimePicker dtp)
        {
            TimeSpan t = dtp.Value.TimeOfDay;
            return new TimeSpan(t.Hours, t.Minutes, 0);
        }

        /// <summary>Hiện "Ca trong ngày/Ca qua đêm · x giờ" theo giờ đang nhập.</summary>
        private void CapNhatThongTinCa()
        {
            TimeSpan bd = LayGio(dtpBatDau);
            TimeSpan kt = LayGio(dtpKetThuc);
            Theme.ChipColors mau;
            if (bd == kt)
            {
                lblThongTinCa.Text = "Giờ kết thúc phải khác giờ bắt đầu";
                mau = Theme.ChipNguy;
            }
            else
            {
                bool quaDem = kt < bd;
                double gio = quaDem ? 24 - bd.TotalHours + kt.TotalHours : (kt - bd).TotalHours;
                lblThongTinCa.Text = (quaDem ? "Ca qua đêm" : "Ca trong ngày") + " · " + DinhDang.So((decimal)gio) + " giờ"
                    + " · hệ số " + DinhDang.So(nudHeSo.Value);
                mau = quaDem ? Theme.ChipTim : Theme.ChipThongTin;
            }
            lblThongTinCa.MauNen = mau.Nen;
            lblThongTinCa.MauChu = mau.Chu;
        }

        private void BatDauThemMoi()
        {
            if (!_duocSua) return;
            _dangThemMoi = true;
            _dangNap = true;
            try
            {
                dgvCa.ClearSelection();
            }
            finally
            {
                _dangNap = false;
            }
            thanhThoiGian.MaCaChon = null;
            string ma = "";
            try
            {
                ma = new CaLamBUS().TaoMaMoi();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            Color[] bangMau = Theme.BangMauBieuDo;
            Color mau = bangMau != null && bangMau.Length > 0 ? bangMau[_ds.Count % bangMau.Length] : Theme.Primary;
            DatForm(ma, "", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), 1m, 5, UcNhanVien_TienIch.MaHex(mau), "");
            cardChinhSua.MoTaTieuDe = "Thêm mới";
            btnXoa.Enabled = false;
            txtTen.Focus();
        }

        private void LuuCa()
        {
            if (!_duocSua) return;
            string ten = txtTen.Text.Trim();
            if (ten.Length == 0)
            {
                khungTen.CoLoi = true;
                txtTen.Focus();
                ThongBao.CanhBao("Vui lòng nhập tên ca.");
                return;
            }
            if (!_dangThemMoi && CaDangChon() == null) return;
            CaLam ca = new CaLam();
            ca.MaCa = txtMa.Text.Trim();
            ca.TenCa = ten;
            ca.GioBatDau = LayGio(dtpBatDau);
            ca.GioKetThuc = LayGio(dtpKetThuc);
            ca.HeSoLuong = nudHeSo.Value;
            ca.SoNguoiToiDa = (int)nudSoNguoi.Value;
            ca.MauHienThi = _maMau;
            ca.MoTa = txtMoTa.Text.Trim();
            bool them = _dangThemMoi;
            string thongBao = them ? "Đã thêm ca " + ten + "." : "Đã lưu thay đổi ca " + ten + ".";
            if (ThucHien(() =>
                {
                    CaLamBUS bus = new CaLamBUS();
                    if (them) bus.Them(ca);
                    else bus.CapNhat(ca);
                }, thongBao))
            {
                _dangThemMoi = false;
                NapLai(ca.MaCa);
            }
        }

        private void XoaCa()
        {
            CaLam ca = CaDangChon();
            if (ca == null || !_duocSua || _dangThemMoi) return;
            string lyDo;
            try
            {
                lyDo = new CaLamBUS().KiemTraXoa(ca.MaCa);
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
            if (!ThongBao.XacNhan("Xóa ca \"" + ca.TenCa + "\" (" + ca.MaCa + ", " + ca.KhungGio + ")?\nThao tác này không thể hoàn tác.",
                    "Xóa ca làm", "Xóa", true)) return;
            int viTri = _ds.FindIndex(x => x.MaCa == ca.MaCa);
            if (ThucHien(() => new CaLamBUS().Xoa(ca.MaCa), "Đã xóa ca " + ca.TenCa + "."))
            {
                List<CaLam> conLai = _ds.Where(x => x.MaCa != ca.MaCa).ToList();
                NapLai(conLai.Count == 0 ? null : conLai[Math.Max(0, Math.Min(viTri, conLai.Count - 1))].MaCa);
            }
        }

        private void ChonMau()
        {
            if (!_duocSua) return;
            dlgMau.Color = Theme.MauTuHex(_maMau, Theme.Primary);
            if (dlgMau.ShowDialog(FindForm()) != DialogResult.OK) return;
            DatMau(UcNhanVien_TienIch.MaHex(dlgMau.Color));
        }

        #endregion

        #region Sự kiện

        private void UcCaLam_SizeChanged(object sender, EventArgs e)
        {
            CanChinhBoCuc();
        }

        private void dgvCa_SizeChanged(object sender, EventArgs e)
        {
            int w = dgvCa.DisplayRectangle.Width;
            if (w > 0) colMoTa.Visible = w >= 780;
        }

        private void dgvCa_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap || CaDangChon() == null) return;
            _dangThemMoi = false;
            HienThiCaChon();
        }

        private void dgvCa_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !_duocSua) return;
            txtTen.Focus();
            txtTen.SelectAll();
        }

        private void dgvCa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && _duocSua)
            {
                e.Handled = true;
                XoaCa();
            }
        }

        private void dgvCa_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (e.Value is TimeSpan)
            {
                e.Value = DinhDang.Gio((TimeSpan)e.Value);
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colThoiLuong.Index)
            {
                e.Value = DinhDang.So(Convert.ToDecimal(e.Value)) + " giờ";
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colHeSo.Index)
            {
                e.Value = "×" + DinhDang.So(Convert.ToDecimal(e.Value));
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colDinhBien.Index)
            {
                e.Value = e.Value + " người";
                e.FormattingApplied = true;
            }
        }

        private void dgvCa_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colMau.Index) return;
            string hex = Convert.ToString(e.Value) ?? "";
            bool chon = (e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected;
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~(DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.Focus));
            e.Handled = true;
            Graphics g = e.Graphics;
            GraphicsState trangThai = g.Save();
            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool coChu = e.CellBounds.Width >= 104;
                int x = coChu ? e.CellBounds.X + 10 : e.CellBounds.X + (e.CellBounds.Width - 18) / 2;
                Rectangle o = new Rectangle(x, e.CellBounds.Y + (e.CellBounds.Height - 18) / 2, 18, 18);
                using (GraphicsPath p = Theme.TaoDuongBoGoc(o, 5))
                using (SolidBrush b = new SolidBrush(Theme.MauTuHex(hex, Theme.Primary)))
                {
                    g.FillPath(b, p);
                }
                if (!coChu) return;
                Rectangle chu = new Rectangle(o.Right + 8, e.CellBounds.Y, Math.Max(0, e.CellBounds.Right - o.Right - 10), e.CellBounds.Height);
                TextRenderer.DrawText(g, hex.ToUpperInvariant(), e.CellStyle.Font ?? dgvCa.Font, chu,
                    chon ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
            finally
            {
                g.Restore(trangThai);
            }
            e.Handled = true;
        }

        private void thanhThoiGian_CaDuocChon(object sender, EventArgs e)
        {
            ChonCa(thanhThoiGian.MaCaChon);
        }

        private void Gio_ValueChanged(object sender, EventArgs e)
        {
            CapNhatThongTinCa();
        }

        private void txtTen_TextChanged(object sender, EventArgs e)
        {
            if (khungTen.CoLoi) khungTen.CoLoi = false;
        }

        private void txtTen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            LuuCa();
        }

        private void pnlMau_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, pnlMau.Width - 1, pnlMau.Height - 1);
            Color mau = Theme.MauTuHex(_maMau, Theme.Primary);
            using (GraphicsPath p = Theme.TaoDuongBoGoc(r, 8))
            {
                using (SolidBrush b = new SolidBrush(mau))
                {
                    g.FillPath(b, p);
                }
                using (Pen pen = new Pen(UcNhanVien_TienIch.Tron(mau, Color.Black, 0.15f)))
                {
                    g.DrawPath(pen, p);
                }
            }
        }

        private void pnlMau_Click(object sender, EventArgs e)
        {
            ChonMau();
        }

        private void btnChonMau_Click(object sender, EventArgs e)
        {
            ChonMau();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            BatDauThemMoi();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            LuuCa();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            XoaCa();
        }

        #endregion
    }
}
