using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    internal static class WebHelpers
    {
        public static object DbVal(string s) => string.IsNullOrWhiteSpace(s) ? DBNull.Value : s.Trim();
        public static object DbVal(DateTime? d) => d.HasValue ? d.Value : DBNull.Value;

        public static string Str(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);
        public static int Int(SqlDataReader r, int i) => r.IsDBNull(i) ? 0 : r.GetInt32(i);
        public static decimal Dec(SqlDataReader r, int i) => r.IsDBNull(i) ? 0m : r.GetDecimal(i);
        public static bool Bool(SqlDataReader r, int i) => !r.IsDBNull(i) && r.GetBoolean(i);
        public static DateTime Date(SqlDataReader r, int i) => r.GetDateTime(i).Date;
        public static DateTime? DateNullable(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetDateTime(i);

        public static bool QuaSoLe(decimal giaTri, int toiDaChuSo)
        {
            decimal nhan = 1m;
            for (int i = 0; i < toiDaChuSo; i++) nhan *= 10m;
            return giaTri * nhan != decimal.Truncate(giaTri * nhan);
        }

        public static void NemNeuCoLoi(IList<string> loi)
        {
            if (loi != null && loi.Count > 0)
                throw new BusinessException(string.Join("\n", loi));
        }

        public static string TaoMaTiepTheoSql(SqlConnection conn, SqlTransaction tran, string table, string col, string prefix, int digits)
        {
            var keys = new List<string>();
            using var cmd = new SqlCommand($"SELECT [{col}] FROM dbo.[{table}]", conn, tran);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                if (!r.IsDBNull(0)) keys.Add(r.GetString(0));
            }
            return QuyTac.TaoMaTiepTheo(keys, prefix, digits);
        }

        public static string MoTaPhanCa(DateTime ngay, string hoTen, string tenCa, string lyDo)
            => $"{ngay:dd/MM/yyyy} · {hoTen} · {tenCa}: {lyDo}";

        public static TimeSpan? ParseGioTuyChon(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            if (TimeSpan.TryParseExact(raw.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out var t)) return t;
            if (TimeSpan.TryParse(raw.Trim(), CultureInfo.InvariantCulture, out var t2)) return new TimeSpan(t2.Hours, t2.Minutes, 0);
            return null;
        }
    }
}
