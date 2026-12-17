using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class QuanTriWebService
    {
        private readonly WebStoragePaths _paths;
        private readonly XmlMirrorService _mirror;
        private readonly WebDatabaseInitializer _dbInit;
        private readonly WebPermissionGuard _guard;

        public QuanTriWebService(WebStoragePaths paths, XmlMirrorService mirror, WebDatabaseInitializer dbInit, WebPermissionGuard guard)
        {
            _paths = paths;
            _mirror = mirror;
            _dbInit = dbInit;
            _guard = guard;
        }

        public List<ThongTinSaoLuu> LayDanhSachSaoLuu()
        {
            var ds = new List<ThongTinSaoLuu>();
            if (!Directory.Exists(_paths.SaoLuuDir)) return ds;
            foreach (string file in Directory.GetFiles(_paths.SaoLuuDir, "*.zip"))
            {
                var fi = new FileInfo(file);
                var tt = new ThongTinSaoLuu { TenFile = fi.Name, DuongDan = fi.FullName, KichThuoc = fi.Length, ThoiGian = fi.LastWriteTime };
                try
                {
                    using var zip = ZipFile.OpenRead(file);
                    tt.SoFile = zip.Entries.Count(e => e.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
                }
                catch
                {
                    tt.SoFile = 0;
                }
                ds.Add(tt);
            }
            return ds.OrderByDescending(x => x.ThoiGian).ToList();
        }

        public string TaoBanSaoLuu(string hauTo = "")
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CaiDat);
            _mirror.DongBoToanBoSqlRaXml();
            string tenFile = $"SaoLuuWeb_{DateTime.Now:yyyyMMdd_HHmmss}{hauTo}.zip";
            string dest = Path.Combine(_paths.SaoLuuDir, tenFile);
            if (File.Exists(dest)) File.Delete(dest);

            using (var zip = ZipFile.Open(dest, ZipArchiveMode.Create))
            {
                foreach (string ten in TepXml.TatCa)
                {
                    string path = _paths.GetXmlPath(ten);
                    if (File.Exists(path))
                        zip.CreateEntryFromFile(path, ten);
                }
            }
            return dest;
        }

        public void PhucHoiTuZip(Stream zipStream)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CaiDat);
            var noiDung = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using var zip = new ZipArchive(zipStream, ZipArchiveMode.Read);
                foreach (var entry in zip.Entries)
                {
                    string ten = TepXml.TatCa.FirstOrDefault(t => string.Equals(t, entry.Name, StringComparison.OrdinalIgnoreCase));
                    if (ten == null) continue;
                    using var sr = new StreamReader(entry.Open(), Encoding.UTF8, true);
                    noiDung[ten] = sr.ReadToEnd();
                }
            }
            catch (InvalidDataException)
            {
                throw new BusinessException("File sao lưu bị hỏng hoặc không phải định dạng .zip.");
            }

            var thieu = TepXml.TatCa.Where(t => !noiDung.ContainsKey(t)).ToList();
            if (thieu.Count > 0)
                throw new BusinessException($"Bản sao lưu không đầy đủ (thiếu: {string.Join(", ", thieu)}) nên không được phục hồi.");

            var loiXsd = new List<string>();
            foreach (var f in noiDung)
            {
                var ds = _mirror.KiemTraXsdNoiDung(f.Key, f.Value);
                if (ds.Count > 0) loiXsd.Add($"{f.Key}: {string.Join("; ", ds.Take(2).Select(x => x.ToString()))}");
            }
            if (loiXsd.Count > 0)
                throw new BusinessException("Bản sao lưu không hợp lệ theo XSD:\n" + string.Join("\n", loiXsd));

            var loiFk = KiemTraKhoaNgoai(noiDung);
            if (loiFk.Count > 0)
                throw new BusinessException("Bản sao lưu bị lệch khóa ngoại:\n" + string.Join("\n", loiFk.Take(5)));

            TaoBanSaoLuu("_TruocPhucHoi");
            foreach (var f in noiDung)
                File.WriteAllText(_paths.GetXmlPath(f.Key), f.Value, new UTF8Encoding(false));

            _dbInit.EnsureInitialized(forceResetFromXml: false);
            _dbInit.ReloadPrimaryFromCurrentXml();
        }

        public void KhoiPhucDuLieuDemo()
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CaiDat);
            _dbInit.EnsureInitialized(forceResetFromXml: true);
        }

        private static List<string> KiemTraKhoaNgoai(Dictionary<string, string> noiDung)
        {
            var loi = new List<string>();
            var docBP = XDocument.Parse(noiDung[TepXml.BoPhan]);
            var docCa = XDocument.Parse(noiDung[TepXml.CaLam]);
            var docNV = XDocument.Parse(noiDung[TepXml.NhanVien]);
            var docPC = XDocument.Parse(noiDung[TepXml.PhanCa]);
            var docCC = XDocument.Parse(noiDung[TepXml.ChamCong]);
            var docLuong = XDocument.Parse(noiDung[TepXml.Luong]);
            var docTK = XDocument.Parse(noiDung[TepXml.TaiKhoan]);

            var maBP = new HashSet<string>(docBP.Root.Elements("BoPhan").Select(x => (string)x.Attribute("MaBP")), StringComparer.OrdinalIgnoreCase);
            var maCa = new HashSet<string>(docCa.Root.Elements("CaLam").Select(x => (string)x.Attribute("MaCa")), StringComparer.OrdinalIgnoreCase);
            var maNV = new HashSet<string>(docNV.Root.Elements("NhanVien").Select(x => (string)x.Attribute("MaNV")), StringComparer.OrdinalIgnoreCase);
            var maPC = new HashSet<string>(docPC.Root.Elements("PhanCa").Select(x => (string)x.Attribute("MaPC")), StringComparer.OrdinalIgnoreCase);

            foreach (var nv in docNV.Root.Elements("NhanVien"))
                if (!maBP.Contains((string)nv.Attribute("MaBP"))) loi.Add($"NhanVien {(string)nv.Attribute("MaNV")} tham chiếu MaBP không tồn tại.");
            foreach (var pc in docPC.Root.Elements("PhanCa"))
            {
                if (!maNV.Contains((string)pc.Attribute("MaNV"))) loi.Add($"PhanCa {(string)pc.Attribute("MaPC")} tham chiếu MaNV mồ côi.");
                if (!maCa.Contains((string)pc.Attribute("MaCa"))) loi.Add($"PhanCa {(string)pc.Attribute("MaPC")} tham chiếu MaCa không tồn tại.");
            }
            foreach (var cc in docCC.Root.Elements("ChamCong"))
                if (!maPC.Contains((string)cc.Attribute("MaPC"))) loi.Add($"ChamCong {(string)cc.Attribute("MaCC")} tham chiếu MaPC mồ côi.");
            foreach (var ct in docLuong.Root.Elements("BangLuong").Elements("ChiTietLuong"))
                if (!maNV.Contains((string)ct.Attribute("MaNV"))) loi.Add($"ChiTietLuong {(string)ct.Attribute("MaNV")} không tồn tại.");
            foreach (var tk in docTK.Root.Elements("TaiKhoan"))
            {
                string link = (string)tk.Element("MaNV");
                if (!string.IsNullOrWhiteSpace(link) && !maNV.Contains(link)) loi.Add($"TaiKhoan {(string)tk.Attribute("TenDangNhap")} liên kết MaNV mồ côi.");
            }
            return loi;
        }
    }
}
