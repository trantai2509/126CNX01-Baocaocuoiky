using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Sao lưu và phục hồi toàn bộ dữ liệu XML (nén .zip).</summary>
    public class SaoLuuBUS
    {
        private const string TienTo = "SaoLuu_";

        private static XmlDataContext Context
        {
            get { return XmlDataContext.Current; }
        }

        /// <summary>Nén mọi file Data\*.xml thành SaoLuu\SaoLuu_yyyyMMdd_HHmmss.zip; trả về đường dẫn.</summary>
        public string SaoLuu()
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CaiDat);
            return TaoBanSaoLuu("");
        }

        /// <summary>Các bản sao lưu, mới nhất trước.</summary>
        public List<ThongTinSaoLuu> LayDanhSach()
        {
            var ds = new List<ThongTinSaoLuu>();
            if (!Directory.Exists(Context.ThuMucSaoLuu)) return ds;
            foreach (string file in Directory.GetFiles(Context.ThuMucSaoLuu, "*.zip"))
            {
                var fi = new FileInfo(file);
                var tt = new ThongTinSaoLuu { TenFile = fi.Name, DuongDan = fi.FullName, KichThuoc = fi.Length, ThoiGian = fi.LastWriteTime };
                DateTime t;
                if (fi.Name.StartsWith(TienTo, StringComparison.OrdinalIgnoreCase) && fi.Name.Length >= TienTo.Length + 15
                    && DateTime.TryParseExact(fi.Name.Substring(TienTo.Length, 15), "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out t))
                    tt.ThoiGian = t;
                try
                {
                    using (ZipArchive zip = ZipFile.OpenRead(file))
                    {
                        tt.SoFile = zip.Entries.Count(e => e.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
                    }
                }
                catch (InvalidDataException)
                {
                    tt.SoFile = 0;
                }
                ds.Add(tt);
            }
            return ds.OrderByDescending(x => x.ThoiGian).ToList();
        }

        /// <summary>
        /// Phục hồi từ file .zip: kiểm tra từng file theo XSD trước; tự sao lưu dữ liệu hiện tại;
        /// thay thế file; xóa bộ đệm và phát sự kiện thay đổi dữ liệu.
        /// </summary>
        public void PhucHoi(string duongDanZip)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CaiDat);
            if (string.IsNullOrWhiteSpace(duongDanZip) || !File.Exists(duongDanZip))
                throw new BusinessException("Không tìm thấy file sao lưu.");

            var noiDung = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (ZipArchive zip = ZipFile.OpenRead(duongDanZip))
                {
                    foreach (ZipArchiveEntry e in zip.Entries)
                    {
                        string ten = TepXml.TatCa.FirstOrDefault(t => string.Equals(t, e.Name, StringComparison.OrdinalIgnoreCase));
                        if (ten == null) continue;
                        using (var sr = new StreamReader(e.Open(), Encoding.UTF8, true))
                        {
                            noiDung[ten] = sr.ReadToEnd();
                        }
                    }
                }
            }
            catch (InvalidDataException)
            {
                throw new BusinessException("File sao lưu bị hỏng hoặc không phải định dạng .zip.");
            }

            List<string> thieu = TepXml.TatCa.Where(t => !noiDung.ContainsKey(t)).ToList();
            if (thieu.Count > 0)
                throw new BusinessException("Bản sao lưu không đầy đủ (thiếu: " + string.Join(", ", thieu)
                                            + ") nên không được phục hồi để bảo vệ toàn vẹn dữ liệu.");

            // Kiểm tra toàn bộ XSD trước khi ghi bất kỳ file nào.
            var loi = new List<string>();
            foreach (KeyValuePair<string, string> f in noiDung)
            {
                List<LoiXml> ds = Context.KiemTraNoiDung(f.Key, f.Value);
                if (ds.Count > 0) loi.Add(f.Key + ": " + string.Join("; ", ds.Take(2).Select(x => x.ToString())));
            }
            if (loi.Count > 0)
                throw new BusinessException("Bản sao lưu không hợp lệ theo lược đồ XSD nên không được phục hồi:\n" + string.Join("\n", loi));

            List<string> loiThamChieu = KiemTraToanVenThamChieu(noiDung);
            if (loiThamChieu.Count > 0)
                throw new BusinessException("Bản sao lưu bị lệch khóa ngoại giữa các tệp XML nên không được phục hồi:\n"
                                            + string.Join("\n", loiThamChieu.Take(5)));

            TaoBanSaoLuu("_TruocPhucHoi");
            foreach (KeyValuePair<string, string> f in noiDung) Context.GhiNoiDung(f.Key, f.Value);
            Context.XoaBoDem();
        }

        private static List<string> KiemTraToanVenThamChieu(Dictionary<string, string> noiDung)
        {
            var loi = new List<string>();
            XDocument docBP = XDocument.Parse(noiDung[TepXml.BoPhan]);
            XDocument docCa = XDocument.Parse(noiDung[TepXml.CaLam]);
            XDocument docNV = XDocument.Parse(noiDung[TepXml.NhanVien]);
            XDocument docPC = XDocument.Parse(noiDung[TepXml.PhanCa]);
            XDocument docCC = XDocument.Parse(noiDung[TepXml.ChamCong]);
            XDocument docLuong = XDocument.Parse(noiDung[TepXml.Luong]);
            XDocument docTK = XDocument.Parse(noiDung[TepXml.TaiKhoan]);

            var maBP = new HashSet<string>(docBP.Root.Elements("BoPhan").Select(x => (string)x.Attribute("MaBP")), StringComparer.OrdinalIgnoreCase);
            var maCa = new HashSet<string>(docCa.Root.Elements("CaLam").Select(x => (string)x.Attribute("MaCa")), StringComparer.OrdinalIgnoreCase);
            var maNV = new HashSet<string>(docNV.Root.Elements("NhanVien").Select(x => (string)x.Attribute("MaNV")), StringComparer.OrdinalIgnoreCase);
            var maPC = new HashSet<string>(docPC.Root.Elements("PhanCa").Select(x => (string)x.Attribute("MaPC")), StringComparer.OrdinalIgnoreCase);

            foreach (XElement nv in docNV.Root.Elements("NhanVien"))
            {
                string bp = (string)nv.Attribute("MaBP");
                if (!maBP.Contains(bp)) loi.Add("NhanVien " + (string)nv.Attribute("MaNV") + " tham chiếu MaBP không tồn tại: " + bp);
            }
            foreach (XElement bp in docBP.Root.Elements("BoPhan"))
            {
                string tr = (string)bp.Element("TruongBoPhan");
                if (!string.IsNullOrWhiteSpace(tr) && !maNV.Contains(tr))
                    loi.Add("BoPhan " + (string)bp.Attribute("MaBP") + " tham chiếu TruongBoPhan không tồn tại: " + tr);
            }
            foreach (XElement pc in docPC.Root.Elements("PhanCa"))
            {
                string nv = (string)pc.Attribute("MaNV");
                string ca = (string)pc.Attribute("MaCa");
                if (!maNV.Contains(nv)) loi.Add("PhanCa " + (string)pc.Attribute("MaPC") + " tham chiếu MaNV mồ côi: " + nv);
                if (!maCa.Contains(ca)) loi.Add("PhanCa " + (string)pc.Attribute("MaPC") + " tham chiếu MaCa không tồn tại: " + ca);
            }
            foreach (XElement cc in docCC.Root.Elements("ChamCong"))
            {
                string pc = (string)cc.Attribute("MaPC");
                string nv = (string)cc.Attribute("MaNV");
                if (!maPC.Contains(pc)) loi.Add("ChamCong " + (string)cc.Attribute("MaCC") + " tham chiếu MaPC mồ côi: " + pc);
                if (!maNV.Contains(nv)) loi.Add("ChamCong " + (string)cc.Attribute("MaCC") + " tham chiếu MaNV mồ côi: " + nv);
            }
            foreach (XElement ct in docLuong.Root.Elements("BangLuong").Elements("ChiTietLuong"))
            {
                string nv = (string)ct.Attribute("MaNV");
                if (!maNV.Contains(nv)) loi.Add("ChiTietLuong tham chiếu MaNV không tồn tại: " + nv);
            }
            foreach (XElement tk in docTK.Root.Elements("TaiKhoan"))
            {
                string nv = (string)tk.Element("MaNV");
                if (!string.IsNullOrWhiteSpace(nv) && !maNV.Contains(nv))
                    loi.Add("TaiKhoan " + (string)tk.Attribute("TenDangNhap") + " gắn MaNV không tồn tại: " + nv);
            }
            return loi;
        }

        public void Xoa(string duongDanZip)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CaiDat);
            string thuMuc = Path.GetFullPath(Context.ThuMucSaoLuu).TrimEnd('\\') + "\\";
            string file = Path.GetFullPath(duongDanZip ?? "");
            if (!file.StartsWith(thuMuc, StringComparison.OrdinalIgnoreCase) || !file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("Chỉ được xóa file sao lưu nằm trong thư mục SaoLuu.");
            if (!File.Exists(file)) throw new BusinessException("Không tìm thấy file sao lưu.");
            File.Delete(file);
        }

        private string TaoBanSaoLuu(string hauTo)
        {
            Directory.CreateDirectory(Context.ThuMucSaoLuu);
            string duongDan = Path.Combine(Context.ThuMucSaoLuu, TienTo + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + hauTo + ".zip");
            for (int i = 2; File.Exists(duongDan); i++)
                duongDan = Path.Combine(Context.ThuMucSaoLuu, TienTo + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + hauTo + "_" + i + ".zip");

            lock (Context.KhoaDongBo)
            {
                using (ZipArchive zip = ZipFile.Open(duongDan, ZipArchiveMode.Create))
                {
                    foreach (string ten in TepXml.TatCa)
                    {
                        string file = Context.DuongDan(ten);
                        if (File.Exists(file)) zip.CreateEntryFromFile(file, ten, CompressionLevel.Optimal);
                    }
                }
            }
            return duongDan;
        }
    }
}
