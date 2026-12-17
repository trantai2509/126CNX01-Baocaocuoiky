<?xml version="1.0" encoding="utf-8"?>
<!--
  BangChamCong.xslt - BẢNG CHẤM CÔNG THÁNG dạng ma trận nhân viên × ngày (XSLT 1.0 → HTML, khổ ngang).

  ĐẦU VÀO: XML trung gian do BaoCaoBUS.XuatBangChamCongThang dựng từ ChamCongBUS.LayBangChamCongThang
           (giá trị số theo InvariantCulture):
    <BangChamCong Thang="10" Nam="2026" SoNgay="31" MaBP="" TenBoPhan="" SoNhanVien="32" HomNay="2026-11-03">
      <Ngay So="1" Thu="T5" CuoiTuan="false" HomNay="false"/>          ← một phần tử cho mỗi ngày 1..SoNgay
      …
      <NhanVien Ma="NV001" HoTen="…" BoPhan="Quản lý" NgayCong="24.5" DiMuon="2" Nghi="1" TangCa="3.5">
        <O So="1">X</O> <O So="2"></O> <O So="3">X/M</O> …             ← ký hiệu từng ngày (DongBangChamCong.KyHieu)
      </NhanVien>
      …
    </BangChamCong>
    Ký hiệu: X đúng giờ, M đi muộn, S về sớm, MS muộn và sớm, P nghỉ có phép, K nghỉ không phép,
             ? ca đã qua chưa chấm, - ca chưa tới, rỗng = không có ca, nhiều ca trong ngày nối bằng "/".
    MaBP/TenBoPhan rỗng = tất cả bộ phận. Thứ: CN, T2 … T7; CuoiTuan = Thứ 7 hoặc Chủ nhật.
  THAM SỐ: tenNhaHang, diaChi, soDienThoai, ngayIn.
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:include href="KieuChung.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="no" doctype-system="about:legacy-compat"/>

  <xsl:param name="tenNhaHang" select="''"/>
  <xsl:param name="diaChi" select="''"/>
  <xsl:param name="soDienThoai" select="''"/>
  <xsl:param name="ngayIn" select="''"/>

  <xsl:key name="ngayTheoSo" match="Ngay" use="@So"/>
  <xsl:key name="oTheoNgay" match="O" use="@So"/>
  <xsl:key name="nvTheoBoPhan" match="NhanVien" use="@BoPhan"/>

  <xsl:variable name="goc" select="/BangChamCong"/>
  <xsl:variable name="ky" select="concat(format-number($goc/@Thang, '00'), '/', $goc/@Nam)"/>
  <xsl:variable name="dsNgay" select="$goc/Ngay"/>
  <xsl:variable name="dsNV" select="$goc/NhanVien"/>
  <xsl:variable name="soCot" select="count($dsNgay) + 7"/>
  <xsl:variable name="dsDauNhom" select="$dsNV[generate-id() = generate-id(key('nvTheoBoPhan', @BoPhan)[1])]"/>

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta http-equiv="X-UA-Compatible" content="IE=edge"/>
        <meta charset="utf-8"/>
        <title><xsl:value-of select="concat('Bảng chấm công tháng ', $ky)"/></title>
        <xsl:call-template name="CssChung"/>
        <xsl:call-template name="CssChamCong"/>
      </head>
      <body>
        <div class="trang rong">
          <xsl:call-template name="DauTrang">
            <xsl:with-param name="tenNhaHang" select="$tenNhaHang"/>
            <xsl:with-param name="diaChi" select="$diaChi"/>
            <xsl:with-param name="soDienThoai" select="$soDienThoai"/>
            <xsl:with-param name="ngayIn" select="$ngayIn"/>
            <xsl:with-param name="loaiChungTu" select="'Bảng chấm công'"/>
          </xsl:call-template>

          <h1 class="tieu-de">BẢNG CHẤM CÔNG THÁNG <xsl:value-of select="$ky"/></h1>
          <div class="phu-de">
            <xsl:choose>
              <xsl:when test="normalize-space($goc/@MaBP) != ''">
                <xsl:text>Bộ phận: </xsl:text><b><xsl:value-of select="$goc/@TenBoPhan"/></b>
                <xsl:value-of select="concat(' (', $goc/@MaBP, ')')"/>
              </xsl:when>
              <xsl:otherwise>Tất cả bộ phận</xsl:otherwise>
            </xsl:choose>
            <xsl:value-of select="concat(' · ', count($dsNV), ' nhân viên · Từ 01/', $ky, ' đến ', format-number($goc/@SoNgay, '00'), '/', $ky)"/>
          </div>

          <table class="o-so">
            <tr>
              <td class="o"><div class="nhan-o">Nhân viên</div><div class="gia-tri"><xsl:value-of select="count($dsNV)"/></div></td>
              <td class="khe"></td>
              <td class="o"><div class="nhan-o">Tổng ngày công</div><div class="gia-tri"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="sum($dsNV/@NgayCong)"/></xsl:call-template></div></td>
              <td class="khe"></td>
              <td class="o"><div class="nhan-o">Lượt đi muộn</div><div class="gia-tri"><xsl:value-of select="sum($dsNV/@DiMuon)"/></div></td>
              <td class="khe"></td>
              <td class="o"><div class="nhan-o">Ngày nghỉ</div><div class="gia-tri"><xsl:value-of select="sum($dsNV/@Nghi)"/></div></td>
              <td class="khe"></td>
              <td class="o"><div class="nhan-o">Giờ tăng ca</div><div class="gia-tri"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="sum($dsNV/@TangCa)"/></xsl:call-template></div></td>
            </tr>
          </table>

          <xsl:choose>
            <xsl:when test="$dsNV">
              <xsl:call-template name="MaTran"/>
            </xsl:when>
            <xsl:otherwise>
              <div class="thong-bao">Không có nhân viên nào trong bảng chấm công tháng <xsl:value-of select="$ky"/>.</div>
            </xsl:otherwise>
          </xsl:choose>

          <xsl:call-template name="ChuGiai"/>

          <xsl:call-template name="ChuKy">
            <xsl:with-param name="chucDanh1" select="'Người lập bảng'"/>
            <xsl:with-param name="chucDanh2" select="'Kế toán'"/>
            <xsl:with-param name="chucDanh3" select="'Quản lý nhà hàng'"/>
            <xsl:with-param name="ngayIn" select="$ngayIn"/>
          </xsl:call-template>

          <xsl:call-template name="ChanTrang">
            <xsl:with-param name="nguon" select="'PhanCa.xml, ChamCong.xml (tổng hợp qua ChamCongBUS)'"/>
          </xsl:call-template>
        </div>
      </body>
    </html>
  </xsl:template>

  <!-- ============================== MA TRẬN ============================== -->

  <xsl:template name="MaTran">
    <table class="bang cham-cong">
      <thead>
        <tr>
          <th rowspan="2" class="c-stt">STT</th>
          <th rowspan="2" class="c-ma">Mã NV</th>
          <th rowspan="2" class="c-ten">Họ và tên</th>
          <xsl:for-each select="$dsNgay">
            <th>
              <xsl:attribute name="class">
                <xsl:text>c-ngay</xsl:text>
                <xsl:if test="@CuoiTuan = 'true'"> cuoi-tuan</xsl:if>
                <xsl:if test="@HomNay = 'true'"> hom-nay</xsl:if>
              </xsl:attribute>
              <xsl:value-of select="@So"/>
            </th>
          </xsl:for-each>
          <th rowspan="2" class="c-tong">Ngày<br/>công</th>
          <th rowspan="2" class="c-tong">Đi<br/>muộn</th>
          <th rowspan="2" class="c-tong">Nghỉ</th>
          <th rowspan="2" class="c-tong">Giờ<br/>TC</th>
        </tr>
        <tr>
          <xsl:for-each select="$dsNgay">
            <th>
              <xsl:attribute name="class">
                <xsl:text>thu</xsl:text>
                <xsl:if test="@CuoiTuan = 'true'"> cuoi-tuan</xsl:if>
                <xsl:if test="@HomNay = 'true'"> hom-nay</xsl:if>
              </xsl:attribute>
              <xsl:value-of select="@Thu"/>
            </th>
          </xsl:for-each>
        </tr>
      </thead>
      <tbody>
        <xsl:for-each select="$dsDauNhom">
          <xsl:variable name="nhom" select="key('nvTheoBoPhan', @BoPhan)"/>
          <xsl:if test="count($dsDauNhom) &gt; 1">
            <tr class="nhom">
              <td colspan="{$soCot}">
                <xsl:value-of select="concat(@BoPhan, ' · ', count($nhom), ' nhân viên')"/>
              </td>
            </tr>
          </xsl:if>
          <xsl:for-each select="$nhom">
            <tr>
              <xsl:if test="position() mod 2 = 0"><xsl:attribute name="class">chan</xsl:attribute></xsl:if>
              <td class="giua"><xsl:value-of select="position()"/></td>
              <td class="giua"><xsl:value-of select="@Ma"/></td>
              <td class="ten"><xsl:value-of select="@HoTen"/></td>
              <xsl:for-each select="O">
                <xsl:variable name="kh" select="normalize-space(.)"/>
                <td>
                  <xsl:attribute name="class">
                    <xsl:text>o</xsl:text>
                    <xsl:if test="key('ngayTheoSo', @So)/@CuoiTuan = 'true'"> cuoi-tuan</xsl:if>
                  </xsl:attribute>
                  <xsl:if test="$kh != ''">
                    <span>
                      <xsl:attribute name="class">
                        <xsl:text>kh </xsl:text>
                        <xsl:call-template name="LopKyHieu"><xsl:with-param name="kh" select="$kh"/></xsl:call-template>
                      </xsl:attribute>
                      <xsl:value-of select="$kh"/>
                    </span>
                  </xsl:if>
                </td>
              </xsl:for-each>
              <td class="so dam"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="@NgayCong"/></xsl:call-template></td>
              <td>
                <xsl:attribute name="class">so<xsl:if test="number(@DiMuon) = 0"> mo</xsl:if></xsl:attribute>
                <xsl:value-of select="@DiMuon"/>
              </td>
              <td>
                <xsl:attribute name="class">so<xsl:if test="number(@Nghi) = 0"> mo</xsl:if></xsl:attribute>
                <xsl:value-of select="@Nghi"/>
              </td>
              <td>
                <xsl:attribute name="class">so<xsl:if test="number(@TangCa) = 0"> mo</xsl:if></xsl:attribute>
                <xsl:call-template name="SoLe"><xsl:with-param name="so" select="@TangCa"/></xsl:call-template>
              </td>
            </tr>
          </xsl:for-each>
        </xsl:for-each>
        <!-- Dòng cuối: số người đi làm từng ngày (ô có X, M, S hoặc MS) và tổng các cột tổng hợp. -->
        <tr class="tong-cong">
          <td colspan="3">Số người đi làm</td>
          <xsl:for-each select="$dsNgay">
            <td>
              <xsl:attribute name="class">giua<xsl:if test="@CuoiTuan = 'true'"> cuoi-tuan</xsl:if></xsl:attribute>
              <xsl:value-of select="count(key('oTheoNgay', @So)[contains(., 'X') or contains(., 'M') or contains(., 'S')])"/>
            </td>
          </xsl:for-each>
          <td class="so"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="sum($dsNV/@NgayCong)"/></xsl:call-template></td>
          <td class="so"><xsl:value-of select="sum($dsNV/@DiMuon)"/></td>
          <td class="so"><xsl:value-of select="sum($dsNV/@Nghi)"/></td>
          <td class="so"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="sum($dsNV/@TangCa)"/></xsl:call-template></td>
        </tr>
      </tbody>
    </table>
  </xsl:template>

  <!-- Lớp CSS tô màu theo ký hiệu; ô nhiều ca ("X/M", "X/?"...) tô theo ký hiệu đáng chú ý nhất. -->
  <xsl:template name="LopKyHieu">
    <xsl:param name="kh"/>
    <xsl:choose>
      <xsl:when test="$kh = 'X'">kh-x</xsl:when>
      <xsl:when test="$kh = 'M'">kh-m</xsl:when>
      <xsl:when test="$kh = 'S'">kh-s</xsl:when>
      <xsl:when test="$kh = 'MS'">kh-ms</xsl:when>
      <xsl:when test="$kh = 'P'">kh-p</xsl:when>
      <xsl:when test="$kh = 'K'">kh-k</xsl:when>
      <xsl:when test="$kh = '?'">kh-hoi</xsl:when>
      <xsl:when test="$kh = '-'">kh-chua</xsl:when>
      <xsl:when test="contains($kh, 'K')">kh-k</xsl:when>
      <xsl:when test="contains($kh, '?')">kh-hoi</xsl:when>
      <xsl:when test="contains($kh, 'M') and contains($kh, 'S')">kh-ms</xsl:when>
      <xsl:when test="contains($kh, 'M')">kh-m</xsl:when>
      <xsl:when test="contains($kh, 'S')">kh-s</xsl:when>
      <xsl:when test="contains($kh, 'P')">kh-p</xsl:when>
      <xsl:when test="contains($kh, 'X')">kh-x</xsl:when>
      <xsl:otherwise>kh-chua</xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="ChuGiai">
    <table class="chu-giai">
      <tr>
        <td><span class="kh kh-x">X</span> Đi làm đúng giờ</td>
        <td><span class="kh kh-m">M</span> Đi muộn</td>
        <td><span class="kh kh-s">S</span> Về sớm</td>
        <td><span class="kh kh-ms">MS</span> Đi muộn và về sớm</td>
        <td><span class="kh kh-p">P</span> Nghỉ có phép</td>
      </tr>
      <tr>
        <td><span class="kh kh-k">K</span> Nghỉ không phép</td>
        <td><span class="kh kh-hoi">?</span> Ca đã qua, chưa chấm công</td>
        <td><span class="kh kh-chua">-</span> Ca chưa tới</td>
        <td><span class="mau-cuoi-tuan"></span> Thứ 7, Chủ nhật</td>
        <td class="mo">Ô trống: không có ca · "X/M": nhiều ca trong ngày</td>
      </tr>
    </table>
  </xsl:template>

  <xsl:template name="CssChamCong">
    <style type="text/css">
      @page { size: A4 landscape; margin: 8mm; }
      table.o-so td.o { width: 20%; }
      table.cham-cong { font-size: 11px; }
      table.cham-cong th { padding: 4px 1px; font-size: 11px; line-height: 1.2; }
      table.cham-cong th.c-stt { width: 26px; }
      table.cham-cong th.c-ma { width: 44px; }
      table.cham-cong th.c-ten { width: 150px; }
      table.cham-cong th.c-ngay { width: 23px; }
      table.cham-cong th.c-tong { width: 38px; }
      table.cham-cong th.thu { background: #F97316; border-color: #EA580C; font-weight: 400; font-size: 10px; }
      table.cham-cong th.cuoi-tuan { background: #9A3412; border-color: #7C2D12; }
      table.cham-cong th.hom-nay { background: #0F172A; border-color: #0F172A; }
      table.cham-cong td { padding: 3px 3px; }
      table.cham-cong td.o { text-align: center; padding: 2px 1px; }
      table.bang.cham-cong td.cuoi-tuan { background: #E2E8F0; }
      table.bang.cham-cong tr.tong-cong td.cuoi-tuan { background: #FED7AA; }
      table.cham-cong td.ten { white-space: nowrap; }
      table.cham-cong tr.nhom td { padding: 5px 6px; }

      .kh { display: inline-block; min-width: 15px; padding: 0 2px; line-height: 16px; border-radius: 3px;
            font-weight: 700; font-size: 10px; text-align: center; white-space: nowrap; }
      .kh-x { background: #DCFCE7; color: #166534; }
      .kh-m { background: #FEF3C7; color: #92400E; }
      .kh-s { background: #CCFBF1; color: #115E59; }
      .kh-ms { background: #FFEDD5; color: #C2410C; }
      .kh-p { background: #DBEAFE; color: #1E40AF; }
      .kh-k { background: #FEE2E2; color: #B91C1C; }
      .kh-hoi { background: #EDE9FE; color: #5B21B6; }
      .kh-chua { background: transparent; color: #94A3B8; font-weight: 400; }

      table.chu-giai { margin-top: 12px; font-size: 12px; color: #334155; }
      table.chu-giai td { padding: 3px 18px 3px 0; white-space: nowrap; }
      table.chu-giai .kh { margin-right: 4px; }
      .mau-cuoi-tuan { display: inline-block; width: 15px; height: 13px; background: #E2E8F0; border: 1px solid #CBD5E1; vertical-align: -2px; margin-right: 4px; }
      @media print {
        table.cham-cong { font-size: 9.5px; }
        table.cham-cong th { font-size: 9.5px; padding: 3px 1px; }
        table.cham-cong td { padding: 2px 2px; }
        .kh { font-size: 9px; line-height: 14px; min-width: 13px; }
      }
    </style>
  </xsl:template>

</xsl:stylesheet>
