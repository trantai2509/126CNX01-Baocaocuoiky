<?xml version="1.0" encoding="utf-8"?>
<!--
  LichPhanCa.xslt - LỊCH PHÂN CA theo ngày × ca (XSLT 1.0 → HTML).

  ĐẦU VÀO: PhanCa.xml (DanhSachPhanCa/PhanCa[@MaPC, @MaNV, @MaCa, @Ngay="yyyy-MM-dd"]).
  THAM SỐ: tuSo, denSo     khoảng ngày dạng số yyyyMMdd (vd 20261102, 20261108); lọc bằng
                           number(translate(@Ngay, '-', '')). Để trống: 7 ngày cuối cùng có trong file.
           tieuDe          tiêu đề in đậm (trống = "LỊCH PHÂN CA").
           thuMucDuLieu    URI file:/// của thư mục Data (có "/" cuối): tên nhân viên lấy từ
                           document(concat($thuMucDuLieu, 'NhanVien.xml')), danh mục ca từ CaLam.xml
                           (trống = tìm cạnh file đầu vào).
           tenNhaHang, diaChi, soDienThoai, ngayIn; homNay (yyyyMMdd, không bắt buộc) để tô dòng hôm nay.
  KHÓA TRÊN TÀI LIỆU PHỤ: key() luôn tra trong tài liệu chứa nút ngữ cảnh, nên muốn tra NhanVien.xml / CaLam.xml
  bằng khóa thì chuyển ngữ cảnh sang tài liệu đó bằng <xsl:for-each select="$docNhanVien"> (và quay về PhanCa.xml
  bằng <xsl:for-each select="$goc">).
  Mỗi dòng là một ngày (sinh bằng đệ quy NgayKeTiep), mỗi cột là một ca (tiêu đề tô màu MauHienThi của ca),
  ô liệt kê tên nhân viên được phân ca đó.
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:include href="KieuChung.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="no" doctype-system="about:legacy-compat"/>

  <xsl:param name="tuSo" select="''"/>
  <xsl:param name="denSo" select="''"/>
  <xsl:param name="maBP" select="''"/>
  <xsl:param name="tieuDe" select="''"/>
  <xsl:param name="thuMucDuLieu" select="''"/>
  <xsl:param name="tenNhaHang" select="''"/>
  <xsl:param name="diaChi" select="''"/>
  <xsl:param name="soDienThoai" select="''"/>
  <xsl:param name="ngayIn" select="''"/>
  <xsl:param name="homNay" select="''"/>

  <xsl:key name="nvTheoMa" match="NhanVien" use="@MaNV"/>
  <xsl:key name="caTheoMa" match="CaLam" use="@MaCa"/>
  <xsl:key name="pcTheoNgayCa" match="PhanCa" use="concat(@Ngay, '|', @MaCa)"/>
  <xsl:key name="pcTheoNgay" match="PhanCa" use="@Ngay"/>

  <xsl:variable name="goc" select="/"/>
  <xsl:variable name="docNhanVien" select="document(concat($thuMucDuLieu, 'NhanVien.xml'), /)"/>
  <xsl:variable name="docCaLam" select="document(concat($thuMucDuLieu, 'CaLam.xml'), /)"/>
  <xsl:variable name="dsCa" select="$docCaLam/DanhSachCaLam/CaLam"/>

  <!-- Khoảng ngày: tham số, hoặc 7 ngày kết thúc ở ngày lớn nhất trong file. -->
  <xsl:variable name="ngayCuoiFile">
    <xsl:for-each select="/DanhSachPhanCa/PhanCa">
      <xsl:sort select="number(translate(@Ngay, '-', ''))" data-type="number" order="descending"/>
      <xsl:if test="position() = 1"><xsl:value-of select="number(translate(@Ngay, '-', ''))"/></xsl:if>
    </xsl:for-each>
  </xsl:variable>
  <xsl:variable name="den">
    <xsl:choose>
      <xsl:when test="string(number($denSo)) != 'NaN'"><xsl:value-of select="number($denSo)"/></xsl:when>
      <xsl:otherwise><xsl:value-of select="$ngayCuoiFile"/></xsl:otherwise>
    </xsl:choose>
  </xsl:variable>
  <xsl:variable name="tu">
    <xsl:choose>
      <xsl:when test="string(number($tuSo)) != 'NaN'"><xsl:value-of select="number($tuSo)"/></xsl:when>
      <xsl:when test="string(number($den)) != 'NaN'">
        <xsl:call-template name="LuiNgay">
          <xsl:with-param name="so" select="number($den)"/>
          <xsl:with-param name="soNgay" select="6"/>
        </xsl:call-template>
      </xsl:when>
    </xsl:choose>
  </xsl:variable>
  <xsl:variable name="soTu" select="number($tu)"/>
  <xsl:variable name="soDen" select="number($den)"/>
  <xsl:variable name="coKhoang" select="$soTu = $soTu and $soDen = $soDen and $soTu &lt;= $soDen"/>
  <xsl:variable name="dsTrongKhoang"
      select="/DanhSachPhanCa/PhanCa[number(translate(@Ngay, '-', '')) &gt;= $soTu and number(translate(@Ngay, '-', '')) &lt;= $soDen]"/>
  <xsl:variable name="dsNhanVien" select="$docNhanVien/DanhSachNhanVien/NhanVien[string($maBP) = '' or @MaBP = $maBP]"/>
  <xsl:variable name="dsNVCoCa" select="$dsNhanVien[@MaNV = $dsTrongKhoang/@MaNV]"/>
  <xsl:variable name="dsNVChuaCa" select="$dsNhanVien[TrangThai = 'DangLam'][not(@MaNV = $dsTrongKhoang/@MaNV)]"/>

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta http-equiv="X-UA-Compatible" content="IE=edge"/>
        <meta charset="utf-8"/>
        <title>
          <xsl:choose>
            <xsl:when test="normalize-space($tieuDe) != ''"><xsl:value-of select="$tieuDe"/></xsl:when>
            <xsl:otherwise>Lịch phân ca</xsl:otherwise>
          </xsl:choose>
        </title>
        <xsl:call-template name="CssChung"/>
        <xsl:call-template name="CssLichPhanCa"/>
      </head>
      <body>
        <div class="trang rong">
          <xsl:call-template name="DauTrang">
            <xsl:with-param name="tenNhaHang" select="$tenNhaHang"/>
            <xsl:with-param name="diaChi" select="$diaChi"/>
            <xsl:with-param name="soDienThoai" select="$soDienThoai"/>
            <xsl:with-param name="ngayIn" select="$ngayIn"/>
            <xsl:with-param name="loaiChungTu" select="'Lịch phân ca'"/>
          </xsl:call-template>

          <h1 class="tieu-de">
            <xsl:choose>
              <xsl:when test="normalize-space($tieuDe) != ''"><xsl:value-of select="$tieuDe"/></xsl:when>
              <xsl:otherwise>LỊCH PHÂN CA</xsl:otherwise>
            </xsl:choose>
          </h1>

          <xsl:choose>
            <xsl:when test="$coKhoang">
              <div class="phu-de">
                <xsl:text>Từ </xsl:text>
                <xsl:call-template name="TenNgayDayDu"><xsl:with-param name="so" select="$soTu"/></xsl:call-template>
                <xsl:text> đến </xsl:text>
                <xsl:call-template name="TenNgayDayDu"><xsl:with-param name="so" select="$soDen"/></xsl:call-template>
              </div>

              <table class="o-so">
                <tr>
                  <td class="o"><div class="nhan-o">Lượt phân ca</div><div class="gia-tri"><xsl:value-of select="count($dsTrongKhoang)"/></div></td>
                  <td class="khe"></td>
                  <td class="o"><div class="nhan-o">Nhân viên có ca</div><div class="gia-tri"><xsl:value-of select="count($dsNVCoCa)"/></div></td>
                  <td class="khe"></td>
                  <td class="o"><div class="nhan-o">Đang làm, chưa có ca</div><div class="gia-tri"><xsl:value-of select="count($dsNVChuaCa)"/></div></td>
                  <td class="khe"></td>
                  <td class="o"><div class="nhan-o">Số ca làm việc</div><div class="gia-tri"><xsl:value-of select="count($dsCa)"/></div></td>
                </tr>
              </table>

              <table class="bang lich">
                <thead>
                  <tr>
                    <th class="c-ngay">Ngày</th>
                    <xsl:for-each select="$dsCa">
                      <xsl:sort select="@MaCa"/>
                      <th class="c-ca" style="background: {MauHienThi}; border-color: {MauHienThi};">
                        <div class="ten-ca"><xsl:value-of select="TenCa"/></div>
                        <div class="gio-ca">
                          <xsl:value-of select="concat(GioBatDau, ' – ', GioKetThuc)"/>
                          <xsl:if test="number(translate(GioKetThuc, ':', '')) &lt;= number(translate(GioBatDau, ':', ''))"> (hôm sau)</xsl:if>
                        </div>
                      </th>
                    </xsl:for-each>
                    <th class="c-tong">Tổng</th>
                  </tr>
                </thead>
                <tbody>
                  <xsl:call-template name="DongNgay">
                    <xsl:with-param name="so" select="$soTu"/>
                  </xsl:call-template>
                  <tr class="tong-cong">
                    <td>Tổng số lượt</td>
                    <xsl:for-each select="$dsCa">
                      <xsl:sort select="@MaCa"/>
                      <xsl:variable name="maCa" select="string(@MaCa)"/>
                      <td class="giua"><xsl:value-of select="count($dsTrongKhoang[@MaCa = $maCa])"/> lượt</td>
                    </xsl:for-each>
                    <td class="so"><xsl:value-of select="count($dsTrongKhoang)"/></td>
                  </tr>
                </tbody>
              </table>

              <xsl:if test="$dsNVChuaCa">
                <div class="chua-ca">
                  <b>Nhân viên đang làm chưa được phân ca trong khoảng này: </b>
                  <xsl:for-each select="$dsNVChuaCa">
                    <xsl:sort select="@MaNV"/>
                    <xsl:value-of select="concat(HoTen, ' (', @MaNV, ')')"/>
                    <xsl:if test="position() != last()">, </xsl:if>
                  </xsl:for-each>
                </div>
              </xsl:if>

              <xsl:call-template name="ChuKy">
                <xsl:with-param name="chucDanh1" select="'Người lập lịch'"/>
                <xsl:with-param name="chucDanh2" select="'Quản lý nhà hàng'"/>
                <xsl:with-param name="ngayIn" select="$ngayIn"/>
              </xsl:call-template>
            </xsl:when>
            <xsl:otherwise>
              <div class="thong-bao">Không có dữ liệu phân ca hoặc khoảng ngày không hợp lệ.</div>
            </xsl:otherwise>
          </xsl:choose>

          <xsl:call-template name="ChanTrang">
            <xsl:with-param name="nguon" select="'PhanCa.xml, NhanVien.xml, CaLam.xml'"/>
          </xsl:call-template>
        </div>
      </body>
    </html>
  </xsl:template>

  <!-- Một dòng cho mỗi ngày từ $so đến $soDen (đệ quy, tối đa 366 dòng). Ngữ cảnh: gốc PhanCa.xml. -->
  <xsl:template name="DongNgay">
    <xsl:param name="so"/>
    <xsl:param name="dem" select="0"/>
    <xsl:if test="$so &lt;= $soDen and $dem &lt; 366">
      <xsl:variable name="chuoi">
        <xsl:call-template name="ChuoiNgayXml"><xsl:with-param name="so" select="$so"/></xsl:call-template>
      </xsl:variable>
      <xsl:variable name="thu">
        <xsl:call-template name="ThuTrongTuan"><xsl:with-param name="so" select="$so"/></xsl:call-template>
      </xsl:variable>
      <xsl:variable name="laHomNay" select="string($so) = string($homNay)"/>
      <tr>
        <xsl:attribute name="class">
          <xsl:if test="$dem mod 2 = 1">chan</xsl:if>
          <xsl:if test="number($thu) = 0 or number($thu) = 6"> cuoi-tuan</xsl:if>
          <xsl:if test="$laHomNay"> hom-nay</xsl:if>
        </xsl:attribute>
        <td class="c-ngay">
          <div class="ten-thu"><xsl:call-template name="TenThu"><xsl:with-param name="thu" select="$thu"/></xsl:call-template></div>
          <div class="ngay-so"><xsl:call-template name="NgayTuSo"><xsl:with-param name="so" select="$so"/></xsl:call-template></div>
          <xsl:if test="$laHomNay"><span class="nhan nhan-cam">Hôm nay</span></xsl:if>
        </td>
        <xsl:for-each select="$dsCa">
          <xsl:sort select="@MaCa"/>
          <xsl:variable name="maCa" select="string(@MaCa)"/>
          <td class="o-ca">
            <xsl:call-template name="OCa">
              <xsl:with-param name="ngay" select="string($chuoi)"/>
              <xsl:with-param name="maCa" select="$maCa"/>
            </xsl:call-template>
          </td>
        </xsl:for-each>
        <td class="so dam">
          <xsl:for-each select="$goc"><xsl:value-of select="count(key('pcTheoNgay', string($chuoi)))"/></xsl:for-each>
        </td>
      </tr>
      <xsl:variable name="ke">
        <xsl:call-template name="NgayKeTiep"><xsl:with-param name="so" select="$so"/></xsl:call-template>
      </xsl:variable>
      <xsl:call-template name="DongNgay">
        <xsl:with-param name="so" select="number($ke)"/>
        <xsl:with-param name="dem" select="$dem + 1"/>
      </xsl:call-template>
    </xsl:if>
  </xsl:template>

  <!-- Ô của một ca trong một ngày: số người / tối đa và danh sách tên (tra NhanVien.xml bằng khóa). -->
  <xsl:template name="OCa">
    <xsl:param name="ngay"/>
    <xsl:param name="maCa"/>
    <xsl:for-each select="$docCaLam">
      <xsl:variable name="ca" select="key('caTheoMa', $maCa)"/>
      <xsl:variable name="mau" select="string($ca/MauHienThi)"/>
      <xsl:variable name="toiDa" select="number($ca/SoNguoiToiDa)"/>
      <xsl:for-each select="$goc">
        <xsl:variable name="dsPC" select="key('pcTheoNgayCa', concat($ngay, '|', $maCa))"/>
        <xsl:choose>
          <xsl:when test="$dsPC">
            <div>
              <xsl:attribute name="class">dem-ca<xsl:if test="$toiDa = $toiDa and count($dsPC) &gt; $toiDa"> vuot</xsl:if></xsl:attribute>
              <xsl:value-of select="count($dsPC)"/>
              <xsl:if test="$toiDa = $toiDa"><xsl:value-of select="concat('/', $toiDa)"/></xsl:if>
              <xsl:text> người</xsl:text>
            </div>
            <xsl:for-each select="$dsPC">
              <xsl:sort select="@MaNV"/>
              <xsl:variable name="maNV" select="string(@MaNV)"/>
              <xsl:for-each select="$docNhanVien">
                <xsl:variable name="nv" select="key('nvTheoMa', $maNV)"/>
                <span class="nv" style="border-left-color: {$mau};" title="{concat($maNV, ' · ', $nv/ChucVu)}">
                  <xsl:choose>
                    <xsl:when test="$nv"><xsl:value-of select="$nv/HoTen"/></xsl:when>
                    <xsl:otherwise><xsl:value-of select="$maNV"/></xsl:otherwise>
                  </xsl:choose>
                </span>
              </xsl:for-each>
            </xsl:for-each>
          </xsl:when>
          <xsl:otherwise><span class="mo">—</span></xsl:otherwise>
        </xsl:choose>
      </xsl:for-each>
    </xsl:for-each>
  </xsl:template>

  <!-- Lùi soNgay ngày từ một ngày yyyyMMdd. -->
  <xsl:template name="LuiNgay">
    <xsl:param name="so"/>
    <xsl:param name="soNgay"/>
    <xsl:choose>
      <xsl:when test="$soNgay &gt; 0">
        <xsl:variable name="truoc">
          <xsl:call-template name="NgayTruoc"><xsl:with-param name="so" select="$so"/></xsl:call-template>
        </xsl:variable>
        <xsl:call-template name="LuiNgay">
          <xsl:with-param name="so" select="number($truoc)"/>
          <xsl:with-param name="soNgay" select="$soNgay - 1"/>
        </xsl:call-template>
      </xsl:when>
      <xsl:otherwise><xsl:value-of select="$so"/></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- "Thứ 2, 02/11/2026". -->
  <xsl:template name="TenNgayDayDu">
    <xsl:param name="so"/>
    <xsl:call-template name="TenThu">
      <xsl:with-param name="thu"><xsl:call-template name="ThuTrongTuan"><xsl:with-param name="so" select="$so"/></xsl:call-template></xsl:with-param>
    </xsl:call-template>
    <xsl:text>, </xsl:text>
    <xsl:call-template name="NgayTuSo"><xsl:with-param name="so" select="$so"/></xsl:call-template>
  </xsl:template>

  <xsl:template name="CssLichPhanCa">
    <style type="text/css">
      @page { size: A4 landscape; margin: 10mm; }
      table.o-so td.o { width: 25%; }
      table.lich { table-layout: fixed; }
      table.lich th.c-ngay { width: 112px; }
      table.lich th.c-tong { width: 64px; }
      table.lich th.c-ca { padding: 7px 6px; }
      .ten-ca { font-size: 13px; font-weight: 700; }
      .gio-ca { font-size: 11px; font-weight: 400; opacity: 0.92; }
      table.lich td { vertical-align: top; padding: 6px 6px; }
      table.lich td.c-ngay { background: #F8FAFC; }
      table.lich tr.cuoi-tuan td.c-ngay { background: #FFF7ED; }
      table.lich tr.cuoi-tuan td.c-ngay .ten-thu { color: #C2410C; }
      table.lich tr.hom-nay td { background: #FFFBEB; }
      table.lich tr.hom-nay td.c-ngay { box-shadow: inset 4px 0 0 #EA580C; }
      table.lich td.so { vertical-align: middle; font-size: 15px; }
      table.lich tr.tong-cong td { vertical-align: middle; }
      .ten-thu { font-weight: 700; color: #0F172A; }
      .ngay-so { color: #475569; font-size: 12px; margin-bottom: 3px; }
      .dem-ca { font-size: 10.5px; color: #64748B; margin-bottom: 3px; }
      .dem-ca.vuot { color: #B91C1C; font-weight: 700; }
      .nv { display: inline-block; margin: 0 3px 3px 0; padding: 1px 6px; background: #FFFFFF; border: 1px solid #E2E8F0;
            border-left: 3px solid #94A3B8; border-radius: 3px; font-size: 11.5px; line-height: 17px; white-space: nowrap; }
      .chua-ca { margin-top: 10px; padding: 8px 12px; background: #F8FAFC; border-left: 4px solid #94A3B8; color: #334155; font-size: 12px; }
      @media print {
        .nv { font-size: 10px; line-height: 14px; padding: 0 4px; margin: 0 2px 2px 0; }
        table.lich td { padding: 4px 4px; }
      }
    </style>
  </xsl:template>

</xsl:stylesheet>
