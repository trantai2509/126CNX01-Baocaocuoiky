using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>
    /// Nghiệp vụ tính lương: lương theo ngày công, tăng ca, phụ cấp, thưởng, khấu trừ;
    /// vòng đời bảng lương Tạm tính → Đã chốt → Đã thanh toán.
    /// </summary>
    public class LuongBUS
    {
        private const string KhongRo = "(Không rõ)";
        private readonly LuongDAL _dal = new LuongDAL();

        /// <summary>Bảng lương của tháng (null nếu chưa tính).</summary>
        public BangLuong LayBangLuong(int thang, int nam)
        {
            return _dal.LayBangLuong(thang, nam);
        }

        /// <summary>Các kỳ lương đã có (kèm tổng tiền), kỳ mới nhất trước.</summary>
        public List<BangLuong> LayDanhSachKyLuong()
        {
            List<BangLuong> ds = _dal.LayTatCa(false);
            ds.Reverse();
            return ds;
        }

        /// <summary>Tháng đã có bảng lương ở trạng thái Đã chốt hoặc Đã thanh toán.</summary>
        public bool DaKhoa(int thang, int nam)
        {
            return new KhoaThang().DaKhoa(thang, nam);
        }

        /// <summary>Các cảnh báo trước khi tính lương (ca chưa chấm công, chưa chấm giờ ra...).</summary>
        public CanhBaoTinhLuong KiemTraTruocKhiTinh(int thang, int nam)
        {
            KiemTraKy(thang, nam);
            var cb = new CanhBaoTinhLuong { Thang = thang, Nam = nam };
            BangLuong cu = _dal.LayBangLuong(thang, nam);
            cb.DaTonTai = cu != null;
            cb.TrangThaiHienTai = cu != null ? cu.TrangThai : (TrangThaiBangLuong?)null;

            if (QuyTac.DauThang(thang, nam) > DateTime.Today)
                cb.ChiTiet.Add("Tháng " + thang.ToString("00") + "/" + nam + " chưa bắt đầu — bảng lương sẽ chưa có số liệu.");

            List<PhanCa> phanCa = new PhanCaDAL().LayTheoThang(thang, nam);
            List<ChamCong> chamCong = new ChamCongDAL().LayTheoThang(thang, nam);
            var daCham = new HashSet<string>(chamCong.Select(c => c.MaPC), StringComparer.OrdinalIgnoreCase);
            var caLam = new CaLamDAL().LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var tenNV = new NhanVienDAL().LayTatCa().ToDictionary(n => n.MaNV, n => n.HoTen, StringComparer.OrdinalIgnoreCase);
            DateTime bayGio = DateTime.Now;

            foreach (PhanCa pc in phanCa.OrderBy(p => p.Ngay))
            {
                if (daCham.Contains(pc.MaPC)) continue;
                CaLam ca;
                if (!caLam.TryGetValue(pc.MaCa, out ca)) continue;
                DateTime batDau, ketThuc;
                QuyTac.LayKhungCa(ca, pc.Ngay, out batDau, out ketThuc);
                if (ketThuc > bayGio) continue;
                cb.SoCaChuaChamCong++;
                if (cb.SoCaChuaChamCong <= 10)
                {
                    string ten;
                    cb.ChiTiet.Add(TienIchBUS.MoTaPhanCa(pc.Ngay, tenNV.TryGetValue(pc.MaNV, out ten) ? ten : pc.MaNV, ca.TenCa, "chưa chấm công"));
                }
            }
            if (cb.SoCaChuaChamCong > 10) cb.ChiTiet.Add("... và " + (cb.SoCaChuaChamCong - 10) + " ca khác chưa chấm công");

            cb.SoCaChuaChamGioRa = chamCong.Count(c => c.TrangThai.LaCoMat() && c.GioVao.HasValue && !c.GioRa.HasValue);
            if (cb.SoCaChuaChamGioRa > 0)
                cb.ChiTiet.Add(cb.SoCaChuaChamGioRa + " ca mới chấm giờ vào, chưa chấm giờ ra (chưa được tính giờ làm).");

            cb.SoNhanVienDuKien = new HashSet<string>(phanCa.Select(p => p.MaNV).Concat(chamCong.Select(c => c.MaNV)),
                                                      StringComparer.OrdinalIgnoreCase).Count;
            return cb;
        }

        /// <summary>
        /// Tính (hoặc tính lại) bảng lương tạm tính của tháng rồi lưu Luong.xml.
        /// Giữ lại ThuongKhac/KhauTruKhac/GhiChu đã nhập tay. Bảng lương đã chốt → BusinessException.
        /// </summary>
        public BangLuong TinhLuong(int thang, int nam)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.Luong);
            KiemTraKy(thang, nam);
            string ky = thang.ToString("00") + "/" + nam;
            BangLuong cu = _dal.LayBangLuong(thang, nam);
            if (cu != null && cu.DaKhoa) throw new BusinessException("Bảng lương tháng " + ky + " đã chốt — không thể tính lại.");

            CauHinh cauHinh = new CauHinhDAL().Lay();
            var caLam = new CaLamDAL().LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var tenBoPhan = new BoPhanDAL().LayTatCa().ToDictionary(b => b.MaBP, b => b.TenBoPhan, StringComparer.OrdinalIgnoreCase);
            List<ChamCong> chamCong = new ChamCongDAL().LayTheoThang(thang, nam);
            List<PhanCa> phanCa = new PhanCaDAL().LayTheoThang(thang, nam);
            var coDuLieu = new HashSet<string>(chamCong.Select(c => c.MaNV).Concat(phanCa.Select(p => p.MaNV)), StringComparer.OrdinalIgnoreCase);
            List<NhanVien> nhanVien = new NhanVienDAL().LayTatCa().Where(n => coDuLieu.Contains(n.MaNV)).ToList();
            if (nhanVien.Count == 0)
                throw new BusinessException("Tháng " + ky + " chưa có dữ liệu phân ca/chấm công để tính lương.");

            var nhapTay = cu != null
                ? cu.ChiTiet.ToDictionary(c => c.MaNV, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, ChiTietLuong>(StringComparer.OrdinalIgnoreCase);
            var theoNhanVien = chamCong.GroupBy(c => c.MaNV, StringComparer.OrdinalIgnoreCase)
                                       .ToDictionary(g => g.Key, g => (IList<ChamCong>)g.ToList(), StringComparer.OrdinalIgnoreCase);

            var bl = new BangLuong { Thang = thang, Nam = nam, TrangThai = TrangThaiBangLuong.TamTinh, NgayTinh = TienIchBUS.BayGio() };
            foreach (NhanVien nv in nhanVien)
            {
                ChiTietLuong cuCuaNV;
                nhapTay.TryGetValue(nv.MaNV, out cuCuaNV);
                IList<ChamCong> dsCC;
                if (!theoNhanVien.TryGetValue(nv.MaNV, out dsCC)) dsCC = new List<ChamCong>();
                string tenBP;
                ChiTietLuong ct = TinhChiTiet(nv, nv.MaBP != null && tenBoPhan.TryGetValue(nv.MaBP, out tenBP) ? tenBP : KhongRo,
                                              dsCC, caLam, cauHinh,
                                              cuCuaNV != null ? cuCuaNV.ThuongKhac : 0,
                                              cuCuaNV != null ? cuCuaNV.KhauTruKhac : 0,
                                              cuCuaNV != null ? cuCuaNV.GhiChu : null);
                ct.Thang = thang;
                ct.Nam = nam;
                bl.ChiTiet.Add(ct);
            }
            bl.ChiTiet = bl.ChiTiet.OrderBy(c => c.TenBoPhan, StringComparer.CurrentCulture).ThenBy(c => c.MaNV, StringComparer.Ordinal).ToList();
            _dal.Luu(bl);
            return bl;
        }

        /// <summary>Nhập thưởng khác / khấu trừ khác / ghi chú cho một nhân viên rồi tính lại tổng.</summary>
        public void CapNhatDieuChinh(int thang, int nam, string maNV, decimal thuongKhac, decimal khauTruKhac, string ghiChu)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.Luong);
            BangLuong bl = LayHoacBaoLoi(thang, nam);
            if (bl.DaKhoa) throw new BusinessException("Bảng lương " + bl.TenKy.ToLower() + " đã chốt — không thể điều chỉnh.");
            ChiTietLuong ct = bl.ChiTiet.FirstOrDefault(c => string.Equals(c.MaNV, maNV, StringComparison.OrdinalIgnoreCase));
            if (ct == null) throw new BusinessException("Nhân viên " + maNV + " không có trong bảng lương " + bl.TenKy.ToLower() + ".");

            var loi = new List<string>();
            if (thuongKhac < 0 || thuongKhac > 1000000000m) loi.Add("Thưởng khác phải từ 0 đến 1.000.000.000 đ.");
            if (khauTruKhac < 0 || khauTruKhac > 1000000000m) loi.Add("Khấu trừ khác phải từ 0 đến 1.000.000.000 đ.");
            ghiChu = QuyTac.ChuanHoaChuoi(ghiChu);
            if (ghiChu != null && ghiChu.Length > 500) loi.Add("Ghi chú tối đa 500 ký tự.");
            TienIchBUS.NemNeuCoLoi(loi);

            ct.ThuongKhac = QuyTac.LamTronTien(thuongKhac);
            ct.KhauTruKhac = QuyTac.LamTronTien(khauTruKhac);
            ct.GhiChu = ghiChu;
            TinhTong(ct);
            _dal.Luu(bl);
        }

        /// <summary>Tạm tính → Đã chốt.</summary>
        public void ChotBangLuong(int thang, int nam, string nguoiChot)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.Luong);
            BangLuong bl = LayHoacBaoLoi(thang, nam);
            if (bl.TrangThai != TrangThaiBangLuong.TamTinh)
                throw new BusinessException("Chỉ chốt được bảng lương đang ở trạng thái Tạm tính.");
            if (bl.ChiTiet.Count == 0) throw new BusinessException("Bảng lương chưa có nhân viên nào.");
            bl.TrangThai = TrangThaiBangLuong.DaChot;
            bl.NgayChot = TienIchBUS.BayGio();
            string ten = (nguoiChot ?? "").Trim().ToLowerInvariant();
            bl.NguoiChot = System.Text.RegularExpressions.Regex.IsMatch(ten, @"^[a-z0-9_.]{3,30}$") ? ten : null;
            _dal.Luu(bl);
        }

        /// <summary>Đã chốt → Tạm tính (chỉ Quản trị; không áp dụng cho bảng đã thanh toán).</summary>
        public void MoKhoaBangLuong(int thang, int nam)
        {
            BangLuong bl = LayHoacBaoLoi(thang, nam);
            if (bl.TrangThai == TrangThaiBangLuong.DaThanhToan)
                throw new BusinessException("Bảng lương đã thanh toán, không thể mở khóa.");
            if (bl.TrangThai != TrangThaiBangLuong.DaChot)
                throw new BusinessException("Bảng lương chưa chốt nên không cần mở khóa.");
            if (PhienDangNhap.DaDangNhap && !PhienDangNhap.LaQuanTri)
                throw new BusinessException("Chỉ Quản trị mới được mở khóa bảng lương.");
            bl.TrangThai = TrangThaiBangLuong.TamTinh;
            bl.NgayChot = null;
            bl.NguoiChot = null;
            _dal.Luu(bl);
        }

        /// <summary>Đã chốt → Đã thanh toán.</summary>
        public void DanhDauDaThanhToan(int thang, int nam)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.Luong);
            BangLuong bl = LayHoacBaoLoi(thang, nam);
            if (bl.TrangThai != TrangThaiBangLuong.DaChot)
                throw new BusinessException("Chỉ bảng lương đã chốt mới được đánh dấu đã thanh toán.");
            bl.TrangThai = TrangThaiBangLuong.DaThanhToan;
            _dal.Luu(bl);
        }

        /// <summary>Xóa bảng lương (chỉ khi đang Tạm tính).</summary>
        public void XoaBangLuong(int thang, int nam)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.Luong);
            BangLuong bl = LayHoacBaoLoi(thang, nam);
            if (bl.TrangThai != TrangThaiBangLuong.TamTinh)
                throw new BusinessException("Chỉ xóa được bảng lương đang ở trạng thái Tạm tính.");
            _dal.Xoa(thang, nam);
        }

        /// <summary>Lịch sử lương của một nhân viên qua các tháng.</summary>
        public List<ChiTietLuong> LayLichSuLuong(string maNV)
        {
            return _dal.LayLichSuNhanVien(maNV);
        }

        /// <summary>
        /// Hàm thuần tính chi tiết lương một nhân viên trong tháng từ danh sách chấm công của tháng đó.
        /// Công thức: xem tài liệu thiết kế (mục "Công thức tính lương").
        /// </summary>
        public static ChiTietLuong TinhChiTiet(NhanVien nv, string tenBoPhan, IList<ChamCong> dsChamCong,
                                               IDictionary<string, CaLam> caTheoMa, CauHinh cauHinh,
                                               decimal thuongKhac, decimal khauTruKhac, string ghiChu)
        {
            if (nv == null) throw new ArgumentNullException("nv");
            if (cauHinh == null) throw new ArgumentNullException("cauHinh");

            bool toanThoiGian = nv.LoaiHinh == LoaiHinhLamViec.ToanThoiGian;
            decimal ngayCongChuan = cauHinh.NgayCongChuan > 0 ? cauHinh.NgayCongChuan : 26m;
            decimal luongNgay, luongGio;
            if (toanThoiGian)
            {
                luongNgay = nv.LuongCoBan / ngayCongChuan;
                luongGio = luongNgay / 8m;
            }
            else
            {
                luongGio = nv.LuongTheoGio;
                luongNgay = luongGio * 8m;
            }

            var ct = new ChiTietLuong
            {
                MaNV = nv.MaNV,
                HoTen = nv.HoTen,
                TenBoPhan = string.IsNullOrWhiteSpace(tenBoPhan) ? KhongRo : tenBoPhan,
                LoaiHinh = nv.LoaiHinh,
                LuongCoBan = nv.LuongCoBan,
                LuongTheoGio = nv.LuongTheoGio,
                NgayCongChuan = ngayCongChuan
            };

            decimal ngayCong = 0, soGioLam = 0, soGioTangCa = 0, phuCapCaDem = 0, tienTangCa = 0;
            foreach (ChamCong r in dsChamCong ?? new List<ChamCong>())
            {
                if (r.TrangThai == TrangThaiChamCong.NghiCoPhep)
                {
                    ct.SoNgayNghiCoPhep++;
                    continue;
                }
                if (r.TrangThai == TrangThaiChamCong.NghiKhongPhep)
                {
                    ct.SoNgayNghiKhongPhep++;
                    continue;
                }

                CaLam ca = null;
                if (caTheoMa != null && r.MaCa != null) caTheoMa.TryGetValue(r.MaCa, out ca);
                decimal thoiLuong = ca != null && ca.ThoiLuongGio > 0 ? ca.ThoiLuongGio : 8m;
                decimal heSoCa = ca != null ? ca.HeSoLuong : 1m;

                decimal cong = Math.Min(1m, r.SoGioLam / thoiLuong);
                ngayCong += cong;
                soGioLam += r.SoGioLam;

                decimal luongCa = toanThoiGian ? cong * luongNgay : r.SoGioLam * luongGio;
                if (heSoCa > 1) phuCapCaDem += luongCa * (heSoCa - 1);

                if (r.TrangThai.LaDiMuon())
                {
                    ct.SoLanDiMuon++;
                    ct.SoPhutDiMuon += r.SoPhutMuon;
                }
                if (r.SoGioTangCa > 0)
                {
                    soGioTangCa += r.SoGioTangCa;
                    tienTangCa += r.SoGioTangCa * luongGio * QuyTac.HeSoTangCa(r.Ngay, cauHinh);
                }
            }

            ct.NgayCong = Math.Round(ngayCong, 2, MidpointRounding.AwayFromZero);
            ct.SoGioLam = Math.Round(soGioLam, 2, MidpointRounding.AwayFromZero);
            ct.SoGioTangCa = Math.Round(soGioTangCa, 2, MidpointRounding.AwayFromZero);

            // Lương theo ngày công tính trên số công đã làm tròn để diễn giải được chính xác cho nhân viên.
            ct.LuongNgayCong = QuyTac.LamTronTien(toanThoiGian ? luongNgay * ct.NgayCong : luongGio * ct.SoGioLam);
            ct.TienTangCa = QuyTac.LamTronTien(tienTangCa);
            ct.PhuCapCaDem = QuyTac.LamTronTien(phuCapCaDem);
            ct.PhuCap = QuyTac.LamTronTien(nv.PhuCap * Math.Min(1m, ct.NgayCong / ngayCongChuan));
            ct.ThuongChuyenCan = DatChuyenCan(ct, cauHinh) ? QuyTac.LamTronTien(cauHinh.ThuongChuyenCan) : 0;
            ct.ThuongKhac = QuyTac.LamTronTien(Math.Max(0, thuongKhac));

            ct.PhatDiMuon = QuyTac.LamTronTien(ct.SoLanDiMuon * cauHinh.PhatDiMuonMoiLan);
            ct.PhatNghiKhongPhep = QuyTac.LamTronTien(ct.SoNgayNghiKhongPhep * cauHinh.PhatNghiKhongPhep);
            ct.BaoHiem = toanThoiGian && ct.NgayCong >= cauHinh.SoNgayCongToiThieuDongBH
                ? QuyTac.LamTronTien(nv.LuongCoBan * cauHinh.TongTyLeBaoHiem / 100m)
                : 0;
            ct.KhauTruKhac = QuyTac.LamTronTien(Math.Max(0, khauTruKhac));
            ct.GhiChu = QuyTac.ChuanHoaChuoi(ghiChu);
            TinhTong(ct);
            return ct;
        }

        /// <summary>Diễn giải từng khoản lương bằng lời (nhiều dòng) để hiển thị cho người dùng.</summary>
        public static string GiaiThichCongThuc(ChiTietLuong ct, CauHinh cauHinh)
        {
            if (ct == null) return "";
            if (cauHinh == null) cauHinh = new CauHinh();
            var sb = new StringBuilder();
            bool toanThoiGian = ct.LoaiHinh == LoaiHinhLamViec.ToanThoiGian;
            decimal chuan = ct.NgayCongChuan > 0 ? ct.NgayCongChuan : 26m;
            decimal luongGio = toanThoiGian ? ct.LuongCoBan / chuan / 8m : ct.LuongTheoGio;

            sb.AppendLine("THU NHẬP");
            if (toanThoiGian)
            {
                sb.AppendLine("• Lương ngày công = " + DinhDang.Tien(ct.LuongCoBan) + " ÷ " + DinhDang.So(chuan) + " × "
                              + DinhDang.So(ct.NgayCong) + " công = " + DinhDang.Tien(ct.LuongNgayCong));
                sb.AppendLine("   (mỗi ca tính tối đa 1 công = giờ làm ÷ thời lượng ca)");
            }
            else
            {
                sb.AppendLine("• Lương theo giờ = " + DinhDang.So(ct.SoGioLam) + " giờ × " + DinhDang.Tien(ct.LuongTheoGio)
                              + " = " + DinhDang.Tien(ct.LuongNgayCong));
            }

            if (ct.SoGioTangCa > 0)
                sb.AppendLine("• Tăng ca = " + DinhDang.So(ct.SoGioTangCa) + " giờ × " + DinhDang.Tien(QuyTac.LamTronTien(luongGio))
                              + "/giờ × hệ số (ngày thường " + DinhDang.So(cauHinh.HeSoTangCaNgayThuong) + ", Chủ nhật "
                              + DinhDang.So(cauHinh.HeSoTangCaNgayNghi) + ", ngày lễ " + DinhDang.So(cauHinh.HeSoTangCaNgayLe)
                              + ") = " + DinhDang.Tien(ct.TienTangCa));
            else
                sb.AppendLine("• Tăng ca: không có giờ tăng ca.");

            if (ct.PhuCapCaDem > 0)
                sb.AppendLine("• Phụ cấp ca đêm (phần vượt hệ số 1 của ca, ví dụ ca tối hệ số 1,3) = " + DinhDang.Tien(ct.PhuCapCaDem));
            sb.AppendLine("• Phụ cấp = phụ cấp tháng × min(1; " + DinhDang.So(ct.NgayCong) + " ÷ " + DinhDang.So(chuan) + ") = "
                          + DinhDang.Tien(ct.PhuCap));

            if (!toanThoiGian)
                sb.AppendLine("• Thưởng chuyên cần: chỉ áp dụng cho nhân viên toàn thời gian.");
            else if (ct.ThuongChuyenCan > 0)
                sb.AppendLine("• Thưởng chuyên cần = " + DinhDang.Tien(ct.ThuongChuyenCan)
                              + " (không nghỉ không phép, đi muộn " + ct.SoLanDiMuon + " lần ≤ " + cauHinh.SoLanMuonToiDaDuocThuong
                              + ", đủ ≥ 80% ngày công chuẩn)");
            else
                sb.AppendLine("• Không đạt thưởng chuyên cần: " + LyDoKhongChuyenCan(ct, cauHinh) + ".");
            if (ct.ThuongKhac > 0) sb.AppendLine("• Thưởng khác (nhập tay) = " + DinhDang.Tien(ct.ThuongKhac));
            sb.AppendLine("→ Tổng thu nhập = " + DinhDang.Tien(ct.TongThuNhap));

            sb.AppendLine();
            sb.AppendLine("KHẤU TRỪ");
            sb.AppendLine("• Phạt đi muộn = " + ct.SoLanDiMuon + " lần × " + DinhDang.Tien(cauHinh.PhatDiMuonMoiLan) + " = " + DinhDang.Tien(ct.PhatDiMuon));
            sb.AppendLine("• Phạt nghỉ không phép = " + ct.SoNgayNghiKhongPhep + " ca × " + DinhDang.Tien(cauHinh.PhatNghiKhongPhep) + " = "
                          + DinhDang.Tien(ct.PhatNghiKhongPhep));
            if (!toanThoiGian)
                sb.AppendLine("• Bảo hiểm: nhân viên bán thời gian không trích bảo hiểm.");
            else if (ct.BaoHiem > 0)
                sb.AppendLine("• Bảo hiểm (BHXH " + DinhDang.So(cauHinh.TyLeBHXH) + "% + BHYT " + DinhDang.So(cauHinh.TyLeBHYT) + "% + BHTN "
                              + DinhDang.So(cauHinh.TyLeBHTN) + "%) = " + DinhDang.Tien(ct.LuongCoBan) + " × "
                              + DinhDang.So(cauHinh.TongTyLeBaoHiem) + "% = " + DinhDang.Tien(ct.BaoHiem));
            else
                sb.AppendLine("• Bảo hiểm: không trích vì ngày công (" + DinhDang.So(ct.NgayCong) + ") dưới "
                              + cauHinh.SoNgayCongToiThieuDongBH + " ngày.");
            if (ct.KhauTruKhac > 0) sb.AppendLine("• Khấu trừ khác (nhập tay) = " + DinhDang.Tien(ct.KhauTruKhac));
            sb.AppendLine("→ Tổng khấu trừ = " + DinhDang.Tien(ct.TongKhauTru));
            sb.AppendLine();
            sb.Append("THỰC LĨNH = max(0; " + DinhDang.Tien(ct.TongThuNhap) + " − " + DinhDang.Tien(ct.TongKhauTru) + ") = "
                      + DinhDang.Tien(ct.ThucLinh));
            return sb.ToString();
        }

        // ======================================================================

        /// <summary>Tính lại ba khoản tổng từ các khoản thành phần.</summary>
        internal static void TinhTong(ChiTietLuong ct)
        {
            ct.TongThuNhap = ct.LuongNgayCong + ct.TienTangCa + ct.PhuCap + ct.PhuCapCaDem + ct.ThuongChuyenCan + ct.ThuongKhac;
            ct.TongKhauTru = ct.PhatDiMuon + ct.PhatNghiKhongPhep + ct.BaoHiem + ct.KhauTruKhac;
            ct.ThucLinh = Math.Max(0, ct.TongThuNhap - ct.TongKhauTru);
        }

        private static bool DatChuyenCan(ChiTietLuong ct, CauHinh cauHinh)
        {
            return ct.LoaiHinh == LoaiHinhLamViec.ToanThoiGian
                   && ct.SoNgayNghiKhongPhep == 0
                   && ct.SoLanDiMuon <= cauHinh.SoLanMuonToiDaDuocThuong
                   && ct.NgayCong >= 0.8m * ct.NgayCongChuan;
        }

        private static string LyDoKhongChuyenCan(ChiTietLuong ct, CauHinh cauHinh)
        {
            var lyDo = new List<string>();
            if (ct.SoNgayNghiKhongPhep > 0) lyDo.Add("có " + ct.SoNgayNghiKhongPhep + " ca nghỉ không phép");
            if (ct.SoLanDiMuon > cauHinh.SoLanMuonToiDaDuocThuong)
                lyDo.Add("đi muộn " + ct.SoLanDiMuon + " lần (> " + cauHinh.SoLanMuonToiDaDuocThuong + ")");
            if (ct.NgayCong < 0.8m * ct.NgayCongChuan)
                lyDo.Add("ngày công " + DinhDang.So(ct.NgayCong) + " < 80% ngày công chuẩn");
            return lyDo.Count > 0 ? string.Join(", ", lyDo) : "không đủ điều kiện";
        }

        private BangLuong LayHoacBaoLoi(int thang, int nam)
        {
            KiemTraKy(thang, nam);
            BangLuong bl = _dal.LayBangLuong(thang, nam);
            if (bl == null)
                throw new BusinessException("Tháng " + thang.ToString("00") + "/" + nam + " chưa có bảng lương. Hãy tính lương trước.");
            return bl;
        }

        private static void KiemTraKy(int thang, int nam)
        {
            if (thang < 1 || thang > 12 || nam < 2000 || nam > 2100)
                throw new BusinessException("Kỳ lương không hợp lệ.");
        }
    }
}
