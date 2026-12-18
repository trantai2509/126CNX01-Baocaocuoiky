using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.Web.Data
{
    /// <summary>
    /// Quản lý kết nối ADO.NET SQL Server cho cả CSDL Chính và CSDL Chi nhánh.
    /// Thiết lập Encrypt=false, TrustServerCertificate=true để tương thích hoàn toàn Microsoft.Data.SqlClient 6.x với LocalDB.
    /// </summary>
    public class SqlConnectionFactory
    {
        private readonly WebStoragePaths _paths;
        private readonly string[] _instances;
        private readonly string _configuredPrimary;
        private readonly string _configuredBranch;
        private readonly object _lock = new object();
        private string _activeInstance;

        public bool SimulatePrimaryOffline { get; set; }
        public bool SimulateBranchOffline { get; set; }

        public SqlConnectionFactory(WebStoragePaths paths, IConfiguration config)
        {
            _paths = paths;
            _configuredPrimary = config["WebStorage:PrimaryConnectionString"] ?? "";
            _configuredBranch = config["WebStorage:BranchConnectionString"] ?? "";
            var configuredList = config.GetSection("WebStorage:SqlServerInstances").Get<string[]>();
            _instances = configuredList != null && configuredList.Length > 0
                ? configuredList
                : new[] { @"(localdb)\MSSQLLocalDB", @"(localdb)\ProjectModels", @"localhost\SQLEXPRESS", @".\SQLEXPRESS" };
        }

        public string ActiveInstance => _activeInstance ?? _instances[0];

        public string GetLogicalDbName(bool isBranch)
        {
            string defaultAppData = Path.GetFullPath(Path.Combine(_paths.ContentRoot, "App_Data"));
            if (string.Equals(Path.GetFullPath(_paths.AppDataRoot), defaultAppData, StringComparison.OrdinalIgnoreCase))
            {
                return isBranch ? "QLNV_SenVang_Web_BranchSync" : "QLNV_SenVang_Web_Primary";
            }

            string mdfPath = Path.GetFullPath(isBranch ? _paths.BranchMdfPath : _paths.PrimaryMdfPath).ToLowerInvariant();
            using var md5 = MD5.Create();
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(mdfPath));
            var sb = new StringBuilder(isBranch ? "QLNV_Web_B_" : "QLNV_Web_P_");
            for (int i = 0; i < 6; i++)
                sb.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
            return sb.ToString();
        }

        public string FindAvailableInstance()
        {
            lock (_lock)
            {
                if (!string.IsNullOrWhiteSpace(_activeInstance))
                    return _activeInstance;

                foreach (string srv in _instances)
                {
                    try
                    {
                        using var conn = new SqlConnection(BuildMasterConnectionString(srv, 3));
                        conn.Open();
                        using var cmd = new SqlCommand("SELECT 1", conn);
                        cmd.ExecuteScalar();
                        _activeInstance = srv;
                        return srv;
                    }
                    catch
                    {
                        // Thử instance kế tiếp.
                    }
                }
                return null;
            }
        }

        public string BuildMasterConnectionString(string server, int timeoutSeconds = 5)
        {
            var csb = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = "master",
                IntegratedSecurity = true,
                Encrypt = false,
                TrustServerCertificate = true,
                ConnectTimeout = timeoutSeconds,
                MultipleActiveResultSets = true
            };
            return csb.ConnectionString;
        }

        public string BuildDbConnectionString(bool isBranch, int timeoutSeconds = 5)
        {
            if (!isBranch && !string.IsNullOrWhiteSpace(_configuredPrimary))
                return _configuredPrimary;
            if (isBranch && !string.IsNullOrWhiteSpace(_configuredBranch))
                return _configuredBranch;

            string srv = FindAvailableInstance() ?? _instances[0];
            string mdf = isBranch ? _paths.BranchMdfPath : _paths.PrimaryMdfPath;
            var csb = new SqlConnectionStringBuilder
            {
                DataSource = srv,
                InitialCatalog = GetLogicalDbName(isBranch),
                IntegratedSecurity = true,
                Encrypt = false,
                TrustServerCertificate = true,
                ConnectTimeout = timeoutSeconds,
                MultipleActiveResultSets = true
            };
            if (srv.IndexOf("(localdb)", StringComparison.OrdinalIgnoreCase) >= 0)
                csb.AttachDBFilename = mdf;
            return csb.ConnectionString;
        }

        public SqlConnection OpenPrimary()
        {
            if (SimulatePrimaryOffline)
                throw new InvalidOperationException("CSDL Chính đang ở trạng thái mất kết nối (mô phỏng kiểm thử).");
            var conn = new SqlConnection(BuildDbConnectionString(false));
            conn.Open();
            return conn;
        }

        public SqlConnection OpenBranch()
        {
            if (SimulateBranchOffline)
                throw new InvalidOperationException("CSDL Chi nhánh đang ở trạng thái mất kết nối (mô phỏng kiểm thử).");
            var conn = new SqlConnection(BuildDbConnectionString(true));
            conn.Open();
            return conn;
        }

        public ThongTinKetNoiSql KiemTraTrangThaiKetNoi()
        {
            var info = new ThongTinKetNoiSql
            {
                ThuMucDatabase = _paths.DatabaseDir,
                DuongDanDbChinh = _paths.PrimaryMdfPath,
                DuongDanDbChiNhanh = _paths.BranchMdfPath,
                TenMayChu = ActiveInstance
            };

            bool okPrimary = false;
            bool okBranch = false;
            string errPrimary = null;
            string errBranch = null;

            try
            {
                using var conn = OpenPrimary();
                info.TenMayChu = conn.DataSource;
                info.SoBoPhanChinh = CountTable(conn, "BoPhan");
                info.SoNhanVienChinh = CountTable(conn, "NhanVien");
                info.SoCaLamChinh = CountTable(conn, "CaLam");
                info.SoPhanCaChinh = CountTable(conn, "PhanCa");
                okPrimary = true;
            }
            catch (Exception ex)
            {
                errPrimary = ex.Message;
            }

            try
            {
                using var conn = OpenBranch();
                info.SoBoPhanChiNhanh = CountTable(conn, "BoPhan");
                info.SoNhanVienChiNhanh = CountTable(conn, "NhanVien");
                info.SoCaLamChiNhanh = CountTable(conn, "CaLam");
                okBranch = true;
            }
            catch (Exception ex)
            {
                errBranch = ex.Message;
            }

            info.SqlServerKhaDung = okPrimary && okBranch;
            info.DangDungFallbackXml = !okPrimary;

            if (okPrimary && okBranch)
            {
                info.MoTaTrangThai = $"Đã kết nối SQL Server ({info.TenMayChu}): CSDL Chính [{GetLogicalDbName(false)}] ({info.SoNhanVienChinh} NV) & CSDL Chi nhánh [{GetLogicalDbName(true)}] ({info.SoNhanVienChiNhanh} NV).";
            }
            else
            {
                var sb = new StringBuilder("SQL Server mất kết nối — ");
                if (!okPrimary) sb.Append("CSDL Chính lỗi: ").Append(errPrimary).Append(". ");
                if (!okBranch) sb.Append("CSDL Chi nhánh lỗi: ").Append(errBranch).Append('.');
                info.MoTaTrangThai = sb.ToString();
            }
            return info;
        }

        private static int CountTable(SqlConnection conn, string tableName)
        {
            using var cmd = new SqlCommand(
                $"IF OBJECT_ID(N'dbo.{tableName}', N'U') IS NULL SELECT 0 ELSE SELECT COUNT(1) FROM dbo.[{tableName}]", conn);
            return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
        }
    }
}
