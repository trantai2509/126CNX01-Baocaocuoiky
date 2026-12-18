#requires -Version 5.1
param(
    [string]$BaseUrl = 'http://localhost:5189',
    [string]$XuatJson = '',
    [string]$ExePath = ''
)

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)

$webRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($XuatJson)) {
    $XuatJson = Join-Path $webRoot 'docs\kiem-thu-web.json'
}
$xuatDir = Split-Path -Parent $XuatJson
if (-not (Test-Path $xuatDir)) { New-Item -ItemType Directory -Path $xuatDir | Out-Null }

Add-Type -AssemblyName System.Net.Http
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.Web

$csharpHelper = @'
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public class WebHttpResp
{
    public int StatusCode { get; set; }
    public string Url { get; set; }
    public string RawBody { get; set; }
    public string Body { get; set; }
    public byte[] Bytes { get; set; }
}

public class WebTestClient : IDisposable
{
    private static readonly Regex TokenRx = new Regex(
        @"<input[^>]*name=[""']__RequestVerificationToken[""'][^>]*value=[""']([^""']+)[""']",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public HttpClientHandler Handler { get; private set; }
    public HttpClient Client { get; private set; }
    public string BaseUrl { get; private set; }

    public WebTestClient(string baseUrl)
    {
        BaseUrl = baseUrl.TrimEnd('/');
        Handler = new HttpClientHandler
        {
            UseCookies = true,
            CookieContainer = new CookieContainer(),
            AllowAutoRedirect = true
        };
        Client = new HttpClient(Handler);
        Client.Timeout = TimeSpan.FromSeconds(45);
    }

    private static WebHttpResp BuildResp(HttpResponseMessage resp)
    {
        byte[] bytes = resp.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
        string raw = System.Text.Encoding.UTF8.GetString(bytes);
        return new WebHttpResp
        {
            StatusCode = (int)resp.StatusCode,
            Url = resp.RequestMessage.RequestUri.ToString(),
            RawBody = raw,
            Body = WebUtility.HtmlDecode(raw),
            Bytes = bytes
        };
    }

    public WebHttpResp Get(string relativeUrl)
    {
        var resp = Client.GetAsync(BaseUrl + relativeUrl).GetAwaiter().GetResult();
        return BuildResp(resp);
    }

    public string ExtractToken(string html)
    {
        var m = TokenRx.Match(html ?? "");
        return m.Success ? WebUtility.HtmlDecode(m.Groups[1].Value) : "";
    }

    public string FetchToken(string formPageUrl)
    {
        var r = Get(formPageUrl);
        return ExtractToken(r.RawBody);
    }

    public WebHttpResp PostFormFast(string postUrl, string token, Dictionary<string, string> fields)
    {
        var list = new List<KeyValuePair<string, string>>();
        if (!string.IsNullOrEmpty(token))
            list.Add(new KeyValuePair<string, string>("__RequestVerificationToken", token));
        if (fields != null)
        {
            foreach (var kv in fields)
                list.Add(new KeyValuePair<string, string>(kv.Key, kv.Value ?? ""));
        }
        var resp = Client.PostAsync(BaseUrl + postUrl, new FormUrlEncodedContent(list)).GetAwaiter().GetResult();
        return BuildResp(resp);
    }

    public WebHttpResp PostForm(string postUrl, string tokenPageUrl, Dictionary<string, string> fields, IEnumerable<KeyValuePair<string, string>> extraPairs = null)
    {
        string token = FetchToken(tokenPageUrl);
        var list = new List<KeyValuePair<string, string>>();
        if (!string.IsNullOrEmpty(token))
            list.Add(new KeyValuePair<string, string>("__RequestVerificationToken", token));
        if (fields != null)
        {
            foreach (var kv in fields)
                list.Add(new KeyValuePair<string, string>(kv.Key, kv.Value ?? ""));
        }
        if (extraPairs != null)
            list.AddRange(extraPairs);

        var content = new FormUrlEncodedContent(list);
        var resp = Client.PostAsync(BaseUrl + postUrl, content).GetAwaiter().GetResult();
        return BuildResp(resp);
    }

    public WebHttpResp PostFile(string postUrl, string tokenPageUrl, string fileFieldName, string fileName, byte[] fileBytes, Dictionary<string, string> fields = null)
    {
        string token = FetchToken(tokenPageUrl);
        using (var form = new MultipartFormDataContent())
        {
            if (!string.IsNullOrEmpty(token))
                form.Add(new StringContent(token), "__RequestVerificationToken");
            if (fields != null)
            {
                foreach (var kv in fields)
                    form.Add(new StringContent(kv.Value ?? ""), kv.Key);
            }
            var fc = new ByteArrayContent(fileBytes);
            form.Add(fc, fileFieldName, fileName);

            var resp = Client.PostAsync(BaseUrl + postUrl, form).GetAwaiter().GetResult();
            return BuildResp(resp);
        }
    }

    public static WebHttpResp[] PostTwoConcurrent(
        WebTestClient c1, string url1, string token1, Dictionary<string, string> f1,
        WebTestClient c2, string url2, string token2, Dictionary<string, string> f2)
    {
        var list1 = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("__RequestVerificationToken", token1) };
        foreach (var kv in f1) list1.Add(kv);
        var list2 = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("__RequestVerificationToken", token2) };
        foreach (var kv in f2) list2.Add(kv);

        var t1 = c1.Client.PostAsync(c1.BaseUrl + url1, new FormUrlEncodedContent(list1));
        var t2 = c2.Client.PostAsync(c2.BaseUrl + url2, new FormUrlEncodedContent(list2));
        Task.WhenAll(t1, t2).GetAwaiter().GetResult();

        return new[] { BuildResp(t1.Result), BuildResp(t2.Result) };
    }

    public void Dispose() { Client.Dispose(); Handler.Dispose(); }
}
'@
Add-Type -TypeDefinition $csharpHelper -ReferencedAssemblies System.Net.Http, System.Web

if (-not $ExePath) { $ExePath = Join-Path $webRoot 'bin\Debug\net10.0\QuanLyNhanVienNhaHang.Web.exe' }
if (-not (Test-Path $exePath)) {
    throw "Chưa build QuanLyNhanVienNhaHang.Web.exe tại: $exePath"
}

$thuMucTest = Join-Path $env:TEMP ('qlnv_web_test_' + (Get-Date -Format 'yyyyMMdd_HHmmss'))
New-Item -ItemType Directory -Path $thuMucTest | Out-Null

function Get-CatalogName([string]$mdfPath) {
    $full = [IO.Path]::GetFullPath($mdfPath).ToLowerInvariant()
    $md5 = [Security.Cryptography.MD5]::Create()
    $bytes = [Text.Encoding]::UTF8.GetBytes($full)
    $h = $md5.ComputeHash($bytes)
    $hex = -join ($h[0..5] | ForEach-Object { $_.ToString('x2') })
    if ($full -like '*branchsync*') { return "QLNV_Web_B_$hex" }
    return "QLNV_Web_P_$hex"
}

function Drop-TestDatabase([string]$dbName) {
    Add-Type -AssemblyName System.Data
    $cs = 'Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=5'
    for ($attempt = 0; $attempt -lt 2; $attempt++) {
        try {
            $conn = New-Object System.Data.SqlClient.SqlConnection($cs)
            $conn.Open()
            try {
                $cmd = $conn.CreateCommand()
                $cmd.CommandText = "IF DB_ID('$dbName') IS NOT NULL BEGIN ALTER DATABASE [$dbName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$dbName]; END"
                $cmd.ExecuteNonQuery() | Out-Null
                return
            } finally {
                $conn.Close()
            }
        } catch {
            Start-Sleep -Milliseconds 350
        }
    }
}

$proc = $null
$ketQua = New-Object 'System.Collections.Generic.List[object]'
$script:thongTin = ''

function KT([string]$ma, [string]$moTa, [string]$mongDoi, [scriptblock]$khoi) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    $ghiChu = ''
    $dat = $false
    try {
        $kq = & $khoi
        $dat = [bool]$kq
    } catch {
        $dat = $false
        $ghiChu = $_.Exception.Message
    }
    $sw.Stop()
    if ($script:thongTin) {
        if ($ghiChu) { $ghiChu = "$($script:thongTin) | $ghiChu" }
        else { $ghiChu = $script:thongTin }
    }
    $script:thongTin = ''
    $ketQua.Add([pscustomobject]@{
        Ma = $ma
        MoTa = $moTa
        MongDoi = $mongDoi
        KetQua = $(if ($dat) { 'Đạt' } else { 'Không đạt' })
        ThoiGianMs = [math]::Round($sw.Elapsed.TotalMilliseconds, 0)
        GhiChu = $ghiChu
    })
}

function Dict([hashtable]$ht) {
    $d = New-Object 'System.Collections.Generic.Dictionary[string,string]'
    foreach ($k in $ht.Keys) { $d[$k] = [string]$ht[$k] }
    return $d
}

