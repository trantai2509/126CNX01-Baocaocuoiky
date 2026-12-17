using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Quản lý 2 cơ sở dữ liệu SQL Server (LocalDB vật lý .mdf hoặc SQL Server Express)
    /// và kho dự phòng XML cục bộ cho mục đích đồng bộ ADO.NET &lt;-&gt; XML (4.1, 4.6, 4.7, 4.8).
    /// </summary>
    public class SqlDbManager
    {
        private const string TenTepPrimaryMdf = "QLNV_SenVang_Primary.mdf";
        private const string TenTepBranchMdf = "QLNV_SenVang_BranchSync.mdf";

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly string[] MayChuThu =
        {
            @"(localdb)\MSSQLLocalDB",
            @"(localdb)\ProjectModels",
            @"localhost\SQLEXPRESS",
            @".\SQLEXPRESS"
        };

        private readonly string _thuMucDatabase;
        private readonly bool _thuKetNoiSql;
        private string _mayChuHoatDong;
        private bool? _sqlKhaDung;
        private string _lyDoFallback = "";

        public SqlDbManager() : this(null, true)
        {
        }

        public SqlDbManager(string thuMucDatabase, bool thuKetNoiSql = true)
        {
            _thuMucDatabase = string.IsNullOrWhiteSpace(thuMucDatabase)
                ? XacDinhThuMucDatabaseMacDinh()
                : Path.GetFullPath(thuMucDatabase);
            _thuKetNoiSql = thuKetNoiSql;
        }

        public string ThuMucDatabase
        {
            get { return _thuMucDatabase; }
        }

        public string DuongDanPrimaryMdf
        {
            get { return Path.Combine(_thuMucDatabase, TenTepPrimaryMdf); }
        }

        public string DuongDanBranchMdf
        {
            get { return Path.Combine(_thuMucDatabase, TenTepBranchMdf); }
        }

        private string ThuMucFallbackPrimary
        {
            get { return Path.Combine(_thuMucDatabase, "Fallback_Sql_Xml", "Primary"); }
        }

        private string ThuMucFallbackBranch
        {
            get { return Path.Combine(_thuMucDatabase, "Fallback_Sql_Xml", "BranchSync"); }
        }

        /// <summary>Tên logic duy nhất theo thư mục để tránh xung đột AttachDbFilename giữa repo và thư mục kiểm thử tạm.</summary>
        private string TenDbLogic(bool chiNhanh)
        {
            string duongDan = (chiNhanh ? DuongDanBranchMdf : DuongDanPrimaryMdf).ToLowerInvariant();
            using (MD5 md5 = MD5.Create())
            {
                byte[] b = md5.ComputeHash(Encoding.UTF8.GetBytes(duongDan));
                var sb = new StringBuilder(chiNhanh ? "QLNV_SV_B_" : "QLNV_SV_P_");
                for (int i = 0; i < 6; i++) sb.Append(b[i].ToString("x2", Inv));
                return sb.ToString();
            }
        }

        private static string XacDinhThuMucDatabaseMacDinh()
        {
            XmlDataContext ctx = XmlDataContext.Current;
            string goc = ctx != null ? ctx.ThuMucGoc : AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo dir = new DirectoryInfo(Path.GetFullPath(goc));

            // 1. Khi chạy từ bin\Debug hoặc thư mục source dự án: ưu tiên thư mục Database\ đồng cấp của solution.
            DirectoryInfo cur = dir;
            for (int i = 0; i < 4 && cur != null; i++, cur = cur.Parent)
            {
                string ungVien = Path.Combine(cur.FullName, "Database");
                if (Directory.Exists(ungVien)) return ungVien;
            }

            // 2. Trong môi trường kiểm thử tách biệt: tạo Database\ ngay bên trong thư mục dữ liệu gốc hiện tại.
            string dbTrongGoc = Path.Combine(dir.FullName, "Database");
            if (!Directory.Exists(dbTrongGoc)) Directory.CreateDirectory(dbTrongGoc);
            return dbTrongGoc;
        }

        private string TaoChuoiKetNoiMaster(string mayChu)
        {
            var csb = new SqlConnectionStringBuilder
            {
                DataSource = mayChu,
                InitialCatalog = "master",
                IntegratedSecurity = true,
                ConnectTimeout = 3,
                MultipleActiveResultSets = true
            };
            return csb.ConnectionString;
        }

        private string TaoChuoiKetNoiDb(bool chiNhanh)
        {
            string mdf = chiNhanh ? DuongDanBranchMdf : DuongDanPrimaryMdf;
            string dbName = TenDbLogic(chiNhanh);
            var csb = new SqlConnectionStringBuilder
            {
                DataSource = _mayChuHoatDong,
                InitialCatalog = dbName,
                IntegratedSecurity = true,
                ConnectTimeout = 5,
                MultipleActiveResultSets = true
            };
            if (_mayChuHoatDong.IndexOf("(localdb)", StringComparison.OrdinalIgnoreCase) >= 0)
                csb.AttachDBFilename = mdf;
            return csb.ConnectionString;
        }

        public bool KiemTraKetNoiSql()
        {
            if (!_thuKetNoiSql)
            {
                _sqlKhaDung = false;
                _lyDoFallback = "Chế độ chạy kiểm thử chỉ dùng XML.";
                return false;
            }
            if (_sqlKhaDung.HasValue) return _sqlKhaDung.Value;

            foreach (string server in MayChuThu)
            {
                try
                {
                    using (var conn = new SqlConnection(TaoChuoiKetNoiMaster(server)))
                    {
                        conn.Open();
                        using (var cmd = new SqlCommand("SELECT 1", conn))
                        {
                            cmd.ExecuteScalar();
                        }
                        _mayChuHoatDong = server;
                        _sqlKhaDung = true;
                        _lyDoFallback = "";
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    _lyDoFallback = ex.Message;
                }
            }

            _sqlKhaDung = false;
            return false;
        }

        /// <summary>Đảm bảo 2 CSDL tồn tại (LocalDB .mdf hoặc fallback XML), tạo bảng và nạp dữ liệu ban đầu.</summary>
        public void DamBaoKhoiTao(bool epNapTuXmlChinh = false)
        {
            if (!Directory.Exists(_thuMucDatabase)) Directory.CreateDirectory(_thuMucDatabase);

            if (KiemTraKetNoiSql())
            {
                try
                {
                    DamBaoTepVaBangLocalDb(false);
                    DamBaoTepVaBangLocalDb(true);
                    if (epNapTuXmlChinh || DemBangSql("NhanVien", false) == 0)
                        DongBoXmlHienTaiVaoPrimarySql();
                    if (DemBangSql("NhanVien", true) == 0)
                        KhoiTaoDuLieuChiNhanh2Sql();
                    return;
                }
                catch (Exception ex)
                {
                    _sqlKhaDung = false;
                    _lyDoFallback = "Lỗi khởi tạo LocalDB (" + ex.Message + "), chuyển sang kho XML dự phòng.";
                }
            }

            DamBaoKhoFallbackXml(epNapTuXmlChinh);
        }

        private void DamBaoTepVaBangLocalDb(bool chiNhanh)
        {
            string mdf = chiNhanh ? DuongDanBranchMdf : DuongDanPrimaryMdf;
            string ldf = Path.ChangeExtension(mdf, "_log.ldf");
            string dbName = TenDbLogic(chiNhanh);

            using (var conn = new SqlConnection(TaoChuoiKetNoiMaster(_mayChuHoatDong)))
            {
                conn.Open();
                bool coTrongCatalog;
                using (var chk = new SqlCommand("SELECT COUNT(1) FROM sys.databases WHERE name = @n", conn))
                {
                    chk.Parameters.AddWithValue("@n", dbName);
                    coTrongCatalog = Convert.ToInt32(chk.ExecuteScalar(), Inv) > 0;
                }

                if (!coTrongCatalog)
                {
                    if (File.Exists(mdf))
                    {
                        string attachSql = File.Exists(ldf)
                            ? string.Format(Inv, "CREATE DATABASE [{0}] ON (FILENAME = N'{1}'), (FILENAME = N'{2}') FOR ATTACH",
                                dbName, EscapeSqlLiteral(mdf), EscapeSqlLiteral(ldf))
                            : string.Format(Inv, "CREATE DATABASE [{0}] ON (FILENAME = N'{1}') FOR ATTACH_REBUILD_LOG",
                                dbName, EscapeSqlLiteral(mdf));
                        using (var cmd = new SqlCommand(attachSql, conn)) cmd.ExecuteNonQuery();
                    }
                    else if (_mayChuHoatDong.IndexOf("(localdb)", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        string createSql = string.Format(Inv,
                            "CREATE DATABASE [{0}] ON PRIMARY (NAME = N'{0}', FILENAME = N'{1}') LOG ON (NAME = N'{0}_log', FILENAME = N'{2}')",
                            dbName, EscapeSqlLiteral(mdf), EscapeSqlLiteral(ldf));
                        using (var cmd = new SqlCommand(createSql, conn)) cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        string createSql = string.Format(Inv, "CREATE DATABASE [{0}]", dbName);
                        using (var cmd = new SqlCommand(createSql, conn)) cmd.ExecuteNonQuery();
                    }
                }
            }

            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(chiNhanh)))
            {
                conn.Open();
                string ddl = @"
IF OBJECT_ID(N'dbo.BoPhan', N'U') IS NULL
CREATE TABLE dbo.BoPhan (
    MaBP NVARCHAR(10) NOT NULL PRIMARY KEY,
    TenBoPhan NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(300) NULL,
    MaTruongBoPhan NVARCHAR(10) NULL
);
IF OBJECT_ID(N'dbo.CaLam', N'U') IS NULL
CREATE TABLE dbo.CaLam (
    MaCa NVARCHAR(10) NOT NULL PRIMARY KEY,
    TenCa NVARCHAR(100) NOT NULL,
    GioBatDau NVARCHAR(10) NOT NULL,
    GioKetThuc NVARCHAR(10) NOT NULL,
    HeSoLuong DECIMAL(5,2) NOT NULL DEFAULT(1.0),
    SoNguoiToiDa INT NOT NULL DEFAULT(10),
    MauHienThi NVARCHAR(20) NOT NULL DEFAULT(N'#F59E0B'),
    MoTa NVARCHAR(300) NULL
);
IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
CREATE TABLE dbo.NhanVien (
    MaNV NVARCHAR(10) NOT NULL PRIMARY KEY,
    MaBP NVARCHAR(10) NOT NULL,
    HoTen NVARCHAR(120) NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    NgaySinh DATE NOT NULL,
    CCCD NVARCHAR(20) NOT NULL,
    SoDienThoai NVARCHAR(20) NOT NULL,
    Email NVARCHAR(120) NULL,
    DiaChi NVARCHAR(250) NULL,
    ChucVu NVARCHAR(100) NOT NULL,
    LoaiHinh NVARCHAR(30) NOT NULL,
    NgayVaoLam DATE NOT NULL,
    LuongCoBan DECIMAL(18,0) NOT NULL DEFAULT(0),
    LuongTheoGio DECIMAL(18,0) NOT NULL DEFAULT(0),
    PhuCap DECIMAL(18,0) NOT NULL DEFAULT(0),
    TrangThai NVARCHAR(30) NOT NULL DEFAULT(N'DangLam'),
    GhiChu NVARCHAR(400) NULL,
    NgayCapNhat DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
    CONSTRAINT FK_NV_BP FOREIGN KEY (MaBP) REFERENCES dbo.BoPhan(MaBP)
);
IF OBJECT_ID(N'dbo.PhanCa', N'U') IS NULL
CREATE TABLE dbo.PhanCa (
    MaPC NVARCHAR(20) NOT NULL PRIMARY KEY,
    MaNV NVARCHAR(10) NOT NULL,
    MaCa NVARCHAR(10) NOT NULL,
    Ngay DATE NOT NULL,
    GhiChu NVARCHAR(300) NULL
);
IF OBJECT_ID(N'dbo.LichSuDongBo', N'U') IS NULL
CREATE TABLE dbo.LichSuDongBo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ThoiGian DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
    ChieuDongBo NVARCHAR(100) NOT NULL,
    DuongDanXml NVARCHAR(400) NOT NULL,
    SoBoPhan INT NOT NULL,
    SoNhanVien INT NOT NULL,
    SoCaLam INT NOT NULL,
    GhiChu NVARCHAR(400) NULL
);";
                using (var cmd = new SqlCommand(ddl, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string EscapeSqlLiteral(string val)
        {
            return (val ?? "").Replace("'", "''");
        }

        private int DemBangSql(string bang, bool chiNhanh)
        {
            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(chiNhanh)))
            {
                conn.Open();
                string tenHopLe;
                switch (bang)
                {
                    case "BoPhan": tenHopLe = "dbo.BoPhan"; break;
                    case "CaLam": tenHopLe = "dbo.CaLam"; break;
                    case "PhanCa": tenHopLe = "dbo.PhanCa"; break;
                    default: tenHopLe = "dbo.NhanVien"; break;
                }
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM " + tenHopLe, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar(), Inv);
                }
            }
        }

        /// <summary>Đồng bộ dữ liệu XML đang vận hành (Data\BoPhan/CaLam/NhanVien/PhanCa.xml) vào CSDL Chính SQL Server.</summary>
        public void DongBoXmlHienTaiVaoPrimarySql()
        {
            if (!XmlDataContext.DaKhoiTao) return;
            List<BoPhan> dsBP = new BoPhanDAL().LayTatCa();
            List<CaLam> dsCa = new CaLamDAL().LayTatCa();
            List<NhanVien> dsNV = new NhanVienDAL().LayTatCa();
            List<PhanCa> dsPC = new PhanCaDAL().LayTatCa();

            if (!KiemTraKetNoiSql())
            {
                GhiKhoFallback(false, dsBP, dsCa, dsNV);
                return;
            }

            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(false)))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        UpsertBoPhanSql(conn, tran, dsBP);
                        UpsertCaLamSql(conn, tran, dsCa);
                        UpsertNhanVienSql(conn, tran, dsNV, true);
                        using (var delPc = new SqlCommand("DELETE FROM dbo.PhanCa", conn, tran)) delPc.ExecuteNonQuery();
                        foreach (PhanCa pc in dsPC)
                        {
                            using (var ins = new SqlCommand(
                                "INSERT INTO dbo.PhanCa (MaPC, MaNV, MaCa, Ngay, GhiChu) VALUES (@MaPC, @MaNV, @MaCa, @Ngay, @GhiChu)",
                                conn, tran))
                            {
                                ins.Parameters.AddWithValue("@MaPC", pc.MaPC);
                                ins.Parameters.AddWithValue("@MaNV", pc.MaNV);
                                ins.Parameters.AddWithValue("@MaCa", pc.MaCa);
                                ins.Parameters.AddWithValue("@Ngay", pc.Ngay.Date);
                                ins.Parameters.AddWithValue("@GhiChu", (object)pc.GhiChu ?? DBNull.Value);
                                ins.ExecuteNonQuery();
                            }
                        }
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private void KhoiTaoDuLieuChiNhanh2Sql()
        {
            List<BoPhan> dsBP = TaoBoPhanChiNhanh2Mau();
            List<CaLam> dsCa = TaoCaLamChiNhanh2Mau();
            List<NhanVien> dsNV = TaoNhanVienChiNhanh2Mau();

            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(true)))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        UpsertBoPhanSql(conn, tran, dsBP);
                        UpsertCaLamSql(conn, tran, dsCa);
                        UpsertNhanVienSql(conn, tran, dsNV, true);
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private void DamBaoKhoFallbackXml(bool epNapTuXmlChinh)
        {
            Directory.CreateDirectory(ThuMucFallbackPrimary);
            Directory.CreateDirectory(ThuMucFallbackBranch);

            if (epNapTuXmlChinh || !File.Exists(Path.Combine(ThuMucFallbackPrimary, "NhanVien.xml")))
            {
                if (XmlDataContext.DaKhoiTao)
                    GhiKhoFallback(false, new BoPhanDAL().LayTatCa(), new CaLamDAL().LayTatCa(), new NhanVienDAL().LayTatCa());
                else
                    GhiKhoFallback(false, new List<BoPhan>(), new List<CaLam>(), new List<NhanVien>());
            }

            if (!File.Exists(Path.Combine(ThuMucFallbackBranch, "NhanVien.xml")))
                GhiKhoFallback(true, TaoBoPhanChiNhanh2Mau(), TaoCaLamChiNhanh2Mau(), TaoNhanVienChiNhanh2Mau());
        }

        private void GhiKhoFallback(bool chiNhanh, IList<BoPhan> dsBP, IList<CaLam> dsCa, IList<NhanVien> dsNV)
        {
            string dir = chiNhanh ? ThuMucFallbackBranch : ThuMucFallbackPrimary;
            Directory.CreateDirectory(dir);
            new XDocument(new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("DanhSachBoPhan", dsBP.Select(b => new XElement("BoPhan",
                    new XAttribute("MaBP", b.MaBP ?? ""),
                    new XElement("TenBoPhan", b.TenBoPhan ?? ""),
                    new XElement("MoTa", b.MoTa ?? ""),
                    new XElement("TruongBoPhan", b.MaTruongBoPhan ?? "")))))
                .Save(Path.Combine(dir, "BoPhan.xml"));

            new XDocument(new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("DanhSachCaLam", dsCa.Select(c => new XElement("CaLam",
                    new XAttribute("MaCa", c.MaCa ?? ""),
                    new XElement("TenCa", c.TenCa ?? ""),
                    new XElement("GioBatDau", c.GioBatDau.ToString(@"hh\:mm", Inv)),
                    new XElement("GioKetThuc", c.GioKetThuc.ToString(@"hh\:mm", Inv)),
                    new XElement("HeSoLuong", c.HeSoLuong.ToString(Inv)),
                    new XElement("SoNguoiToiDa", c.SoNguoiToiDa),
                    new XElement("MauHienThi", c.MauHienThi ?? "#F59E0B"),
                    new XElement("MoTa", c.MoTa ?? "")))))
                .Save(Path.Combine(dir, "CaLam.xml"));

            new XDocument(new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("DanhSachNhanVien", dsNV.Select(n => new XElement("NhanVien",
                    new XAttribute("MaNV", n.MaNV ?? ""),
                    new XAttribute("MaBP", n.MaBP ?? ""),
                    new XElement("HoTen", n.HoTen ?? ""),
                    new XElement("GioiTinh", n.GioiTinh.ToString()),
                    new XElement("NgaySinh", n.NgaySinh.ToString("yyyy-MM-dd", Inv)),
                    new XElement("CCCD", n.CCCD ?? ""),
                    new XElement("SoDienThoai", n.SoDienThoai ?? ""),
                    new XElement("Email", n.Email ?? ""),
                    new XElement("DiaChi", n.DiaChi ?? ""),
                    new XElement("ChucVu", n.ChucVu ?? ""),
                    new XElement("LoaiHinh", n.LoaiHinh.ToString()),
                    new XElement("NgayVaoLam", n.NgayVaoLam.ToString("yyyy-MM-dd", Inv)),
                    new XElement("LuongCoBan", n.LuongCoBan.ToString("0", Inv)),
                    new XElement("LuongTheoGio", n.LuongTheoGio.ToString("0", Inv)),
                    new XElement("PhuCap", n.PhuCap.ToString("0", Inv)),
                    new XElement("TrangThai", n.TrangThai.ToString()),
                    new XElement("GhiChu", n.GhiChu ?? "")))))
                .Save(Path.Combine(dir, "NhanVien.xml"));
        }

        private List<BoPhan> DocBoPhanFallback(bool chiNhanh)
        {
            string p = Path.Combine(chiNhanh ? ThuMucFallbackBranch : ThuMucFallbackPrimary, "BoPhan.xml");
            if (!File.Exists(p)) return new List<BoPhan>();
            XDocument d = DocXDocumentAnToan(p);
            return d.Root.Elements("BoPhan").Select(x => new BoPhan
            {
                MaBP = (string)x.Attribute("MaBP") ?? "",
                TenBoPhan = (string)x.Element("TenBoPhan") ?? "",
                MoTa = (string)x.Element("MoTa") ?? "",
                MaTruongBoPhan = (string)x.Element("TruongBoPhan") ?? ""
            }).ToList();
        }

        private List<CaLam> DocCaLamFallback(bool chiNhanh)
        {
            string p = Path.Combine(chiNhanh ? ThuMucFallbackBranch : ThuMucFallbackPrimary, "CaLam.xml");
            if (!File.Exists(p)) return new List<CaLam>();
            XDocument d = DocXDocumentAnToan(p);
            return d.Root.Elements("CaLam").Select(x => new CaLam
            {
                MaCa = (string)x.Attribute("MaCa") ?? "",
                TenCa = (string)x.Element("TenCa") ?? "",
                GioBatDau = TimeSpan.ParseExact((string)x.Element("GioBatDau") ?? "06:00", @"hh\:mm", Inv),
                GioKetThuc = TimeSpan.ParseExact((string)x.Element("GioKetThuc") ?? "14:00", @"hh\:mm", Inv),
                HeSoLuong = decimal.Parse((string)x.Element("HeSoLuong") ?? "1", Inv),
                SoNguoiToiDa = (int?)x.Element("SoNguoiToiDa") ?? 10,
                MauHienThi = (string)x.Element("MauHienThi") ?? "#F59E0B",
                MoTa = (string)x.Element("MoTa") ?? ""
            }).ToList();
        }

        private List<NhanVien> DocNhanVienFallback(bool chiNhanh)
        {
            string p = Path.Combine(chiNhanh ? ThuMucFallbackBranch : ThuMucFallbackPrimary, "NhanVien.xml");
            if (!File.Exists(p)) return new List<NhanVien>();
            XDocument d = DocXDocumentAnToan(p);
            return d.Root.Elements("NhanVien").Select(x =>
            {
                GioiTinh gt;
                Enum.TryParse((string)x.Element("GioiTinh"), out gt);
                LoaiHinhLamViec lh;
                Enum.TryParse((string)x.Element("LoaiHinh"), out lh);
                TrangThaiNhanVien tt;
                if (!Enum.TryParse((string)x.Element("TrangThai"), out tt)) tt = TrangThaiNhanVien.DangLam;
                return new NhanVien
                {
                    MaNV = (string)x.Attribute("MaNV") ?? "",
                    MaBP = (string)x.Attribute("MaBP") ?? "",
                    HoTen = (string)x.Element("HoTen") ?? "",
                    GioiTinh = gt,
                    NgaySinh = DateTime.ParseExact((string)x.Element("NgaySinh") ?? "1998-01-01", "yyyy-MM-dd", Inv),
                    CCCD = (string)x.Element("CCCD") ?? "",
                    SoDienThoai = (string)x.Element("SoDienThoai") ?? "",
                    Email = (string)x.Element("Email"),
                    DiaChi = (string)x.Element("DiaChi"),
                    ChucVu = (string)x.Element("ChucVu") ?? "",
                    LoaiHinh = lh,
                    NgayVaoLam = DateTime.ParseExact((string)x.Element("NgayVaoLam") ?? "2024-01-01", "yyyy-MM-dd", Inv),
                    LuongCoBan = decimal.Parse((string)x.Element("LuongCoBan") ?? "0", Inv),
                    LuongTheoGio = decimal.Parse((string)x.Element("LuongTheoGio") ?? "0", Inv),
                    PhuCap = decimal.Parse((string)x.Element("PhuCap") ?? "0", Inv),
                    TrangThai = tt,
                    GhiChu = (string)x.Element("GhiChu")
                };
            }).ToList();
        }

        private static XDocument DocXDocumentAnToan(string duongDan)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using (var r = XmlReader.Create(duongDan, settings))
            {
                return XDocument.Load(r);
            }
        }

        // ============================== TRUY VẤN SQL / THÔNG TIN ==============================

        public ThongTinKetNoiSql LayThongTinKetNoi()
        {
            DamBaoKhoiTao(false);
            bool sqlOk = KiemTraKetNoiSql();
            var info = new ThongTinKetNoiSql
            {
                SqlServerKhaDung = sqlOk,
                DangDungFallbackXml = !sqlOk,
                TenMayChu = sqlOk ? _mayChuHoatDong : "XML Fallback Store",
                ThuMucDatabase = _thuMucDatabase,
                DuongDanDbChinh = DuongDanPrimaryMdf,
                DuongDanDbChiNhanh = DuongDanBranchMdf,
                MoTaTrangThai = sqlOk
                    ? "Đã kết nối SQL Server (" + _mayChuHoatDong + ") · 2 file CSDL .mdf sẵn sàng"
                    : "Đang dùng kho XML dự phòng (" + _lyDoFallback + ")"
            };

            if (sqlOk)
            {
                info.SoBoPhanChinh = DemBangSql("BoPhan", false);
                info.SoNhanVienChinh = DemBangSql("NhanVien", false);
                info.SoCaLamChinh = DemBangSql("CaLam", false);
                info.SoPhanCaChinh = DemBangSql("PhanCa", false);
                info.SoBoPhanChiNhanh = DemBangSql("BoPhan", true);
                info.SoNhanVienChiNhanh = DemBangSql("NhanVien", true);
                info.SoCaLamChiNhanh = DemBangSql("CaLam", true);
            }
            else
            {
                info.SoBoPhanChinh = DocBoPhanFallback(false).Count;
                info.SoNhanVienChinh = DocNhanVienFallback(false).Count;
                info.SoCaLamChinh = DocCaLamFallback(false).Count;
                info.SoPhanCaChinh = XmlDataContext.DaKhoiTao ? new PhanCaDAL().Dem() : 0;
                info.SoBoPhanChiNhanh = DocBoPhanFallback(true).Count;
                info.SoNhanVienChiNhanh = DocNhanVienFallback(true).Count;
                info.SoCaLamChiNhanh = DocCaLamFallback(true).Count;
            }
            return info;
        }

        public List<BoPhan> DocBoPhan(bool chiNhanh = false)
        {
            DamBaoKhoiTao(false);
            if (!KiemTraKetNoiSql()) return DocBoPhanFallback(chiNhanh);
            var ds = new List<BoPhan>();
            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(chiNhanh)))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT MaBP, TenBoPhan, MoTa, MaTruongBoPhan FROM dbo.BoPhan ORDER BY MaBP", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        ds.Add(new BoPhan
                        {
                            MaBP = r.GetString(0),
                            TenBoPhan = r.GetString(1),
                            MoTa = r.IsDBNull(2) ? null : r.GetString(2),
                            MaTruongBoPhan = r.IsDBNull(3) ? null : r.GetString(3)
                        });
                    }
                }
            }
            return ds;
        }

        public List<CaLam> DocCaLam(bool chiNhanh = false)
        {
            DamBaoKhoiTao(false);
            if (!KiemTraKetNoiSql()) return DocCaLamFallback(chiNhanh);
            var ds = new List<CaLam>();
            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(chiNhanh)))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa FROM dbo.CaLam ORDER BY MaCa", conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        ds.Add(new CaLam
                        {
                            MaCa = r.GetString(0),
                            TenCa = r.GetString(1),
                            GioBatDau = TimeSpan.ParseExact(r.GetString(2), @"hh\:mm", Inv),
                            GioKetThuc = TimeSpan.ParseExact(r.GetString(3), @"hh\:mm", Inv),
                            HeSoLuong = r.GetDecimal(4),
                            SoNguoiToiDa = r.GetInt32(5),
                            MauHienThi = r.GetString(6),
                            MoTa = r.IsDBNull(7) ? null : r.GetString(7)
                        });
                    }
                }
            }
            return ds;
        }

        private static string BoDau(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            string norm = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(norm.Length);
            foreach (char ch in norm)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC)
                .Replace('đ', 'd').Replace('Đ', 'D')
                .Trim().ToLowerInvariant();
        }

        public List<DongNhanSuSql> TruyVanNhanVienSql(string tuKhoa, string maBP, TrangThaiNhanVien? trangThai, LoaiHinhLamViec? loaiHinh, bool chiNhanh = false)
        {
            DamBaoKhoiTao(false);
            string kwKhongDau = BoDau(tuKhoa);
            if (!KiemTraKetNoiSql())
            {
                var mapBP = DocBoPhanFallback(chiNhanh).ToDictionary(b => b.MaBP, b => b.TenBoPhan, StringComparer.OrdinalIgnoreCase);
                IEnumerable<NhanVien> q = DocNhanVienFallback(chiNhanh);
                if (!string.IsNullOrWhiteSpace(maBP)) q = q.Where(n => string.Equals(n.MaBP, maBP, StringComparison.OrdinalIgnoreCase));
                if (trangThai.HasValue) q = q.Where(n => n.TrangThai == trangThai.Value);
                if (loaiHinh.HasValue) q = q.Where(n => n.LoaiHinh == loaiHinh.Value);
                var ketQuaFallback = q.OrderBy(n => n.MaNV).Select(n => new DongNhanSuSql
                {
                    MaNV = n.MaNV,
                    HoTen = n.HoTen,
                    GioiTinh = n.GioiTinh.ToString(),
                    NgaySinh = n.NgaySinh,
                    CCCD = n.CCCD,
                    SoDienThoai = n.SoDienThoai,
                    MaBP = n.MaBP,
                    TenBoPhan = mapBP.ContainsKey(n.MaBP) ? mapBP[n.MaBP] : n.MaBP,
                    ChucVu = n.ChucVu,
                    LoaiHinh = n.LoaiHinh.ToString(),
                    NgayVaoLam = n.NgayVaoLam,
                    LuongCoBan = n.LuongCoBan,
                    LuongTheoGio = n.LuongTheoGio,
                    PhuCap = n.PhuCap,
                    TrangThai = n.TrangThai.ToString(),
                    NguonDuLieu = chiNhanh ? "XML Fallback (Chi nhánh 2)" : "XML Fallback (Chính)"
                }).ToList();
                if (kwKhongDau.Length > 0)
                {
                    ketQuaFallback = ketQuaFallback.Where(d => BoDau(d.MaNV + " " + d.HoTen + " " + d.SoDienThoai + " " + d.CCCD + " " + d.ChucVu + " " + d.TenBoPhan).Contains(kwKhongDau)).ToList();
                }
                return ketQuaFallback;
            }

            var ds = new List<DongNhanSuSql>();
            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(chiNhanh)))
            {
                conn.Open();
                var sql = new StringBuilder(@"
SELECT n.MaNV, n.HoTen, n.GioiTinh, n.NgaySinh, n.CCCD, n.SoDienThoai,
       n.MaBP, ISNULL(b.TenBoPhan, n.MaBP) AS TenBoPhan, n.ChucVu,
       n.LoaiHinh, n.NgayVaoLam, n.LuongCoBan, n.LuongTheoGio, n.PhuCap, n.TrangThai
FROM dbo.NhanVien n
LEFT JOIN dbo.BoPhan b ON n.MaBP = b.MaBP
WHERE 1 = 1");

                using (var cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    if (!string.IsNullOrWhiteSpace(maBP))
                    {
                        sql.Append(" AND n.MaBP = @MaBP");
                        cmd.Parameters.AddWithValue("@MaBP", maBP.Trim());
                    }
                    if (trangThai.HasValue)
                    {
                        sql.Append(" AND n.TrangThai = @TrangThai");
                        cmd.Parameters.AddWithValue("@TrangThai", trangThai.Value.ToString());
                    }
                    if (loaiHinh.HasValue)
                    {
                        sql.Append(" AND n.LoaiHinh = @LoaiHinh");
                        cmd.Parameters.AddWithValue("@LoaiHinh", loaiHinh.Value.ToString());
                    }
                    sql.Append(" ORDER BY n.MaNV");
                    cmd.CommandText = sql.ToString();

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ds.Add(new DongNhanSuSql
                            {
                                MaNV = r.GetString(0),
                                HoTen = r.GetString(1),
                                GioiTinh = r.GetString(2),
                                NgaySinh = r.GetDateTime(3),
                                CCCD = r.GetString(4),
                                SoDienThoai = r.GetString(5),
                                MaBP = r.GetString(6),
                                TenBoPhan = r.GetString(7),
                                ChucVu = r.GetString(8),
                                LoaiHinh = r.GetString(9),
                                NgayVaoLam = r.GetDateTime(10),
                                LuongCoBan = r.GetDecimal(11),
                                LuongTheoGio = r.GetDecimal(12),
                                PhuCap = r.GetDecimal(13),
                                TrangThai = r.GetString(14),
                                NguonDuLieu = chiNhanh ? "SQL BranchSync (.mdf)" : "SQL Primary (.mdf)"
                            });
                        }
                    }
                }
            }
            if (kwKhongDau.Length > 0)
            {
                ds = ds.Where(d => BoDau(d.MaNV + " " + d.HoTen + " " + d.SoDienThoai + " " + d.CCCD + " " + d.ChucVu + " " + d.TenBoPhan).Contains(kwKhongDau)).ToList();
            }
            return ds;
        }

        public int NhapNhanVienVaoSql(IList<NhanVien> ds, bool chiNhanh = false, bool capNhatNeuTrung = true)
        {
            DamBaoKhoiTao(false);
            if (ds == null || ds.Count == 0) return 0;

            if (!KiemTraKetNoiSql())
            {
                List<BoPhan> dsBP = DocBoPhanFallback(chiNhanh);
                List<CaLam> dsCa = DocCaLamFallback(chiNhanh);
                List<NhanVien> hienTai = DocNhanVienFallback(chiNhanh);
                var map = hienTai.ToDictionary(x => x.MaNV, StringComparer.OrdinalIgnoreCase);
                int count = 0;
                foreach (NhanVien nv in ds)
                {
                    if (map.ContainsKey(nv.MaNV))
                    {
                        if (!capNhatNeuTrung) continue;
                        map[nv.MaNV] = nv.SaoChep();
                        count++;
                    }
                    else
                    {
                        map[nv.MaNV] = nv.SaoChep();
                        count++;
                    }
                }
                GhiKhoFallback(chiNhanh, dsBP, dsCa, map.Values.OrderBy(x => x.MaNV).ToList());
                return count;
            }

            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(chiNhanh)))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int count = UpsertNhanVienSql(conn, tran, ds, capNhatNeuTrung);
                        tran.Commit();
                        return count;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>Xuất dữ liệu SQL Server bằng mệnh đề FOR XML AUTO, ELEMENTS, ROOT(...) chuẩn bài tập SQL + XML.</summary>
        public string XuatForXmlSqlServer(string tenBang, bool chiNhanh = false)
        {
            DamBaoKhoiTao(false);
            string query;
            string root;
            switch ((tenBang ?? "").Trim())
            {
                case "BoPhan":
                    root = "SqlForXmlBoPhan";
                    query = "SELECT MaBP, TenBoPhan, MoTa, MaTruongBoPhan FROM dbo.BoPhan ORDER BY MaBP FOR XML AUTO, ELEMENTS, ROOT('SqlForXmlBoPhan')";
                    break;
                case "CaLam":
                    root = "SqlForXmlCaLam";
                    query = "SELECT MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi FROM dbo.CaLam ORDER BY MaCa FOR XML AUTO, ELEMENTS, ROOT('SqlForXmlCaLam')";
                    break;
                default:
                    root = "SqlForXmlNhaHangSenVang";
                    query = "SELECT BoPhan.MaBP, BoPhan.TenBoPhan, NhanVien.MaNV, NhanVien.HoTen, NhanVien.ChucVu, NhanVien.LoaiHinh, NhanVien.LuongCoBan, NhanVien.LuongTheoGio, NhanVien.TrangThai FROM dbo.BoPhan AS BoPhan LEFT JOIN dbo.NhanVien AS NhanVien ON BoPhan.MaBP = NhanVien.MaBP ORDER BY BoPhan.MaBP, NhanVien.MaNV FOR XML AUTO, ELEMENTS, ROOT('SqlForXmlNhaHangSenVang')";
                    break;
            }

            if (KiemTraKetNoiSql())
            {
                using (var conn = new SqlConnection(TaoChuoiKetNoiDb(chiNhanh)))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        var sb = new StringBuilder();
                        using (XmlReader xr = cmd.ExecuteXmlReader())
                        {
                            xr.MoveToContent();
                            while (!xr.EOF)
                            {
                                string s = xr.ReadOuterXml();
                                if (!string.IsNullOrEmpty(s)) sb.Append(s);
                                xr.MoveToContent();
                            }
                        }
                        if (sb.Length > 0)
                        {
                            XDocument formatted = XDocument.Parse(sb.ToString());
                            return formatted.Declaration != null
                                ? formatted.ToString()
                                : "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n" + formatted.ToString();
                        }
                    }
                }
            }

            // Fallback định dạng FOR XML nếu chạy trên máy không có LocalDB
            List<BoPhan> bps = DocBoPhan(chiNhanh);
            List<NhanVien> nvs = TruyVanNhanVienSql(null, null, null, null, chiNhanh)
                .Select(d => new NhanVien { MaNV = d.MaNV, MaBP = d.MaBP, HoTen = d.HoTen, ChucVu = d.ChucVu, LuongCoBan = d.LuongCoBan, LuongTheoGio = d.LuongTheoGio })
                .ToList();
            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"),
                new XElement(root, bps.Select(b => new XElement("BoPhan",
                    new XElement("MaBP", b.MaBP),
                    new XElement("TenBoPhan", b.TenBoPhan),
                    nvs.Where(n => string.Equals(n.MaBP, b.MaBP, StringComparison.OrdinalIgnoreCase))
                        .Select(n => new XElement("NhanVien",
                            new XElement("MaNV", n.MaNV),
                            new XElement("HoTen", n.HoTen),
                            new XElement("ChucVu", n.ChucVu)))))));
            return doc.Declaration + Environment.NewLine + doc.ToString();
        }

        /// <summary>Thực hiện đồng bộ giữa 2 CSDL thông qua file XML trung gian trong giao dịch SQL Server (mục 4.7).</summary>
        public KetQuaDongBoCsdl DongBoHaiCsdlQuaXml(bool tuChinhSangChiNhanh, string xmlTrungGianPath)
        {
            DamBaoKhoiTao(false);
            var kq = new KetQuaDongBoCsdl
            {
                ThoiGian = DateTime.Now,
                ChieuDongBo = tuChinhSangChiNhanh
                    ? "Primary (.mdf) -> XML trung gian -> BranchSync (.mdf)"
                    : "BranchSync (.mdf) -> XML trung gian -> Primary (.mdf)",
                DuongDanXmlTrungGian = Path.GetFullPath(xmlTrungGianPath),
                TruocDongBo = LayThongTinKetNoi()
            };

            bool nguonLaChiNhanh = !tuChinhSangChiNhanh;
            bool dichLaChiNhanh = tuChinhSangChiNhanh;

            List<BoPhan> bpNguon = DocBoPhan(nguonLaChiNhanh);
            List<CaLam> caNguon = DocCaLam(nguonLaChiNhanh);
            List<DongNhanSuSql> nvNguon = TruyVanNhanVienSql(null, null, null, null, nguonLaChiNhanh);

            // Bước 1: Ghi file XML trung gian theo phân cấp từ CSDL nguồn
            var docTrungGian = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("GoiDongBoNhaHangSenVang",
                    new XAttribute("ThoiGian", kq.ThoiGian.ToString("yyyy-MM-ddTHH:mm:ss", Inv)),
                    new XAttribute("ChieuDongBo", kq.ChieuDongBo),
                    new XAttribute("Nguon", nguonLaChiNhanh ? "QLNV_SenVang_BranchSync" : "QLNV_SenVang_Primary"),
                    new XAttribute("Dich", dichLaChiNhanh ? "QLNV_SenVang_BranchSync" : "QLNV_SenVang_Primary"),
                    new XElement("DanhSachBoPhan", bpNguon.Select(b => new XElement("BoPhan",
                        new XAttribute("MaBP", b.MaBP),
                        new XElement("TenBoPhan", b.TenBoPhan ?? ""),
                        new XElement("MoTa", b.MoTa ?? ""),
                        new XElement("TruongBoPhan", b.MaTruongBoPhan ?? "")))),
                    new XElement("DanhSachCaLam", caNguon.Select(c => new XElement("CaLam",
                        new XAttribute("MaCa", c.MaCa),
                        new XElement("TenCa", c.TenCa ?? ""),
                        new XElement("GioBatDau", c.GioBatDau.ToString(@"hh\:mm", Inv)),
                        new XElement("GioKetThuc", c.GioKetThuc.ToString(@"hh\:mm", Inv)),
                        new XElement("HeSoLuong", c.HeSoLuong.ToString(Inv)),
                        new XElement("SoNguoiToiDa", c.SoNguoiToiDa),
                        new XElement("MauHienThi", c.MauHienThi ?? "#F59E0B"),
                        new XElement("MoTa", c.MoTa ?? "")))),
                    new XElement("DanhSachNhanVien", nvNguon.Select(n => new XElement("NhanVien",
                        new XAttribute("MaNV", n.MaNV),
                        new XAttribute("MaBP", n.MaBP),
                        new XElement("HoTen", n.HoTen ?? ""),
                        new XElement("GioiTinh", n.GioiTinh ?? "Nam"),
                        new XElement("NgaySinh", n.NgaySinh.ToString("yyyy-MM-dd", Inv)),
                        new XElement("CCCD", n.CCCD ?? ""),
                        new XElement("SoDienThoai", n.SoDienThoai ?? ""),
                        new XElement("ChucVu", n.ChucVu ?? ""),
                        new XElement("LoaiHinh", n.LoaiHinh ?? "ToanThoiGian"),
                        new XElement("NgayVaoLam", n.NgayVaoLam.ToString("yyyy-MM-dd", Inv)),
                        new XElement("LuongCoBan", n.LuongCoBan.ToString("0", Inv)),
                        new XElement("LuongTheoGio", n.LuongTheoGio.ToString("0", Inv)),
                        new XElement("PhuCap", n.PhuCap.ToString("0", Inv)),
                        new XElement("TrangThai", n.TrangThai ?? "DangLam"))))));

            string thuMucXml = Path.GetDirectoryName(kq.DuongDanXmlTrungGian);
            if (!string.IsNullOrEmpty(thuMucXml) && !Directory.Exists(thuMucXml)) Directory.CreateDirectory(thuMucXml);
            using (var w = XmlWriter.Create(kq.DuongDanXmlTrungGian, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
            {
                docTrungGian.Save(w);
            }

            // Bước 2: Đọc lại XML trung gian vừa tạo và nạp vào CSDL đích
            XDocument goiDoc = DocXDocumentAnToan(kq.DuongDanXmlTrungGian);
            List<BoPhan> bpDoc = goiDoc.Root.Element("DanhSachBoPhan").Elements("BoPhan").Select(x => new BoPhan
            {
                MaBP = (string)x.Attribute("MaBP"),
                TenBoPhan = (string)x.Element("TenBoPhan"),
                MoTa = (string)x.Element("MoTa"),
                MaTruongBoPhan = (string)x.Element("TruongBoPhan")
            }).ToList();

            List<CaLam> caDoc = goiDoc.Root.Element("DanhSachCaLam").Elements("CaLam").Select(x => new CaLam
            {
                MaCa = (string)x.Attribute("MaCa"),
                TenCa = (string)x.Element("TenCa"),
                GioBatDau = TimeSpan.ParseExact((string)x.Element("GioBatDau"), @"hh\:mm", Inv),
                GioKetThuc = TimeSpan.ParseExact((string)x.Element("GioKetThuc"), @"hh\:mm", Inv),
                HeSoLuong = decimal.Parse((string)x.Element("HeSoLuong"), Inv),
                SoNguoiToiDa = (int)x.Element("SoNguoiToiDa"),
                MauHienThi = (string)x.Element("MauHienThi") ?? "#F59E0B",
                MoTa = (string)x.Element("MoTa")
            }).ToList();

            List<NhanVien> nvDoc = goiDoc.Root.Element("DanhSachNhanVien").Elements("NhanVien").Select(x =>
            {
                GioiTinh gt;
                Enum.TryParse((string)x.Element("GioiTinh"), out gt);
                LoaiHinhLamViec lh;
                Enum.TryParse((string)x.Element("LoaiHinh"), out lh);
                TrangThaiNhanVien tt;
                if (!Enum.TryParse((string)x.Element("TrangThai"), out tt)) tt = TrangThaiNhanVien.DangLam;
                return new NhanVien
                {
                    MaNV = (string)x.Attribute("MaNV"),
                    MaBP = (string)x.Attribute("MaBP"),
                    HoTen = (string)x.Element("HoTen"),
                    GioiTinh = gt,
                    NgaySinh = DateTime.ParseExact((string)x.Element("NgaySinh"), "yyyy-MM-dd", Inv),
                    CCCD = (string)x.Element("CCCD"),
                    SoDienThoai = (string)x.Element("SoDienThoai"),
                    ChucVu = (string)x.Element("ChucVu"),
                    LoaiHinh = lh,
                    NgayVaoLam = DateTime.ParseExact((string)x.Element("NgayVaoLam"), "yyyy-MM-dd", Inv),
                    LuongCoBan = decimal.Parse((string)x.Element("LuongCoBan"), Inv),
                    LuongTheoGio = decimal.Parse((string)x.Element("LuongTheoGio"), Inv),
                    PhuCap = decimal.Parse((string)x.Element("PhuCap"), Inv),
                    TrangThai = tt
                };
            }).ToList();

            var maHienCoDich = new HashSet<string>(
                TruyVanNhanVienSql(null, null, null, null, dichLaChiNhanh).Select(d => d.MaNV),
                StringComparer.OrdinalIgnoreCase);

            foreach (NhanVien nv in nvDoc)
            {
                if (maHienCoDich.Contains(nv.MaNV)) kq.SoNhanVienCapNhat++;
                else kq.SoNhanVienThemMoi++;
            }

            if (KiemTraKetNoiSql())
            {
                using (var conn = new SqlConnection(TaoChuoiKetNoiDb(dichLaChiNhanh)))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            UpsertBoPhanSql(conn, tran, bpDoc);
                            UpsertCaLamSql(conn, tran, caDoc);
                            UpsertNhanVienSql(conn, tran, nvDoc, true);
                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
                GhiLichSuDongBoSql(kq.ChieuDongBo, kq.DuongDanXmlTrungGian, bpDoc.Count, nvDoc.Count, caDoc.Count,
                    "Thêm " + kq.SoNhanVienThemMoi + ", cập nhật " + kq.SoNhanVienCapNhat);
            }
            else
            {
                List<BoPhan> bpCu = DocBoPhanFallback(dichLaChiNhanh);
                List<CaLam> caCu = DocCaLamFallback(dichLaChiNhanh);
                List<NhanVien> nvCu = DocNhanVienFallback(dichLaChiNhanh);

                var mapBP = bpCu.ToDictionary(b => b.MaBP, StringComparer.OrdinalIgnoreCase);
                foreach (BoPhan b in bpDoc) mapBP[b.MaBP] = b;

                var mapCa = caCu.ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
                foreach (CaLam c in caDoc) mapCa[c.MaCa] = c;

                var mapNV = nvCu.ToDictionary(n => n.MaNV, StringComparer.OrdinalIgnoreCase);
                foreach (NhanVien n in nvDoc) mapNV[n.MaNV] = n;

                GhiKhoFallback(dichLaChiNhanh, mapBP.Values.OrderBy(x => x.MaBP).ToList(),
                    mapCa.Values.OrderBy(x => x.MaCa).ToList(), mapNV.Values.OrderBy(x => x.MaNV).ToList());
            }

            kq.SoBoPhanDongBo = bpDoc.Count;
            kq.SoCaLamDongBo = caDoc.Count;
            kq.ThanhCong = true;
            kq.SauDongBo = LayThongTinKetNoi();
            kq.ThongDiep = string.Format(Inv,
                "Đồng bộ thành công qua XML ({0}): {1} bộ phận, {2} ca làm, thêm mới {3} NV, cập nhật {4} NV.",
                Path.GetFileName(kq.DuongDanXmlTrungGian), kq.SoBoPhanDongBo, kq.SoCaLamDongBo,
                kq.SoNhanVienThemMoi, kq.SoNhanVienCapNhat);
            kq.ChiTiet.Add("Gói XML trung gian: " + kq.DuongDanXmlTrungGian);
            kq.ChiTiet.Add("Bộ phận nguồn -> đích: " + bpDoc.Count + " bản ghi.");
            kq.ChiTiet.Add("Nhân viên thêm mới: " + kq.SoNhanVienThemMoi + ", cập nhật: " + kq.SoNhanVienCapNhat + ".");
            return kq;
        }

        private void GhiLichSuDongBoSql(string chieu, string xmlPath, int soBP, int soNV, int soCa, string ghiChu)
        {
            if (!KiemTraKetNoiSql()) return;
            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(true)))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.LichSuDongBo (ChieuDongBo, DuongDanXml, SoBoPhan, SoNhanVien, SoCaLam, GhiChu) VALUES (@C, @P, @BP, @NV, @Ca, @G)",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@C", chieu);
                    cmd.Parameters.AddWithValue("@P", xmlPath);
                    cmd.Parameters.AddWithValue("@BP", soBP);
                    cmd.Parameters.AddWithValue("@NV", soNV);
                    cmd.Parameters.AddWithValue("@Ca", soCa);
                    cmd.Parameters.AddWithValue("@G", (object)ghiChu ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<DongLichSuDongBo> LayLichSuDongBo()
        {
            DamBaoKhoiTao(false);
            var ds = new List<DongLichSuDongBo>();
            if (!KiemTraKetNoiSql()) return ds;

            using (var conn = new SqlConnection(TaoChuoiKetNoiDb(true)))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT TOP 25 Id, ThoiGian, ChieuDongBo, DuongDanXml, SoBoPhan, SoNhanVien, SoCaLam, GhiChu FROM dbo.LichSuDongBo ORDER BY Id DESC",
                    conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        ds.Add(new DongLichSuDongBo
                        {
                            Id = r.GetInt32(0),
                            ThoiGian = r.GetDateTime(1),
                            ChieuDongBo = r.GetString(2),
                            DuongDanXml = r.GetString(3),
                            SoBoPhan = r.GetInt32(4),
                            SoNhanVien = r.GetInt32(5),
                            SoCaLam = r.GetInt32(6),
                            GhiChu = r.IsDBNull(7) ? "" : r.GetString(7)
                        });
                    }
                }
            }
            return ds;
        }

        // ============================== UPSERT HELPERS ==============================

        private static void UpsertBoPhanSql(SqlConnection conn, SqlTransaction tran, IList<BoPhan> ds)
        {
            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.BoPhan WHERE MaBP = @MaBP)
    UPDATE dbo.BoPhan SET TenBoPhan = @Ten, MoTa = @MoTa, MaTruongBoPhan = @Truong WHERE MaBP = @MaBP;
