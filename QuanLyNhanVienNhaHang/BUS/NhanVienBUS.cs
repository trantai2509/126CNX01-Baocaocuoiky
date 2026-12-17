using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Nghiệp vụ quản lý nhân viên: thêm, sửa, xóa, tìm kiếm, cho nghỉ việc.</summary>
    public class NhanVienBUS
    {
        private static readonly Regex MauMa = new Regex(@"^NV[0-9]{3,6}$");
        private static readonly Regex KyTuPhanCach = new Regex(@"[\s.\-]");
        private const string KhongRo = "(Không rõ)";

        private readonly NhanVienDAL _dal = new NhanVienDAL();
        private readonly BoPhanDAL _bpDal = new BoPhanDAL();

        /// <summary>Tất cả nhân viên (đã điền TenBoPhan), sắp theo MaNV.</summary>
        public List<NhanVien> LayTatCa()
        {
            return DienTenBoPhan(_dal.LayTatCa());
        }

        /// <summary>Một nhân viên (đã điền TenBoPhan) hoặc null.</summary>
        public NhanVien LayTheoMa(string maNV)
        {
            NhanVien nv = _dal.LayTheoMa(maNV);
            if (nv != null) DienTenBoPhan(new List<NhanVien> { nv });
            return nv;
        }

        /// <summary>Nhân viên có TrangThai = DangLam (đã điền TenBoPhan), sắp theo MaNV.</summary>
        public List<NhanVien> LayDangLam()
        {
            return DienTenBoPhan(_dal.LayTheoTrangThai(TrangThaiNhanVien.DangLam));
        }

        /// <summary>
        /// Tìm kiếm không phân biệt hoa thường và không dấu ("nguyen van" khớp "Nguyễn Văn An")
        /// trên MaNV, HoTen, SoDienThoai, CCCD, Email, ChucVu, TenBoPhan; kết hợp lọc theo bộ phận / trạng thái / loại hình
        /// (tham số null = không lọc). Từ khóa rỗng = lấy tất cả theo bộ lọc.
        /// </summary>
        public List<NhanVien> TimKiem(string tuKhoa, string maBP = null, TrangThaiNhanVien? trangThai = null,
                                      LoaiHinhLamViec? loaiHinh = null)
        {
            // Lọc bộ phận bằng XPath ngay trên cây XML: /DanhSachNhanVien/NhanVien[@MaBP='BP01']
            List<NhanVien> ds = string.IsNullOrWhiteSpace(maBP) ? _dal.LayTatCa() : _dal.LayTheoBoPhan(maBP.Trim());
            DienTenBoPhan(ds);

            IEnumerable<NhanVien> kq = ds;
            if (trangThai.HasValue) kq = kq.Where(n => n.TrangThai == trangThai.Value);
            if (loaiHinh.HasValue) kq = kq.Where(n => n.LoaiHinh == loaiHinh.Value);

            string k = QuyTac.BoDau(tuKhoa);
            if (k.Length > 0)
            {
                kq = kq.Where(n => new[] { n.MaNV, n.HoTen, n.SoDienThoai, n.CCCD, n.Email, n.ChucVu, n.TenBoPhan }
                    .Any(truong => QuyTac.BoDau(truong).Contains(k)));
            }
            return kq.ToList();
        }

        /// <summary>Mã kế tiếp dạng NV + 3 chữ số (NV001, NV002...).</summary>
        public string TaoMaMoi()
        {
            return QuyTac.TaoMaTiepTheo(_dal.LayTatCaKhoa(), "NV", 3);
        }

        /// <summary>Danh sách lỗi nhập liệu bằng tiếng Việt (rỗng = hợp lệ). Không ghi file.</summary>
        public List<string> KiemTra(NhanVien nv, bool laThemMoi)
        {
            var loi = new List<string>();
            if (nv == null)
            {
                loi.Add("Thiếu thông tin nhân viên.");
                return loi;
            }
            nv = nv.SaoChep();
            ChuanHoa(nv);

            // ---- Mã nhân viên
            if (string.IsNullOrWhiteSpace(nv.MaNV) || !MauMa.IsMatch(nv.MaNV))
                loi.Add("Mã nhân viên phải có dạng NV + 3 đến 6 chữ số (ví dụ NV001).");
            else if (laThemMoi && _dal.TonTai(nv.MaNV))
                loi.Add("Mã nhân viên " + nv.MaNV + " đã tồn tại.");
            else if (!laThemMoi && !_dal.TonTai(nv.MaNV))
                loi.Add("Không tìm thấy nhân viên " + nv.MaNV + ".");

            // ---- Thông tin cá nhân
            if (!QuyTac.LaHoTenHopLe(nv.HoTen))
                loi.Add("Họ tên chỉ gồm chữ cái và khoảng trắng, dài 2–50 ký tự.");

            DateTime homNay = DateTime.Today;
            if (nv.NgaySinh.Date > homNay) loi.Add("Ngày sinh không được ở tương lai.");
            else
            {
                if (nv.TinhTuoi(nv.NgayVaoLam.Date) < 15)
                    loi.Add("Nhân viên phải từ đủ 15 tuổi tại ngày vào làm (Bộ luật Lao động 2019).");
                if (nv.TinhTuoi(homNay) > 70) loi.Add("Tuổi của nhân viên không được vượt quá 70.");
            }

            List<NhanVien> nguoiKhac = _dal.LayTatCa().Where(x => x.MaNV != nv.MaNV).ToList();

            if (!QuyTac.LaCCCDHopLe(nv.CCCD)) loi.Add("Số CCCD phải gồm đúng 12 chữ số.");
            else
            {
                NhanVien trung = nguoiKhac.FirstOrDefault(x => x.CCCD == nv.CCCD);
                if (trung != null) loi.Add("Số CCCD đã thuộc về nhân viên " + trung.MaNV + " – " + trung.HoTen + ".");
            }

            if (!QuyTac.LaSoDienThoaiHopLe(nv.SoDienThoai))
                loi.Add("Số điện thoại phải gồm 10 chữ số, bắt đầu bằng 03, 05, 07, 08 hoặc 09.");
            else
            {
                NhanVien trung = nguoiKhac.FirstOrDefault(x => x.SoDienThoai == nv.SoDienThoai);
                if (trung != null) loi.Add("Số điện thoại đã thuộc về nhân viên " + trung.MaNV + " – " + trung.HoTen + ".");
            }

            if (!string.IsNullOrEmpty(nv.Email))
            {
                if (!QuyTac.LaEmailHopLe(nv.Email)) loi.Add("Email không hợp lệ.");
                else
                {
                    NhanVien trung = nguoiKhac.FirstOrDefault(x => string.Equals(x.Email, nv.Email, StringComparison.OrdinalIgnoreCase));
                    if (trung != null) loi.Add("Email đã thuộc về nhân viên " + trung.MaNV + " – " + trung.HoTen + ".");
                }
            }
            if (nv.DiaChi != null && nv.DiaChi.Length > 500) loi.Add("Địa chỉ tối đa 500 ký tự.");

            // ---- Công việc
            if (string.IsNullOrWhiteSpace(nv.MaBP)) loi.Add("Vui lòng chọn bộ phận.");
            else if (!_bpDal.TonTai(nv.MaBP)) loi.Add("Bộ phận " + nv.MaBP + " không tồn tại.");

            if (string.IsNullOrWhiteSpace(nv.ChucVu)) loi.Add("Vui lòng nhập chức vụ.");
            else if (nv.ChucVu.Length > 50) loi.Add("Chức vụ tối đa 50 ký tự.");

            if (nv.NgayVaoLam.Date > homNay.AddDays(60)) loi.Add("Ngày vào làm không được quá 60 ngày kể từ hôm nay.");
            if (nv.GhiChu != null && nv.GhiChu.Length > 500) loi.Add("Ghi chú tối đa 500 ký tự.");

            // ---- Lương
            if (nv.LoaiHinh == LoaiHinhLamViec.ToanThoiGian)
            {
                decimal toiThieu = new CauHinhDAL().Lay().LuongToiThieuVung;
                if (nv.LuongCoBan < toiThieu)
                    loi.Add("Lương cơ bản không được thấp hơn lương tối thiểu vùng " + DinhDang.Tien(toiThieu) + ".");
                else if (nv.LuongCoBan > 500000000m)
                    loi.Add("Lương cơ bản không được vượt quá 500.000.000 đ.");
            }
            else if (nv.LuongTheoGio < 20000m || nv.LuongTheoGio > 1000000m)
            {
                loi.Add("Lương theo giờ của nhân viên bán thời gian phải từ 20.000 đ đến 1.000.000 đ.");
            }
            if (nv.PhuCap < 0 || nv.PhuCap > 50000000m) loi.Add("Phụ cấp phải từ 0 đến 50.000.000 đ.");
            return loi;
        }

        /// <summary>Chuẩn hóa + kiểm tra, rồi thêm vào NhanVien.xml. Lỗi → BusinessException.</summary>
        public void Them(NhanVien nv)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.NhanVien);
            ChuanHoa(nv);
            TienIchBUS.NemNeuCoLoi(KiemTra(nv, true));
            _dal.Them(nv);
        }

        /// <summary>
        /// Chuẩn hóa + kiểm tra, rồi cập nhật trong NhanVien.xml. Nếu nhân viên thôi ở trạng thái Đang làm thì
        /// hủy các ca đã phân từ ngày mai; nếu không còn đủ điều kiện làm trưởng bộ phận thì gỡ khỏi bộ phận.
        /// </summary>
        public void CapNhat(NhanVien nv)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.NhanVien);
            ChuanHoa(nv);
            TienIchBUS.NemNeuCoLoi(KiemTra(nv, false));
            NhanVien cu = _dal.LayTheoMa(nv.MaNV);
            _dal.CapNhat(nv);

            if (cu != null && cu.TrangThai == TrangThaiNhanVien.DangLam && nv.TrangThai != TrangThaiNhanVien.DangLam)
                HuyCaTuongLai(nv.MaNV);
            GoTruongBoPhanNeuCan(nv);
        }

        /// <summary>null nếu được phép xóa; ngược lại trả về lý do (đã có chấm công / bảng lương / đang là trưởng bộ phận...).</summary>
        public string KiemTraXoa(string maNV)
        {
            NhanVien nv = _dal.LayTheoMa(maNV);
            if (nv == null) return "Không tìm thấy nhân viên " + maNV + ".";

            var lyDo = new List<string>();
            if (new ChamCongDAL().CoChamCongCuaNhanVien(maNV)) lyDo.Add("đã có dữ liệu chấm công");
            if (new LuongDAL().CoLuongCuaNhanVien(maNV)) lyDo.Add("đã có trong bảng lương");
            foreach (BoPhan bp in _bpDal.LayTatCa().Where(b => b.MaTruongBoPhan == maNV))
                lyDo.Add("đang là trưởng bộ phận " + bp.TenBoPhan);
            foreach (TaiKhoan tk in new TaiKhoanDAL().LayTatCa().Where(t => t.MaNV == maNV))
                lyDo.Add("đang gắn với tài khoản " + tk.TenDangNhap);

            if (lyDo.Count == 0) return null;
            return "Không thể xóa " + nv.MaNV + " – " + nv.HoTen + " vì " + string.Join(", ", lyDo)
                   + ". Bạn có thể chuyển nhân viên sang trạng thái \"Đã nghỉ việc\".";
        }

        /// <summary>Xóa hẳn nhân viên chưa phát sinh dữ liệu (kèm các phân ca chưa chấm công của họ).</summary>
        public void Xoa(string maNV)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.NhanVien);
            string lyDo = KiemTraXoa(maNV);
            if (lyDo != null) throw new BusinessException(lyDo);
            new PhanCaDAL().XoaTheoDieuKien("[@MaNV=" + XmlHelper.XPathLiteral(maNV) + "]");
            _dal.Xoa(maNV);
        }

        /// <summary>
        /// Chuyển trạng thái sang Đã nghỉ việc và hủy các phân ca từ ngày mai trở đi (chưa chấm công).
        /// Trả về số phân ca đã hủy.
        /// </summary>
        public int ChoNghiViec(string maNV)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.NhanVien);
            NhanVien nv = _dal.LayTheoMa(maNV);
            if (nv == null) throw new BusinessException("Không tìm thấy nhân viên " + maNV + ".");
            if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec) return 0;

            nv.TrangThai = TrangThaiNhanVien.DaNghiViec;
            _dal.CapNhat(nv);
            GoTruongBoPhanNeuCan(nv);
            return HuyCaTuongLai(maNV);
        }

        // ======================================================================

        /// <summary>Hủy các ca từ ngày mai trở đi chưa chấm công, không thuộc tháng đã khóa lương.</summary>
        private static int HuyCaTuongLai(string maNV)
        {
            var pcDal = new PhanCaDAL();
            DateTime ngayMai = DateTime.Today.AddDays(1);
            List<PhanCa> ds = pcDal.LayTheoNhanVien(maNV, ngayMai, ngayMai.AddYears(2));
            if (ds.Count == 0) return 0;

            HashSet<string> daCham = new ChamCongDAL().LayTapMaPCDaCham(ngayMai, ngayMai.AddYears(2));
            var khoa = new KhoaThang();
            List<string> canXoa = ds.Where(p => !daCham.Contains(p.MaPC) && !khoa.DaKhoa(p.Ngay)).Select(p => p.MaPC).ToList();
            return pcDal.XoaNhieu(canXoa);
        }

        /// <summary>Gỡ chức trưởng bộ phận khi nhân viên đã chuyển bộ phận khác hoặc không còn đang làm.</summary>
        private void GoTruongBoPhanNeuCan(NhanVien nv)
        {
            foreach (BoPhan bp in _bpDal.LayTatCa().Where(b => b.MaTruongBoPhan == nv.MaNV))
            {
                if (nv.MaBP != bp.MaBP || nv.TrangThai != TrangThaiNhanVien.DangLam)
                {
                    bp.MaTruongBoPhan = null;
                    _bpDal.CapNhat(bp);
                }
            }
        }

        private List<NhanVien> DienTenBoPhan(List<NhanVien> ds)
        {
            Dictionary<string, string> ten = _bpDal.LayTatCa().ToDictionary(b => b.MaBP, b => b.TenBoPhan, StringComparer.OrdinalIgnoreCase);
            foreach (NhanVien nv in ds)
            {
                string t;
                nv.TenBoPhan = nv.MaBP != null && ten.TryGetValue(nv.MaBP, out t) ? t : KhongRo;
            }
            ds.Sort((a, b) => string.CompareOrdinal(a.MaNV, b.MaNV));
            return ds;
        }

        private static void ChuanHoa(NhanVien nv)
        {
            if (nv == null) throw new ArgumentNullException("nv");
            nv.MaNV = (nv.MaNV ?? "").Trim().ToUpperInvariant();
            nv.MaBP = string.IsNullOrWhiteSpace(nv.MaBP) ? null : nv.MaBP.Trim().ToUpperInvariant();
            nv.HoTen = QuyTac.ChuanHoaHoTen(nv.HoTen);
            nv.CCCD = KyTuPhanCach.Replace(nv.CCCD ?? "", "");
            nv.SoDienThoai = KyTuPhanCach.Replace(nv.SoDienThoai ?? "", "");
            nv.Email = QuyTac.ChuanHoaChuoi(nv.Email);
            if (nv.Email != null) nv.Email = nv.Email.ToLowerInvariant();
            nv.DiaChi = QuyTac.ChuanHoaChuoi(nv.DiaChi);
            nv.ChucVu = QuyTac.ChuanHoaChuoi(nv.ChucVu);
            nv.GhiChu = QuyTac.ChuanHoaChuoi(nv.GhiChu);
            nv.NgaySinh = nv.NgaySinh.Date;
            nv.NgayVaoLam = nv.NgayVaoLam.Date;
            if (nv.LoaiHinh == LoaiHinhLamViec.ToanThoiGian) nv.LuongTheoGio = 0;
            else nv.LuongCoBan = 0;
            nv.LuongCoBan = QuyTac.LamTronTien(nv.LuongCoBan);
            nv.LuongTheoGio = QuyTac.LamTronTien(nv.LuongTheoGio);
            nv.PhuCap = QuyTac.LamTronTien(nv.PhuCap);
        }
    }
}
