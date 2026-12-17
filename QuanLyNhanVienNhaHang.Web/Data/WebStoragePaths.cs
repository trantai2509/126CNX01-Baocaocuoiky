using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace QuanLyNhanVienNhaHang.Web.Data
{
    /// <summary>
    /// Quản lý toàn bộ đường dẫn cô lập bên trong QuanLyNhanVienNhaHang.Web\App_Data
    /// để tuyệt đối không ghi đè dữ liệu XML, MDF/LDF, Schemas hoặc Reports của bản WinForms.
    /// </summary>
    public class WebStoragePaths
    {
        public string ContentRoot { get; }
        public string AppDataRoot { get; }
        public string XmlDir { get; }
        public string SchemaDir { get; }
        public string DtdDir { get; }
        public string ReportDir { get; }
        public string DatabaseDir { get; }
        public string ExportsDir { get; }
        public string SaoLuuDir { get; }
        public string SeedSourceRoot { get; }

        public string PrimaryMdfPath => Path.Combine(DatabaseDir, "QLNV_SenVang_Web_Primary.mdf");
        public string BranchMdfPath => Path.Combine(DatabaseDir, "QLNV_SenVang_Web_BranchSync.mdf");

        public WebStoragePaths(IWebHostEnvironment env, IConfiguration config)
        {
            ContentRoot = Path.GetFullPath(env.ContentRootPath);
            string appDataName = config["WebStorage:AppDataFolderName"] ?? "App_Data";
            AppDataRoot = Path.IsPathRooted(appDataName)
                ? Path.GetFullPath(appDataName)
                : Path.GetFullPath(Path.Combine(ContentRoot, appDataName));

            XmlDir = Path.Combine(AppDataRoot, "Xml");
            SchemaDir = Path.Combine(AppDataRoot, "Schemas");
            DtdDir = Path.Combine(SchemaDir, "DTD");
            ReportDir = Path.Combine(AppDataRoot, "Reports");
            DatabaseDir = Path.Combine(AppDataRoot, "Database");
            ExportsDir = Path.Combine(AppDataRoot, "Exports");
            SaoLuuDir = Path.Combine(AppDataRoot, "SaoLuu");

            SeedSourceRoot = ResolveSeedSource(ContentRoot, config["WebStorage:SeedSourceRelativePath"]);
            EnsureDirectoriesAndInitialResources();
        }

        public string GetXmlPath(string tenFile) => Path.Combine(XmlDir, tenFile);
        public string GetSchemaPath(string tenXsd) => Path.Combine(SchemaDir, tenXsd);
        public string GetDtdPath(string tenFileXml) => Path.Combine(DtdDir, Path.ChangeExtension(tenFileXml, ".dtd"));
        public string GetReportPath(string tenXslt) => Path.Combine(ReportDir, tenXslt);

        public void EnsureDirectoriesAndInitialResources()
        {
            Directory.CreateDirectory(AppDataRoot);
            Directory.CreateDirectory(XmlDir);
            Directory.CreateDirectory(SchemaDir);
            Directory.CreateDirectory(DtdDir);
            Directory.CreateDirectory(ReportDir);
            Directory.CreateDirectory(DatabaseDir);
            Directory.CreateDirectory(ExportsDir);
            Directory.CreateDirectory(SaoLuuDir);

            if (string.IsNullOrEmpty(SeedSourceRoot) || !Directory.Exists(SeedSourceRoot))
                return;

            CopyMissingFiles(Path.Combine(SeedSourceRoot, "Data"), XmlDir, "*.xml");
            CopyMissingFiles(Path.Combine(SeedSourceRoot, "Schemas"), SchemaDir, "*.xsd");
            CopyMissingFiles(Path.Combine(SeedSourceRoot, "Schemas", "DTD"), DtdDir, "*.dtd");
            CopyMissingFiles(Path.Combine(SeedSourceRoot, "Reports"), ReportDir, "*.xslt");
        }

        /// <summary>Chép mới từ bộ mẫu gốc của WinForms sang App_Data\Xml (chỉ ghi trong thư mục Web).</summary>
        public void ResetXmlFromSeed()
        {
            if (string.IsNullOrEmpty(SeedSourceRoot))
                throw new InvalidOperationException("Không tìm thấy thư mục dữ liệu gốc WinForms để khôi phục mẫu.");
            string srcData = Path.Combine(SeedSourceRoot, "Data");
            if (!Directory.Exists(srcData))
                throw new DirectoryNotFoundException("Không tìm thấy thư mục Data gốc: " + srcData);

            foreach (string srcFile in Directory.GetFiles(srcData, "*.xml"))
            {
                string destFile = Path.Combine(XmlDir, Path.GetFileName(srcFile));
                File.Copy(srcFile, destFile, overwrite: true);
            }
        }

        private static void CopyMissingFiles(string sourceDir, string targetDir, string searchPattern)
        {
            if (!Directory.Exists(sourceDir)) return;
            foreach (string src in Directory.GetFiles(sourceDir, searchPattern))
            {
                string dest = Path.Combine(targetDir, Path.GetFileName(src));
                if (!File.Exists(dest))
                    File.Copy(src, dest, overwrite: false);
            }
        }

        private static string ResolveSeedSource(string contentRoot, string configuredRelative)
        {
            if (!string.IsNullOrWhiteSpace(configuredRelative))
            {
                string candidate = Path.IsPathRooted(configuredRelative)
                    ? Path.GetFullPath(configuredRelative)
                    : Path.GetFullPath(Path.Combine(contentRoot, configuredRelative));
                if (Directory.Exists(Path.Combine(candidate, "Data")))
                    return candidate;
            }

            var cur = new DirectoryInfo(contentRoot);
            for (int i = 0; i < 6 && cur != null; i++, cur = cur.Parent)
            {
                string nested = Path.Combine(cur.FullName, "QuanLyNhanVienNhaHang");
                if (Directory.Exists(Path.Combine(nested, "Data")) && File.Exists(Path.Combine(nested, "Data", "NhanVien.xml")))
                    return nested;
                if (Directory.Exists(Path.Combine(cur.FullName, "Data")) && File.Exists(Path.Combine(cur.FullName, "Data", "NhanVien.xml")))
                    return cur.FullName;
            }
            return null;
        }
    }
}