ELSE
    INSERT INTO dbo.BoPhan (MaBP, TenBoPhan, MoTa, MaTruongBoPhan) VALUES (@MaBP, @Ten, @MoTa, @Truong);";

            foreach (BoPhan bp in ds)
            {
                using (var cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaBP", bp.MaBP);
                    cmd.Parameters.AddWithValue("@Ten", bp.TenBoPhan ?? "");
                    cmd.Parameters.AddWithValue("@MoTa", (object)bp.MoTa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Truong", (object)bp.MaTruongBoPhan ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void UpsertCaLamSql(SqlConnection conn, SqlTransaction tran, IList<CaLam> ds)
        {
            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.CaLam WHERE MaCa = @MaCa)
    UPDATE dbo.CaLam SET TenCa = @Ten, GioBatDau = @Bd, GioKetThuc = @Kt, HeSoLuong = @Hs, SoNguoiToiDa = @Max, MauHienThi = @Mau, MoTa = @MoTa WHERE MaCa = @MaCa;
ELSE
    INSERT INTO dbo.CaLam (MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa) VALUES (@MaCa, @Ten, @Bd, @Kt, @Hs, @Max, @Mau, @MoTa);";

            foreach (CaLam ca in ds)
            {
                using (var cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaCa", ca.MaCa);
                    cmd.Parameters.AddWithValue("@Ten", ca.TenCa ?? "");
                    cmd.Parameters.AddWithValue("@Bd", ca.GioBatDau.ToString(@"hh\:mm", Inv));
                    cmd.Parameters.AddWithValue("@Kt", ca.GioKetThuc.ToString(@"hh\:mm", Inv));
                    cmd.Parameters.AddWithValue("@Hs", ca.HeSoLuong);
                    cmd.Parameters.AddWithValue("@Max", ca.SoNguoiToiDa);
                    cmd.Parameters.AddWithValue("@Mau", ca.MauHienThi ?? "#F59E0B");
                    cmd.Parameters.AddWithValue("@MoTa", (object)ca.MoTa ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static int UpsertNhanVienSql(SqlConnection conn, SqlTransaction tran, IList<NhanVien> ds, bool capNhatNeuTrung)
        {
            const string sqlUpdate = @"
IF EXISTS (SELECT 1 FROM dbo.NhanVien WHERE MaNV = @MaNV)
BEGIN
    IF @CapNhat = 1
        UPDATE dbo.NhanVien SET MaBP=@MaBP, HoTen=@HoTen, GioiTinh=@GT, NgaySinh=@NS, CCCD=@CCCD,
            SoDienThoai=@SDT, Email=@Email, DiaChi=@DC, ChucVu=@CV, LoaiHinh=@LH, NgayVaoLam=@NVL,
            LuongCoBan=@LCB, LuongTheoGio=@LTG, PhuCap=@PC, TrangThai=@TT, GhiChu=@GC, NgayCapNhat=SYSDATETIME()
        WHERE MaNV=@MaNV;
END
ELSE
    INSERT INTO dbo.NhanVien (MaNV, MaBP, HoTen, GioiTinh, NgaySinh, CCCD, SoDienThoai, Email, DiaChi, ChucVu, LoaiHinh, NgayVaoLam, LuongCoBan, LuongTheoGio, PhuCap, TrangThai, GhiChu)
    VALUES (@MaNV, @MaBP, @HoTen, @GT, @NS, @CCCD, @SDT, @Email, @DC, @CV, @LH, @NVL, @LCB, @LTG, @PC, @TT, @GC);";

            int count = 0;
            foreach (NhanVien nv in ds)
            {
                using (var cmd = new SqlCommand(sqlUpdate, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@CapNhat", capNhatNeuTrung ? 1 : 0);
                    cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
                    cmd.Parameters.AddWithValue("@MaBP", nv.MaBP);
                    cmd.Parameters.AddWithValue("@HoTen", nv.HoTen ?? "");
                    cmd.Parameters.AddWithValue("@GT", nv.GioiTinh.ToString());
                    cmd.Parameters.AddWithValue("@NS", nv.NgaySinh.Date);
                    cmd.Parameters.AddWithValue("@CCCD", nv.CCCD ?? "");
                    cmd.Parameters.AddWithValue("@SDT", nv.SoDienThoai ?? "");
                    cmd.Parameters.AddWithValue("@Email", (object)nv.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DC", (object)nv.DiaChi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CV", nv.ChucVu ?? "");
                    cmd.Parameters.AddWithValue("@LH", nv.LoaiHinh.ToString());
                    cmd.Parameters.AddWithValue("@NVL", nv.NgayVaoLam.Date);
                    cmd.Parameters.AddWithValue("@LCB", nv.LuongCoBan);
                    cmd.Parameters.AddWithValue("@LTG", nv.LuongTheoGio);
                    cmd.Parameters.AddWithValue("@PC", nv.PhuCap);
                    cmd.Parameters.AddWithValue("@TT", nv.TrangThai.ToString());
                    cmd.Parameters.AddWithValue("@GC", (object)nv.GhiChu ?? DBNull.Value);
                    count += cmd.ExecuteNonQuery() >= 0 ? 1 : 0;
                }
            }
            return count;
        }

        // ============================== SEED CHI NHÁNH 2 ==============================

        private static List<BoPhan> TaoBoPhanChiNhanh2Mau()
        {
            return new List<BoPhan>
            {
                new BoPhan { MaBP = "BP01", TenBoPhan = "Phục vụ", MoTa = "Đón khách, order món, phục vụ bàn", MaTruongBoPhan = "NV002" },
                new BoPhan { MaBP = "BP02", TenBoPhan = "Bếp", MoTa = "Chế biến món ăn chính", MaTruongBoPhan = "NV006" },
                new BoPhan { MaBP = "BP09", TenBoPhan = "Chi nhánh 2 - Sảnh Quận 3", MoTa = "Tổ điều phối sảnh tiệc Chi nhánh 2 (Quận 3)", MaTruongBoPhan = "NV201" }
            };
        }

        private static List<CaLam> TaoCaLamChiNhanh2Mau()
        {
            return new List<CaLam>
            {
                new CaLam { MaCa = "CA01", TenCa = "Ca sáng", GioBatDau = new TimeSpan(6, 0, 0), GioKetThuc = new TimeSpan(14, 0, 0), HeSoLuong = 1m, SoNguoiToiDa = 16, MauHienThi = "#F59E0B", MoTa = "Ca sáng" },
                new CaLam { MaCa = "CA05", TenCa = "Ca tiệc tối CN2", GioBatDau = new TimeSpan(18, 0, 0), GioKetThuc = new TimeSpan(23, 0, 0), HeSoLuong = 1.25m, SoNguoiToiDa = 10, MauHienThi = "#EC4899", MoTa = "Ca cao điểm Chi nhánh Quận 3" }
            };
        }

        private static List<NhanVien> TaoNhanVienChiNhanh2Mau()
        {
            var d = new DateTime(2025, 6, 15);
            return new List<NhanVien>
            {
                new NhanVien { MaNV = "NV201", MaBP = "BP09", HoTen = "Trần Minh Khánh", GioiTinh = GioiTinh.Nam, NgaySinh = new DateTime(1993, 4, 12), CCCD = "079093008811", SoDienThoai = "0908201001", ChucVu = "Quản lý sảnh CN2", LoaiHinh = LoaiHinhLamViec.ToanThoiGian, NgayVaoLam = d, LuongCoBan = 14500000m, PhuCap = 1200000m, TrangThai = TrangThaiNhanVien.DangLam, GhiChu = "Điều phối sảnh Quận 3" },
                new NhanVien { MaNV = "NV202", MaBP = "BP09", HoTen = "Nguyễn Ngọc Mai", GioiTinh = GioiTinh.Nu, NgaySinh = new DateTime(1997, 8, 22), CCCD = "079197008812", SoDienThoai = "0908201002", ChucVu = "Tổ trưởng phục vụ CN2", LoaiHinh = LoaiHinhLamViec.ToanThoiGian, NgayVaoLam = d.AddDays(10), LuongCoBan = 9500000m, PhuCap = 600000m, TrangThai = TrangThaiNhanVien.DangLam },
                new NhanVien { MaNV = "NV203", MaBP = "BP09", HoTen = "Lê Hoàng Phúc", GioiTinh = GioiTinh.Nam, NgaySinh = new DateTime(2000, 11, 5), CCCD = "079200008813", SoDienThoai = "0908201003", ChucVu = "Đầu bếp bếp Âu CN2", LoaiHinh = LoaiHinhLamViec.ToanThoiGian, NgayVaoLam = d.AddMonths(1), LuongCoBan = 11000000m, PhuCap = 500000m, TrangThai = TrangThaiNhanVien.DangLam },
                new NhanVien { MaNV = "NV204", MaBP = "BP01", HoTen = "Phạm Thảo Vy", GioiTinh = GioiTinh.Nu, NgaySinh = new DateTime(2002, 2, 18), CCCD = "079302008814", SoDienThoai = "0908201004", ChucVu = "Nhân viên lễ tân CN2", LoaiHinh = LoaiHinhLamViec.ToanThoiGian, NgayVaoLam = d.AddMonths(2), LuongCoBan = 7800000m, PhuCap = 300000m, TrangThai = TrangThaiNhanVien.DangLam },
                new NhanVien { MaNV = "NV205", MaBP = "BP02", HoTen = "Võ Quang Dũng", GioiTinh = GioiTinh.Nam, NgaySinh = new DateTime(1999, 7, 9), CCCD = "079099008815", SoDienThoai = "0908201005", ChucVu = "Phụ bếp CN2", LoaiHinh = LoaiHinhLamViec.ToanThoiGian, NgayVaoLam = d.AddMonths(3), LuongCoBan = 7200000m, PhuCap = 300000m, TrangThai = TrangThaiNhanVien.DangLam },
                new NhanVien { MaNV = "NV206", MaBP = "BP09", HoTen = "Đặng Thùy Trang", GioiTinh = GioiTinh.Nu, NgaySinh = new DateTime(2004, 9, 30), CCCD = "079304008816", SoDienThoai = "0908201006", ChucVu = "Phục vụ bán thời gian CN2", LoaiHinh = LoaiHinhLamViec.BanThoiGian, NgayVaoLam = d.AddMonths(4), LuongTheoGio = 32000m, TrangThai = TrangThaiNhanVien.DangLam }
            };
        }
    }
}