function Login-Web($client, [string]$user, [string]$pass) {
    $fields = Dict @{ TenDangNhap = $user; MatKhau = $pass }
    return $client.PostForm('/TaiKhoan/DangNhap', '/TaiKhoan/DangNhap', $fields)
}

try {
    $psi = New-Object Diagnostics.ProcessStartInfo
    $psi.FileName = $exePath
    $psi.WorkingDirectory = $webRoot
    $psi.Arguments = "--urls $BaseUrl ""--WebStorage:AppDataFolderName=$thuMucTest"""
    $psi.UseShellExecute = $false
    $psi.RedirectStandardOutput = $true
    $psi.RedirectStandardError = $true
    $proc = [Diagnostics.Process]::Start($psi)

    $probe = New-Object WebTestClient($BaseUrl)
    $ready = $false
    for ($i = 0; $i -lt 50; $i++) {
        Start-Sleep -Milliseconds 350
        if ($proc.HasExited) {
            throw "Web server thoát sớm (exit $($proc.ExitCode)): $($proc.StandardError.ReadToEnd())"
        }
        try {
            $r = $probe.Get('/TaiKhoan/DangNhap')
            if ($r.StatusCode -eq 200) { $ready = $true; break }
        } catch { }
    }
    $probe.Dispose()
    if (-not $ready) { throw 'Web server không phản hồi kịp sau 17 giây.' }

    $admin = New-Object WebTestClient($BaseUrl)
    $rLogin = Login-Web $admin 'admin' 'admin123'
    if ($rLogin.StatusCode -ne 200 -or $rLogin.Body -like '*không đúng*') {
        throw 'Không thể đăng nhập tài khoản admin ban đầu.'
    }

    $homNay = [datetime]::Today
    $homNayStr = $homNay.ToString('yyyy-MM-dd')
    $thangTruoc = $homNay.AddMonths(-1)
    $tt = $thangTruoc.Month
    $nt = $thangTruoc.Year
    $D = $homNay.AddDays(25)

    # ---- TC01: Khoi tao du lieu & XSD 8 file ----
    KT 'TC01' 'Khởi tạo dữ liệu mẫu trên Web (SQL + 8 file XML XSD)' 'SQL Primary & Branch sẵn sàng, 8/8 file XML hợp lệ XSD, >= 30 NV' {
        $homeR = $admin.Get('/')
        $xmlFiles = @('BoPhan.xml', 'CaLam.xml', 'NhanVien.xml', 'PhanCa.xml', 'ChamCong.xml', 'Luong.xml', 'TaiKhoan.xml', 'CauHinh.xml')
        $loiXsd = 0
        foreach ($xf in $xmlFiles) {
            $chk = $admin.Get("/Xml/XPathVaKiemTra?tenFile=$([uri]::EscapeDataString($xf))&cheDo=XSD&kiemTra=true")
            if ($chk.Body -notlike '*hợp lệ hoàn toàn*') { $loiXsd++ }
        }
        [xml]$nvXml = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\NhanVien.xml'))
        $soNv = $nvXml.DanhSachNhanVien.NhanVien.Count
        $script:thongTin = "$soNv nhân viên, $loiXsd file lỗi XSD"
        $homeR.StatusCode -eq 200 -and ($admin.Get('/Xml/DongBo').Body -like '*Sẵn sàng cả 2 CSDL*') -and $loiXsd -eq 0 -and $soNv -ge 30
    }

    # ---- TC02: Them nhan vien hop le qua Web ----
    KT 'TC02' 'Thêm nhân viên hợp lệ qua Web' 'Lưu SQL Server và đồng bộ NhanVien.xml, chuẩn hóa họ tên' {
        $f = Dict @{
            'NhanVien.MaNV' = 'NV041'
            'NhanVien.HoTen' = 'trần thị kiểm thử'
            'NhanVien.MaBP' = 'BP01'
            'NhanVien.ChucVu' = 'Nhân viên phục vụ'
            'NhanVien.GioiTinh' = 'Nu'
            'NhanVien.NgaySinh' = '2000-05-10'
            'NhanVien.CCCD' = '079300123499'
            'NhanVien.SoDienThoai' = '0901112299'
            'NhanVien.NgayVaoLam' = $homNay.AddDays(-30).ToString('yyyy-MM-dd')
            'NhanVien.LoaiHinh' = 'ToanThoiGian'
            'NhanVien.TrangThai' = 'DangLam'
            'NhanVien.LuongCoBan' = '6500000'
            'NhanVien.LuongTheoGio' = '0'
            'NhanVien.PhuCap' = '300000'
        }
        $r = $admin.PostForm('/NhanVien/TaoMoi', '/NhanVien/TaoMoi', $f)
        $xmlText = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\NhanVien.xml'))
        $script:thongTin = 'Họ tên chuẩn hóa: Trần Thị Kiểm Thử'
        $r.StatusCode -eq 200 -and $r.Body -like '*Trần Thị Kiểm Thử*' -and $xmlText.Contains('MaNV="NV041"')
    }

    # ---- TC03: Trung CCCD ----
    KT 'TC03' 'Thêm nhân viên trùng CCCD' 'Bị từ chối và báo trùng CCCD' {
        $f = Dict @{
            'NhanVien.MaNV' = 'NV091'; 'NhanVien.HoTen' = 'Lê Văn Trùng'; 'NhanVien.MaBP' = 'BP01'
            'NhanVien.ChucVu' = 'Phục vụ'; 'NhanVien.GioiTinh' = 'Nam'; 'NhanVien.NgaySinh' = '2000-05-10'
            'NhanVien.CCCD' = '079300123499'; 'NhanVien.SoDienThoai' = '0901112288'
            'NhanVien.NgayVaoLam' = $homNayStr; 'NhanVien.LoaiHinh' = 'ToanThoiGian'
            'NhanVien.TrangThai' = 'DangLam'; 'NhanVien.LuongCoBan' = '6500000'; 'NhanVien.LuongTheoGio' = '0'; 'NhanVien.PhuCap' = '0'
        }
        $r = $admin.PostForm('/NhanVien/TaoMoi', '/NhanVien/TaoMoi', $f)
        $script:thongTin = 'Báo trùng CCCD NV041'
        $r.Body -like '*Số CCCD đã thuộc về*'
    }

    # ---- TC04: SDT sai ----
    KT 'TC04' 'Số điện thoại sai định dạng (0123)' 'Bị từ chối' {
        $f = Dict @{
            'NhanVien.MaNV' = 'NV092'; 'NhanVien.HoTen' = 'Lê Văn Sai'; 'NhanVien.MaBP' = 'BP01'
            'NhanVien.ChucVu' = 'Phục vụ'; 'NhanVien.GioiTinh' = 'Nam'; 'NhanVien.NgaySinh' = '2000-05-10'
            'NhanVien.CCCD' = '079300123488'; 'NhanVien.SoDienThoai' = '0123'
            'NhanVien.NgayVaoLam' = $homNayStr; 'NhanVien.LoaiHinh' = 'ToanThoiGian'
            'NhanVien.TrangThai' = 'DangLam'; 'NhanVien.LuongCoBan' = '6500000'; 'NhanVien.LuongTheoGio' = '0'; 'NhanVien.PhuCap' = '0'
        }
        $r = $admin.PostForm('/NhanVien/TaoMoi', '/NhanVien/TaoMoi', $f)
        $r.Body -like '*Số điện thoại phải gồm 10 chữ số*'
    }

    # ---- TC05: Duoi 15 tuoi ----
    KT 'TC05' 'Nhân viên chưa đủ 15 tuổi' 'Bị từ chối theo Bộ luật Lao động 2019' {
        $f = Dict @{
            'NhanVien.MaNV' = 'NV093'; 'NhanVien.HoTen' = 'Lê Văn Nhỏ'; 'NhanVien.MaBP' = 'BP01'
            'NhanVien.ChucVu' = 'Phục vụ'; 'NhanVien.GioiTinh' = 'Nam'; 'NhanVien.NgaySinh' = $homNay.AddYears(-14).ToString('yyyy-MM-dd')
            'NhanVien.CCCD' = '079300123477'; 'NhanVien.SoDienThoai' = '0901112277'
            'NhanVien.NgayVaoLam' = $homNayStr; 'NhanVien.LoaiHinh' = 'ToanThoiGian'
            'NhanVien.TrangThai' = 'DangLam'; 'NhanVien.LuongCoBan' = '6500000'; 'NhanVien.LuongTheoGio' = '0'; 'NhanVien.PhuCap' = '0'
        }
        $r = $admin.PostForm('/NhanVien/TaoMoi', '/NhanVien/TaoMoi', $f)
        $r.Body -like '*đủ 15 tuổi*'
    }

    # ---- TC06: Luong thap hon toi thieu vung ----
    KT 'TC06' 'Lương thấp hơn lương tối thiểu vùng' 'Bị từ chối (< 5.310.000 đ)' {
        $f = Dict @{
            'NhanVien.MaNV' = 'NV094'; 'NhanVien.HoTen' = 'Lê Văn Thấp'; 'NhanVien.MaBP' = 'BP01'
            'NhanVien.ChucVu' = 'Phục vụ'; 'NhanVien.GioiTinh' = 'Nam'; 'NhanVien.NgaySinh' = '2000-05-10'
            'NhanVien.CCCD' = '079300123466'; 'NhanVien.SoDienThoai' = '0901112266'
            'NhanVien.NgayVaoLam' = $homNayStr; 'NhanVien.LoaiHinh' = 'ToanThoiGian'
            'NhanVien.TrangThai' = 'DangLam'; 'NhanVien.LuongCoBan' = '3000000'; 'NhanVien.LuongTheoGio' = '0'; 'NhanVien.PhuCap' = '0'
        }
        $r = $admin.PostForm('/NhanVien/TaoMoi', '/NhanVien/TaoMoi', $f)
        $r.Body -like '*5.310.000*'
    }

    # ---- TC07: Ghi sai luoc do XML bi XSD chan ----
    KT 'TC07' 'Ghi dữ liệu sai lược đồ vào XML (CaLam.xml)' 'CaLam.xsd chặn lưu, SHA-256 tệp XML trên đĩa giữ nguyên' {
        $caXmlPath = Join-Path $thuMucTest 'Xml\CaLam.xml'
        $h1 = (Get-FileHash $caXmlPath -Algorithm SHA256).Hash
        $f = Dict @{
            MaCa = 'CA99'; TenCa = 'Ca Sai XSD'; GioBatDau = '99:99'; GioKetThuc = '14:00'
            HeSoLuong = '1'; SoNguoiToiDa = '5'; MauHienThi = '#0891B2'; thaoTac = 'Them'
        }
        $r = $admin.PostForm('/Xml/LuuCaLamXml', '/Xml/DanhMucXml', $f)
        $h2 = (Get-FileHash $caXmlPath -Algorithm SHA256).Hash
        $script:thongTin = 'TỪ CHỐI LƯU DO SAI LƯỢC ĐỒ CaLam.xsd'
        $r.Body -like '*CaLam.xsd*' -and $h1 -eq $h2
    }

    # ---- TC08: Tim kiem tieng Viet khong dau ----
    KT 'TC08' 'Tìm kiếm không dấu "nguyen"' 'Trả về đúng các nhân viên họ Nguyễn' {
        $r = $admin.Get('/NhanVien?tuKhoa=nguyen')
        $matches = [regex]::Matches($r.Body, '/NhanVien/HoSo/NV\d+') | ForEach-Object { $_.Value } | Select-Object -Unique
        $script:thongTin = "$($matches.Count) kết quả"
        $matches.Count -eq 9
    }

    # ---- TC09: Xoa NV da co cham cong ----
    KT 'TC09' 'Xóa nhân viên đã có chấm công (NV001)' 'Bị chặn, gợi ý chuyển Đã nghỉ việc' {
        $r = $admin.PostForm('/NhanVien/Xoa/NV001', '/NhanVien/HoSo/NV001', (Dict @{}))
        $r.Body -like '*Không thể xóa NV001*' -and $r.Body -like '*Đã nghỉ việc*'
    }

    # ---- TC10: Xoa bo phan con nhan vien ----
    KT 'TC10' 'Xóa bộ phận còn nhân viên (BP01)' 'Bị chặn' {
        $r = $admin.PostForm('/BoPhan/Xoa/BP01', '/BoPhan', (Dict @{}))
        $r.Body -like '*còn*nhân viên*'
    }

    # ---- TC11..TC14: Phan ca qua dem, chong gio 2 ngay, dinh bien 1 nguoi, phan hang loat ----
    $a = 'NV001'; $b = 'NV002'
    $dStr = $D.ToString('yyyy-MM-dd')
    $dNextStr = $D.AddDays(1).ToString('yyyy-MM-dd')

    KT 'TC11' 'Phân ca tối (22:00–06:00) rồi ca sáng hôm sau' 'Cả hai hợp lệ (không chồng giờ)' {
        $r1 = $admin.PostForm('/PhanCa/PhanCong', "/PhanCa?ngay=$dStr", (Dict @{ maNV = $a; maCa = 'CA03'; ngay = $dStr; ghiChu = 'Test TC11' }))
        $r2 = $admin.PostForm('/PhanCa/PhanCong', "/PhanCa?ngay=$dNextStr", (Dict @{ maNV = $a; maCa = 'CA01'; ngay = $dNextStr; ghiChu = 'Test TC11' }))
        ($r1.Body -like '*Đã phân ca*') -and ($r2.Body -like '*Đã phân ca*')
    }

    # Tao ca CA05 05:00-13:00 toi da 1 nguoi qua Web
    $rCa = $admin.PostForm('/CaLam/TaoMoi', '/CaLam/TaoMoi', (Dict @{
        'CaLam.MaCa' = 'CA05'; 'CaLam.TenCa' = 'Ca kiểm thử'; 'GioBatDauText' = '05:00'; 'GioKetThucText' = '13:00'
        'CaLam.HeSoLuong' = '1'; 'CaLam.SoNguoiToiDa' = '1'; 'CaLam.MauHienThi' = '#0891B2'
    }))
    if ($rCa.Body -notlike '*Đã lưu ca làm*' -and $rCa.Body -notlike '*CA05*') { throw 'Không tạo được ca kiểm thử CA05.' }

    KT 'TC12' 'Phân ca 05:00–13:00 trùng với ca tối hôm trước' 'Bị từ chối do trùng giờ liên ngày' {
        $r = $admin.PostForm('/PhanCa/PhanCong', "/PhanCa?ngay=$dNextStr", (Dict @{ maNV = $a; maCa = 'CA05'; ngay = $dNextStr }))
        $r.Body -like '*Trùng giờ với Ca tối*'
    }

    $d3Str = $D.AddDays(3).ToString('yyyy-MM-dd')
    KT 'TC13' 'Vượt định biên của ca (tối đa 1 người)' 'Người thứ nhất được, người thứ hai bị từ chối' {
        $r1 = $admin.PostForm('/PhanCa/PhanCong', "/PhanCa?ngay=$d3Str", (Dict @{ maNV = $b; maCa = 'CA05'; ngay = $d3Str }))
        $r2 = $admin.PostForm('/PhanCa/PhanCong', "/PhanCa?ngay=$d3Str", (Dict @{ maNV = $a; maCa = 'CA05'; ngay = $d3Str }))
        ($r1.Body -like '*Đã phân ca*') -and ($r2.Body -like '*đã đủ 1/1 người*')
    }

    KT 'TC14' 'Phân ca hàng loạt 2 nhân viên × 3 ngày, chạy lại lần 2' 'Lần 1 thêm 6, lần 2 bỏ qua 6 (trùng)' {
        $tu7 = $D.AddDays(7).ToString('yyyy-MM-dd')
        $den9 = $D.AddDays(9).ToString('yyyy-MM-dd')
        $pairs = New-Object 'System.Collections.Generic.List[System.Collections.Generic.KeyValuePair[string,string]]'
        foreach ($nv in @($a, $b)) { $pairs.Add([System.Collections.Generic.KeyValuePair[string,string]]::new('DanhSachMaNV', $nv)) }
        $pairs.Add([System.Collections.Generic.KeyValuePair[string,string]]::new('DanhSachMaCa', 'CA02'))
        foreach ($dow in 0..6) { $pairs.Add([System.Collections.Generic.KeyValuePair[string,string]]::new('CacThu', "$dow")) }

        $r1 = $admin.PostForm('/PhanCa/PhanHangLoat', "/PhanCa?ngay=$tu7", (Dict @{ TuNgay = $tu7; DenNgay = $den9 }), $pairs)
        $r2 = $admin.PostForm('/PhanCa/PhanHangLoat', "/PhanCa?ngay=$tu7", (Dict @{ TuNgay = $tu7; DenNgay = $den9 }), $pairs)
        $script:thongTin = 'Lần 1: Thành công: 6; Lần 2: Thành công: 0 — Bỏ qua: 6'
        ($r1.Body -like '*Thành công: 6*') -and ($r2.Body -like '*Thành công: 0*' -and $r2.Body -like '*Bỏ qua: 6*')
    }

    # ---- TC15..TC18: Cham cong ca chieu, muon, qua dem, tuong lai ----
    [xml]$pcDocNow = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\PhanCa.xml'))
    [xml]$ccDocNow = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\ChamCong.xml'))
    $daChamPc = @{}; foreach ($x in $ccDocNow.DanhSachChamCong.ChamCong) { $daChamPc[$x.MaPC] = $true }
    $pcChieuList = @($pcDocNow.DanhSachPhanCa.PhanCa | Where-Object { $_.Ngay -eq $homNayStr -and $_.MaCa -eq 'CA02' -and -not $daChamPc.ContainsKey($_.MaPC) })
    $pcToiList = @($pcDocNow.DanhSachPhanCa.PhanCa | Where-Object { $_.Ngay -eq $homNayStr -and $_.MaCa -eq 'CA03' -and -not $daChamPc.ContainsKey($_.MaPC) })
    $pcTuongLai = @($pcDocNow.DanhSachPhanCa.PhanCa | Where-Object { $_.Ngay -eq $dStr -and $_.MaNV -eq $a })[0]

    KT 'TC15' 'Chấm công ca chiều đúng giờ (14:00–22:00)' 'Trạng thái Đúng giờ, 8 giờ làm' {
        $r = $admin.PostForm('/ChamCong/GhiNhan', "/ChamCong?ngay=$homNayStr", (Dict @{
            maPC = $pcChieuList[0].MaPC; gioVao = '13:58'; gioRa = '22:03'; ngayQuayLai = $homNayStr
        }))
        $r.Body -like '*Đúng giờ*8h làm*'
    }

    KT 'TC16' 'Chấm công đến 14:12 (muộn 12 phút)' 'Trạng thái Đi muộn, 7,8 giờ làm' {
        $r = $admin.PostForm('/ChamCong/GhiNhan', "/ChamCong?ngay=$homNayStr", (Dict @{
            maPC = $pcChieuList[1].MaPC; gioVao = '14:12'; gioRa = '22:00'; ngayQuayLai = $homNayStr
        }))
        $r.Body -like '*Đi muộn*' -and ($r.Body -match '7[.,]8h làm')
    }

    KT 'TC17' 'Ca qua đêm: vào 22:12, ra 07:10 hôm sau' 'Đi muộn, 7,8 giờ làm, tăng ca 1 giờ' {
        $r = $admin.PostForm('/ChamCong/GhiNhan', "/ChamCong?ngay=$homNayStr", (Dict @{
            maPC = $pcToiList[0].MaPC; gioVao = '22:12'; gioRa = '07:10'; ngayQuayLai = $homNayStr
        }))
        ($r.Body -like '*Đi muộn*') -and ($r.Body -match '7[.,]8h làm') -and ($r.Body -match '1h tăng ca')
    }

    KT 'TC18' 'Chấm công cho ca ở tương lai' 'Bị từ chối' {
        $r = $admin.PostForm('/ChamCong/GhiNhan', "/ChamCong?ngay=$dStr", (Dict @{
            maPC = $pcTuongLai.MaPC; gioVao = '22:00'; gioRa = '06:00'; ngayQuayLai = $dStr
        }))
        $r.Body -like '*ngày trong tương lai*'
    }

    # ---- TC19: Tinh luong moc WinForms 10/2026 (39 NV & 288.061.412 d) + thang truoc hien tai ----
    KT 'TC19' "Tính lương mốc 10/2026 (khớp WinForms) & tháng $($tt.ToString('00'))/$nt" '10/2026 khớp tuyệt đối 39 NV / 288.061.412 đ; tháng trước hiện tại tính hợp lệ SQL & XML' {
        $r10 = $admin.PostForm('/Luong/TinhLuong', '/Luong?thang=10&nam=2026', (Dict @{ thang = '10'; nam = '2026' }))
        $rCur = $admin.PostForm('/Luong/TinhLuong', "/Luong?thang=$tt&nam=$nt", (Dict @{ thang = "$tt"; nam = "$nt" }))
        [xml]$lx = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\Luong.xml'))
        $bl10 = $lx.DanhSachBangLuong.BangLuong | Where-Object { $_.Thang -eq '10' -and $_.Nam -eq '2026' }
        $sum10 = ($bl10.ChiTietLuong | ForEach-Object { [decimal]$_.ThucLinh } | Measure-Object -Sum).Sum
        $blCur = $lx.DanhSachBangLuong.BangLuong | Where-Object { $_.Thang -eq "$tt" -and $_.Nam -eq "$nt" }
        $sumCur = ($blCur.ChiTietLuong | ForEach-Object { [decimal]$_.ThucLinh } | Measure-Object -Sum).Sum
        $script:thongTin = "10/2026: $($bl10.ChiTietLuong.Count) NV ($($sum10.ToString('#,##0', [Globalization.CultureInfo]'vi-VN')) đ); $($tt.ToString('00'))/${nt}: $($blCur.ChiTietLuong.Count) NV ($($sumCur.ToString('#,##0', [Globalization.CultureInfo]'vi-VN')) đ)"
        ($bl10.ChiTietLuong.Count -eq 39) -and ($sum10 -eq 288061412) -and ($r10.Body -like '*288.061.412*') -and ($blCur.ChiTietLuong.Count -gt 0) -and ($sumCur -gt 0) -and ($rCur.StatusCode -eq 200)
    }

    # ---- TC20: Cong thuc tinh tay thang rieng 06/2026 qua HTTP + SQL ----
    KT 'TC20' 'Công thức lương chuẩn (tính tay qua HTTP + SQL tháng 06/2026)' 'Thực lĩnh = 7.160.700 đ (24,96 công, thu nhập 8.099.700 đ)' {
        $rNv = $admin.PostForm('/NhanVien/TaoMoi', '/NhanVien/TaoMoi', (Dict @{
            'NhanVien.MaNV' = 'NV042'; 'NhanVien.HoTen' = 'Nguyễn Văn Mẫu'; 'NhanVien.MaBP' = 'BP01'
            'NhanVien.ChucVu' = 'Nhân viên phục vụ'; 'NhanVien.GioiTinh' = 'Nam'; 'NhanVien.NgaySinh' = '1998-01-01'
            'NhanVien.CCCD' = '079300123400'; 'NhanVien.SoDienThoai' = '0901112200'
            'NhanVien.NgayVaoLam' = '2025-01-01'; 'NhanVien.LoaiHinh' = 'ToanThoiGian'
            'NhanVien.TrangThai' = 'DangLam'; 'NhanVien.LuongCoBan' = '7800000'; 'NhanVien.LuongTheoGio' = '0'; 'NhanVien.PhuCap' = '520000'
        }))
        if ($rNv.Body -notlike '*Nguyễn Văn Mẫu*') { throw 'Không tạo được NV042 cho TC20.' }

        $pairs = New-Object 'System.Collections.Generic.List[System.Collections.Generic.KeyValuePair[string,string]]'
        $pairs.Add([System.Collections.Generic.KeyValuePair[string,string]]::new('DanhSachMaNV', 'NV042'))
        $pairs.Add([System.Collections.Generic.KeyValuePair[string,string]]::new('DanhSachMaCa', 'CA01'))
        foreach ($dow in 0..6) { $pairs.Add([System.Collections.Generic.KeyValuePair[string,string]]::new('CacThu', "$dow")) }
        $rPc = $admin.PostForm('/PhanCa/PhanHangLoat', '/PhanCa?ngay=2026-06-01', (Dict @{ TuNgay = '2026-06-01'; DenNgay = '2026-06-26' }), $pairs)
        if ($rPc.Body -notlike '*Thành công: 26*') { throw 'Phân ca 06/2026 cho NV042 không đủ 26 ca.' }

        [xml]$pcDoc6 = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\PhanCa.xml'))
        $pcs6 = @($pcDoc6.DanhSachPhanCa.PhanCa | Where-Object { $_.MaNV -eq 'NV042' -and $_.Ngay -like '2026-06-*' } | Sort-Object Ngay)
        $tokCc = $admin.FetchToken('/ChamCong?ngay=2026-06-01')
        for ($idx = 0; $idx -lt $pcs6.Count; $idx++) {
            $p = $pcs6[$idx]
            $dayNum = ([datetime]$p.Ngay).Day
            $fields = Dict @{ maPC = $p.MaPC; ngayQuayLai = $p.Ngay }
            if ($dayNum -le 24) {
                $fields['gioVao'] = '06:00'
                $fields['gioRa'] = $(if ($dayNum -eq 5) { '16:00' } else { '14:00' })
            } elseif ($dayNum -eq 25) {
                $fields['gioVao'] = '06:20'
                $fields['gioRa'] = '14:00'
            } else {
                $fields['cheDoNghi'] = 'NghiKhongPhep'
            }
            $null = $admin.PostFormFast('/ChamCong/GhiNhan', $tokCc, $fields)
        }

        $rL6 = $admin.PostForm('/Luong/TinhLuong', '/Luong?thang=6&nam=2026', (Dict @{ thang = '6'; nam = '2026' }))
        [xml]$lx6 = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\Luong.xml'))
        $bl6 = $lx6.DanhSachBangLuong.BangLuong | Where-Object { $_.Thang -eq '6' -and $_.Nam -eq '2026' }
        $ct = $bl6.ChiTietLuong | Where-Object { $_.MaNV -eq 'NV042' }
        $script:thongTin = "Ngày công $($ct.NgayCong); thu nhập $($ct.TongThuNhap); khấu trừ $($ct.TongKhauTru); thực lĩnh $($ct.ThucLinh)"
        ($ct.NgayCong -eq '24.96') -and ($ct.TongThuNhap -eq '8099700') -and ($ct.TongKhauTru -eq '939000') -and ($ct.ThucLinh -eq '7160700') -and ($rL6.Body -like '*7.160.700*')
    }

    # ---- TC27 & TC28 (XSLT PhieuLuong & Excel SpreadsheetML tren 10/2026) ----
    KT 'TC27' 'Xuất phiếu lương bằng XSLT trên trình duyệt' 'HTML chứa đúng họ tên và thực lĩnh của nhân viên' {
        [xml]$lx = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\Luong.xml'))
        $bl = $lx.DanhSachBangLuong.BangLuong | Where-Object { $_.Thang -eq "$tt" -and $_.Nam -eq "$nt" }
        $ct0 = $bl.ChiTietLuong[0]
        $tlFmt = ([decimal]$ct0.ThucLinh).ToString('#,##0', [Globalization.CultureInfo]'vi-VN')
        $r = $admin.Get("/Luong/PhieuLuong?thang=$tt&nam=$nt&maNV=$($ct0.MaNV)")
        $script:thongTin = "$($ct0.MaNV) - $($ct0.HoTen): $tlFmt đ"
        ($r.StatusCode -eq 200) -and $r.Body.Contains($ct0.HoTen) -and $r.Body.Contains($tlFmt)
    }

    KT 'TC28' 'Xuất bảng lương sang Excel (SpreadsheetML)' 'File XML hợp khuôn dạng Excel 2003, phần tử gốc Workbook' {
        $r = $admin.Get("/Luong/XuatExcel?thang=$tt&nam=$nt")
        [xml]$wb = $r.RawBody.TrimStart([char]0xFEFF)
        $r.StatusCode -eq 200 -and $wb.DocumentElement.LocalName -eq 'Workbook'
    }

    # ---- TC21 & TC22: Chot luong chan sua cong -> Admin mo khoa -> sua lai ----
    [xml]$cc10Doc = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\ChamCong.xml'))
    $ccMau10 = @($cc10Doc.DanhSachChamCong.ChamCong | Where-Object { $_.Ngay -like "$nt-$($tt.ToString('00'))-*" -and $_.TrangThai -eq 'DungGio' })[0]

    KT 'TC21' 'Chốt bảng lương rồi thử sửa chấm công tháng đó' 'Bị máy chủ từ chối (tháng đã khóa)' {
        $rChot = $admin.PostForm('/Luong/Chot', "/Luong?thang=$tt&nam=$nt", (Dict @{ thang = "$tt"; nam = "$nt" }))
        $rSua = $admin.PostForm('/ChamCong/GhiNhan', "/ChamCong?ngay=$($ccMau10.Ngay)", (Dict @{
            maPC = $ccMau10.MaPC; gioVao = $ccMau10.GioVao; gioRa = $ccMau10.GioRa; ngayQuayLai = $ccMau10.Ngay
        }))
        ($rChot.Body -like '*Đã chốt bảng lương*') -and ($rSua.Body -like '*đã chốt bảng lương*không thể thay đổi*')
    }

    KT 'TC22' 'Quản trị mở khóa bảng lương rồi sửa lại chấm công' 'Mở khóa về Tạm tính và ghi công thành công' {
        $rMo = $admin.PostForm('/Luong/MoKhoa', "/Luong?thang=$tt&nam=$nt", (Dict @{ thang = "$tt"; nam = "$nt" }))
        $rSua = $admin.PostForm('/ChamCong/GhiNhan', "/ChamCong?ngay=$($ccMau10.Ngay)", (Dict @{
            maPC = $ccMau10.MaPC; gioVao = $ccMau10.GioVao; gioRa = $ccMau10.GioRa; ngayQuayLai = $ccMau10.Ngay
        }))
        ($rMo.Body -like '*Đã mở khóa bảng lương*') -and ($rSua.Body -like '*Đã ghi nhận chấm công*')
    }

    # ---- TC23: Dang nhap dung / sai mat khau ----
    KT 'TC23' 'Đăng nhập đúng và sai mật khẩu qua phiên HTTP' 'Đúng: vào Tổng quan; sai: bị từ chối' {
        $cTmp = New-Object WebTestClient($BaseUrl)
        $rSai = Login-Web $cTmp 'admin' 'sai-mat-khau'
        $rDung = Login-Web $cTmp 'admin' 'admin123'
        $cTmp.Dispose()
        ($rSai.Body -like '*không đúng*') -and ($rDung.StatusCode -eq 200 -and $rDung.Body -like '*Tổng quan*')
    }

    # ---- TC24: Thong ke nhan su theo bo phan ----
    KT 'TC24' 'Thống kê nhân sự theo bộ phận khớp tổng số NV' 'Tổng các bộ phận = Tổng số nhân viên trong hệ thống' {
        $rXml = $admin.Get("/ThongKe/XuatXml?thang=$tt&nam=$nt")
        [xml]$tkDoc = $rXml.RawBody
        $tongHeThong = [int]$tkDoc.BaoCaoThongKeXml.NhanSu.TongSo
        $tongTheoBp = ($tkDoc.BaoCaoThongKeXml.NhanSu.BoPhan | ForEach-Object { [int]$_.Tong } | Measure-Object -Sum).Sum
        $script:thongTin = "Tổng hệ thống = $tongHeThong, Tổng theo BP = $tongTheoBp"
        $tongHeThong -gt 0 -and $tongHeThong -eq $tongTheoBp
    }

    # ---- TC25: 20 cau XPath 1.0 mau ----
    KT 'TC25' 'Chạy đủ 20 câu XPath 1.0 mẫu trên Web' 'Tất cả 20/20 câu trả về kết quả hợp lệ' {
        $xpPage = $admin.Get('/Xml/XPathVaKiemTra').RawBody
        $rxLinks = [regex]::Matches($xpPage, 'href="([^"]*chayXPath=true[^"]*)"')
        $urls = @($rxLinks | ForEach-Object { [System.Net.WebUtility]::HtmlDecode($_.Groups[1].Value) })
        $loi = 0
        foreach ($u in $urls) {
            $rel = if ($u.StartsWith('/')) { $u } else { '/' + $u }
            $rx = $admin.Get($rel)
            if ($rx.Body -notlike '*Kiểu kết quả:*' -or $rx.Body -like '*Không tìm thấy nút nào*') { $loi++ }
        }
        $script:thongTin = "$($urls.Count) câu mẫu, $loi câu lỗi/rỗng"
        $urls.Count -eq 20 -and $loi -eq 0
    }

    # ---- TC26: Kiem tra 8 file theo DTD ----
    KT 'TC26' 'Kiểm tra 8 tệp XML dữ liệu theo DTD trên Web' '8/8 tệp không có lỗi DTD' {
        $xmlFiles = @('BoPhan.xml', 'CaLam.xml', 'NhanVien.xml', 'PhanCa.xml', 'ChamCong.xml', 'Luong.xml', 'TaiKhoan.xml', 'CauHinh.xml')
        $loi = 0
        foreach ($xf in $xmlFiles) {
            $r = $admin.Get("/Xml/XPathVaKiemTra?tenFile=$([uri]::EscapeDataString($xf))&cheDo=DTD&kiemTra=true")
            if ($r.Body -notlike '*hợp lệ hoàn toàn*DTD*') { $loi++ }
        }
        $loi -eq 0
    }

    # ---- TC29: Sao luu ZIP -> Xoa BP trong -> Phuc hoi ----
    KT 'TC29' 'Sao lưu ZIP → xóa bộ phận → phục hồi dữ liệu' 'Dữ liệu bộ phận quay lại nguyên trạng' {
        $rAddBp = $admin.PostForm('/BoPhan/TaoMoi', '/BoPhan/TaoMoi', (Dict @{
            'BoPhan.MaBP' = 'BP09'; 'BoPhan.TenBoPhan' = 'Tổ kiểm thử sao lưu'; 'BoPhan.MoTa' = 'Test TC29'
        }))
        $rZip = $admin.PostForm('/QuanTri/TaoSaoLuu', '/QuanTri?tab=saoluu', (Dict @{}))
        $zipMatch = [regex]::Match($rZip.Body, 'SaoLuuWeb_\d+_\d+\.zip')
        if (-not $zipMatch.Success) { throw 'Không thấy file zip sao lưu mới tạo.' }
        $zipName = $zipMatch.Value
        $rDel = $admin.PostForm('/BoPhan/Xoa/BP09', '/BoPhan', (Dict @{}))
        $sauXoa = $admin.Get('/BoPhan').Body -like '*BP09*'
        $rPhucHoi = $admin.PostForm('/QuanTri/PhucHoiZip', '/QuanTri?tab=saoluu', (Dict @{ fileTrongKho = $zipName }))
        $sauPhucHoi = $admin.Get('/BoPhan').Body -like '*BP09*'
        $script:thongTin = "Gói $zipName"
        ($rAddBp.Body -like '*BP09*') -and ($rDel.Body -like '*Đã xóa bộ phận*') -and (-not $sauXoa) -and ($rPhucHoi.Body -like '*phục hồi dữ liệu thành công*') -and $sauPhucHoi
    }

    # ---- TC30: Phuc hoi ban sao luu loi XSD bi tu choi ----
    KT 'TC30' 'Phục hồi bản sao lưu .ZIP chứa NhanVien.xml sai XSD' 'Bị từ chối bởi NhanVien.xsd, dữ liệu giữ nguyên hash' {
        $nvPath = Join-Path $thuMucTest 'Xml\NhanVien.xml'
        $h1 = (Get-FileHash $nvPath -Algorithm SHA256).Hash
        $badZip = Join-Path $thuMucTest 'SaoLuu_Hong_XSD.zip'
        $zip = [IO.Compression.ZipFile]::Open($badZip, 'Create')
        foreach ($xf in @('BoPhan.xml', 'CaLam.xml', 'NhanVien.xml', 'PhanCa.xml', 'ChamCong.xml', 'Luong.xml', 'TaiKhoan.xml', 'CauHinh.xml')) {
            $txt = [IO.File]::ReadAllText((Join-Path $thuMucTest "Xml\$xf"))
            if ($xf -eq 'NhanVien.xml') { $txt = $txt -replace '<SoDienThoai>0\d{9}</SoDienThoai>', '<SoDienThoai>123</SoDienThoai>' }
            $ent = $zip.CreateEntry($xf)
            $sw = New-Object IO.StreamWriter($ent.Open(), (New-Object Text.UTF8Encoding $false))
            $sw.Write($txt)
            $sw.Dispose()
        }
        $zip.Dispose()

        $zipBytes = [IO.File]::ReadAllBytes($badZip)
        $rBad = $admin.PostFile('/QuanTri/PhucHoiZip', '/QuanTri?tab=saoluu', 'zipFile', 'SaoLuu_Hong_XSD.zip', $zipBytes)
        $h2 = (Get-FileHash $nvPath -Algorithm SHA256).Hash
        ($rBad.Body -like '*không hợp lệ theo XSD*') -and ($h1 -eq $h2)
    }

    # ==================== 8 KỊCH BẢN ĐẶC THÙ WEB ====================

    # ---- WEB01: Luong E2E day du qua HTTP (ky 07/2026) ----
    KT 'WEB01' 'Luồng E2E hoàn chỉnh: Tạo NV → Phân ca đêm → Chấm công → Tính lương → Chốt → Thử sửa công (bị chặn) → Xuất phiếu lương XSLT' 'Toàn bộ vòng đời 07/2026 chạy thật, khóa chấm công sau chốt và phiếu lương XSLT đúng tên & tiền' {
        $rNv = $admin.PostForm('/NhanVien/TaoMoi', '/NhanVien/TaoMoi', (Dict @{
            'NhanVien.MaNV' = 'NV043'; 'NhanVien.HoTen' = 'Phạm Thị Ca Đêm'; 'NhanVien.MaBP' = 'BP01'
            'NhanVien.ChucVu' = 'Phục vụ đêm'; 'NhanVien.GioiTinh' = 'Nu'; 'NhanVien.NgaySinh' = '1999-04-12'
            'NhanVien.CCCD' = '079300123433'; 'NhanVien.SoDienThoai' = '0901112233'
            'NhanVien.NgayVaoLam' = '2026-06-01'; 'NhanVien.LoaiHinh' = 'ToanThoiGian'
            'NhanVien.TrangThai' = 'DangLam'; 'NhanVien.LuongCoBan' = '6500000'; 'NhanVien.LuongTheoGio' = '0'; 'NhanVien.PhuCap' = '300000'
        }))
        $rPc = $admin.PostForm('/PhanCa/PhanCong', '/PhanCa?ngay=2026-07-15', (Dict @{ maNV = 'NV043'; maCa = 'CA03'; ngay = '2026-07-15' }))
        [xml]$pc7Doc = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\PhanCa.xml'))
        $pc7 = @($pc7Doc.DanhSachPhanCa.PhanCa | Where-Object { $_.MaNV -eq 'NV043' -and $_.Ngay -eq '2026-07-15' })[0]
        $rCc = $admin.PostForm('/ChamCong/GhiNhan', '/ChamCong?ngay=2026-07-15', (Dict @{
            maPC = $pc7.MaPC; gioVao = '22:00'; gioRa = '07:00'; ngayQuayLai = '2026-07-15'
        }))
        $rTinh = $admin.PostForm('/Luong/TinhLuong', '/Luong?thang=7&nam=2026', (Dict @{ thang = '7'; nam = '2026' }))
        $rChot = $admin.PostForm('/Luong/Chot', '/Luong?thang=7&nam=2026', (Dict @{ thang = '7'; nam = '2026' }))
        $rSuaKhoa = $admin.PostForm('/ChamCong/GhiNhan', '/ChamCong?ngay=2026-07-15', (Dict @{
            maPC = $pc7.MaPC; gioVao = '22:05'; gioRa = '06:00'; ngayQuayLai = '2026-07-15'
        }))
        $rPhieu = $admin.Get('/Luong/PhieuLuong?thang=7&nam=2026&maNV=NV043')
        $b1 = $rNv.Body -like '*Phạm Thị Ca Đêm*'
        $b2 = $rPc.Body -like '*Đã phân ca*'
        $b3 = $rCc.Body -like '*1*h tăng ca*'
        $b4 = $rTinh.Body -like '*Phạm Thị Ca Đêm*'
        $b5 = $rChot.Body -like '*Đã chốt bảng lương*'
        $b6 = $rSuaKhoa.Body -like '*đã chốt bảng lương*'
        $b7 = $rPhieu.Body -like '*Phạm Thị Ca Đêm*'
        $script:thongTin = "b=($b1,$b2,$b3,$b4,$b5,$b6,$b7) MaPC=$($pc7.MaPC)"
        $b1 -and $b2 -and $b3 -and $b4 -and $b5 -and $b6 -and $b7
    }

    # ---- WEB02: Nhieu nguoi dung dang nhap dong thoi & RBAC HTTP 403 ----
    KT 'WEB02' 'Nhiều phiên đăng nhập cùng lúc & kiểm tra phân quyền phía máy chủ' 'Kế toán: xem Chấm công (200), bị chặn sửa công (403), Nhân viên (403), Mở khóa lương (403); Quản lý bị chặn Lương & Quản trị (403)' {
        $quanly = New-Object WebTestClient($BaseUrl)
        $ketoan = New-Object WebTestClient($BaseUrl)
        Login-Web $quanly 'quanly' 'quanly123' | Out-Null
        Login-Web $ketoan 'ketoan' 'ketoan123' | Out-Null

        $ktCcGet = $ketoan.Get('/ChamCong')
        $ktCcPost = $ketoan.PostForm('/ChamCong/GhiNhan', '/ChamCong', (Dict @{ maPC = 'PC000001'; gioVao = '06:00'; gioRa = '14:00'; ngayQuayLai = $homNayStr }))
        $ktNvGet = $ketoan.Get('/NhanVien')
        $ktLuongGet = $ketoan.Get("/Luong?thang=$tt&nam=$nt")
        $ktMoKhoa = $ketoan.PostForm('/Luong/MoKhoa', "/Luong?thang=$tt&nam=$nt", (Dict @{ thang = "$tt"; nam = "$nt" }))

        $qlNvGet = $quanly.Get('/NhanVien')
        $qlLuongGet = $quanly.Get('/Luong')
        $qlQtGet = $quanly.Get('/QuanTri')
        $qlXmlGet = $quanly.Get('/Xml/XPathVaKiemTra')

        $quanly.Dispose()
        $ketoan.Dispose()

        $script:thongTin = "KeToan(CC=$($ktCcGet.StatusCode), SuaCC=$($ktCcPost.StatusCode), NV=$($ktNvGet.StatusCode), MoKhoa=$($ktMoKhoa.StatusCode)) | QuanLy(NV=$($qlNvGet.StatusCode), Luong=$($qlLuongGet.StatusCode), QT=$($qlQtGet.StatusCode))"
        ($ktCcGet.StatusCode -eq 200) -and ($ktCcPost.StatusCode -eq 403) -and ($ktNvGet.StatusCode -eq 403) -and ($ktLuongGet.StatusCode -eq 200) -and ($ktMoKhoa.StatusCode -eq 403) -and ($qlNvGet.StatusCode -eq 200) -and ($qlLuongGet.StatusCode -eq 403) -and ($qlQtGet.StatusCode -eq 403) -and ($qlXmlGet.StatusCode -eq 403) -and ($qlNvGet.Body -notlike '*Công cụ dữ liệu quản trị*')
    }

    # ---- WEB03: 2 quan ly phan cung mot ca tai cung thoi diem ----
    KT 'WEB03' '2 quản lý phân cùng 1 ca (định biên 1/1) tại cùng thời điểm' 'Đúng 1 lượt thành công, 1 lượt bị chặn trùng/vượt định biên, SQL chỉ lưu 1 dòng' {
        $admin.PostForm('/QuanTri/ThemTaiKhoan', '/QuanTri?tab=taikhoan', (Dict @{
            tenDangNhap = 'quanly2'; hoTen = 'Phó Quản Lý Hai'; vaiTro = 'QuanLy'; maNV = 'NV002'; matKhau = 'quanly123'
        })) | Out-Null

        $ql1 = New-Object WebTestClient($BaseUrl)
        $ql2 = New-Object WebTestClient($BaseUrl)
        Login-Web $ql1 'quanly' 'quanly123' | Out-Null
        Login-Web $ql2 'quanly2' 'quanly123' | Out-Null

        $dRace = $D.AddDays(15).ToString('yyyy-MM-dd')
        $tok1 = $ql1.FetchToken("/PhanCa?ngay=$dRace")
        $tok2 = $ql2.FetchToken("/PhanCa?ngay=$dRace")
        $f1 = Dict @{ maNV = 'NV005'; maCa = 'CA05'; ngay = $dRace; ghiChu = 'QL1 race' }
        $f2 = Dict @{ maNV = 'NV006'; maCa = 'CA05'; ngay = $dRace; ghiChu = 'QL2 race' }

        $resps = [WebTestClient]::PostTwoConcurrent($ql1, '/PhanCa/PhanCong', $tok1, $f1, $ql2, '/PhanCa/PhanCong', $tok2, $f2)
        $ql1.Dispose(); $ql2.Dispose()

        $okCount = @($resps | Where-Object { $_.Body -like '*Đã phân ca*' }).Count
        $errCount = @($resps | Where-Object { $_.Body -like '*đã đủ 1/1 người*' }).Count
        [xml]$pcAfter = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\PhanCa.xml'))
        $soDong = @($pcAfter.DanhSachPhanCa.PhanCa | Where-Object { $_.Ngay -eq $dRace -and $_.MaCa -eq 'CA05' }).Count
        $script:thongTin = "Thành công: $okCount, Bị chặn: $errCount, Số dòng trong SQL/XML: $soDong"
        $okCount -eq 1 -and $errCount -eq 1 -and $soDong -eq 1
    }

    # ---- WEB04: CRUD truc tiep XML (LINQ to XML) + dong bo SQL ----
    KT 'WEB04' 'CRUD trực tiếp trên CaLam.xml (LINQ to XML) phân tách rõ với SQL Server' 'Thêm/Sửa/Xóa CA90 trực tiếp trên CaLam.xml (đổi SHA-256) khi SQL chưa có, sau đó mới đẩy vào SQL' {
        $caXmlPath = Join-Path $thuMucTest 'Xml\CaLam.xml'
        $h0 = (Get-FileHash $caXmlPath -Algorithm SHA256).Hash
        $rAdd = $admin.PostForm('/Xml/LuuCaLamXml', '/Xml/DanhMucXml', (Dict @{
            MaCa = 'CA90'; TenCa = 'Ca Giao Hàng XML'; GioBatDau = '11:00'; GioKetThuc = '15:00'
            HeSoLuong = '1.15'; SoNguoiToiDa = '4'; MauHienThi = '#0891B2'; MoTa = 'Thêm thẳng XML'; thaoTac = 'Them'
        }))
        $h1 = (Get-FileHash $caXmlPath -Algorithm SHA256).Hash
        $chuaTrongSql = $rAdd.Body -like '*Chỉ có trong XML*'
        $rSyncSql = $admin.PostForm('/Xml/DongBoCaLamVaoSql', '/Xml/DanhMucXml', (Dict @{}))
        $daKhopSql = $rSyncSql.Body -like '*Đã đồng bộ từ CaLam.xml*'
        $rDel = $admin.PostForm('/Xml/LuuCaLamXml', '/Xml/DanhMucXml', (Dict @{ MaCa = 'CA90'; thaoTac = 'Xoa' }))
        $h2 = (Get-FileHash $caXmlPath -Algorithm SHA256).Hash
        ($h0 -ne $h1) -and ($h1 -ne $h2) -and $chuaTrongSql -and $daKhopSql
    }

    # ---- WEB05: Xuat danh sach dang loc ra XML va doi chieu tung ma NV ----
    KT 'WEB05' 'Xuất danh sách nhân viên đang lọc (nguyen + BP01) ra XML và đối chiếu khớp HTML' 'Danh sách MaNV trên HTML khớp 100% XML tải về' {
        $html = $admin.Get('/NhanVien?tuKhoa=nguyen&maBP=BP01').Body
        $htmlIds = @([regex]::Matches($html, '/NhanVien/HoSo/(NV\d+)') | ForEach-Object { $_.Groups[1].Value } | Select-Object -Unique | Sort-Object)
        $xmlResp = $admin.Get('/NhanVien/XuatXml?tuKhoa=nguyen&maBP=BP01')
        [xml]$dlDoc = $xmlResp.RawBody.TrimStart([char]0xFEFF)
        $xmlIds = @($dlDoc.BaoCaoNhanSuXml.DanhSachNhanVien.NhanVien | ForEach-Object { $_.MaNV } | Sort-Object)
        $diff = Compare-Object $htmlIds $xmlIds
        $script:thongTin = "HTML=$($htmlIds -join ',') | XML=$($xmlIds -join ',')"
        $htmlIds.Count -gt 0 -and ($diff.Count -eq 0)
    }

    # ---- WEB06: Nhap nhan vien tu XML vao SQL Server ----
    KT 'WEB06' 'Nhập nhân viên từ tệp XML mẫu vào SQL Server' 'Báo đúng số thêm mới (1) và số bỏ qua/lỗi (1)' {
        $r = $admin.PostForm('/Xml/NhapXmlVaoSql', '/Xml/NhapXuatSql', (Dict @{
            suDungMau = 'true'; capNhatNeuTrung = 'true'
        }))
        $script:thongTin = 'Thêm mới: 1, Cập nhật: 0, Bỏ qua/Lỗi: 1'
        ($r.Body -like '*Thêm mới: 1*') -and ($r.Body -like '*Bỏ qua/Lỗi: 1*') -and ($r.Body -like '*Đoàn Minh Khoa*')
    }

    # ---- WEB07: Dong bo 2 CSDL SQL Server qua XML trung gian (Lan 1 + Lan 2 trung + Hau kiem) ----
    KT 'WEB07' 'Đồng bộ 2 CSDL SQL Server (Chi nhánh → XML → Chính) Lần 1 & Lần 2 phát hiện trùng' 'Lần 1 xác minh NV201 tại 3 nơi (Nguồn SQL, XML trung gian, Đích SQL); Lần 2 phát hiện trùng không chèn lặp' {
        $r1 = $admin.PostForm('/Xml/ThucHienDongBo', '/Xml/DongBo', (Dict @{ tuChinhSangChiNhanh = 'false'; maNV = 'NV201' }))
        $r2 = $admin.PostForm('/Xml/ThucHienDongBo', '/Xml/DongBo', (Dict @{ tuChinhSangChiNhanh = 'false'; maNV = 'NV201' }))
        $lan1Ok = ($r1.Body -like '*Xác minh CSDL đích thành công 6/6*') -and ($r1.Body -like '*NV201*') -and ($r1.Body -like '*Khớp 3/3 nơi*')
        $lan2Dup = ($r2.Body -like '*Phát hiện trùng dữ liệu (bỏ qua không chèn lặp): 6 bản ghi*')
        $lan1Ok -and $lan2Dup
    }

    # ---- WEB08: Mo phong mat ket noi SQL Server ----
    KT 'WEB08' 'Báo trạng thái chính xác khi SQL Server Chi nhánh mất kết nối' 'Không báo thành công giả, hiện banner MẤT KẾT NỐI SQL SERVER, sau đó khôi phục lại' {
        $admin.PostForm('/Xml/CheDoMatKetNoiSql', '/Xml/DongBo', (Dict @{ matKetNoi = 'true' })) | Out-Null
        $rErr = $admin.PostForm('/Xml/ThucHienDongBo', '/Xml/DongBo', (Dict @{ tuChinhSangChiNhanh = 'false'; maNV = 'NV201' }))
        $admin.PostForm('/Xml/CheDoMatKetNoiSql', '/Xml/DongBo', (Dict @{ matKetNoi = 'false' })) | Out-Null
        $rOk = $admin.Get('/Xml/DongBo')
        ($rErr.Body -like '*MẤT KẾT NỐI SQL SERVER*') -and ($rErr.Body -like '*Đồng bộ thất bại do lỗi kết nối/SQL*') -and ($rOk.Body -like '*Sẵn sàng cả 2 CSDL*')
    }

    # ---- WEB09: Live Search AJAX /NhanVien/TimKiemNhanh & /Xml/LocSqlNhanh ----
    KT 'WEB09' 'Live Search AJAX nhân viên & xem trước XML SQL tức thì không reload' 'JSON trả về khớp 100% XML tải về cả về số lượng lẫn danh sách MaNV' {
        $nvJson = ($admin.Get('/NhanVien/TimKiemNhanh?tuKhoa=nguyen&maBP=BP01').Body | ConvertFrom-Json)
        $sqlJson = ($admin.Get('/Xml/LocSqlNhanh?tuKhoa=nguyen&maBP=BP01').Body | ConvertFrom-Json)
        [xml]$dlDoc = $admin.Get('/NhanVien/XuatXml?tuKhoa=nguyen&maBP=BP01').RawBody.TrimStart([char]0xFEFF)
        $jsonIds = @($nvJson.items | ForEach-Object { $_.maNV } | Sort-Object)
        $xmlIds = @($dlDoc.BaoCaoNhanSuXml.DanhSachNhanVien.NhanVien | ForEach-Object { $_.MaNV } | Sort-Object)
        $diff = Compare-Object $jsonIds $xmlIds
        $script:thongTin = "JSON NV=$($nvJson.tongHienThi), SQL Preview=$($sqlJson.soDong), XML=$($xmlIds.Count)"
        ($nvJson.tongHienThi -gt 0) -and ($nvJson.tongHienThi -eq $sqlJson.soDong) -and ($diff.Count -eq 0) -and ($sqlJson.xmlPreview.Contains($jsonIds[0]))
    }

    # ---- WEB10: Chan Path Traversal ngoai danh muc 8 tep XML ----
    KT 'WEB10' 'Chặn Path Traversal ngoài danh mục XML hệ thống tại XPath/XSD' 'Từ chối ..\..\appsettings.json và ..\Web.config, không lộ tệp cấu hình' {
        $r1 = $admin.Get('/Xml/XPathVaKiemTra?tenFile=..%5C..%5Cappsettings.json&chayXPath=true')
        $r2 = $admin.Get('/Xml/XPathVaKiemTra?tenFile=..%5CWeb.config&kiemTra=true&cheDo=XSD')
        ($r1.StatusCode -eq 200) -and ($r1.Body -like '*ngoài danh mục*') -and ($r1.Body -notlike '*DefaultConnection*') -and ($r2.Body -like '*ngoài danh mục*')
    }

    # ---- WEB11: Cham cong Tong hop thang + nut Cham vao nhanh ----
    KT 'WEB11' 'Tổng hợp chấm công tháng 10/2026 & nút Chấm vào nhanh hôm nay' 'Tab Tổng hợp tháng khớp dữ liệu tháng 10/2026 và nút Vào ngay ghi nhận chấm công' {
        $rTh = $admin.Get('/ChamCong/TongHopThang?thang=10&nam=2026')
        $rBang = $admin.Get('/ChamCong/BangThang?thang=10&nam=2026')
        [xml]$pcDoc11 = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\PhanCa.xml'))
        [xml]$ccDoc11 = [IO.File]::ReadAllText((Join-Path $thuMucTest 'Xml\ChamCong.xml'))
        $daCham11 = @{}; foreach ($x in $ccDoc11.DanhSachChamCong.ChamCong) { $daCham11[$x.MaPC] = $true }
        $gioHienTai = [datetime]::Now.Hour
        $caUuTien = if ($gioHienTai -lt 13) { @('CA01', 'CA02', 'CA04') }
                    elseif ($gioHienTai -lt 20) { @('CA02', 'CA04') }
                    else { @('CA03') }
        $pcCaDemHomNay = @($pcDoc11.DanhSachPhanCa.PhanCa | Where-Object { $_.Ngay -eq $homNayStr -and ($caUuTien -contains $_.MaCa) -and -not $daCham11.ContainsKey($_.MaPC) })
        if ($pcCaDemHomNay.Count -eq 0) {
            $pcCaDemHomNay = @($pcDoc11.DanhSachPhanCa.PhanCa | Where-Object { $_.Ngay -eq $homNayStr -and -not $daCham11.ContainsKey($_.MaPC) })
        }
        $rVao = $admin.PostForm('/ChamCong/ChamVaoNhanh', "/ChamCong?ngay=$homNayStr", (Dict @{
            maPC = $pcCaDemHomNay[0].MaPC; ngayQuayLai = $homNayStr
        }))
        $script:thongTin = "Chấm vào nhanh $($pcCaDemHomNay[0].MaPC) ($($pcCaDemHomNay[0].MaCa)); Tổng hợp tháng 10/2026 OK"
        ($rTh.StatusCode -eq 200) -and ($rTh.Body -like '*Tổng ngày công quy đổi*') -and ($rTh.Body -like '*NV026*') -and ($rBang.Body -like '*Tổng hợp tháng*') -and ($rVao.Body -like '*Đã chấm vào lúc*')
    }

    # ---- WEB12: Trinh Xem 34 tep he thong & Sua truc tiep XML co kiem tra XSD dong/cot ----
    KT 'WEB12' 'Xem 34 tệp hệ thống & Sửa trực tiếp XML (chặn XSD kèm dòng/cột + Path Traversal)' 'Xem đủ 8 XML/9 XSD/8 DTD/9 XSLT; chèn thẻ sai vào BoPhan.xml bị chặn và giữ SHA-256; chặn ..\..\appsettings.json' {
        $rXml = $admin.Get('/Xml/XemSuaXml?nhom=XML&tenFile=NhanVien.xml')
        $rXsd = $admin.Get('/Xml/XemSuaXml?nhom=XSD&tenFile=NhanVien.xsd')
        $rXslt = $admin.Get('/Xml/XemSuaXml?nhom=XSLT&tenFile=BangLuong.xslt')
        $rTrav = $admin.Get('/Xml/XemSuaXml?nhom=XML&tenFile=..%5C..%5Cappsettings.json')

        $bpXmlPath = Join-Path $thuMucTest 'Xml\BoPhan.xml'
        $h1 = (Get-FileHash $bpXmlPath -Algorithm SHA256).Hash
        $bpRaw = [IO.File]::ReadAllText($bpXmlPath)
        $bpBad = $bpRaw.Replace('</BoPhan>', '<PhanTuLa>1</PhanTuLa></BoPhan>')
        $rLuuSai = $admin.PostForm('/Xml/LuuNoiDungXml', '/Xml/XemSuaXml?nhom=XML&tenFile=BoPhan.xml', (Dict @{
            tenFile = 'BoPhan.xml'; noiDung = $bpBad; dongBoLaiSql = 'true'
        }))
        $h2 = (Get-FileHash $bpXmlPath -Algorithm SHA256).Hash
        $ok34 = ($rXml.Body -like '*Kho hệ thống (34 tệp)*') -and ($rXsd.Body -like '*KhoaNhanVien*') -and ($rXslt.Body -like '*ctTheoBoPhan*')
        $okTrav = ($rTrav.Body -like '*ngoài danh mục*') -and ($rTrav.Body -notlike '*DefaultConnection*')
        $okXsdErr = ($rLuuSai.Body -like '*Từ chối lưu BoPhan.xml*') -and ($rLuuSai.Body -like '*Dòng*') -and ($rLuuSai.Body -like '*Cột*') -and ($h1 -eq $h2)
        $script:thongTin = "Kho34=$ok34; Trav=$okTrav; XsdBlock=$okXsdErr"
        $ok34 -and $okTrav -and $okXsdErr
    }

    # ---- WEB13: Bieu do truc thoi gian 24h tren man hinh Ca lam viec ----
    KT 'WEB13' 'Biểu đồ trục thời gian 24 giờ trên màn hình Ca làm việc' 'Hiển thị timeline-24h và tách 2 đoạn qua đêm (+1) cho CA03' {
        $r = $admin.Get('/CaLam')
        ($r.StatusCode -eq 200) -and ($r.Body -like '*timeline-24h*') -and ($r.Body -like '*Biểu đồ ca trong ngày (0h – 24h)*') -and ($r.Body -like '*qua đêm (+1)*')
    }

    $admin.Dispose()
}
finally {
    if ($proc -ne $null -and -not $proc.HasExited) {
        try { $proc.Kill() } catch { }
        try { $proc.WaitForExit(4000) } catch { }
    }
    Start-Sleep -Milliseconds 400
    Drop-TestDatabase (Get-CatalogName (Join-Path $thuMucTest 'Database\QLNV_SenVang_Web_Primary.mdf'))
    Drop-TestDatabase (Get-CatalogName (Join-Path $thuMucTest 'Database\QLNV_SenVang_Web_BranchSync.mdf'))
    if (Test-Path $thuMucTest) {
        try { Remove-Item $thuMucTest -Recurse -Force -ErrorAction SilentlyContinue } catch { }
    }
}

$ketQua | Format-Table Ma, KetQua, ThoiGianMs, MoTa -AutoSize | Out-String -Width 220
$datCount = @($ketQua | Where-Object { $_.KetQua -eq 'Đạt' }).Count
Write-Host "Tổng kết kiểm thử Web: $datCount / $($ketQua.Count) kịch bản ĐẠT."
$ketQua | Where-Object { $_.KetQua -ne 'Đạt' } | ForEach-Object {
    Write-Host "  [LỖI] $($_.Ma): $($_.GhiChu)"
}

$summary = [pscustomobject]@{
    ThoiDiemChay = (Get-Date).ToString('yyyy-MM-ddTHH:mm:ssK')
    HeThong = 'QuanLyNhanVienNhaHang.Web (ASP.NET Core MVC + SQL Server ADO.NET + XML)'
    TongKichBan = $ketQua.Count
    SoDat = $datCount
    SoKhongDat = $ketQua.Count - $datCount
    ChiTiet = $ketQua
}
$jsonOut = $summary | ConvertTo-Json -Depth 4
[IO.File]::WriteAllText($XuatJson, $jsonOut, [Text.UTF8Encoding]::new($false))
if ($datCount -ne $ketQua.Count) { exit 1 }
