using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Data
{
    /// <summary>
    /// Khởi tạo 2 cơ sở dữ liệu SQL Server vật lý riêng cho Web tại App_Data\Database\:
    /// - Primary (đầy đủ 11 bảng nghiệp vụ nạp từ App_Data\Xml\*.xml)
    /// - BranchSync (CSDL chi nhánh Quận 3 gồm NV201..NV206 phục vụ đồng bộ 2 CSDL qua XML trung gian).
    /// </summary>
    public class WebDatabaseInitializer
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private readonly WebStoragePaths _paths;
        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly object _initLock = new object();

        public WebDatabaseInitializer(WebStoragePaths paths, SqlConnectionFactory factory, XmlMirrorService mirror)
        {
            _paths = paths;
            _factory = factory;
            _mirror = mirror;
        }

        public void EnsureInitialized(bool forceResetFromXml = false)
        {
            lock (_initLock)
            {
                _paths.EnsureDirectoriesAndInitialResources();
                if (forceResetFromXml)
                    _paths.ResetXmlFromSeed();

                string srv = _factory.FindAvailableInstance();
                if (string.IsNullOrEmpty(srv))
                    return; // Giao diện sẽ hiển thị đúng trạng thái SQL mất kết nối qua SqlConnectionFactory.

                EnsureDatabaseFileAndTables(srv, isBranch: false);
                EnsureDatabaseFileAndTables(srv, isBranch: true);

                using (var conn = _factory.OpenPrimary())
                {
                    if (forceResetFromXml || IsEmpty(conn, "BoPhan") || IsEmpty(conn, "TaiKhoan"))
                    {
                        SeedPrimaryFromXml(conn);
                    }
                }

                using (var conn = _factory.OpenBranch())
                {
                    if (forceResetFromXml || IsEmpty(conn, "BoPhan") || IsEmpty(conn, "NhanVien"))
                    {
                        SeedBranchDemoData(conn);
                    }
                }

                ExtendDemoDataToTodayIfNeeded();
            }
        }

        public void ReloadPrimaryFromCurrentXml()
        {
            lock (_initLock)
            {
                using var conn = _factory.OpenPrimary();
                SeedPrimaryFromXml(conn);
            }
        }

        private void EnsureDatabaseFileAndTables(string server, bool isBranch)
        {
            string mdf = isBranch ? _paths.BranchMdfPath : _paths.PrimaryMdfPath;
            string ldf = Path.ChangeExtension(mdf, "_log.ldf");
            string dbName = _factory.GetLogicalDbName(isBranch);

            using (var master = new SqlConnection(_factory.BuildMasterConnectionString(server, 10)))
            {
                master.Open();
                bool exists;
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM sys.databases WHERE name = @n", master))
                {
                    cmd.Parameters.AddWithValue("@n", dbName);
                    exists = Convert.ToInt32(cmd.ExecuteScalar(), Inv) > 0;
                }

                if (exists && server.IndexOf("(localdb)", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    string curPhys = null;
                    using (var chkPhys = new SqlCommand(@"
SELECT TOP 1 mf.physical_name
FROM sys.databases d
JOIN sys.master_files mf ON d.database_id = mf.database_id AND mf.type = 0
WHERE d.name = @n", master))
                    {
                        chkPhys.Parameters.AddWithValue("@n", dbName);
                        curPhys = chkPhys.ExecuteScalar() as string;
                    }

                    bool pathMatch = !string.IsNullOrWhiteSpace(curPhys)
                        && string.Equals(Path.GetFullPath(curPhys), Path.GetFullPath(mdf), StringComparison.OrdinalIgnoreCase);

                    if (!pathMatch || string.IsNullOrWhiteSpace(curPhys) || !File.Exists(curPhys))
                    {
                        using (var single = new SqlCommand($"ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE", master))
                        {
                            try { single.ExecuteNonQuery(); } catch { }
                        }
                        if (!string.IsNullOrWhiteSpace(curPhys) && File.Exists(curPhys))
                        {
                            using var det = new SqlCommand("EXEC sp_detach_db @dbname = @n", master);
                            det.Parameters.AddWithValue("@n", dbName);
                            det.ExecuteNonQuery();
                        }
                        else
                        {
                            using var drp = new SqlCommand($"DROP DATABASE [{dbName}]", master);
                            drp.ExecuteNonQuery();
                        }
                        exists = false;
                    }
                }

                if (!exists)
                {
                    if (File.Exists(mdf))
                    {
                        string sql = File.Exists(ldf)
                            ? $"CREATE DATABASE [{dbName}] ON (FILENAME = N'{Esc(mdf)}'), (FILENAME = N'{Esc(ldf)}') FOR ATTACH"
                            : $"CREATE DATABASE [{dbName}] ON (FILENAME = N'{Esc(mdf)}') FOR ATTACH_REBUILD_LOG";
                        using var cmd = new SqlCommand(sql, master);
                        cmd.ExecuteNonQuery();
                    }
                    else if (server.IndexOf("(localdb)", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        string sql = $"CREATE DATABASE [{dbName}] ON PRIMARY (NAME = N'{dbName}', FILENAME = N'{Esc(mdf)}') LOG ON (NAME = N'{dbName}_log', FILENAME = N'{Esc(ldf)}')";
                        using var cmd = new SqlCommand(sql, master);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        using var cmd = new SqlCommand($"CREATE DATABASE [{dbName}]", master);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            using var conn = isBranch ? _factory.OpenBranch() : _factory.OpenPrimary();
            string ddl = isBranch ? GetBranchDdl() : GetPrimaryDdl();
            using var ddlCmd = new SqlCommand(ddl, conn);
            ddlCmd.ExecuteNonQuery();
        }

        private static bool IsEmpty(SqlConnection conn, string tableName)
        {
            using var cmd = new SqlCommand($"SELECT COUNT(1) FROM dbo.[{tableName}]", conn);
            return Convert.ToInt32(cmd.ExecuteScalar(), Inv) == 0;
        }

        private void SeedPrimaryFromXml(SqlConnection conn)
        {
            using var tran = conn.BeginTransaction();
            try
            {
                string[] deleteOrder =
                {
                    "ChiTietLuong", "BangLuong", "ChamCong", "PhanCa",
                    "TaiKhoan", "NhanVien", "CaLam", "BoPhan", "NgayNghiLe", "CauHinh"
                };
                foreach (string t in deleteOrder)
                {
                    using var del = new SqlCommand($"DELETE FROM dbo.[{t}]", conn, tran);
                    del.ExecuteNonQuery();
                }

                // 1. BoPhan
                XDocument docBp = LoadXmlSafe(_paths.GetXmlPath(TepXml.BoPhan));
                var dtBp = new DataTable();
                dtBp.Columns.Add("MaBP", typeof(string));
                dtBp.Columns.Add("TenBoPhan", typeof(string));
                dtBp.Columns.Add("MoTa", typeof(string));
                dtBp.Columns.Add("MaTruongBoPhan", typeof(string));
                foreach (XElement e in docBp.Root?.Elements("BoPhan") ?? Array.Empty<XElement>())
                {
                    dtBp.Rows.Add(
                        (string)e.Attribute("MaBP"),
                        (string)e.Element("TenBoPhan"),
                        NullIfWhite((string)e.Element("MoTa")),
                        NullIfWhite((string)e.Element("TruongBoPhan")));
                }
                BulkWrite(conn, tran, "dbo.BoPhan", dtBp);

                // 2. CaLam
                XDocument docCa = LoadXmlSafe(_paths.GetXmlPath(TepXml.CaLam));
                var dtCa = new DataTable();
                dtCa.Columns.Add("MaCa", typeof(string));
                dtCa.Columns.Add("TenCa", typeof(string));
                dtCa.Columns.Add("GioBatDau", typeof(string));
                dtCa.Columns.Add("GioKetThuc", typeof(string));
                dtCa.Columns.Add("HeSoLuong", typeof(decimal));
                dtCa.Columns.Add("SoNguoiToiDa", typeof(int));
                dtCa.Columns.Add("MauHienThi", typeof(string));
                dtCa.Columns.Add("MoTa", typeof(string));
                foreach (XElement e in docCa.Root?.Elements("CaLam") ?? Array.Empty<XElement>())
                {
                    dtCa.Rows.Add(
                        (string)e.Attribute("MaCa"),
                        (string)e.Element("TenCa"),
                        (string)e.Element("GioBatDau"),
                        (string)e.Element("GioKetThuc"),
                        decimal.Parse((string)e.Element("HeSoLuong") ?? "1", Inv),
                        int.Parse((string)e.Element("SoNguoiToiDa") ?? "10", Inv),
                        (string)e.Element("MauHienThi") ?? "#F59E0B",
                        NullIfWhite((string)e.Element("MoTa")));
                }
                BulkWrite(conn, tran, "dbo.CaLam", dtCa);

                // 3. NhanVien
                XDocument docNv = LoadXmlSafe(_paths.GetXmlPath(TepXml.NhanVien));
                var dtNv = new DataTable();
                dtNv.Columns.Add("MaNV", typeof(string));
                dtNv.Columns.Add("MaBP", typeof(string));
                dtNv.Columns.Add("HoTen", typeof(string));
                dtNv.Columns.Add("GioiTinh", typeof(string));
                dtNv.Columns.Add("NgaySinh", typeof(DateTime));
                dtNv.Columns.Add("CCCD", typeof(string));
                dtNv.Columns.Add("SoDienThoai", typeof(string));
                dtNv.Columns.Add("Email", typeof(string));
                dtNv.Columns.Add("DiaChi", typeof(string));
                dtNv.Columns.Add("ChucVu", typeof(string));
                dtNv.Columns.Add("LoaiHinh", typeof(string));
                dtNv.Columns.Add("NgayVaoLam", typeof(DateTime));
                dtNv.Columns.Add("LuongCoBan", typeof(decimal));
                dtNv.Columns.Add("LuongTheoGio", typeof(decimal));
                dtNv.Columns.Add("PhuCap", typeof(decimal));
                dtNv.Columns.Add("TrangThai", typeof(string));
                dtNv.Columns.Add("GhiChu", typeof(string));
                dtNv.Columns.Add("NgayCapNhat", typeof(DateTime));
                DateTime now = DateTime.Now;
                foreach (XElement e in docNv.Root?.Elements("NhanVien") ?? Array.Empty<XElement>())
                {
                    dtNv.Rows.Add(
                        (string)e.Attribute("MaNV"),
                        (string)e.Attribute("MaBP"),
                        (string)e.Element("HoTen"),
                        (string)e.Element("GioiTinh"),
                        DateTime.ParseExact((string)e.Element("NgaySinh"), "yyyy-MM-dd", Inv),
                        (string)e.Element("CCCD"),
                        (string)e.Element("SoDienThoai"),
                        NullIfWhite((string)e.Element("Email")),
                        NullIfWhite((string)e.Element("DiaChi")),
                        (string)e.Element("ChucVu"),
                        (string)e.Element("LoaiHinh"),
                        DateTime.ParseExact((string)e.Element("NgayVaoLam"), "yyyy-MM-dd", Inv),
                        decimal.Parse((string)e.Element("LuongCoBan") ?? "0", Inv),
                        decimal.Parse((string)e.Element("LuongTheoGio") ?? "0", Inv),
                        decimal.Parse((string)e.Element("PhuCap") ?? "0", Inv),
                        (string)e.Element("TrangThai"),
                        NullIfWhite((string)e.Element("GhiChu")),
                        now);
                }
                BulkWrite(conn, tran, "dbo.NhanVien", dtNv);

                // 4. PhanCa
                XDocument docPc = LoadXmlSafe(_paths.GetXmlPath(TepXml.PhanCa));
                var dtPc = new DataTable();
                dtPc.Columns.Add("MaPC", typeof(string));
                dtPc.Columns.Add("MaNV", typeof(string));
                dtPc.Columns.Add("MaCa", typeof(string));
                dtPc.Columns.Add("Ngay", typeof(DateTime));
                dtPc.Columns.Add("GhiChu", typeof(string));
                foreach (XElement e in docPc.Root?.Elements("PhanCa") ?? Array.Empty<XElement>())
                {
                    dtPc.Rows.Add(
                        (string)e.Attribute("MaPC"),
                        (string)e.Attribute("MaNV"),
                        (string)e.Attribute("MaCa"),
                        DateTime.ParseExact((string)e.Attribute("Ngay"), "yyyy-MM-dd", Inv),
                        NullIfWhite((string)e.Element("GhiChu")));
                }
                BulkWrite(conn, tran, "dbo.PhanCa", dtPc);

                // 5. ChamCong
                XDocument docCc = LoadXmlSafe(_paths.GetXmlPath(TepXml.ChamCong));
                var dtCc = new DataTable();
                dtCc.Columns.Add("MaCC", typeof(string));
                dtCc.Columns.Add("MaPC", typeof(string));
                dtCc.Columns.Add("MaNV", typeof(string));
                dtCc.Columns.Add("MaCa", typeof(string));
                dtCc.Columns.Add("Ngay", typeof(DateTime));
                dtCc.Columns.Add("GioVao", typeof(string));
                dtCc.Columns.Add("GioRa", typeof(string));
                dtCc.Columns.Add("TrangThai", typeof(string));
                dtCc.Columns.Add("SoPhutMuon", typeof(int));
                dtCc.Columns.Add("SoPhutVeSom", typeof(int));
                dtCc.Columns.Add("SoGioLam", typeof(decimal));
                dtCc.Columns.Add("SoGioTangCa", typeof(decimal));
                dtCc.Columns.Add("GhiChu", typeof(string));
                foreach (XElement e in docCc.Root?.Elements("ChamCong") ?? Array.Empty<XElement>())
                {
                    dtCc.Rows.Add(
                        (string)e.Attribute("MaCC"),
                        (string)e.Attribute("MaPC"),
                        (string)e.Attribute("MaNV"),
                        (string)e.Attribute("MaCa"),
                        DateTime.ParseExact((string)e.Attribute("Ngay"), "yyyy-MM-dd", Inv),
                        NullIfWhite((string)e.Element("GioVao")),
                        NullIfWhite((string)e.Element("GioRa")),
                        (string)e.Element("TrangThai"),
                        int.Parse((string)e.Element("SoPhutMuon") ?? "0", Inv),
                        int.Parse((string)e.Element("SoPhutVeSom") ?? "0", Inv),
                        decimal.Parse((string)e.Element("SoGioLam") ?? "0", Inv),
                        decimal.Parse((string)e.Element("SoGioTangCa") ?? "0", Inv),
                        NullIfWhite((string)e.Element("GhiChu")));
                }
                BulkWrite(conn, tran, "dbo.ChamCong", dtCc);

                // 6. BangLuong + ChiTietLuong
                XDocument docL = LoadXmlSafe(_paths.GetXmlPath(TepXml.Luong));
                var dtBl = new DataTable();
                dtBl.Columns.Add("Thang", typeof(int));
                dtBl.Columns.Add("Nam", typeof(int));
                dtBl.Columns.Add("TrangThai", typeof(string));
                dtBl.Columns.Add("NgayTinh", typeof(DateTime));
                dtBl.Columns.Add("NgayChot", typeof(DateTime));
                dtBl.Columns.Add("NguoiChot", typeof(string));

                var dtCt = new DataTable();
                dtCt.Columns.Add("Thang", typeof(int));
                dtCt.Columns.Add("Nam", typeof(int));
                dtCt.Columns.Add("MaNV", typeof(string));
                dtCt.Columns.Add("HoTen", typeof(string));
                dtCt.Columns.Add("TenBoPhan", typeof(string));
                dtCt.Columns.Add("LoaiHinh", typeof(string));
                dtCt.Columns.Add("LuongCoBan", typeof(decimal));
                dtCt.Columns.Add("LuongTheoGio", typeof(decimal));
                dtCt.Columns.Add("NgayCongChuan", typeof(decimal));
                dtCt.Columns.Add("NgayCong", typeof(decimal));
                dtCt.Columns.Add("SoGioLam", typeof(decimal));
                dtCt.Columns.Add("SoGioTangCa", typeof(decimal));
                dtCt.Columns.Add("SoLanDiMuon", typeof(int));
                dtCt.Columns.Add("SoPhutDiMuon", typeof(int));
                dtCt.Columns.Add("SoNgayNghiCoPhep", typeof(int));
                dtCt.Columns.Add("SoNgayNghiKhongPhep", typeof(int));
                dtCt.Columns.Add("LuongNgayCong", typeof(decimal));
                dtCt.Columns.Add("TienTangCa", typeof(decimal));
                dtCt.Columns.Add("PhuCap", typeof(decimal));
                dtCt.Columns.Add("PhuCapCaDem", typeof(decimal));
                dtCt.Columns.Add("ThuongChuyenCan", typeof(decimal));
                dtCt.Columns.Add("ThuongKhac", typeof(decimal));
                dtCt.Columns.Add("PhatDiMuon", typeof(decimal));
                dtCt.Columns.Add("PhatNghiKhongPhep", typeof(decimal));
                dtCt.Columns.Add("BaoHiem", typeof(decimal));
                dtCt.Columns.Add("KhauTruKhac", typeof(decimal));
                dtCt.Columns.Add("TongThuNhap", typeof(decimal));
                dtCt.Columns.Add("TongKhauTru", typeof(decimal));
                dtCt.Columns.Add("ThucLinh", typeof(decimal));
                dtCt.Columns.Add("GhiChu", typeof(string));

                foreach (XElement b in docL.Root?.Elements("BangLuong") ?? Array.Empty<XElement>())
                {
                    int thang = int.Parse((string)b.Attribute("Thang"), Inv);
                    int nam = int.Parse((string)b.Attribute("Nam"), Inv);
                    DateTime ngayTinh = ParseDt(b.Element("NgayTinh")?.Value) ?? now;
                    object ngayChot = (object)ParseDt(b.Element("NgayChot")?.Value) ?? DBNull.Value;
                    dtBl.Rows.Add(thang, nam, (string)b.Attribute("TrangThai"), ngayTinh, ngayChot, NullIfWhite((string)b.Element("NguoiChot")));

                    foreach (XElement ct in b.Elements("ChiTietLuong"))
                    {
                        dtCt.Rows.Add(
                            thang, nam, (string)ct.Attribute("MaNV"),
                            (string)ct.Element("HoTen"),
                            (string)ct.Element("TenBoPhan"),
                            (string)ct.Element("LoaiHinh"),
                            ParseDec(ct, "LuongCoBan"),
                            ParseDec(ct, "LuongTheoGio"),
                            ParseDec(ct, "NgayCongChuan", 26m),
                            ParseDec(ct, "NgayCong"),
                            ParseDec(ct, "SoGioLam"),
                            ParseDec(ct, "SoGioTangCa"),
                            ParseInt(ct, "SoLanDiMuon"),
                            ParseInt(ct, "SoPhutDiMuon"),
                            ParseInt(ct, "SoNgayNghiCoPhep"),
                            ParseInt(ct, "SoNgayNghiKhongPhep"),
                            ParseDec(ct, "LuongNgayCong"),
                            ParseDec(ct, "TienTangCa"),
                            ParseDec(ct, "PhuCap"),
                            ParseDec(ct, "PhuCapCaDem"),
                            ParseDec(ct, "ThuongChuyenCan"),
                            ParseDec(ct, "ThuongKhac"),
                            ParseDec(ct, "PhatDiMuon"),
                            ParseDec(ct, "PhatNghiKhongPhep"),
                            ParseDec(ct, "BaoHiem"),
                            ParseDec(ct, "KhauTruKhac"),
                            ParseDec(ct, "TongThuNhap"),
                            ParseDec(ct, "TongKhauTru"),
                            ParseDec(ct, "ThucLinh"),
                            NullIfWhite((string)ct.Element("GhiChu")));
                    }
                }
                BulkWrite(conn, tran, "dbo.BangLuong", dtBl);
                BulkWrite(conn, tran, "dbo.ChiTietLuong", dtCt);

                // 7. TaiKhoan
                XDocument docTk = LoadXmlSafe(_paths.GetXmlPath(TepXml.TaiKhoan));
                var dtTk = new DataTable();
                dtTk.Columns.Add("TenDangNhap", typeof(string));
                dtTk.Columns.Add("HoTen", typeof(string));
                dtTk.Columns.Add("VaiTro", typeof(string));
                dtTk.Columns.Add("MatKhauHash", typeof(string));
                dtTk.Columns.Add("Muoi", typeof(string));
                dtTk.Columns.Add("HoatDong", typeof(bool));
                dtTk.Columns.Add("MaNV", typeof(string));
                dtTk.Columns.Add("LanDangNhapCuoi", typeof(DateTime));
                foreach (XElement e in docTk.Root?.Elements("TaiKhoan") ?? Array.Empty<XElement>())
                {
                    object last = (object)ParseDt(e.Element("LanDangNhapCuoi")?.Value) ?? DBNull.Value;
                    dtTk.Rows.Add(
                        (string)e.Attribute("TenDangNhap"),
                        (string)e.Element("HoTen"),
                        (string)e.Element("VaiTro"),
                        (string)e.Element("MatKhauHash"),
                        (string)e.Element("Muoi"),
                        bool.Parse((string)e.Element("HoatDong") ?? "true"),
                        NullIfWhite((string)e.Element("MaNV")),
                        last);
                }
                BulkWrite(conn, tran, "dbo.TaiKhoan", dtTk);

                // 8. CauHinh & NgayNghiLe
                XDocument docCh = LoadXmlSafe(_paths.GetXmlPath(TepXml.CauHinh));
                XElement rootCh = docCh.Root;
                XElement tt = rootCh?.Element("ThongTinNhaHang");
                XElement cc = rootCh?.Element("QuyDinhChamCong");
                XElement ql = rootCh?.Element("QuyDinhLuong");
                var def = new CauHinh();

                using (var cmdCh = new SqlCommand(@"
INSERT INTO dbo.CauHinh (
    Id, TenNhaHang, DiaChi, SoDienThoai, Email,
    SoPhutChoPhepMuon, SoPhutChoPhepVeSom, SoPhutToiThieuTangCa,
    NgayCongChuan, HeSoTangCaNgayThuong, HeSoTangCaNgayNghi, HeSoTangCaNgayLe,
    PhatDiMuonMoiLan, PhatNghiKhongPhep, ThuongChuyenCan, SoLanMuonToiDaDuocThuong,
    TyLeBHXH, TyLeBHYT, TyLeBHTN, SoNgayCongToiThieuDongBH, LuongToiThieuVung
) VALUES (
    1, @TenNhaHang, @DiaChi, @SoDienThoai, @Email,
    @Muon, @VeSom, @ToiThieuOT,
    @NgayChuan, @HsThuong, @HsNghi, @HsLe,
    @PhatMuon, @PhatNghi, @ThuongCC, @MuonMax,
    @Bhxh, @Bhyt, @Bhtn, @CongBh, @LuongMin
)", conn, tran))
                {
                    cmdCh.Parameters.AddWithValue("@TenNhaHang", (string)tt?.Element("TenNhaHang") ?? def.TenNhaHang);
                    cmdCh.Parameters.AddWithValue("@DiaChi", (string)tt?.Element("DiaChi") ?? def.DiaChi);
                    cmdCh.Parameters.AddWithValue("@SoDienThoai", (string)tt?.Element("SoDienThoai") ?? def.SoDienThoai);
                    cmdCh.Parameters.AddWithValue("@Email", NullIfWhite((string)tt?.Element("Email")));
                    cmdCh.Parameters.AddWithValue("@Muon", ParseInt(cc, "SoPhutChoPhepMuon", def.SoPhutChoPhepMuon));
                    cmdCh.Parameters.AddWithValue("@VeSom", ParseInt(cc, "SoPhutChoPhepVeSom", def.SoPhutChoPhepVeSom));
                    cmdCh.Parameters.AddWithValue("@ToiThieuOT", ParseInt(cc, "SoPhutToiThieuTangCa", def.SoPhutToiThieuTangCa));
                    cmdCh.Parameters.AddWithValue("@NgayChuan", ParseDec(ql, "NgayCongChuan", def.NgayCongChuan));
                    cmdCh.Parameters.AddWithValue("@HsThuong", ParseDec(ql, "HeSoTangCaNgayThuong", def.HeSoTangCaNgayThuong));
                    cmdCh.Parameters.AddWithValue("@HsNghi", ParseDec(ql, "HeSoTangCaNgayNghi", def.HeSoTangCaNgayNghi));
                    cmdCh.Parameters.AddWithValue("@HsLe", ParseDec(ql, "HeSoTangCaNgayLe", def.HeSoTangCaNgayLe));
                    cmdCh.Parameters.AddWithValue("@PhatMuon", ParseDec(ql, "PhatDiMuonMoiLan", def.PhatDiMuonMoiLan));
                    cmdCh.Parameters.AddWithValue("@PhatNghi", ParseDec(ql, "PhatNghiKhongPhep", def.PhatNghiKhongPhep));
                    cmdCh.Parameters.AddWithValue("@ThuongCC", ParseDec(ql, "ThuongChuyenCan", def.ThuongChuyenCan));
                    cmdCh.Parameters.AddWithValue("@MuonMax", ParseInt(ql, "SoLanMuonToiDaDuocThuong", def.SoLanMuonToiDaDuocThuong));
                    cmdCh.Parameters.AddWithValue("@Bhxh", ParseDec(ql, "TyLeBHXH", def.TyLeBHXH));
                    cmdCh.Parameters.AddWithValue("@Bhyt", ParseDec(ql, "TyLeBHYT", def.TyLeBHYT));
                    cmdCh.Parameters.AddWithValue("@Bhtn", ParseDec(ql, "TyLeBHTN", def.TyLeBHTN));
                    cmdCh.Parameters.AddWithValue("@CongBh", ParseInt(ql, "SoNgayCongToiThieuDongBH", def.SoNgayCongToiThieuDongBH));
                    cmdCh.Parameters.AddWithValue("@LuongMin", ParseDec(ql, "LuongToiThieuVung", def.LuongToiThieuVung));
                    cmdCh.ExecuteNonQuery();
                }

                var dtLe = new DataTable();
                dtLe.Columns.Add("Ngay", typeof(DateTime));
                dtLe.Columns.Add("Ten", typeof(string));
                foreach (XElement nl in rootCh?.Element("DanhSachNgayLe")?.Elements("NgayLe") ?? Array.Empty<XElement>())
                {
                    dtLe.Rows.Add(
                        DateTime.ParseExact((string)nl.Attribute("Ngay"), "yyyy-MM-dd", Inv),
                        (string)nl.Attribute("Ten"));
                }
                BulkWrite(conn, tran, "dbo.NgayNghiLe", dtLe);

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        private void SeedBranchDemoData(SqlConnection conn)
        {
            using var tran = conn.BeginTransaction();
            try
            {
                foreach (string t in new[] { "NhanVien", "CaLam", "BoPhan" })
                {
                    using var del = new SqlCommand($"DELETE FROM dbo.[{t}]", conn, tran);
                    del.ExecuteNonQuery();
                }

                string seedSql = @"
INSERT INTO dbo.BoPhan (MaBP, TenBoPhan, MoTa, MaTruongBoPhan) VALUES
(N'BP01', N'Phục vụ', N'Đón khách, phục vụ sảnh chi nhánh Quận 3', N'NV201'),
(N'BP02', N'Bếp', N'Bếp nóng, sơ chế chi nhánh Quận 3', N'NV202'),
(N'BP06', N'Pha chế', N'Quầy bar, trà, nước ép chi nhánh Quận 3', NULL);

INSERT INTO dbo.CaLam (MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa) VALUES
(N'CA01', N'Ca sáng', N'06:00', N'14:00', 1.00, 12, N'#F59E0B', N'Ca sáng chi nhánh 2'),
(N'CA02', N'Ca chiều', N'14:00', N'22:00', 1.00, 12, N'#2563EB', N'Ca chiều chi nhánh 2');

INSERT INTO dbo.NhanVien (MaNV, MaBP, HoTen, GioiTinh, NgaySinh, CCCD, SoDienThoai, Email, DiaChi, ChucVu, LoaiHinh, NgayVaoLam, LuongCoBan, LuongTheoGio, PhuCap, TrangThai, GhiChu) VALUES
(N'NV201', N'BP01', N'Phan Nhật Minh', N'Nam', '1997-04-11', N'079201100201', N'0908882011', N'minh.phan2@senvang.vn', N'22 Võ Văn Tần, Quận 3, TP.HCM', N'Tổ trưởng phục vụ CN2', N'ToanThoiGian', '2024-03-01', 9200000, 0, 500000, N'DangLam', N'Nhân sự chi nhánh Quận 3'),
(N'NV202', N'BP02', N'Lâm Thanh Sơn', N'Nam', '1995-09-19', N'079201100202', N'0908882012', N'son.lam2@senvang.vn', N'58 Bà Huyện Thanh Quan, Quận 3, TP.HCM', N'Đầu bếp chính CN2', N'ToanThoiGian', '2023-08-15', 11500000, 0, 700000, N'DangLam', N'Nhân sự chi nhánh Quận 3'),
(N'NV203', N'BP06', N'Vương Ngọc Diệp', N'Nu', '2001-12-03', N'079201100203', N'0908882013', N'diep.vuong2@senvang.vn', N'144 Cách Mạng Tháng 8, Quận 3, TP.HCM', N'Pha chế trưởng CN2', N'ToanThoiGian', '2024-11-10', 8400000, 0, 400000, N'DangLam', N'Nhân sự chi nhánh Quận 3'),
(N'NV204', N'BP01', N'Trịnh Khánh Vy', N'Nu', '2003-06-21', N'079201100204', N'0908882014', N'vy.trinh2@senvang.vn', N'19 Trương Định, Quận 3, TP.HCM', N'Nhân viên phục vụ CN2', N'ToanThoiGian', '2025-02-01', 6900000, 0, 300000, N'DangLam', N'Nhân sự chi nhánh Quận 3'),
(N'NV205', N'BP02', N'Bùi Quang Khải', N'Nam', '2002-01-14', N'079201100205', N'0908882015', N'khai.bui2@senvang.vn', N'88 Lê Quý Đôn, Quận 3, TP.HCM', N'Phụ bếp CN2', N'BanThoiGian', '2025-05-12', 0, 34000, 0, N'DangLam', N'Nhân sự chi nhánh Quận 3'),
(N'NV206', N'BP01', N'Tạ Minh Thư', N'Nu', '2004-07-30', N'079201100206', N'0908882016', N'thu.ta2@senvang.vn', N'310 Nguyễn Đình Chiểu, Quận 3, TP.HCM', N'Lễ tân sảnh CN2', N'ToanThoiGian', '2025-09-01', 7300000, 0, 350000, N'DangLam', N'Nhân sự chi nhánh Quận 3');";

                using (var cmd = new SqlCommand(seedSql, conn, tran))
                {
                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        private static void BulkWrite(SqlConnection conn, SqlTransaction tran, string destinationTable, DataTable table)
        {
            if (table.Rows.Count == 0) return;
            using var bulk = new SqlBulkCopy(conn, SqlBulkCopyOptions.CheckConstraints, tran)
            {
                DestinationTableName = destinationTable,
                BatchSize = 2000
            };
            foreach (DataColumn col in table.Columns)
                bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);
            bulk.WriteToServer(table);
        }

        private void ExtendDemoDataToTodayIfNeeded()
        {
            DateTime homNay = DateTime.Today;
            DateTime targetPcEnd = homNay.AddDays(13);
            DateTime targetCcEnd = homNay.AddDays(-1);
            QuyTac.ThangTruoc(homNay.Month, homNay.Year, out int prevThang, out int prevNam);

            using var conn = _factory.OpenPrimary();

            DateTime? maxPc = ReadMaxDate(conn, "dbo.PhanCa");
            DateTime? maxCc = ReadMaxDate(conn, "dbo.ChamCong");

            bool hasPrevLuong;
            using (var cmdBl = new SqlCommand("SELECT COUNT(1) FROM dbo.BangLuong WHERE Thang = @T AND Nam = @N", conn))
            {
                cmdBl.Parameters.AddWithValue("@T", prevThang);
                cmdBl.Parameters.AddWithValue("@N", prevNam);
                hasPrevLuong = Convert.ToInt32(cmdBl.ExecuteScalar(), Inv) > 0;
            }

            bool hasHolidaysYear;
            using (var cmdLe = new SqlCommand("SELECT COUNT(1) FROM dbo.NgayNghiLe WHERE YEAR(Ngay) = @Y", conn))
            {
                cmdLe.Parameters.AddWithValue("@Y", homNay.Year);
                hasHolidaysYear = Convert.ToInt32(cmdLe.ExecuteScalar(), Inv) > 0;
            }

            bool needPc = !maxPc.HasValue || maxPc.Value.Date < targetPcEnd;
            bool needCc = !maxCc.HasValue || maxCc.Value.Date < targetCcEnd;
            bool needBl = !hasPrevLuong;
            bool needLe = !hasHolidaysYear;
            if (!needPc && !needCc && !needBl && !needLe)
                return;

            var caMap = ReadCaLamMapSql(conn);
            var boPhanMap = ReadBoPhanMapSql(conn);
            var allNvs = ReadAllNhanVienSql(conn);
            var activeNvs = allNvs.Where(n => n.TrangThai == TrangThaiNhanVien.DangLam).ToList();
            var cauHinh = ReadCauHinhSql(conn);

            bool changedPc = false;
            bool changedCc = false;
            bool changedLuong = false;
            bool changedCauHinh = false;

            if (needLe)
            {
                var defaultHolidays = new[]
                {
                    (new DateTime(homNay.Year, 1, 1), "Tết Dương lịch"),
                    (new DateTime(homNay.Year, 4, 30), "Ngày Giải phóng miền Nam"),
                    (new DateTime(homNay.Year, 5, 1), "Ngày Quốc tế Lao động"),
                    (new DateTime(homNay.Year, 9, 2), "Ngày Quốc khánh")
                };
                var existingDates = new HashSet<DateTime>(cauHinh.DanhSachNgayLe.Select(h => h.Ngay.Date));
                foreach (var (hDate, hName) in defaultHolidays)
                {
                    if (existingDates.Contains(hDate)) continue;
                    using var insLe = new SqlCommand("INSERT INTO dbo.NgayNghiLe (Ngay, Ten) VALUES (@Ngay, @Ten)", conn);
                    insLe.Parameters.AddWithValue("@Ngay", hDate);
                    insLe.Parameters.AddWithValue("@Ten", hName);
                    insLe.ExecuteNonQuery();
                    cauHinh.DanhSachNgayLe.Add(new NgayNghiLe { Ngay = hDate, Ten = hName });
                    changedCauHinh = true;
                }
            }

            if (needPc && activeNvs.Count > 0 && caMap.Count > 0)
            {
                DateTime startPc = maxPc.HasValue ? maxPc.Value.Date.AddDays(1) : homNay.AddDays(-7);
                var activeSet = new HashSet<string>(activeNvs.Select(n => n.MaNV), StringComparer.OrdinalIgnoreCase);

                var tplByDow = new Dictionary<DayOfWeek, List<(string MaNV, string MaCa)>>();
                var fallbackTpl = new List<(string MaNV, string MaCa)>();
                if (maxPc.HasValue)
                {
                    using var cmdTpl = new SqlCommand(@"
SELECT Ngay, MaNV, MaCa FROM dbo.PhanCa
WHERE Ngay BETWEEN @Tu AND @Den ORDER BY Ngay, MaPC", conn);
                    cmdTpl.Parameters.AddWithValue("@Tu", maxPc.Value.Date.AddDays(-6));
                    cmdTpl.Parameters.AddWithValue("@Den", maxPc.Value.Date);
                    using var rTpl = cmdTpl.ExecuteReader();
                    while (rTpl.Read())
                    {
                        DateTime ng = rTpl.GetDateTime(0).Date;
                        string maNV = rTpl.GetString(1);
                        string maCa = rTpl.GetString(2);
                        if (!activeSet.Contains(maNV) || !caMap.ContainsKey(maCa)) continue;
                        if (!tplByDow.TryGetValue(ng.DayOfWeek, out var list))
                        {
                            list = new List<(string, string)>();
                            tplByDow[ng.DayOfWeek] = list;
                        }
                        list.Add((maNV, maCa));
                        fallbackTpl.Add((maNV, maCa));
                    }
                }

                var shiftsByEmpDate = new Dictionary<(string MaNV, DateTime Date), List<CaLam>>();
                var countByDateCa = new Dictionary<(DateTime Date, string MaCa), int>();
                var hasExact = new HashSet<(string MaNV, string MaCa, DateTime Date)>();
                using (var cmdEx = new SqlCommand("SELECT MaNV, MaCa, Ngay FROM dbo.PhanCa WHERE Ngay >= @Tu", conn))
                {
                    cmdEx.Parameters.AddWithValue("@Tu", startPc.AddDays(-1));
                    using var rEx = cmdEx.ExecuteReader();
                    while (rEx.Read())
                    {
                        string maNV = rEx.GetString(0);
                        string maCa = rEx.GetString(1);
                        DateTime ng = rEx.GetDateTime(2).Date;
                        if (!caMap.TryGetValue(maCa, out var caObj)) continue;
                        hasExact.Add((maNV, maCa, ng));
                        var key = (maNV, ng);
                        if (!shiftsByEmpDate.TryGetValue(key, out var lst))
                        {
                            lst = new List<CaLam>();
                            shiftsByEmpDate[key] = lst;
                        }
                        lst.Add(caObj);
                        var ck = (ng, maCa);
                        countByDateCa[ck] = (countByDateCa.TryGetValue(ck, out var c) ? c : 0) + 1;
                    }
                }

                var allMaPc = new List<string>();
                using (var cmdIds = new SqlCommand("SELECT MaPC FROM dbo.PhanCa", conn))
                using (var rIds = cmdIds.ExecuteReader())
                {
                    while (rIds.Read()) allMaPc.Add(rIds.GetString(0));
                }
                int nextPcNum = QuyTac.LaySoLonNhat(allMaPc, "PC");

                var dtNewPc = new DataTable();
                dtNewPc.Columns.Add("MaPC", typeof(string));
                dtNewPc.Columns.Add("MaNV", typeof(string));
                dtNewPc.Columns.Add("MaCa", typeof(string));
                dtNewPc.Columns.Add("Ngay", typeof(DateTime));
                dtNewPc.Columns.Add("GhiChu", typeof(string));

                bool TryAddShift(DateTime d, string maNV, string maCa)
                {
                    if (!caMap.TryGetValue(maCa, out var caMoi)) return false;
                    if (hasExact.Contains((maNV, maCa, d))) return false;
                    int curCount = countByDateCa.TryGetValue((d, maCa), out var cnt) ? cnt : 0;
                    if (curCount >= caMoi.SoNguoiToiDa) return false;

                    for (int delta = -1; delta <= 1; delta++)
                    {
                        DateTime checkDay = d.AddDays(delta);
                        if (!shiftsByEmpDate.TryGetValue((maNV, checkDay), out var existList)) continue;
                        foreach (var caCu in existList)
                        {
                            if (QuyTac.TrungGio(caMoi, d, caCu, checkDay))
                                return false;
                        }
                    }

                    nextPcNum++;
                    dtNewPc.Rows.Add(QuyTac.DinhDangMa("PC", nextPcNum, 6), maNV, maCa, d, DBNull.Value);
                    hasExact.Add((maNV, maCa, d));
                    if (!shiftsByEmpDate.TryGetValue((maNV, d), out var empList))
                    {
                        empList = new List<CaLam>();
                        shiftsByEmpDate[(maNV, d)] = empList;
                    }
                    empList.Add(caMoi);
                    countByDateCa[(d, maCa)] = curCount + 1;
                    return true;
                }

                for (DateTime d = startPc; d <= targetPcEnd; d = d.AddDays(1))
                {
                    var pairs = tplByDow.TryGetValue(d.DayOfWeek, out var dowList) && dowList.Count > 0
                        ? dowList
                        : fallbackTpl;
                    foreach (var (maNV, maCa) in pairs)
                        TryAddShift(d, maNV, maCa);

                    int offset = Math.Abs((int)(d - startPc).TotalDays);
                    void EnsureShiftMinimum(string maCa, int minCount)
                    {
                        if (!caMap.TryGetValue(maCa, out var caTarget)) return;
                        int target = Math.Min(minCount, caTarget.SoNguoiToiDa);
                        for (int i = 0; i < activeNvs.Count; i++)
                        {
                            int cur = countByDateCa.TryGetValue((d, maCa), out var c) ? c : 0;
                            if (cur >= target) break;
                            var nv = activeNvs[(i + offset) % activeNvs.Count];
                            TryAddShift(d, nv.MaNV, maCa);
                        }
                    }

                    EnsureShiftMinimum("CA01", 3);
                    EnsureShiftMinimum("CA02", 4);
                    EnsureShiftMinimum("CA03", 2);
                }

                if (dtNewPc.Rows.Count > 0)
                {
                    using var tran = conn.BeginTransaction();
                    try
                    {
                        BulkWrite(conn, tran, "dbo.PhanCa", dtNewPc);
                        tran.Commit();
                        changedPc = true;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }

            if (needCc && caMap.Count > 0)
            {
                DateTime ccFrom = maxCc.HasValue ? maxCc.Value.Date.AddDays(1) : new DateTime(2026, 11, 1);
                if (ccFrom <= targetCcEnd)
                {
                    var pendingPcs = new List<(string MaPC, string MaNV, string MaCa, DateTime Ngay)>();
                    using (var cmdPc = new SqlCommand(@"
SELECT p.MaPC, p.MaNV, p.MaCa, p.Ngay
FROM dbo.PhanCa p
WHERE p.Ngay >= @Tu AND p.Ngay <= @Den
  AND NOT EXISTS (SELECT 1 FROM dbo.ChamCong c WHERE c.MaPC = p.MaPC)
ORDER BY p.Ngay, p.MaPC", conn))
                    {
                        cmdPc.Parameters.AddWithValue("@Tu", ccFrom);
                        cmdPc.Parameters.AddWithValue("@Den", targetCcEnd);
                        using var rPc = cmdPc.ExecuteReader();
                        while (rPc.Read())
                            pendingPcs.Add((rPc.GetString(0), rPc.GetString(1), rPc.GetString(2), rPc.GetDateTime(3).Date));
                    }

                    if (pendingPcs.Count > 0)
                    {
                        var allMaCc = new List<string>();
                        using (var cmdIds = new SqlCommand("SELECT MaCC FROM dbo.ChamCong", conn))
                        using (var rIds = cmdIds.ExecuteReader())
                        {
                            while (rIds.Read()) allMaCc.Add(rIds.GetString(0));
                        }
                        int nextCcNum = QuyTac.LaySoLonNhat(allMaCc, "CC");

                        var dtNewCc = new DataTable();
                        dtNewCc.Columns.Add("MaCC", typeof(string));
                        dtNewCc.Columns.Add("MaPC", typeof(string));
                        dtNewCc.Columns.Add("MaNV", typeof(string));
                        dtNewCc.Columns.Add("MaCa", typeof(string));
                        dtNewCc.Columns.Add("Ngay", typeof(DateTime));
                        dtNewCc.Columns.Add("GioVao", typeof(string));
                        dtNewCc.Columns.Add("GioRa", typeof(string));
                        dtNewCc.Columns.Add("TrangThai", typeof(string));
                        dtNewCc.Columns.Add("SoPhutMuon", typeof(int));
                        dtNewCc.Columns.Add("SoPhutVeSom", typeof(int));
                        dtNewCc.Columns.Add("SoGioLam", typeof(decimal));
                        dtNewCc.Columns.Add("SoGioTangCa", typeof(decimal));
                        dtNewCc.Columns.Add("GhiChu", typeof(string));

                        for (int idx = 0; idx < pendingPcs.Count; idx++)
                        {
                            var pc = pendingPcs[idx];
                            if (!caMap.TryGetValue(pc.MaCa, out var ca)) continue;

                            int bucket = (pc.Ngay.Day * 17 + pc.Ngay.Month * 7 + idx) % 24;
                            TimeSpan? gv = null, gr = null;
                            TrangThaiChamCong? nghi = null;

                            if (bucket == 0)
                            {
                                nghi = TrangThaiChamCong.NghiKhongPhep;
                            }
                            else if (bucket == 1)
                            {
                                nghi = TrangThaiChamCong.NghiCoPhep;
                            }
                            else if (bucket == 2 || bucket == 3)
                            {
                                gv = NormTs(ca.GioBatDau.Add(TimeSpan.FromMinutes(14)));
                                gr = NormTs(ca.GioKetThuc);
                            }
                            else if (bucket == 4 && (ca.GioKetThuc < ca.GioBatDau || ca.GioKetThuc <= new TimeSpan(22, 30, 0)))
                            {
                                gv = NormTs(ca.GioBatDau);
                                gr = NormTs(ca.GioKetThuc.Add(TimeSpan.FromMinutes(75)));
                            }
                            else
                            {
                                gv = NormTs(ca.GioBatDau.Add(TimeSpan.FromMinutes(-2)));
                                gr = NormTs(ca.GioKetThuc.Add(TimeSpan.FromMinutes(2)));
                            }

                            var kq = QuyTac.TinhCong(ca, pc.Ngay, gv, gr, nghi, cauHinh);
                            nextCcNum++;
                            dtNewCc.Rows.Add(
                                QuyTac.DinhDangMa("CC", nextCcNum, 6),
                                pc.MaPC,
                                pc.MaNV,
                                pc.MaCa,
                                pc.Ngay,
                                gv.HasValue ? (object)gv.Value.ToString(@"hh\:mm", Inv) : DBNull.Value,
                                gr.HasValue ? (object)gr.Value.ToString(@"hh\:mm", Inv) : DBNull.Value,
                                kq.TrangThai.ToString(),
                                kq.SoPhutMuon,
                                kq.SoPhutVeSom,
                                kq.SoGioLam,
                                kq.SoGioTangCa,
                                DBNull.Value);
                        }

                        if (dtNewCc.Rows.Count > 0)
                        {
                            using var tran = conn.BeginTransaction();
                            try
                            {
                                BulkWrite(conn, tran, "dbo.ChamCong", dtNewCc);
                                tran.Commit();
                                changedCc = true;
                            }
                            catch
                            {
                                tran.Rollback();
                                throw;
                            }
                        }
                    }
                }
            }

            if (needBl)
            {
                DateTime dauThang = QuyTac.DauThang(prevThang, prevNam);
                DateTime cuoiThang = QuyTac.CuoiThang(prevThang, prevNam);
                var ccThang = ReadChamCongRangeSql(conn, dauThang, cuoiThang);
                var coDuLieu = new HashSet<string>(ccThang.Select(c => c.MaNV), StringComparer.OrdinalIgnoreCase);

                using (var cmdPcNv = new SqlCommand("SELECT DISTINCT MaNV FROM dbo.PhanCa WHERE Ngay BETWEEN @Tu AND @Den", conn))
                {
                    cmdPcNv.Parameters.AddWithValue("@Tu", dauThang);
                    cmdPcNv.Parameters.AddWithValue("@Den", cuoiThang);
                    using var rNv = cmdPcNv.ExecuteReader();
                    while (rNv.Read()) coDuLieu.Add(rNv.GetString(0));
                }

                var nvThang = allNvs.Where(n => coDuLieu.Contains(n.MaNV)).ToList();
                if (nvThang.Count > 0)
                {
                    var theoNv = ccThang.GroupBy(c => c.MaNV, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(g => g.Key, g => (IList<ChamCong>)g.ToList(), StringComparer.OrdinalIgnoreCase);
                    DateTime now = DateTime.Now;
                    DateTime ngayTinh = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);

                    var dtBl = new DataTable();
                    dtBl.Columns.Add("Thang", typeof(int));
                    dtBl.Columns.Add("Nam", typeof(int));
                    dtBl.Columns.Add("TrangThai", typeof(string));
                    dtBl.Columns.Add("NgayTinh", typeof(DateTime));
                    dtBl.Columns.Add("NgayChot", typeof(DateTime));
                    dtBl.Columns.Add("NguoiChot", typeof(string));
                    dtBl.Rows.Add(prevThang, prevNam, TrangThaiBangLuong.TamTinh.ToString(), ngayTinh, DBNull.Value, DBNull.Value);

                    var dtCt = new DataTable();
                    dtCt.Columns.Add("Thang", typeof(int));
                    dtCt.Columns.Add("Nam", typeof(int));
                    dtCt.Columns.Add("MaNV", typeof(string));
                    dtCt.Columns.Add("HoTen", typeof(string));
                    dtCt.Columns.Add("TenBoPhan", typeof(string));
                    dtCt.Columns.Add("LoaiHinh", typeof(string));
                    dtCt.Columns.Add("LuongCoBan", typeof(decimal));
                    dtCt.Columns.Add("LuongTheoGio", typeof(decimal));
                    dtCt.Columns.Add("NgayCongChuan", typeof(decimal));
                    dtCt.Columns.Add("NgayCong", typeof(decimal));
                    dtCt.Columns.Add("SoGioLam", typeof(decimal));
                    dtCt.Columns.Add("SoGioTangCa", typeof(decimal));
                    dtCt.Columns.Add("SoLanDiMuon", typeof(int));
                    dtCt.Columns.Add("SoPhutDiMuon", typeof(int));
                    dtCt.Columns.Add("SoNgayNghiCoPhep", typeof(int));
                    dtCt.Columns.Add("SoNgayNghiKhongPhep", typeof(int));
                    dtCt.Columns.Add("LuongNgayCong", typeof(decimal));
                    dtCt.Columns.Add("TienTangCa", typeof(decimal));
                    dtCt.Columns.Add("PhuCap", typeof(decimal));
                    dtCt.Columns.Add("PhuCapCaDem", typeof(decimal));
                    dtCt.Columns.Add("ThuongChuyenCan", typeof(decimal));
                    dtCt.Columns.Add("ThuongKhac", typeof(decimal));
                    dtCt.Columns.Add("PhatDiMuon", typeof(decimal));
                    dtCt.Columns.Add("PhatNghiKhongPhep", typeof(decimal));
                    dtCt.Columns.Add("BaoHiem", typeof(decimal));
                    dtCt.Columns.Add("KhauTruKhac", typeof(decimal));
                    dtCt.Columns.Add("TongThuNhap", typeof(decimal));
                    dtCt.Columns.Add("TongKhauTru", typeof(decimal));
                    dtCt.Columns.Add("ThucLinh", typeof(decimal));
                    dtCt.Columns.Add("GhiChu", typeof(string));

                    foreach (var nv in nvThang)
                    {
                        string tenBp = boPhanMap.TryGetValue(nv.MaBP, out var bp) ? bp : "(Không rõ)";
                        if (!theoNv.TryGetValue(nv.MaNV, out var dsCc)) dsCc = new List<ChamCong>();
                        var ct = LuongWebService.TinhChiTiet(nv, tenBp, dsCc, caMap, cauHinh, 0m, 0m, null);
                        dtCt.Rows.Add(
                            prevThang, prevNam, ct.MaNV, ct.HoTen, ct.TenBoPhan, ct.LoaiHinh.ToString(),
                            ct.LuongCoBan, ct.LuongTheoGio, ct.NgayCongChuan, ct.NgayCong,
                            ct.SoGioLam, ct.SoGioTangCa, ct.SoLanDiMuon, ct.SoPhutDiMuon,
                            ct.SoNgayNghiCoPhep, ct.SoNgayNghiKhongPhep, ct.LuongNgayCong, ct.TienTangCa,
                            ct.PhuCap, ct.PhuCapCaDem, ct.ThuongChuyenCan, ct.ThuongKhac,
                            ct.PhatDiMuon, ct.PhatNghiKhongPhep, ct.BaoHiem, ct.KhauTruKhac,
                            ct.TongThuNhap, ct.TongKhauTru, ct.ThucLinh, NullIfWhite(ct.GhiChu));
                    }

                    using var tran = conn.BeginTransaction();
                    try
                    {
                        BulkWrite(conn, tran, "dbo.BangLuong", dtBl);
                        BulkWrite(conn, tran, "dbo.ChiTietLuong", dtCt);
                        tran.Commit();
                        changedLuong = true;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }

            if (changedPc) _mirror.DongBoPhanCaRaXml();
            if (changedCc) _mirror.DongBoChamCongRaXml();
            if (changedLuong) _mirror.DongBoLuongRaXml();
            if (changedCauHinh) _mirror.DongBoCauHinhRaXml(cauHinh);
        }

        private static TimeSpan NormTs(TimeSpan ts)
        {
            int mins = ((int)Math.Round(ts.TotalMinutes) % 1440 + 1440) % 1440;
            return TimeSpan.FromMinutes(mins);
        }

        private static DateTime? ReadMaxDate(SqlConnection conn, string table)
        {
            using var cmd = new SqlCommand($"SELECT MAX(Ngay) FROM {table}", conn);
            object o = cmd.ExecuteScalar();
            return o == null || o == DBNull.Value ? null : Convert.ToDateTime(o, Inv).Date;
        }

        private static Dictionary<string, CaLam> ReadCaLamMapSql(SqlConnection conn)
        {
            var map = new Dictionary<string, CaLam>(StringComparer.OrdinalIgnoreCase);
            using var cmd = new SqlCommand("SELECT MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa FROM dbo.CaLam", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var ca = new CaLam
                {
                    MaCa = r.GetString(0),
                    TenCa = r.GetString(1),
                    GioBatDau = TimeSpan.ParseExact(r.GetString(2), @"hh\:mm", Inv),
                    GioKetThuc = TimeSpan.ParseExact(r.GetString(3), @"hh\:mm", Inv),
                    HeSoLuong = r.GetDecimal(4),
                    SoNguoiToiDa = r.GetInt32(5),
                    MauHienThi = r.GetString(6),
                    MoTa = r.IsDBNull(7) ? null : r.GetString(7)
                };
                map[ca.MaCa] = ca;
            }
            return map;
        }

        private static Dictionary<string, string> ReadBoPhanMapSql(SqlConnection conn)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = new SqlCommand("SELECT MaBP, TenBoPhan FROM dbo.BoPhan", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) map[r.GetString(0)] = r.GetString(1);
            return map;
        }

        private static List<NhanVien> ReadAllNhanVienSql(SqlConnection conn)
        {
            var list = new List<NhanVien>();
            using var cmd = new SqlCommand(@"
SELECT MaNV, MaBP, HoTen, GioiTinh, NgaySinh, CCCD, SoDienThoai, Email, DiaChi,
       ChucVu, LoaiHinh, NgayVaoLam, LuongCoBan, LuongTheoGio, PhuCap, TrangThai, GhiChu
FROM dbo.NhanVien ORDER BY MaNV", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new NhanVien
                {
                    MaNV = r.GetString(0),
                    MaBP = r.GetString(1),
                    HoTen = r.GetString(2),
                    GioiTinh = Enum.TryParse<GioiTinh>(r.GetString(3), true, out var gt) ? gt : GioiTinh.Nam,
                    NgaySinh = r.GetDateTime(4).Date,
                    CCCD = r.GetString(5),
                    SoDienThoai = r.GetString(6),
                    Email = r.IsDBNull(7) ? null : r.GetString(7),
                    DiaChi = r.IsDBNull(8) ? null : r.GetString(8),
                    ChucVu = r.GetString(9),
                    LoaiHinh = Enum.TryParse<LoaiHinhLamViec>(r.GetString(10), true, out var lh) ? lh : LoaiHinhLamViec.ToanThoiGian,
                    NgayVaoLam = r.GetDateTime(11).Date,
                    LuongCoBan = r.GetDecimal(12),
                    LuongTheoGio = r.GetDecimal(13),
                    PhuCap = r.GetDecimal(14),
                    TrangThai = Enum.TryParse<TrangThaiNhanVien>(r.GetString(15), true, out var tt) ? tt : TrangThaiNhanVien.DangLam,
                    GhiChu = r.IsDBNull(16) ? null : r.GetString(16)
                });
            }
            return list;
        }

        private static List<ChamCong> ReadChamCongRangeSql(SqlConnection conn, DateTime tu, DateTime den)
        {
            var list = new List<ChamCong>();
            using var cmd = new SqlCommand(@"
SELECT MaCC, MaPC, MaNV, MaCa, Ngay, GioVao, GioRa, TrangThai, SoPhutMuon, SoPhutVeSom, SoGioLam, SoGioTangCa, GhiChu
FROM dbo.ChamCong WHERE Ngay BETWEEN @Tu AND @Den ORDER BY Ngay, MaCC", conn);
            cmd.Parameters.AddWithValue("@Tu", tu);
            cmd.Parameters.AddWithValue("@Den", den);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ChamCong
                {
                    MaCC = r.GetString(0),
                    MaPC = r.GetString(1),
                    MaNV = r.GetString(2),
                    MaCa = r.GetString(3),
                    Ngay = r.GetDateTime(4).Date,
                    GioVao = r.IsDBNull(5) ? null : (TimeSpan.TryParseExact(r.GetString(5), @"hh\:mm", Inv, out var v) ? v : (TimeSpan?)null),
                    GioRa = r.IsDBNull(6) ? null : (TimeSpan.TryParseExact(r.GetString(6), @"hh\:mm", Inv, out var ra) ? ra : (TimeSpan?)null),
                    TrangThai = Enum.TryParse<TrangThaiChamCong>(r.GetString(7), true, out var tt) ? tt : TrangThaiChamCong.DungGio,
                    SoPhutMuon = r.GetInt32(8),
                    SoPhutVeSom = r.GetInt32(9),
                    SoGioLam = r.GetDecimal(10),
                    SoGioTangCa = r.GetDecimal(11),
                    GhiChu = r.IsDBNull(12) ? null : r.GetString(12)
                });
            }
            return list;
        }

        private static CauHinh ReadCauHinhSql(SqlConnection conn)
        {
            var ch = new CauHinh();
            using (var cmd = new SqlCommand(@"
SELECT TOP 1 TenNhaHang, DiaChi, SoDienThoai, Email,
       SoPhutChoPhepMuon, SoPhutChoPhepVeSom, SoPhutToiThieuTangCa,
       NgayCongChuan, HeSoTangCaNgayThuong, HeSoTangCaNgayNghi, HeSoTangCaNgayLe,
       PhatDiMuonMoiLan, PhatNghiKhongPhep, ThuongChuyenCan, SoLanMuonToiDaDuocThuong,
       TyLeBHXH, TyLeBHYT, TyLeBHTN, SoNgayCongToiThieuDongBH, LuongToiThieuVung
FROM dbo.CauHinh WHERE Id = 1", conn))
            using (var r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    ch.TenNhaHang = r.GetString(0);
                    ch.DiaChi = r.GetString(1);
                    ch.SoDienThoai = r.GetString(2);
                    ch.Email = r.IsDBNull(3) ? null : r.GetString(3);
                    ch.SoPhutChoPhepMuon = r.GetInt32(4);
                    ch.SoPhutChoPhepVeSom = r.GetInt32(5);
                    ch.SoPhutToiThieuTangCa = r.GetInt32(6);
                    ch.NgayCongChuan = r.GetDecimal(7);
                    ch.HeSoTangCaNgayThuong = r.GetDecimal(8);
                    ch.HeSoTangCaNgayNghi = r.GetDecimal(9);
                    ch.HeSoTangCaNgayLe = r.GetDecimal(10);
                    ch.PhatDiMuonMoiLan = r.GetDecimal(11);
                    ch.PhatNghiKhongPhep = r.GetDecimal(12);
                    ch.ThuongChuyenCan = r.GetDecimal(13);
                    ch.SoLanMuonToiDaDuocThuong = r.GetInt32(14);
                    ch.TyLeBHXH = r.GetDecimal(15);
                    ch.TyLeBHYT = r.GetDecimal(16);
                    ch.TyLeBHTN = r.GetDecimal(17);
                    ch.SoNgayCongToiThieuDongBH = r.GetInt32(18);
                    ch.LuongToiThieuVung = r.GetDecimal(19);
                }
            }
            ch.DanhSachNgayLe = new List<NgayNghiLe>();
            using (var cmdLe = new SqlCommand("SELECT Ngay, Ten FROM dbo.NgayNghiLe ORDER BY Ngay", conn))
            using (var rLe = cmdLe.ExecuteReader())
            {
                while (rLe.Read())
                    ch.DanhSachNgayLe.Add(new NgayNghiLe { Ngay = rLe.GetDateTime(0).Date, Ten = rLe.GetString(1) });
            }
            return ch;
        }

        private static XDocument LoadXmlSafe(string path)
        {
            if (!File.Exists(path))
                return new XDocument(new XElement("Empty"));
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using var xr = XmlReader.Create(path, settings);
            return XDocument.Load(xr);
        }

        private static DateTime? ParseDt(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            return DateTime.TryParse(raw.Trim(), Inv, DateTimeStyles.RoundtripKind, out var dt) ? dt : null;
        }
        private static object NullIfWhite(string s) => string.IsNullOrWhiteSpace(s) ? DBNull.Value : s.Trim();
        private static decimal ParseDec(XElement parent, string name, decimal fallback = 0m)
        {
            string raw = (string)parent?.Element(name);
            return decimal.TryParse(raw, NumberStyles.Any, Inv, out var val) ? val : fallback;
        }
        private static int ParseInt(XElement parent, string name, int fallback = 0)
        {
            string raw = (string)parent?.Element(name);
            return int.TryParse(raw, NumberStyles.Integer, Inv, out var val) ? val : fallback;
        }
        private static string Esc(string s) => (s ?? "").Replace("'", "''");

        private static string GetPrimaryDdl() => @"
IF OBJECT_ID(N'dbo.BoPhan', N'U') IS NULL
CREATE TABLE dbo.BoPhan (
    MaBP NVARCHAR(10) NOT NULL PRIMARY KEY,
    TenBoPhan NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500) NULL,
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
    MoTa NVARCHAR(500) NULL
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
    DiaChi NVARCHAR(500) NULL,
    ChucVu NVARCHAR(100) NOT NULL,
    LoaiHinh NVARCHAR(30) NOT NULL,
    NgayVaoLam DATE NOT NULL,
    LuongCoBan DECIMAL(18,0) NOT NULL DEFAULT(0),
    LuongTheoGio DECIMAL(18,0) NOT NULL DEFAULT(0),
    PhuCap DECIMAL(18,0) NOT NULL DEFAULT(0),
    TrangThai NVARCHAR(30) NOT NULL DEFAULT(N'DangLam'),
    GhiChu NVARCHAR(500) NULL,
    NgayCapNhat DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
    CONSTRAINT FK_WebPrimary_NhanVien_BoPhan FOREIGN KEY (MaBP) REFERENCES dbo.BoPhan(MaBP)
);
IF OBJECT_ID(N'dbo.PhanCa', N'U') IS NULL
CREATE TABLE dbo.PhanCa (
    MaPC NVARCHAR(20) NOT NULL PRIMARY KEY,
    MaNV NVARCHAR(10) NOT NULL,
    MaCa NVARCHAR(10) NOT NULL,
    Ngay DATE NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT FK_WebPrimary_PhanCa_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
    CONSTRAINT FK_WebPrimary_PhanCa_CaLam FOREIGN KEY (MaCa) REFERENCES dbo.CaLam(MaCa),
    CONSTRAINT UQ_WebPrimary_PhanCa_NV_Ca_Ngay UNIQUE (MaNV, MaCa, Ngay)
);
IF OBJECT_ID(N'dbo.ChamCong', N'U') IS NULL
CREATE TABLE dbo.ChamCong (
    MaCC NVARCHAR(20) NOT NULL PRIMARY KEY,
    MaPC NVARCHAR(20) NOT NULL UNIQUE,
    MaNV NVARCHAR(10) NOT NULL,
    MaCa NVARCHAR(10) NOT NULL,
    Ngay DATE NOT NULL,
    GioVao NVARCHAR(10) NULL,
    GioRa NVARCHAR(10) NULL,
    TrangThai NVARCHAR(30) NOT NULL,
    SoPhutMuon INT NOT NULL DEFAULT(0),
    SoPhutVeSom INT NOT NULL DEFAULT(0),
    SoGioLam DECIMAL(8,2) NOT NULL DEFAULT(0),
    SoGioTangCa DECIMAL(8,2) NOT NULL DEFAULT(0),
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT FK_WebPrimary_ChamCong_PhanCa FOREIGN KEY (MaPC) REFERENCES dbo.PhanCa(MaPC)
);
IF OBJECT_ID(N'dbo.BangLuong', N'U') IS NULL
CREATE TABLE dbo.BangLuong (
    Thang INT NOT NULL,
    Nam INT NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL,
    NgayTinh DATETIME2(0) NOT NULL,
    NgayChot DATETIME2(0) NULL,
    NguoiChot NVARCHAR(50) NULL,
    CONSTRAINT PK_WebPrimary_BangLuong PRIMARY KEY (Thang, Nam)
);
IF OBJECT_ID(N'dbo.ChiTietLuong', N'U') IS NULL
CREATE TABLE dbo.ChiTietLuong (
    Thang INT NOT NULL,
    Nam INT NOT NULL,
    MaNV NVARCHAR(10) NOT NULL,
    HoTen NVARCHAR(120) NOT NULL,
    TenBoPhan NVARCHAR(100) NOT NULL,
    LoaiHinh NVARCHAR(30) NOT NULL,
    LuongCoBan DECIMAL(18,0) NOT NULL,
    LuongTheoGio DECIMAL(18,0) NOT NULL,
    NgayCongChuan DECIMAL(6,2) NOT NULL,
    NgayCong DECIMAL(8,2) NOT NULL,
    SoGioLam DECIMAL(10,2) NOT NULL,
    SoGioTangCa DECIMAL(10,2) NOT NULL,
    SoLanDiMuon INT NOT NULL,
    SoPhutDiMuon INT NOT NULL,
    SoNgayNghiCoPhep INT NOT NULL,
    SoNgayNghiKhongPhep INT NOT NULL,
    LuongNgayCong DECIMAL(18,0) NOT NULL,
    TienTangCa DECIMAL(18,0) NOT NULL,
    PhuCap DECIMAL(18,0) NOT NULL,
    PhuCapCaDem DECIMAL(18,0) NOT NULL,
    ThuongChuyenCan DECIMAL(18,0) NOT NULL,
    ThuongKhac DECIMAL(18,0) NOT NULL,
    PhatDiMuon DECIMAL(18,0) NOT NULL,
    PhatNghiKhongPhep DECIMAL(18,0) NOT NULL,
    BaoHiem DECIMAL(18,0) NOT NULL,
    KhauTruKhac DECIMAL(18,0) NOT NULL,
    TongThuNhap DECIMAL(18,0) NOT NULL,
    TongKhauTru DECIMAL(18,0) NOT NULL,
    ThucLinh DECIMAL(18,0) NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT PK_WebPrimary_ChiTietLuong PRIMARY KEY (Thang, Nam, MaNV),
    CONSTRAINT FK_WebPrimary_ChiTiet_BangLuong FOREIGN KEY (Thang, Nam) REFERENCES dbo.BangLuong(Thang, Nam) ON DELETE CASCADE
);
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
CREATE TABLE dbo.TaiKhoan (
    TenDangNhap NVARCHAR(50) NOT NULL PRIMARY KEY,
    HoTen NVARCHAR(120) NOT NULL,
    VaiTro NVARCHAR(30) NOT NULL,
    MatKhauHash NVARCHAR(200) NOT NULL,
    Muoi NVARCHAR(100) NOT NULL,
    HoatDong BIT NOT NULL DEFAULT(1),
    MaNV NVARCHAR(10) NULL,
    LanDangNhapCuoi DATETIME2(0) NULL
);
IF OBJECT_ID(N'dbo.CauHinh', N'U') IS NULL
CREATE TABLE dbo.CauHinh (
    Id INT NOT NULL PRIMARY KEY,
    TenNhaHang NVARCHAR(150) NOT NULL,
    DiaChi NVARCHAR(500) NOT NULL,
    SoDienThoai NVARCHAR(30) NOT NULL,
    Email NVARCHAR(120) NULL,
    SoPhutChoPhepMuon INT NOT NULL,
    SoPhutChoPhepVeSom INT NOT NULL,
    SoPhutToiThieuTangCa INT NOT NULL,
    NgayCongChuan DECIMAL(5,2) NOT NULL,
    HeSoTangCaNgayThuong DECIMAL(5,2) NOT NULL,
    HeSoTangCaNgayNghi DECIMAL(5,2) NOT NULL,
    HeSoTangCaNgayLe DECIMAL(5,2) NOT NULL,
    PhatDiMuonMoiLan DECIMAL(18,0) NOT NULL,
    PhatNghiKhongPhep DECIMAL(18,0) NOT NULL,
    ThuongChuyenCan DECIMAL(18,0) NOT NULL,
    SoLanMuonToiDaDuocThuong INT NOT NULL,
    TyLeBHXH DECIMAL(5,2) NOT NULL,
    TyLeBHYT DECIMAL(5,2) NOT NULL,
    TyLeBHTN DECIMAL(5,2) NOT NULL,
    SoNgayCongToiThieuDongBH INT NOT NULL,
    LuongToiThieuVung DECIMAL(18,0) NOT NULL
);
IF OBJECT_ID(N'dbo.NgayNghiLe', N'U') IS NULL
CREATE TABLE dbo.NgayNghiLe (
    Ngay DATE NOT NULL PRIMARY KEY,
    Ten NVARCHAR(120) NOT NULL
);
IF OBJECT_ID(N'dbo.LichSuDongBo', N'U') IS NULL
CREATE TABLE dbo.LichSuDongBo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ThoiGian DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
    ChieuDongBo NVARCHAR(120) NOT NULL,
    DuongDanXml NVARCHAR(400) NOT NULL,
    SoBoPhan INT NOT NULL,
    SoNhanVien INT NOT NULL,
    SoCaLam INT NOT NULL,
    SoNhanVienXacMinh INT NOT NULL DEFAULT(0),
    GhiChu NVARCHAR(500) NULL
);";

        private static string GetBranchDdl() => @"
IF OBJECT_ID(N'dbo.BoPhan', N'U') IS NULL
CREATE TABLE dbo.BoPhan (
    MaBP NVARCHAR(10) NOT NULL PRIMARY KEY,
    TenBoPhan NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500) NULL,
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
    MoTa NVARCHAR(500) NULL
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
    DiaChi NVARCHAR(500) NULL,
    ChucVu NVARCHAR(100) NOT NULL,
    LoaiHinh NVARCHAR(30) NOT NULL,
    NgayVaoLam DATE NOT NULL,
    LuongCoBan DECIMAL(18,0) NOT NULL DEFAULT(0),
    LuongTheoGio DECIMAL(18,0) NOT NULL DEFAULT(0),
    PhuCap DECIMAL(18,0) NOT NULL DEFAULT(0),
    TrangThai NVARCHAR(30) NOT NULL DEFAULT(N'DangLam'),
    GhiChu NVARCHAR(500) NULL,
    NgayCapNhat DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
    CONSTRAINT FK_WebBranch_NhanVien_BoPhan FOREIGN KEY (MaBP) REFERENCES dbo.BoPhan(MaBP)
);
IF OBJECT_ID(N'dbo.LichSuDongBo', N'U') IS NULL
CREATE TABLE dbo.LichSuDongBo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ThoiGian DATETIME2(0) NOT NULL DEFAULT(SYSDATETIME()),
    ChieuDongBo NVARCHAR(120) NOT NULL,
    DuongDanXml NVARCHAR(400) NOT NULL,
    SoBoPhan INT NOT NULL,
    SoNhanVien INT NOT NULL,
    SoCaLam INT NOT NULL,
    SoNhanVienXacMinh INT NOT NULL DEFAULT(0),
    GhiChu NVARCHAR(500) NULL
);";
    }
}
