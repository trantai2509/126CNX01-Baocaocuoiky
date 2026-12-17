using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Nghiệp vụ chấm công: ghi nhận giờ vào/ra, đi muộn, về sớm, nghỉ; tổng hợp tháng.</summary>
    public class ChamCongBUS
    {
        private readonly ChamCongDAL _dal = new ChamCongDAL();
        private readonly PhanCaDAL _pcDal = new PhanCaDAL();

        /// <summary>Các ca đã phân trong ngày ghép với kết quả chấm công (lọc theo ca / bộ phận nếu khác null).</summary>
        public List<DongChamCong> LayBangChamCongNgay(DateTime ngay, string maCa = null, string maBP = null)
        {
            ngay = ngay.Date;
            IEnumerable<PhanCa> phanCa = _pcDal.LayTheoNgay(ngay);
            if (!string.IsNullOrWhiteSpace(maCa)) phanCa = phanCa.Where(p => p.MaCa == maCa);

            var nhanVien = new NhanVienDAL().LayTatCa().ToDictionary(n => n.MaNV, StringComparer.OrdinalIgnoreCase);
            var caLam = new CaLamDAL().LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var tenBoPhan = new BoPhanDAL().LayTatCa().ToDictionary(b => b.MaBP, b => b.TenBoPhan, StringComparer.OrdinalIgnoreCase);
            var chamCong = _dal.LayTheoNgay(ngay).GroupBy(c => c.MaPC).ToDictionary(g => g.Key, g => g.First());

            var ds = new List<DongChamCong>();
            foreach (PhanCa pc in phanCa)
            {
                NhanVien nv;
                nhanVien.TryGetValue(pc.MaNV, out nv);
                if (!string.IsNullOrWhiteSpace(maBP) && (nv == null || nv.MaBP != maBP)) continue;
                CaLam ca;
                caLam.TryGetValue(pc.MaCa, out ca);
                ChamCong cc;
                chamCong.TryGetValue(pc.MaPC, out cc);
                string tenBP;

                var dong = new DongChamCong
                {
                    MaPC = pc.MaPC,
                    Ngay = pc.Ngay,
                    MaNV = pc.MaNV,
                    HoTen = nv != null ? nv.HoTen : pc.MaNV,
                    TenBoPhan = nv != null && nv.MaBP != null && tenBoPhan.TryGetValue(nv.MaBP, out tenBP) ? tenBP : "(Không rõ)",
                    MaCa = pc.MaCa,
                    TenCa = ca != null ? ca.TenCa : pc.MaCa,
                    KhungGio = ca != null ? ca.KhungGio : "",
                    MauCa = ca != null ? ca.MauHienThi : "#94A3B8"
                };
                if (cc != null)
                {
                    dong.MaCC = cc.MaCC;
                    dong.GioVao = cc.GioVao;
                    dong.GioRa = cc.GioRa;
                    dong.TrangThai = cc.TrangThai;
                    dong.SoPhutMuon = cc.SoPhutMuon;
                    dong.SoPhutVeSom = cc.SoPhutVeSom;
                    dong.SoGioLam = cc.SoGioLam;
                    dong.SoGioTangCa = cc.SoGioTangCa;
                    dong.GhiChu = cc.GhiChu;
                }
                ds.Add(dong);
            }

            return ds.OrderBy(d => caLam.TryGetValue(d.MaCa, out CaLam c) ? c.GioBatDau : TimeSpan.Zero)
                     .ThenBy(d => d.TenBoPhan, StringComparer.CurrentCulture)
                     .ThenBy(d => d.HoTen, StringComparer.CurrentCulture)
                     .ToList();
        }

        public ChamCong LayTheoPhanCa(string maPC)
        {
            return _dal.LayTheoPhanCa(maPC);
        }

        /// <summary>
        /// Ghi nhận (thêm mới hoặc cập nhật) chấm công cho một phân ca, tính trạng thái bằng QuyTac.TinhCong.
        /// trangThaiNghi = NghiCoPhep/NghiKhongPhep để ghi nghỉ (khi đó bỏ qua giờ vào/ra).
        /// soGioTangCaDieuChinh khác null: quản lý điều chỉnh số giờ tăng ca (0..12, bội số 0,5).
        /// </summary>
        public ChamCong GhiNhan(string maPC, TimeSpan? gioVao, TimeSpan? gioRa, TrangThaiChamCong? trangThaiNghi,
                                string ghiChu, decimal? soGioTangCaDieuChinh = null)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.ChamCong);
            PhanCa pc = _pcDal.LayTheoMa(maPC);
            if (pc == null) throw new BusinessException("Không tìm thấy phân ca " + maPC + ".");
            if (pc.Ngay.Date > DateTime.Today) throw new BusinessException("Không thể chấm công cho ca của ngày trong tương lai.");
            new KhoaThang().BaoLoiNeuKhoa(pc.Ngay, "thay đổi dữ liệu chấm công");

            CaLam ca = new CaLamDAL().LayTheoMa(pc.MaCa);
            if (ca == null) throw new BusinessException("Ca " + pc.MaCa + " của phân ca này không còn tồn tại.");

            if (trangThaiNghi.HasValue && trangThaiNghi.Value.LaCoMat()) trangThaiNghi = null;
            bool laNghi = trangThaiNghi.HasValue;
            if (laNghi)
            {
                gioVao = null;
                gioRa = null;
            }
            gioVao = CatGiay(gioVao);
            gioRa = CatGiay(gioRa);

            KetQuaTinhCong kq = QuyTac.TinhCong(ca, pc.Ngay, gioVao, gioRa, trangThaiNghi, new CauHinhDAL().Lay());

            if (soGioTangCaDieuChinh.HasValue)
            {
                decimal tc = soGioTangCaDieuChinh.Value;
                if (laNghi || !gioRa.HasValue)
                    throw new BusinessException("Chỉ điều chỉnh giờ tăng ca khi nhân viên đã chấm đủ giờ vào và giờ ra.");
                if (tc < 0 || tc > 12 || tc * 2 != Math.Truncate(tc * 2))
                    throw new BusinessException("Số giờ tăng ca phải từ 0 đến 12 và là bội số của 0,5 giờ.");
                kq.SoGioTangCa = tc;
            }

            ghiChu = QuyTac.ChuanHoaChuoi(ghiChu);
            if (ghiChu != null && ghiChu.Length > 500) throw new BusinessException("Ghi chú tối đa 500 ký tự.");

            ChamCong cu = _dal.LayTheoPhanCa(maPC);
            var cc = new ChamCong
            {
                MaCC = cu != null ? cu.MaCC : QuyTac.TaoMaTiepTheo(_dal.LayTatCaKhoa(), "CC", 6),
                MaPC = pc.MaPC,
                MaNV = pc.MaNV,
                MaCa = pc.MaCa,
                Ngay = pc.Ngay.Date,
                GioVao = gioVao,
                GioRa = gioRa,
                TrangThai = kq.TrangThai,
                SoPhutMuon = kq.SoPhutMuon,
                SoPhutVeSom = kq.SoPhutVeSom,
                SoGioLam = kq.SoGioLam,
                SoGioTangCa = kq.SoGioTangCa,
                GhiChu = ghiChu
            };
            if (cu != null) _dal.CapNhat(cc);
            else _dal.Them(cc);
            return cc;
        }

        /// <summary>Chấm giờ vào (giữ nguyên giờ ra nếu đã có).</summary>
        public ChamCong ChamVao(string maPC, TimeSpan gio)
        {
            ChamCong cu = _dal.LayTheoPhanCa(maPC);
            bool coMat = cu != null && cu.TrangThai.LaCoMat();
            return GhiNhan(maPC, gio, coMat ? cu.GioRa : null, null, cu != null ? cu.GhiChu : null);
        }

        /// <summary>Chấm giờ ra (bắt buộc đã có giờ vào).</summary>
        public ChamCong ChamRa(string maPC, TimeSpan gio)
        {
            ChamCong cu = _dal.LayTheoPhanCa(maPC);
            if (cu == null || !cu.GioVao.HasValue)
                throw new BusinessException("Nhân viên chưa chấm giờ vào cho ca này.");
            return GhiNhan(maPC, cu.GioVao, gio, null, cu.GhiChu);
        }

        /// <summary>Xóa bản ghi chấm công của phân ca (trở về "chưa chấm công").</summary>
        public void XoaChamCong(string maPC)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.ChamCong);
            ChamCong cc = _dal.LayTheoPhanCa(maPC);
            if (cc == null) throw new BusinessException("Ca này chưa có dữ liệu chấm công.");
            new KhoaThang().BaoLoiNeuKhoa(cc.Ngay, "thay đổi dữ liệu chấm công");
            _dal.Xoa(cc.MaCC);
        }

        /// <summary>
        /// Điền "đúng giờ" (giờ vào = giờ bắt đầu ca, giờ ra = giờ kết thúc ca) cho các ca chưa chấm công
        /// trong ngày đã kết thúc. Một lần ghi file.
        /// </summary>
        public KetQuaThaoTac DienDungGio(DateTime ngay, string maCa = null, string maBP = null)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.ChamCong);
            ngay = ngay.Date;
            if (ngay > DateTime.Today) throw new BusinessException("Không thể chấm công cho ngày trong tương lai.");
            new KhoaThang().BaoLoiNeuKhoa(ngay, "thay đổi dữ liệu chấm công");

            CauHinh cauHinh = new CauHinhDAL().Lay();
            var caLam = new CaLamDAL().LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var kq = new KetQuaThaoTac();
            var moi = new List<ChamCong>();
            int so = QuyTac.LaySoLonNhat(_dal.LayTatCaKhoa(), "CC");
            DateTime bayGio = DateTime.Now;

            foreach (DongChamCong d in LayBangChamCongNgay(ngay, maCa, maBP).Where(x => !x.DaChamCong))
            {
                CaLam ca;
                if (!caLam.TryGetValue(d.MaCa, out ca))
                {
                    TienIchBUS.GhiBoQua(kq, TienIchBUS.MoTaPhanCa(d.Ngay, d.HoTen, d.TenCa, "ca không còn tồn tại"));
                    continue;
                }
                DateTime batDau, ketThuc;
                QuyTac.LayKhungCa(ca, ngay, out batDau, out ketThuc);
                if (ketThuc > bayGio)
                {
                    TienIchBUS.GhiBoQua(kq, TienIchBUS.MoTaPhanCa(d.Ngay, d.HoTen, d.TenCa, "ca chưa kết thúc"));
                    continue;
                }
                KetQuaTinhCong tinh = QuyTac.TinhCong(ca, ngay, ca.GioBatDau, ca.GioKetThuc, null, cauHinh);
                moi.Add(new ChamCong
                {
                    MaCC = QuyTac.DinhDangMa("CC", ++so, 6),
                    MaPC = d.MaPC,
                    MaNV = d.MaNV,
                    MaCa = d.MaCa,
                    Ngay = ngay,
                    GioVao = ca.GioBatDau,
                    GioRa = ca.GioKetThuc,
                    TrangThai = tinh.TrangThai,
                    SoPhutMuon = tinh.SoPhutMuon,
                    SoPhutVeSom = tinh.SoPhutVeSom,
                    SoGioLam = tinh.SoGioLam,
                    SoGioTangCa = tinh.SoGioTangCa
                });
                kq.SoThanhCong++;
            }
            if (moi.Count > 0) _dal.ThemNhieu(moi);
            TienIchBUS.HoanTatChiTiet(kq);
            return kq;
        }

        public List<ChamCong> LayTheoThang(int thang, int nam)
        {
            return _dal.LayTheoThang(thang, nam).OrderBy(c => c.Ngay).ThenBy(c => c.MaNV, StringComparer.Ordinal).ToList();
        }

        /// <summary>Tổng hợp chấm công tháng theo từng nhân viên (lọc bộ phận nếu khác null).</summary>
        public List<DongTongHopChamCong> TongHopThang(int thang, int nam, string maBP = null)
        {
            DuLieuThang dl = NapThang(thang, nam, maBP);
            var ds = new List<DongTongHopChamCong>();
            foreach (NhanVien nv in dl.NhanVien)
            {
                List<PhanCa> pcs = dl.PhanCaCua(nv.MaNV);
                List<ChamCong> ccs = dl.ChamCongCua(nv.MaNV);
                var dong = new DongTongHopChamCong
                {
                    MaNV = nv.MaNV,
                    HoTen = nv.HoTen,
                    TenBoPhan = nv.TenBoPhan,
                    SoCaPhan = pcs.Count,
                    SoCaDiLam = ccs.Count(c => c.TrangThai.LaCoMat()),
                    DungGio = ccs.Count(c => c.TrangThai == TrangThaiChamCong.DungGio),
                    DiMuon = ccs.Count(c => c.TrangThai.LaDiMuon()),
                    VeSom = ccs.Count(c => c.TrangThai.LaVeSom()),
                    NghiCoPhep = ccs.Count(c => c.TrangThai == TrangThaiChamCong.NghiCoPhep),
                    NghiKhongPhep = ccs.Count(c => c.TrangThai == TrangThaiChamCong.NghiKhongPhep),
                    ChuaCham = pcs.Count(p => !dl.MaPCDaCham.Contains(p.MaPC) && dl.DaKetThuc(p)),
                    TongPhutMuon = ccs.Where(c => c.TrangThai.LaDiMuon()).Sum(c => c.SoPhutMuon),
                    TongGioLam = ccs.Sum(c => c.SoGioLam),
                    TongGioTangCa = ccs.Sum(c => c.SoGioTangCa),
                    NgayCong = Math.Round(ccs.Where(c => c.TrangThai.LaCoMat()).Sum(c => dl.Cong(c)), 2, MidpointRounding.AwayFromZero)
                };
                dong.TyLeDungGio = dong.SoCaDiLam > 0
                    ? Math.Round(dong.DungGio * 100m / dong.SoCaDiLam, 1, MidpointRounding.AwayFromZero)
                    : 0;
                ds.Add(dong);
            }
            return ds;
        }

        /// <summary>Bảng chấm công tháng dạng ma trận nhân viên × ngày.</summary>
        public BangChamCongThang LayBangChamCongThang(int thang, int nam, string maBP = null)
        {
            DuLieuThang dl = NapThang(thang, nam, maBP);
            int soNgay = DateTime.DaysInMonth(nam, thang);
            var bang = new BangChamCongThang { Thang = thang, Nam = nam, SoNgay = soNgay };

            foreach (NhanVien nv in dl.NhanVien)
            {
                var kyHieu = new string[soNgay + 1];
                for (int i = 0; i <= soNgay; i++) kyHieu[i] = "";
                var chamCong = dl.ChamCongCua(nv.MaNV).ToDictionary(c => c.MaPC, StringComparer.OrdinalIgnoreCase);

                foreach (PhanCa pc in dl.PhanCaCua(nv.MaNV).OrderBy(p => p.Ngay).ThenBy(p => dl.GioBatDau(p.MaCa)))
                {
                    ChamCong cc;
                    string kh = chamCong.TryGetValue(pc.MaPC, out cc) ? cc.TrangThai.KyHieu() : dl.DaKetThuc(pc) ? "?" : "-";
                    int ngay = pc.Ngay.Day;
                    kyHieu[ngay] = kyHieu[ngay].Length == 0 ? kh : kyHieu[ngay] + "/" + kh;
                }

                List<ChamCong> ccs = dl.ChamCongCua(nv.MaNV);
                bang.Dong.Add(new DongBangChamCong
                {
                    MaNV = nv.MaNV,
                    HoTen = nv.HoTen,
                    TenBoPhan = nv.TenBoPhan,
                    KyHieu = kyHieu,
                    NgayCong = Math.Round(ccs.Where(c => c.TrangThai.LaCoMat()).Sum(c => dl.Cong(c)), 2, MidpointRounding.AwayFromZero),
                    SoLanDiMuon = ccs.Count(c => c.TrangThai.LaDiMuon()),
                    SoNgayNghi = ccs.Count(c => !c.TrangThai.LaCoMat()),
                    SoGioTangCa = ccs.Sum(c => c.SoGioTangCa)
                });
            }
            return bang;
        }

        // ======================================================================

        private static TimeSpan? CatGiay(TimeSpan? t)
        {
            if (!t.HasValue) return null;
            return new TimeSpan(t.Value.Hours, t.Value.Minutes, 0);
        }

        /// <summary>Nạp một lần toàn bộ dữ liệu của tháng phục vụ các phép tổng hợp.</summary>
        private DuLieuThang NapThang(int thang, int nam, string maBP)
        {
            if (thang < 1 || thang > 12) throw new BusinessException("Tháng không hợp lệ.");
            var dl = new DuLieuThang
            {
                PhanCa = _pcDal.LayTheoThang(thang, nam),
                ChamCong = _dal.LayTheoThang(thang, nam),
                Ca = new CaLamDAL().LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase),
                BayGio = DateTime.Now
            };
            dl.MaPCDaCham = new HashSet<string>(dl.ChamCong.Select(c => c.MaPC), StringComparer.OrdinalIgnoreCase);

            var coDuLieu = new HashSet<string>(dl.PhanCa.Select(p => p.MaNV).Concat(dl.ChamCong.Select(c => c.MaNV)), StringComparer.OrdinalIgnoreCase);
            var tenBoPhan = new BoPhanDAL().LayTatCa().ToDictionary(b => b.MaBP, b => b.TenBoPhan, StringComparer.OrdinalIgnoreCase);
            IEnumerable<NhanVien> nv = new NhanVienDAL().LayTatCa().Where(n => coDuLieu.Contains(n.MaNV));
            if (!string.IsNullOrWhiteSpace(maBP)) nv = nv.Where(n => n.MaBP == maBP);
            dl.NhanVien = nv.ToList();
            foreach (NhanVien n in dl.NhanVien)
            {
                string ten;
                n.TenBoPhan = n.MaBP != null && tenBoPhan.TryGetValue(n.MaBP, out ten) ? ten : "(Không rõ)";
            }
            dl.NhanVien = dl.NhanVien.OrderBy(n => n.TenBoPhan, StringComparer.CurrentCulture).ThenBy(n => n.MaNV, StringComparer.Ordinal).ToList();
            return dl;
        }

        private sealed class DuLieuThang
        {
            public List<PhanCa> PhanCa;
            public List<ChamCong> ChamCong;
            public Dictionary<string, CaLam> Ca;
            public List<NhanVien> NhanVien;
            public HashSet<string> MaPCDaCham;
            public DateTime BayGio;

            public List<PhanCa> PhanCaCua(string maNV)
            {
                return PhanCa.Where(p => p.MaNV == maNV).ToList();
            }

            public List<ChamCong> ChamCongCua(string maNV)
            {
                return ChamCong.Where(c => c.MaNV == maNV).ToList();
            }

            public TimeSpan GioBatDau(string maCa)
            {
                CaLam ca;
                return Ca.TryGetValue(maCa, out ca) ? ca.GioBatDau : TimeSpan.Zero;
            }

            /// <summary>Ca đã kết thúc (tính cả ca qua đêm).</summary>
            public bool DaKetThuc(PhanCa pc)
            {
                CaLam ca;
                if (!Ca.TryGetValue(pc.MaCa, out ca)) return pc.Ngay < BayGio.Date;
                DateTime batDau, ketThuc;
                QuyTac.LayKhungCa(ca, pc.Ngay, out batDau, out ketThuc);
                return ketThuc <= BayGio;
            }

            /// <summary>Công của một bản ghi = min(1, giờ làm / thời lượng ca).</summary>
            public decimal Cong(ChamCong cc)
            {
                CaLam ca;
                decimal thoiLuong = Ca.TryGetValue(cc.MaCa, out ca) ? ca.ThoiLuongGio : 8m;
                return thoiLuong <= 0 ? 0 : Math.Min(1m, cc.SoGioLam / thoiLuong);
            }
        }
    }
}
