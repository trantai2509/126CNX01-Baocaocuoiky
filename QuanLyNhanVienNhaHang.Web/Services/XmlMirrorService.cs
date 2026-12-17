using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    /// <summary>
    /// Quản lý bản sao XML của Web tại App_Data\Xml\:
    /// - Kiểm tra XSD & DTD an toàn chống XXE (trả về số dòng, cột cụ thể).
    /// - Ghi tệp XML nguyên tử theo XSD.
    /// - Phản chiếu dữ liệu từ SQL Server ra tệp XML để các tính năng XPath / XSLT / Sao lưu luôn đồng bộ.
    /// </summary>
    public class XmlMirrorService
    {
        private const string XsiNs = "http://www.w3.org/2001/XMLSchema-instance";
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly Regex KhaiBaoXml = new Regex(@"^\s*<\?xml[^>]*\?>", RegexOptions.Compiled);

        private readonly WebStoragePaths _paths;
        private readonly SqlConnectionFactory _factory;
        private readonly object _fileLock = new object();

        public XmlMirrorService(WebStoragePaths paths, SqlConnectionFactory factory)
        {
            _paths = paths;
            _factory = factory;
        }

        public string GetFilePath(string tenFile) => _paths.GetXmlPath(tenFile);

        public string ComputeSha256(string path)
        {
            if (!File.Exists(path)) return "";
            using var sha = SHA256.Create();
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            byte[] hash = sha.ComputeHash(fs);
            return BitConverter.ToString(hash).Replace("-", "");
        }

        public List<LoiXml> KiemTraXsd(string tenFile)
        {
            string path = _paths.GetXmlPath(tenFile);
            if (!File.Exists(path))
                return new List<LoiXml> { new LoiXml { MucDo = "Lỗi", NoiDung = "Không tìm thấy tệp " + tenFile + "." } };
            string xml = File.ReadAllText(path, Encoding.UTF8);
            return KiemTraXsdNoiDung(tenFile, xml);
        }

        public List<LoiXml> KiemTraXsdNoiDung(string tenFile, string xmlContent)
        {
            string xsdPath = _paths.GetSchemaPath(TepXml.TenSchema(tenFile));
            var errors = new List<LoiXml>();
            if (!File.Exists(xsdPath))
            {
                errors.Add(new LoiXml { MucDo = "Lỗi", NoiDung = "Không tìm thấy lược đồ XSD: " + Path.GetFileName(xsdPath) });
                return errors;
            }

            var schemaSet = new XmlSchemaSet { XmlResolver = new WebXmlSafeResolver(_paths) };
            using (var xrSchema = XmlReader.Create(xsdPath, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = new WebXmlSafeResolver(_paths) }))
            {
                schemaSet.Add(null, xrSchema);
            }
            schemaSet.Compile();

            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                ValidationType = ValidationType.Schema,
                Schemas = schemaSet
            };
            settings.ValidationEventHandler += (_, e) =>
            {
                errors.Add(new LoiXml
                {
                    Dong = e.Exception?.LineNumber ?? 0,
                    Cot = e.Exception?.LinePosition ?? 0,
                    MucDo = e.Severity == XmlSeverityType.Error ? "Lỗi XSD" : "Cảnh báo",
                    NoiDung = e.Message
                });
            };

            try
            {
                using var sr = new StringReader(xmlContent ?? "");
                using var xr = XmlReader.Create(sr, settings);
                while (xr.Read()) { }
            }
            catch (XmlException ex)
            {
                errors.Add(new LoiXml
                {
                    Dong = ex.LineNumber,
                    Cot = ex.LinePosition,
                    MucDo = "Lỗi cú pháp",
                    NoiDung = ex.Message
                });
            }
            return errors;
        }

        public List<LoiXml> KiemTraDtd(string tenFile)
        {
            string xmlPath = _paths.GetXmlPath(tenFile);
            string dtdPath = _paths.GetDtdPath(tenFile);
            var errors = new List<LoiXml>();
            if (!File.Exists(xmlPath))
            {
                errors.Add(new LoiXml { MucDo = "Lỗi", NoiDung = "Không tìm thấy tệp dữ liệu " + tenFile });
                return errors;
            }
            if (!File.Exists(dtdPath))
            {
                errors.Add(new LoiXml { MucDo = "Lỗi", NoiDung = "Không tìm thấy tệp DTD " + Path.GetFileName(dtdPath) });
                return errors;
            }

            string xml = File.ReadAllText(xmlPath, Encoding.UTF8);
            string doctype = $"<!DOCTYPE {TepXml.PhanTuGoc(tenFile)} SYSTEM \"{new Uri(dtdPath).AbsoluteUri}\">";
            Match m = KhaiBaoXml.Match(xml);
            xml = m.Success ? m.Value + doctype + xml.Substring(m.Length) : doctype + xml;

            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Parse,
                ValidationType = ValidationType.DTD,
                MaxCharactersFromEntities = 10240,
                XmlResolver = new WebXmlSafeResolver(_paths)
            };
            settings.ValidationEventHandler += (_, e) =>
            {
                errors.Add(new LoiXml
                {
                    Dong = e.Exception?.LineNumber ?? 0,
                    Cot = e.Exception?.LinePosition ?? 0,
                    MucDo = e.Severity == XmlSeverityType.Error ? "Lỗi DTD" : "Cảnh báo",
                    NoiDung = e.Message
                });
            };

            try
            {
                using var sr = new StringReader(xml);
                using var xr = XmlReader.Create(sr, settings);
                while (xr.Read()) { }
            }
            catch (XmlException ex)
            {
                errors.Add(new LoiXml { Dong = ex.LineNumber, Cot = ex.LinePosition, MucDo = "Lỗi cú pháp", NoiDung = ex.Message });
            }
            return errors;
        }

        public void LuuXDocumentCoKiemTraXsd(string tenFile, XDocument doc)
        {
            if (doc?.Root == null)
                throw new InvalidOperationException("Tài liệu XML rỗng.");

            XNamespace xsi = XsiNs;
            if (doc.Root.Attribute(XNamespace.Xmlns + "xsi") == null)
                doc.Root.SetAttributeValue(XNamespace.Xmlns + "xsi", XsiNs);
            doc.Root.SetAttributeValue(xsi + "noNamespaceSchemaLocation", "../Schemas/" + TepXml.TenSchema(tenFile));

            string formatted = FormatDocument(doc);
            List<LoiXml> loi = KiemTraXsdNoiDung(tenFile, formatted);
            if (loi.Count > 0)
                throw new XmlValidationException(tenFile, loi.Select(x => x.ToString()).ToList());

            string dest = _paths.GetXmlPath(tenFile);
            string temp = dest + ".tmp";
            lock (_fileLock)
            {
                File.WriteAllText(temp, formatted, new UTF8Encoding(false));
                if (File.Exists(dest))
                    File.Replace(temp, dest, dest + ".bak");
                else
                    File.Move(temp, dest);
            }
        }

        public static string FormatDocument(XDocument doc)
        {
            var sb = new StringBuilder();
            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                NewLineChars = "\r\n",
                Encoding = new UTF8Encoding(false),
                OmitXmlDeclaration = false
            };
            using (var sw = new Utf8StringWriter(sb))
            using (var xw = XmlWriter.Create(sw, settings))
            {
                doc.Save(xw);
            }
            return sb.ToString();
        }

        public int DemBanGhiTrongXml(string tenFile)
        {
            string path = _paths.GetXmlPath(tenFile);
            if (!File.Exists(path)) return 0;
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using var xr = XmlReader.Create(path, settings);
            var doc = XDocument.Load(xr);
            return doc.Root == null ? 0 : doc.Root.Elements().Count();
        }

        // =================== PHẢN CHIẾU TỪ SQL SERVER SANG APP_DATA\XML ===================

        public void DongBoBoPhanRaXml()
        {
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand("SELECT MaBP, TenBoPhan, MoTa, MaTruongBoPhan FROM dbo.BoPhan ORDER BY MaBP", conn);
            using var r = cmd.ExecuteReader();
            var root = new XElement("DanhSachBoPhan");
            while (r.Read())
            {
                var el = new XElement("BoPhan",
                    new XAttribute("MaBP", r.GetString(0)),
                    new XElement("TenBoPhan", r.GetString(1)));
                if (!r.IsDBNull(2) && !string.IsNullOrWhiteSpace(r.GetString(2)))
                    el.Add(new XElement("MoTa", r.GetString(2)));
                if (!r.IsDBNull(3) && !string.IsNullOrWhiteSpace(r.GetString(3)))
                    el.Add(new XElement("TruongBoPhan", r.GetString(3)));
                root.Add(el);
            }
            LuuXDocumentCoKiemTraXsd(TepXml.BoPhan, new XDocument(new XDeclaration("1.0", "utf-8", null), root));
        }

        public void DongBoCaLamRaXml()
        {
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand("SELECT MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa FROM dbo.CaLam ORDER BY MaCa", conn);
            using var r = cmd.ExecuteReader();
            var root = new XElement("DanhSachCaLam");
            while (r.Read())
            {
                var el = new XElement("CaLam",
                    new XAttribute("MaCa", r.GetString(0)),
                    new XElement("TenCa", r.GetString(1)),
                    new XElement("GioBatDau", r.GetString(2)),
                    new XElement("GioKetThuc", r.GetString(3)),
                    new XElement("HeSoLuong", r.GetDecimal(4).ToString("0.##", Inv)),
                    new XElement("SoNguoiToiDa", r.GetInt32(5).ToString(Inv)),
                    new XElement("MauHienThi", r.GetString(6)));
                if (!r.IsDBNull(7) && !string.IsNullOrWhiteSpace(r.GetString(7)))
                    el.Add(new XElement("MoTa", r.GetString(7)));
                root.Add(el);
            }
            LuuXDocumentCoKiemTraXsd(TepXml.CaLam, new XDocument(new XDeclaration("1.0", "utf-8", null), root));
        }

        public void DongBoNhanVienRaXml()
        {
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT MaNV, MaBP, HoTen, GioiTinh, NgaySinh, CCCD, SoDienThoai, Email, DiaChi, ChucVu, LoaiHinh,
       NgayVaoLam, LuongCoBan, LuongTheoGio, PhuCap, TrangThai, GhiChu
FROM dbo.NhanVien ORDER BY MaNV", conn);
            using var r = cmd.ExecuteReader();
            var root = new XElement("DanhSachNhanVien");
            while (r.Read())
            {
                var el = new XElement("NhanVien",
                    new XAttribute("MaNV", r.GetString(0)),
                    new XAttribute("MaBP", r.GetString(1)),
                    new XElement("HoTen", r.GetString(2)),
                    new XElement("GioiTinh", r.GetString(3)),
                    new XElement("NgaySinh", r.GetDateTime(4).ToString("yyyy-MM-dd", Inv)),
                    new XElement("CCCD", r.GetString(5)),
                    new XElement("SoDienThoai", r.GetString(6)));
                if (!r.IsDBNull(7) && !string.IsNullOrWhiteSpace(r.GetString(7))) el.Add(new XElement("Email", r.GetString(7)));
                if (!r.IsDBNull(8) && !string.IsNullOrWhiteSpace(r.GetString(8))) el.Add(new XElement("DiaChi", r.GetString(8)));
                el.Add(
                    new XElement("ChucVu", r.GetString(9)),
                    new XElement("LoaiHinh", r.GetString(10)),
                    new XElement("NgayVaoLam", r.GetDateTime(11).ToString("yyyy-MM-dd", Inv)),
                    new XElement("LuongCoBan", r.GetDecimal(12).ToString("0", Inv)),
                    new XElement("LuongTheoGio", r.GetDecimal(13).ToString("0", Inv)),
                    new XElement("PhuCap", r.GetDecimal(14).ToString("0", Inv)),
                    new XElement("TrangThai", r.GetString(15)));
                if (!r.IsDBNull(16) && !string.IsNullOrWhiteSpace(r.GetString(16))) el.Add(new XElement("GhiChu", r.GetString(16)));
                root.Add(el);
            }
            LuuXDocumentCoKiemTraXsd(TepXml.NhanVien, new XDocument(new XDeclaration("1.0", "utf-8", null), root));
        }

        public void DongBoPhanCaRaXml()
        {
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand("SELECT MaPC, MaNV, MaCa, Ngay, GhiChu FROM dbo.PhanCa ORDER BY MaPC", conn);
            using var r = cmd.ExecuteReader();
            var root = new XElement("DanhSachPhanCa");
            while (r.Read())
            {
                var el = new XElement("PhanCa",
                    new XAttribute("MaPC", r.GetString(0)),
                    new XAttribute("MaNV", r.GetString(1)),
                    new XAttribute("MaCa", r.GetString(2)),
                    new XAttribute("Ngay", r.GetDateTime(3).ToString("yyyy-MM-dd", Inv)));
                if (!r.IsDBNull(4) && !string.IsNullOrWhiteSpace(r.GetString(4)))
                    el.Add(new XElement("GhiChu", r.GetString(4)));
                root.Add(el);
            }
            LuuXDocumentCoKiemTraXsd(TepXml.PhanCa, new XDocument(new XDeclaration("1.0", "utf-8", null), root));
        }

        public void DongBoChamCongRaXml()
        {
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT MaCC, MaPC, MaNV, MaCa, Ngay, GioVao, GioRa, TrangThai, SoPhutMuon, SoPhutVeSom, SoGioLam, SoGioTangCa, GhiChu
FROM dbo.ChamCong ORDER BY MaCC", conn);
            using var r = cmd.ExecuteReader();
            var root = new XElement("DanhSachChamCong");
            while (r.Read())
            {
                var el = new XElement("ChamCong",
                    new XAttribute("MaCC", r.GetString(0)),
                    new XAttribute("MaPC", r.GetString(1)),
                    new XAttribute("MaNV", r.GetString(2)),
                    new XAttribute("MaCa", r.GetString(3)),
                    new XAttribute("Ngay", r.GetDateTime(4).ToString("yyyy-MM-dd", Inv)));
                if (!r.IsDBNull(5) && !string.IsNullOrWhiteSpace(r.GetString(5))) el.Add(new XElement("GioVao", r.GetString(5)));
                if (!r.IsDBNull(6) && !string.IsNullOrWhiteSpace(r.GetString(6))) el.Add(new XElement("GioRa", r.GetString(6)));
                el.Add(
                    new XElement("TrangThai", r.GetString(7)),
                    new XElement("SoPhutMuon", r.GetInt32(8).ToString(Inv)),
                    new XElement("SoPhutVeSom", r.GetInt32(9).ToString(Inv)),
                    new XElement("SoGioLam", r.GetDecimal(10).ToString("0.##", Inv)),
                    new XElement("SoGioTangCa", r.GetDecimal(11).ToString("0.##", Inv)));
                if (!r.IsDBNull(12) && !string.IsNullOrWhiteSpace(r.GetString(12))) el.Add(new XElement("GhiChu", r.GetString(12)));
                root.Add(el);
            }
            LuuXDocumentCoKiemTraXsd(TepXml.ChamCong, new XDocument(new XDeclaration("1.0", "utf-8", null), root));
        }

        public void DongBoLuongRaXml()
        {
            using var conn = _factory.OpenPrimary();
            var headerList = new List<(int Thang, int Nam, string TrangThai, DateTime NgayTinh, DateTime? NgayChot, string NguoiChot)>();
            using (var cmd = new SqlCommand("SELECT Thang, Nam, TrangThai, NgayTinh, NgayChot, NguoiChot FROM dbo.BangLuong ORDER BY Nam, Thang", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    headerList.Add((
                        r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetDateTime(3),
                        r.IsDBNull(4) ? null : r.GetDateTime(4),
                        r.IsDBNull(5) ? null : r.GetString(5)));
                }
            }

            var root = new XElement("DanhSachBangLuong");
            foreach (var h in headerList)
            {
                var blEl = new XElement("BangLuong",
                    new XAttribute("Thang", h.Thang.ToString(Inv)),
                    new XAttribute("Nam", h.Nam.ToString(Inv)),
                    new XAttribute("TrangThai", h.TrangThai),
                    new XElement("NgayTinh", h.NgayTinh.ToString("yyyy-MM-ddTHH:mm:ss", Inv)));
                if (h.NgayChot.HasValue)
                    blEl.Add(new XElement("NgayChot", h.NgayChot.Value.ToString("yyyy-MM-ddTHH:mm:ss", Inv)));
                if (!string.IsNullOrWhiteSpace(h.NguoiChot))
                    blEl.Add(new XElement("NguoiChot", h.NguoiChot));

                using var cmdCt = new SqlCommand(@"
SELECT MaNV, HoTen, TenBoPhan, LoaiHinh, LuongCoBan, LuongTheoGio, NgayCongChuan,
       NgayCong, SoGioLam, SoGioTangCa, SoLanDiMuon, SoPhutDiMuon, SoNgayNghiCoPhep, SoNgayNghiKhongPhep,
       LuongNgayCong, TienTangCa, PhuCap, PhuCapCaDem, ThuongChuyenCan, ThuongKhac,
       PhatDiMuon, PhatNghiKhongPhep, BaoHiem, KhauTruKhac, TongThuNhap, TongKhauTru, ThucLinh, GhiChu
FROM dbo.ChiTietLuong WHERE Thang = @T AND Nam = @N ORDER BY TenBoPhan, MaNV", conn);
                cmdCt.Parameters.AddWithValue("@T", h.Thang);
                cmdCt.Parameters.AddWithValue("@N", h.Nam);
                using var rCt = cmdCt.ExecuteReader();
                while (rCt.Read())
                {
                    var ctEl = new XElement("ChiTietLuong",
                        new XAttribute("MaNV", rCt.GetString(0)),
                        new XElement("HoTen", rCt.GetString(1)),
                        new XElement("TenBoPhan", rCt.GetString(2)),
                        new XElement("LoaiHinh", rCt.GetString(3)),
                        new XElement("LuongCoBan", rCt.GetDecimal(4).ToString("0", Inv)),
                        new XElement("LuongTheoGio", rCt.GetDecimal(5).ToString("0", Inv)),
                        new XElement("NgayCongChuan", rCt.GetDecimal(6).ToString("0.##", Inv)),
                        new XElement("NgayCong", rCt.GetDecimal(7).ToString("0.##", Inv)),
                        new XElement("SoGioLam", rCt.GetDecimal(8).ToString("0.##", Inv)),
                        new XElement("SoGioTangCa", rCt.GetDecimal(9).ToString("0.##", Inv)),
                        new XElement("SoLanDiMuon", rCt.GetInt32(10).ToString(Inv)),
                        new XElement("SoPhutDiMuon", rCt.GetInt32(11).ToString(Inv)),
                        new XElement("SoNgayNghiCoPhep", rCt.GetInt32(12).ToString(Inv)),
                        new XElement("SoNgayNghiKhongPhep", rCt.GetInt32(13).ToString(Inv)),
                        new XElement("LuongNgayCong", rCt.GetDecimal(14).ToString("0", Inv)),
                        new XElement("TienTangCa", rCt.GetDecimal(15).ToString("0", Inv)),
                        new XElement("PhuCap", rCt.GetDecimal(16).ToString("0", Inv)),
                        new XElement("PhuCapCaDem", rCt.GetDecimal(17).ToString("0", Inv)),
                        new XElement("ThuongChuyenCan", rCt.GetDecimal(18).ToString("0", Inv)),
                        new XElement("ThuongKhac", rCt.GetDecimal(19).ToString("0", Inv)),
                        new XElement("PhatDiMuon", rCt.GetDecimal(20).ToString("0", Inv)),
                        new XElement("PhatNghiKhongPhep", rCt.GetDecimal(21).ToString("0", Inv)),
                        new XElement("BaoHiem", rCt.GetDecimal(22).ToString("0", Inv)),
                        new XElement("KhauTruKhac", rCt.GetDecimal(23).ToString("0", Inv)),
                        new XElement("TongThuNhap", rCt.GetDecimal(24).ToString("0", Inv)),
                        new XElement("TongKhauTru", rCt.GetDecimal(25).ToString("0", Inv)),
                        new XElement("ThucLinh", rCt.GetDecimal(26).ToString("0", Inv)));
                    if (!rCt.IsDBNull(27) && !string.IsNullOrWhiteSpace(rCt.GetString(27)))
                        ctEl.Add(new XElement("GhiChu", rCt.GetString(27)));
                    blEl.Add(ctEl);
                }
                root.Add(blEl);
            }
            LuuXDocumentCoKiemTraXsd(TepXml.Luong, new XDocument(new XDeclaration("1.0", "utf-8", null), root));
        }

        public void DongBoTaiKhoanRaXml()
        {
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand("SELECT TenDangNhap, HoTen, VaiTro, MatKhauHash, Muoi, HoatDong, MaNV, LanDangNhapCuoi FROM dbo.TaiKhoan ORDER BY TenDangNhap", conn);
            using var r = cmd.ExecuteReader();
            var root = new XElement("DanhSachTaiKhoan");
            while (r.Read())
            {
                var el = new XElement("TaiKhoan",
                    new XAttribute("TenDangNhap", r.GetString(0)),
                    new XElement("HoTen", r.GetString(1)),
                    new XElement("VaiTro", r.GetString(2)),
                    new XElement("MatKhauHash", r.GetString(3)),
                    new XElement("Muoi", r.GetString(4)),
                    new XElement("HoatDong", r.GetBoolean(5) ? "true" : "false"));
                if (!r.IsDBNull(6) && !string.IsNullOrWhiteSpace(r.GetString(6))) el.Add(new XElement("MaNV", r.GetString(6)));
                if (!r.IsDBNull(7)) el.Add(new XElement("LanDangNhapCuoi", r.GetDateTime(7).ToString("yyyy-MM-ddTHH:mm:ss", Inv)));
                root.Add(el);
            }
            LuuXDocumentCoKiemTraXsd(TepXml.TaiKhoan, new XDocument(new XDeclaration("1.0", "utf-8", null), root));
        }

        public void DongBoCauHinhRaXml(CauHinh ch)
        {
            var tt = new XElement("ThongTinNhaHang",
                new XElement("TenNhaHang", ch.TenNhaHang ?? ""),
                new XElement("DiaChi", ch.DiaChi ?? ""),
                new XElement("SoDienThoai", ch.SoDienThoai ?? ""));
            if (!string.IsNullOrWhiteSpace(ch.Email)) tt.Add(new XElement("Email", ch.Email));

            var cc = new XElement("QuyDinhChamCong",
                new XElement("SoPhutChoPhepMuon", ch.SoPhutChoPhepMuon.ToString(Inv)),
                new XElement("SoPhutChoPhepVeSom", ch.SoPhutChoPhepVeSom.ToString(Inv)),
                new XElement("SoPhutToiThieuTangCa", ch.SoPhutToiThieuTangCa.ToString(Inv)));

            var ql = new XElement("QuyDinhLuong",
                new XElement("NgayCongChuan", ch.NgayCongChuan.ToString("0.##", Inv)),
                new XElement("HeSoTangCaNgayThuong", ch.HeSoTangCaNgayThuong.ToString("0.##", Inv)),
                new XElement("HeSoTangCaNgayNghi", ch.HeSoTangCaNgayNghi.ToString("0.##", Inv)),
                new XElement("HeSoTangCaNgayLe", ch.HeSoTangCaNgayLe.ToString("0.##", Inv)),
                new XElement("PhatDiMuonMoiLan", ch.PhatDiMuonMoiLan.ToString("0", Inv)),
                new XElement("PhatNghiKhongPhep", ch.PhatNghiKhongPhep.ToString("0", Inv)),
                new XElement("ThuongChuyenCan", ch.ThuongChuyenCan.ToString("0", Inv)),
                new XElement("SoLanMuonToiDaDuocThuong", ch.SoLanMuonToiDaDuocThuong.ToString(Inv)),
                new XElement("TyLeBHXH", ch.TyLeBHXH.ToString("0.##", Inv)),
                new XElement("TyLeBHYT", ch.TyLeBHYT.ToString("0.##", Inv)),
                new XElement("TyLeBHTN", ch.TyLeBHTN.ToString("0.##", Inv)),
                new XElement("SoNgayCongToiThieuDongBH", ch.SoNgayCongToiThieuDongBH.ToString(Inv)),
                new XElement("LuongToiThieuVung", ch.LuongToiThieuVung.ToString("0", Inv)));

            var le = new XElement("DanhSachNgayLe",
                (ch.DanhSachNgayLe ?? new List<NgayNghiLe>())
                    .OrderBy(n => n.Ngay)
                    .Select(n => new XElement("NgayLe",
                        new XAttribute("Ngay", n.Ngay.ToString("yyyy-MM-dd", Inv)),
                        new XAttribute("Ten", n.Ten ?? ""))));

            var root = new XElement("CauHinh", tt, cc, ql, le);
            LuuXDocumentCoKiemTraXsd(TepXml.CauHinh, new XDocument(new XDeclaration("1.0", "utf-8", null), root));
        }

        public void DongBoToanBoSqlRaXml()
        {
            DongBoBoPhanRaXml();
            DongBoCaLamRaXml();
            DongBoNhanVienRaXml();
            DongBoPhanCaRaXml();
            DongBoChamCongRaXml();
            DongBoLuongRaXml();
            DongBoTaiKhoanRaXml();
        }

        private sealed class Utf8StringWriter : StringWriter
        {
            public Utf8StringWriter(StringBuilder sb) : base(sb) { }
            public override Encoding Encoding => Encoding.UTF8;
        }
    }
}
