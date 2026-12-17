using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Nghiệp vụ phân ca: phân nhân viên vào ca theo ngày, kiểm tra xung đột, lịch tuần.</summary>
    public class PhanCaBUS
    {
        private readonly PhanCaDAL _dal = new PhanCaDAL();

        public List<PhanCa> LayTheoNgay(DateTime ngay)
        {
            return SapXep(_dal.LayTheoNgay(ngay.Date));
        }

        public List<PhanCa> LayTheoKhoang(DateTime tuNgay, DateTime denNgay)
        {
            return SapXep(_dal.LayTheoKhoang(tuNgay.Date, denNgay.Date));
        }

        /// <summary>
        /// Lịch tuần (thứ Hai → Chủ nhật) chứa ngày cho trước: mỗi dòng một nhân viên
        /// (nhân viên đang làm + nhân viên khác nếu có ca trong tuần), lọc theo bộ phận nếu maBP khác null.
        /// </summary>
        public LichTuan LayLichTuan(DateTime ngayTrongTuan, string maBP = null)
        {
            DateTime tu = QuyTac.DauTuan(ngayTrongTuan);
            DateTime den = tu.AddDays(6);
            var lich = new LichTuan { TuNgay = tu, DenNgay = den };

            List<CaLam> dsCa = new CaLamDAL().LayTatCa().OrderBy(c => c.GioBatDau).ThenBy(c => c.MaCa, StringComparer.Ordinal).ToList();
            lich.DanhSachCa = dsCa;
            var caTheoMa = dsCa.ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var tenBoPhan = new BoPhanDAL().LayTatCa().ToDictionary(b => b.MaBP, b => b.TenBoPhan, StringComparer.OrdinalIgnoreCase);

            List<PhanCa> phanCa = _dal.LayTheoKhoang(tu, den);
            var chamCong = new ChamCongDAL().LayTheoKhoang(tu, den)
                .GroupBy(c => c.MaPC).ToDictionary(g => g.Key, g => g.First());

            foreach (PhanCa pc in phanCa)
            {
                string k = LichTuan.Khoa(pc.Ngay, pc.MaCa);
                int n;
                lich.SoNguoiTheoNgayCa[k] = (lich.SoNguoiTheoNgayCa.TryGetValue(k, out n) ? n : 0) + 1;
            }

            var coCa = new HashSet<string>(phanCa.Select(p => p.MaNV), StringComparer.OrdinalIgnoreCase);
            var theoNhanVien = phanCa.GroupBy(p => p.MaNV, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            IEnumerable<NhanVien> nhanVien = new NhanVienDAL().LayTatCa()
                .Where(nv => nv.TrangThai == TrangThaiNhanVien.DangLam || coCa.Contains(nv.MaNV));
            if (!string.IsNullOrWhiteSpace(maBP)) nhanVien = nhanVien.Where(nv => nv.MaBP == maBP);

            foreach (NhanVien nv in nhanVien.OrderBy(n => n.MaBP, StringComparer.Ordinal).ThenBy(n => n.MaNV, StringComparer.Ordinal))
            {
                string ten;
                nv.TenBoPhan = nv.MaBP != null && tenBoPhan.TryGetValue(nv.MaBP, out ten) ? ten : "(Không rõ)";
                var dong = new DongLichTuan { NhanVien = nv, TenBoPhan = nv.TenBoPhan };
                List<PhanCa> cuaNhanVien;
                theoNhanVien.TryGetValue(nv.MaNV, out cuaNhanVien);

                for (int i = 0; i < 7; i++)
                {
                    DateTime ngay = tu.AddDays(i);
                    var o = new OLichTuan { Ngay = ngay };
                    if (cuaNhanVien != null)
                    {
                        IEnumerable<PhanCa> trongNgay = cuaNhanVien.Where(p => p.Ngay == ngay)
                            .OrderBy(p => caTheoMa.TryGetValue(p.MaCa, out CaLam c) ? c.GioBatDau : TimeSpan.Zero);
                        foreach (PhanCa pc in trongNgay)
                        {
                            CaLam ca;
                            caTheoMa.TryGetValue(pc.MaCa, out ca);
                            ChamCong cc;
                            chamCong.TryGetValue(pc.MaPC, out cc);
                            o.Ca.Add(new PhanCaTrongO
                            {
                                MaPC = pc.MaPC,
                                MaCa = pc.MaCa,
                                TenCa = ca != null ? ca.TenCa : pc.MaCa,
                                MauCa = ca != null ? ca.MauHienThi : "#94A3B8",
                                DaChamCong = cc != null,
                                TrangThai = cc != null ? cc.TrangThai : (TrangThaiChamCong?)null
                            });
                        }
                    }
                    dong.O.Add(o);
                }
                lich.Dong.Add(dong);
            }
            return lich;
        }

        /// <summary>Các lý do không thể phân ca (rỗng = được phép).</summary>
        public List<string> KiemTraPhanCa(string maNV, string maCa, DateTime ngay)
        {
            ngay = ngay.Date;
            var bkt = new BoKiemTra(_dal.LayTheoKhoang(ngay.AddDays(-1), ngay.AddDays(1)));
            return bkt.KiemTra(ChuanMa(maNV), ChuanMa(maCa), ngay);
        }

        /// <summary>Phân một nhân viên vào một ca trong một ngày. Vi phạm → BusinessException.</summary>
        public PhanCa PhanCong(string maNV, string maCa, DateTime ngay, string ghiChu = null)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.PhanCa);
            ngay = ngay.Date;
            maNV = ChuanMa(maNV);
            maCa = ChuanMa(maCa);
            var bkt = new BoKiemTra(_dal.LayTheoKhoang(ngay.AddDays(-1), ngay.AddDays(1)));
            TienIchBUS.NemNeuCoLoi(bkt.KiemTra(maNV, maCa, ngay));

            ghiChu = QuyTac.ChuanHoaChuoi(ghiChu);
            if (ghiChu != null && ghiChu.Length > 500) throw new BusinessException("Ghi chú tối đa 500 ký tự.");

            var pc = new PhanCa
            {
                MaPC = QuyTac.TaoMaTiepTheo(_dal.LayTatCaKhoa(), "PC", 6),
                MaNV = maNV,
                MaCa = maCa,
                Ngay = ngay,
                GhiChu = ghiChu
            };
            _dal.Them(pc);
            return pc;
        }

        /// <summary>
        /// Phân hàng loạt: mọi (nhân viên × ca × ngày trong khoảng có thứ thuộc cacThu).
        /// Trường hợp vi phạm được bỏ qua và ghi lý do; toàn bộ được ghi trong một lần lưu file.
        /// </summary>
        public KetQuaThaoTac PhanCaHangLoat(IList<string> dsMaNV, IList<string> dsMaCa, DateTime tuNgay,
                                            DateTime denNgay, IList<DayOfWeek> cacThu)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.PhanCa);
            tuNgay = tuNgay.Date;
            denNgay = denNgay.Date;
            var loi = new List<string>();
            if (dsMaNV == null || dsMaNV.Count == 0) loi.Add("Vui lòng chọn ít nhất một nhân viên.");
            if (dsMaCa == null || dsMaCa.Count == 0) loi.Add("Vui lòng chọn ít nhất một ca.");
            if (cacThu == null || cacThu.Count == 0) loi.Add("Vui lòng chọn ít nhất một thứ trong tuần.");
            if (tuNgay > denNgay) loi.Add("Từ ngày phải trước hoặc bằng đến ngày.");
            else if ((denNgay - tuNgay).TotalDays > 61) loi.Add("Mỗi lần chỉ phân hàng loạt tối đa 62 ngày.");
            TienIchBUS.NemNeuCoLoi(loi);

            var bkt = new BoKiemTra(_dal.LayTheoKhoang(tuNgay.AddDays(-1), denNgay.AddDays(1)));
            var thu = new HashSet<DayOfWeek>(cacThu);
            var cacNgay = new List<DateTime>();
            for (DateTime ngay = tuNgay; ngay <= denNgay; ngay = ngay.AddDays(1))
                if (thu.Contains(ngay.DayOfWeek)) cacNgay.Add(ngay);

            var yeuCau = from ngay in cacNgay
                         from maNV in dsMaNV.Select(ChuanMa).Distinct()
                         from maCa in dsMaCa.Select(ChuanMa).Distinct()
                         select new PhanCa { MaNV = maNV, MaCa = maCa, Ngay = ngay };
            return ThemTheoLo(bkt, yeuCau);
        }

        /// <summary>Hủy một phân ca (không được hủy nếu đã chấm công hoặc tháng đã chốt lương).</summary>
        public void HuyPhanCa(string maPC)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.PhanCa);
            PhanCa pc = _dal.LayTheoMa(maPC);
            if (pc == null) throw new BusinessException("Không tìm thấy phân ca " + maPC + ".");
            if (new ChamCongDAL().LayTheoPhanCa(maPC) != null)
                throw new BusinessException("Ca này đã được chấm công — hãy xóa chấm công trước khi hủy phân ca.");
            new KhoaThang().BaoLoiNeuKhoa(pc.Ngay, "thay đổi lịch phân ca");
            _dal.Xoa(maPC);
        }

        /// <summary>Sao chép lịch của tuần nguồn sang tuần đích (theo cùng thứ trong tuần).</summary>
        public KetQuaThaoTac SaoChepTuan(DateTime ngayTrongTuanNguon, DateTime ngayTrongTuanDich, string maBP = null)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.PhanCa);
            DateTime nguon = QuyTac.DauTuan(ngayTrongTuanNguon);
            DateTime dich = QuyTac.DauTuan(ngayTrongTuanDich);
            if (nguon == dich) throw new BusinessException("Tuần nguồn và tuần đích phải khác nhau.");

            List<PhanCa> dsNguon = LocTheoBoPhan(_dal.LayTheoKhoang(nguon, nguon.AddDays(6)), maBP);
            if (dsNguon.Count == 0)
                throw new BusinessException("Tuần " + nguon.ToString("dd/MM") + " – " + nguon.AddDays(6).ToString("dd/MM/yyyy")
                                            + " chưa có lịch phân ca để sao chép.");

            var bkt = new BoKiemTra(_dal.LayTheoKhoang(dich.AddDays(-1), dich.AddDays(7)));
            int lech = (int)(dich - nguon).TotalDays;
            IEnumerable<PhanCa> yeuCau = SapXep(dsNguon)
                .Select(p => new PhanCa { MaNV = p.MaNV, MaCa = p.MaCa, Ngay = p.Ngay.AddDays(lech), GhiChu = p.GhiChu });
            return ThemTheoLo(bkt, yeuCau);
        }

        /// <summary>Xóa các phân ca chưa chấm công trong tuần (bỏ qua ca đã chấm / tháng đã chốt).</summary>
        public KetQuaThaoTac XoaLichTuan(DateTime ngayTrongTuan, string maBP = null)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.PhanCa);
            DateTime tu = QuyTac.DauTuan(ngayTrongTuan);
            DateTime den = tu.AddDays(6);
            List<PhanCa> ds = SapXep(LocTheoBoPhan(_dal.LayTheoKhoang(tu, den), maBP));
            HashSet<string> daCham = new ChamCongDAL().LayTapMaPCDaCham(tu, den);
            var ten = new NhanVienDAL().LayTatCa().ToDictionary(n => n.MaNV, n => n.HoTen, StringComparer.OrdinalIgnoreCase);
            var tenCa = new CaLamDAL().LayTatCa().ToDictionary(c => c.MaCa, c => c.TenCa, StringComparer.OrdinalIgnoreCase);
            var khoa = new KhoaThang();
            var kq = new KetQuaThaoTac();
            var canXoa = new List<string>();

            foreach (PhanCa pc in ds)
            {
                string lyDo = daCham.Contains(pc.MaPC) ? "đã chấm công" : khoa.DaKhoa(pc.Ngay) ? "tháng đã chốt lương" : null;
                if (lyDo == null)
                {
                    canXoa.Add(pc.MaPC);
                    continue;
                }
                string hoTen, ca;
                TienIchBUS.GhiBoQua(kq, TienIchBUS.MoTaPhanCa(pc.Ngay, ten.TryGetValue(pc.MaNV, out hoTen) ? hoTen : pc.MaNV,
                                                              tenCa.TryGetValue(pc.MaCa, out ca) ? ca : pc.MaCa, lyDo));
            }
            kq.SoThanhCong = _dal.XoaNhieu(canXoa);
            TienIchBUS.HoanTatChiTiet(kq);
            return kq;
        }

        // ======================================================================

        /// <summary>Kiểm tra + thêm một loạt phân ca (cấp mã liên tiếp, một lần ghi file).</summary>
        private KetQuaThaoTac ThemTheoLo(BoKiemTra bkt, IEnumerable<PhanCa> yeuCau)
        {
            var kq = new KetQuaThaoTac();
            var moi = new List<PhanCa>();
            int so = QuyTac.LaySoLonNhat(_dal.LayTatCaKhoa(), "PC");

            foreach (PhanCa pc in yeuCau)
            {
                List<string> loi = bkt.KiemTra(pc.MaNV, pc.MaCa, pc.Ngay);
                if (loi.Count > 0)
                {
                    TienIchBUS.GhiBoQua(kq, pc.Ngay.ToString("dd/MM") + ": " + loi[0]);
                    continue;
                }
                pc.MaPC = QuyTac.DinhDangMa("PC", ++so, 6);
                bkt.Ghi(pc);
                moi.Add(pc);
                kq.SoThanhCong++;
            }
            if (moi.Count > 0) _dal.ThemNhieu(moi);
            TienIchBUS.HoanTatChiTiet(kq);
            return kq;
        }

        private static List<PhanCa> LocTheoBoPhan(List<PhanCa> ds, string maBP)
        {
            if (string.IsNullOrWhiteSpace(maBP)) return ds;
            var thuocBoPhan = new HashSet<string>(new NhanVienDAL().LayTheoBoPhan(maBP).Select(n => n.MaNV), StringComparer.OrdinalIgnoreCase);
            return ds.Where(p => thuocBoPhan.Contains(p.MaNV)).ToList();
        }

        private static List<PhanCa> SapXep(List<PhanCa> ds)
        {
            var batDau = new CaLamDAL().LayTatCa().ToDictionary(c => c.MaCa, c => c.GioBatDau, StringComparer.OrdinalIgnoreCase);
            return ds.OrderBy(p => p.Ngay)
                     .ThenBy(p => batDau.TryGetValue(p.MaCa, out TimeSpan t) ? t : TimeSpan.Zero)
                     .ThenBy(p => p.MaNV, StringComparer.Ordinal)
                     .ToList();
        }

        private static string ChuanMa(string ma)
        {
            return (ma ?? "").Trim().ToUpperInvariant();
        }

        /// <summary>
        /// Bộ kiểm tra quy tắc phân ca trên dữ liệu trong bộ nhớ — dùng chung cho phân ca lẻ, hàng loạt và sao chép tuần,
        /// có tính cả các ca vừa được chấp nhận trong cùng một lô.
        /// </summary>
        private sealed class BoKiemTra
        {
            private readonly Dictionary<string, NhanVien> _nhanVien;
            private readonly Dictionary<string, CaLam> _ca;
            private readonly Dictionary<string, List<PhanCa>> _theoNhanVien = new Dictionary<string, List<PhanCa>>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, int> _soNguoi = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            private readonly KhoaThang _khoa = new KhoaThang();

            public BoKiemTra(IEnumerable<PhanCa> hienCo)
            {
                _nhanVien = new NhanVienDAL().LayTatCa().ToDictionary(n => n.MaNV, StringComparer.OrdinalIgnoreCase);
                _ca = new CaLamDAL().LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
                foreach (PhanCa pc in hienCo) Ghi(pc);
            }

            public void Ghi(PhanCa pc)
            {
                List<PhanCa> ds;
                if (!_theoNhanVien.TryGetValue(pc.MaNV, out ds))
                {
                    ds = new List<PhanCa>();
                    _theoNhanVien[pc.MaNV] = ds;
                }
                ds.Add(pc);
                _soNguoi[LichTuan.Khoa(pc.Ngay, pc.MaCa)] = SoNguoi(pc.Ngay, pc.MaCa) + 1;
            }

            private int SoNguoi(DateTime ngay, string maCa)
            {
                int n;
                return _soNguoi.TryGetValue(LichTuan.Khoa(ngay, maCa), out n) ? n : 0;
            }

            /// <summary>Áp dụng 7 quy tắc theo thứ tự; dừng sớm khi các kiểm tra sau không còn ý nghĩa.</summary>
            public List<string> KiemTra(string maNV, string maCa, DateTime ngay)
            {
                var loi = new List<string>();
                ngay = ngay.Date;

                NhanVien nv;
                if (string.IsNullOrEmpty(maNV) || !_nhanVien.TryGetValue(maNV, out nv))
                {
                    loi.Add("Không tìm thấy nhân viên " + maNV + ".");
                    return loi;
                }
                if (nv.TrangThai != TrangThaiNhanVien.DangLam)
                {
                    loi.Add(nv.HoTen + " đang ở trạng thái " + nv.TenTrangThai + " nên không thể phân ca.");
                    return loi;
                }

                CaLam ca;
                if (string.IsNullOrEmpty(maCa) || !_ca.TryGetValue(maCa, out ca))
                {
                    loi.Add("Không tìm thấy ca " + maCa + ".");
                    return loi;
                }
                if (ngay < nv.NgayVaoLam.Date)
                {
                    loi.Add("Ngày " + ngay.ToString("dd/MM/yyyy") + " trước ngày vào làm của " + nv.HoTen
                            + " (" + nv.NgayVaoLam.ToString("dd/MM/yyyy") + ").");
                    return loi;
                }
                if (_khoa.DaKhoa(ngay))
                {
                    loi.Add("Tháng " + ngay.ToString("MM/yyyy") + " đã chốt bảng lương — không thể thay đổi lịch phân ca.");
                    return loi;
                }

                List<PhanCa> cua;
                if (_theoNhanVien.TryGetValue(maNV, out cua))
                {
                    if (cua.Any(p => p.Ngay == ngay && string.Equals(p.MaCa, maCa, StringComparison.OrdinalIgnoreCase)))
                    {
                        loi.Add(nv.HoTen + " đã được phân " + ca.TenCa + " ngày " + ngay.ToString("dd/MM") + ".");
                        return loi;
                    }
                    foreach (PhanCa p in cua.Where(x => Math.Abs((x.Ngay - ngay).TotalDays) <= 1))
                    {
                        CaLam caKhac;
                        if (_ca.TryGetValue(p.MaCa, out caKhac) && QuyTac.TrungGio(ca, ngay, caKhac, p.Ngay))
                        {
                            loi.Add("Trùng giờ với " + caKhac.TenCa + " ngày " + p.Ngay.ToString("dd/MM") + " của " + nv.HoTen + ".");
                            return loi;
                        }
                    }
                }

                int soNguoi = SoNguoi(ngay, maCa);
                if (soNguoi >= ca.SoNguoiToiDa)
                    loi.Add(ca.TenCa + " ngày " + ngay.ToString("dd/MM") + " đã đủ " + soNguoi + "/" + ca.SoNguoiToiDa + " người.");
                return loi;
            }
        }
    }
}
