<?xml version="1.0" encoding="utf-8"?>
<!--
  BangLuong.xslt - BẢNG LƯƠNG THÁNG nhóm theo bộ phận (XSLT 1.0 → HTML, khổ ngang).

  ĐẦU VÀO: Luong.xml hoặc bản sao làm giàu của một tháng do BaoCaoBUS tạo (xem chú thích trong PhieuLuong.xslt);
           nếu có thuộc tính BangLuong/@BangChuTong (tổng thực lĩnh bằng chữ) thì in thêm dòng "Bằng chữ".
  THAM SỐ: thang, nam (trống = bảng lương cuối cùng trong file), tenNhaHang, diaChi, soDienThoai, ngayIn.

  NHÓM MUENCHIAN: khóa "ctTheoBoPhan" gom ChiTietLuong theo kỳ + TenBoPhan (Luong.xml chứa nhiều tháng nên khóa
  phải có cả tháng/năm). Mỗi nhóm: dòng tiêu đề bộ phận, các dòng nhân viên, dòng cộng bộ phận; cuối bảng là
  dòng TỔNG CỘNG. Cột "Phụ cấp" = PhuCap + PhuCapCaDem, "Thưởng" = ThuongChuyenCan + ThuongKhac,
  "Khấu trừ" = TongKhauTru.
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:include href="KieuChung.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="no" doctype-system="about:legacy-compat"/>

  <xsl:param name="thang" select="''"/>
  <xsl:param name="nam" select="''"/>
  <xsl:param name="tenNhaHang" select="''"/>
  <xsl:param name="diaChi" select="''"/>
  <xsl:param name="soDienThoai" select="''"/>
  <xsl:param name="ngayIn" select="''"/>

  <xsl:key name="ctTheoBoPhan" match="ChiTietLuong" use="concat(../@Nam, '-', ../@Thang, '|', TenBoPhan)"/>

  <xsl:variable name="coKy" select="string($thang) != '' and string($nam) != ''"/>
  <xsl:variable name="bang"
      select="(//BangLuong[$coKy and number(@Thang) = number($thang) and number(@Nam) = number($nam)]
               | (//BangLuong[not($coKy)])[last()])[1]"/>
  <xsl:variable name="khoaKy" select="concat($bang/@Nam, '-', $bang/@Thang, '|')"/>
  <xsl:variable name="dsCT" select="$bang/ChiTietLuong"/>
  <xsl:variable name="dsDauNhom" select="$dsCT[generate-id() = generate-id(key('ctTheoBoPhan', concat($khoaKy, TenBoPhan))[1])]"/>
  <xsl:variable name="ky">
    <xsl:choose>
      <xsl:when test="$bang"><xsl:value-of select="concat(format-number($bang/@Thang, '00'), '/', $bang/@Nam)"/></xsl:when>
      <xsl:when test="$coKy"><xsl:value-of select="concat(format-number($thang, '00'), '/', $nam)"/></xsl:when>
    </xsl:choose>
  </xsl:variable>
  <xsl:variable name="soCot" select="12"/>

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta http-equiv="X-UA-Compatible" content="IE=edge"/>
        <meta charset="utf-8"/>
        <title><xsl:value-of select="concat('Bảng lương tháng ', $ky)"/></title>
        <xsl:call-template name="CssChung"/>
        <xsl:call-template name="CssBangLuong"/>
      </head>
      <body>
        <div class="trang rong">
          <xsl:call-template name="DauTrang">
            <xsl:with-param name="tenNhaHang" select="$tenNhaHang"/>
            <xsl:with-param name="diaChi" select="$diaChi"/>
            <xsl:with-param name="soDienThoai" select="$soDienThoai"/>
            <xsl:with-param name="ngayIn" select="$ngayIn"/>
            <xsl:with-param name="loaiChungTu" select="'Bảng lương'"/>
          </xsl:call-template>

          <h1 class="tieu-de">BẢNG LƯƠNG<xsl:if test="$ky != ''"> THÁNG <xsl:value-of select="$ky"/></xsl:if></h1>

          <xsl:choose>
            <xsl:when test="$bang">
              <xsl:call-template name="DongTrangThai"/>
              <xsl:call-template name="TongQuan"/>
              <xsl:call-template name="BangChiTiet"/>
              <xsl:if test="normalize-space($bang/@BangChuTong) != ''">
                <div class="bang-chu-tong">
                  <xsl:text>Tổng số tiền thực lĩnh (bằng chữ): </xsl:text>
                  <i><xsl:value-of select="$bang/@BangChuTong"/></i>
                </div>
              </xsl:if>
              <xsl:call-template name="ChuKy">
                <xsl:with-param name="chucDanh1" select="'Người lập biểu'"/>
                <xsl:with-param name="chucDanh2" select="'Kế toán'"/>
                <xsl:with-param name="chucDanh3" select="'Quản lý nhà hàng'"/>
                <xsl:with-param name="ngayIn" select="$ngayIn"/>
              </xsl:call-template>
            </xsl:when>
            <xsl:otherwise>
              <div class="thong-bao">
                <xsl:text>Chưa có bảng lương</xsl:text>
                <xsl:if test="$ky != ''"> tháng <xsl:value-of select="$ky"/></xsl:if>
                <xsl:text>. Hãy tính lương trước.</xsl:text>
              </div>
            </xsl:otherwise>
          </xsl:choose>

          <xsl:call-template name="ChanTrang">
            <xsl:with-param name="nguon" select="'Luong.xml'"/>
          </xsl:call-template>
        </div>
      </body>
    </html>
  </xsl:template>

  <!-- Dòng trạng thái: Tạm tính / Đã chốt ngày … bởi … / Đã thanh toán. -->
  <xsl:template name="DongTrangThai">
    <div class="phu-de trang-thai">
      <xsl:call-template name="NhanTrangThaiBangLuong">
        <xsl:with-param name="ma" select="$bang/@TrangThai"/>
      </xsl:call-template>
      <xsl:choose>
        <xsl:when test="$bang/@TrangThai = 'TamTinh'">
          <xsl:text> Tính lương lúc </xsl:text>
          <xsl:call-template name="NgayGio"><xsl:with-param name="giaTri" select="$bang/NgayTinh"/></xsl:call-template>
          <xsl:text> · số liệu có thể thay đổi cho đến khi bảng lương được chốt.</xsl:text>
        </xsl:when>
        <xsl:otherwise>
          <xsl:text> Đã chốt ngày </xsl:text>
          <b><xsl:call-template name="NgayGio"><xsl:with-param name="giaTri" select="$bang/NgayChot"/></xsl:call-template></b>
          <xsl:if test="normalize-space($bang/NguoiChot) != ''">
            <xsl:text> bởi </xsl:text><b><xsl:value-of select="$bang/NguoiChot"/></b>
          </xsl:if>
          <xsl:if test="$bang/@TrangThai = 'DaThanhToan'"> · Đã thanh toán cho nhân viên</xsl:if>
        </xsl:otherwise>
      </xsl:choose>
    </div>
  </xsl:template>

  <xsl:template name="TongQuan">
    <table class="o-so">
      <tr>
        <td class="o">
          <div class="nhan-o">Số nhân viên</div>
          <div class="gia-tri"><xsl:value-of select="count($dsCT)"/></div>
        </td>
        <td class="khe"></td>
        <td class="o">
          <div class="nhan-o">Tổng thu nhập</div>
          <div class="gia-tri"><xsl:call-template name="Tien"><xsl:with-param name="so" select="sum($dsCT/TongThuNhap)"/></xsl:call-template> đ</div>
        </td>
        <td class="khe"></td>
        <td class="o">
          <div class="nhan-o">Tổng khấu trừ</div>
          <div class="gia-tri"><xsl:call-template name="Tien"><xsl:with-param name="so" select="sum($dsCT/TongKhauTru)"/></xsl:call-template> đ</div>
        </td>
        <td class="khe"></td>
        <td class="o o-nhan-manh">
          <div class="nhan-o">Tổng thực lĩnh</div>
          <div class="gia-tri"><xsl:call-template name="Tien"><xsl:with-param name="so" select="sum($dsCT/ThucLinh)"/></xsl:call-template> đ</div>
        </td>
      </tr>
    </table>
  </xsl:template>

  <xsl:template name="BangChiTiet">
    <table class="bang bang-luong">
      <colgroup>
        <col style="width: 38px"/><col style="width: 62px"/><col/><col style="width: 66px"/><col style="width: 56px"/>
        <col style="width: 104px"/><col style="width: 92px"/><col style="width: 100px"/><col style="width: 88px"/>
        <col style="width: 96px"/><col style="width: 112px"/><col style="width: 104px"/>
      </colgroup>
      <thead>
        <tr>
          <th>STT</th>
          <th>Mã NV</th>
          <th>Họ và tên</th>
          <th>Ngày công</th>
          <th>Giờ TC</th>
          <th>Lương ngày công</th>
          <th>Tăng ca</th>
          <th>Phụ cấp<br/>(+ ca đêm)</th>
          <th>Thưởng</th>
          <th>Khấu trừ</th>
          <th>Thực lĩnh</th>
          <th>Ký nhận</th>
        </tr>
      </thead>
      <tbody>
        <xsl:choose>
          <xsl:when test="$dsCT">
            <xsl:for-each select="$dsDauNhom">
              <xsl:sort select="TenBoPhan" lang="vi"/>
              <xsl:variable name="nhom" select="key('ctTheoBoPhan', concat($khoaKy, TenBoPhan))"/>
              <tr class="nhom">
                <td colspan="{$soCot}">
                  <xsl:number value="position()" format="I"/>
                  <xsl:value-of select="concat('. Bộ phận ', TenBoPhan)"/>
                  <span class="nhom-phu"><xsl:value-of select="concat(' · ', count($nhom), ' nhân viên')"/></span>
                </td>
              </tr>
              <xsl:apply-templates select="$nhom" mode="dong">
                <xsl:sort select="@MaNV"/>
              </xsl:apply-templates>
              <xsl:call-template name="DongCong">
                <xsl:with-param name="ds" select="$nhom"/>
                <xsl:with-param name="nhan" select="concat('Cộng bộ phận ', TenBoPhan)"/>
                <xsl:with-param name="lop" select="'cong-nhom'"/>
              </xsl:call-template>
            </xsl:for-each>
            <xsl:call-template name="DongCong">
              <xsl:with-param name="ds" select="$dsCT"/>
              <xsl:with-param name="nhan" select="concat('TỔNG CỘNG (', count($dsCT), ' nhân viên)')"/>
              <xsl:with-param name="lop" select="'tong-cong'"/>
            </xsl:call-template>
          </xsl:when>
          <xsl:otherwise>
            <tr class="trong"><td colspan="{$soCot}">Bảng lương tháng <xsl:value-of select="$ky"/> chưa có nhân viên nào.</td></tr>
          </xsl:otherwise>
        </xsl:choose>
      </tbody>
    </table>
  </xsl:template>

  <xsl:template match="ChiTietLuong" mode="dong">
    <tr>
      <xsl:if test="position() mod 2 = 0"><xsl:attribute name="class">chan</xsl:attribute></xsl:if>
      <td class="giua"><xsl:value-of select="position()"/></td>
      <td class="giua"><xsl:value-of select="@MaNV"/></td>
      <td class="ten"><xsl:value-of select="HoTen"/></td>
      <td class="so"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="NgayCong"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="SoGioTangCa"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="LuongNgayCong"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="TienTangCa"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="number(PhuCap) + number(PhuCapCaDem)"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="number(ThuongChuyenCan) + number(ThuongKhac)"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="TongKhauTru"/></xsl:call-template></td>
      <td class="so tl"><xsl:call-template name="Tien"><xsl:with-param name="so" select="ThucLinh"/></xsl:call-template></td>
      <td class="ky"></td>
    </tr>
  </xsl:template>

  <!-- Dòng cộng của một tập ChiTietLuong (cộng bộ phận hoặc tổng cộng). -->
  <xsl:template name="DongCong">
    <xsl:param name="ds"/>
    <xsl:param name="nhan"/>
    <xsl:param name="lop"/>
    <tr class="{$lop}">
      <td colspan="3"><xsl:value-of select="$nhan"/></td>
      <td class="so"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="sum($ds/NgayCong)"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="sum($ds/SoGioTangCa)"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="sum($ds/LuongNgayCong)"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="sum($ds/TienTangCa)"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="sum($ds/PhuCap) + sum($ds/PhuCapCaDem)"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="sum($ds/ThuongChuyenCan) + sum($ds/ThuongKhac)"/></xsl:call-template></td>
      <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="sum($ds/TongKhauTru)"/></xsl:call-template></td>
      <td class="so tl"><xsl:call-template name="Tien"><xsl:with-param name="so" select="sum($ds/ThucLinh)"/></xsl:call-template></td>
      <td></td>
    </tr>
  </xsl:template>

  <xsl:template name="CssBangLuong">
    <style type="text/css">
      @page { size: A4 landscape; margin: 10mm; }
      .trang-thai .nhan { vertical-align: 1px; margin-right: 2px; }
      table.o-so td.o { width: 25%; }
      table.o-so td.o.o-nhan-manh { background: #FFF7ED; }
      table.o-so td.o.o-nhan-manh .gia-tri { color: #C2410C; }
      table.bang-luong { font-size: 12.5px; table-layout: fixed; }
      table.bang-luong th { font-size: 12px; padding: 6px 4px; line-height: 1.25; }
      table.bang-luong td { padding: 5px 5px; }
      table.bang-luong td.ten { overflow: hidden; white-space: nowrap; }
      table.bang-luong td.tl { font-weight: 700; color: #9A3412; }
      table.bang-luong tr.nhom td { padding: 6px 8px; }
      .nhom-phu { font-weight: 400; color: #C2410C; }
      table.bang-luong tr.cong-nhom td { border-bottom: 2px solid #E2E8F0; }
      .bang-chu-tong { margin-top: 10px; padding: 8px 12px; background: #FFF7ED; border-left: 4px solid #EA580C; color: #7C2D12; }
      @media print {
        table.bang-luong { font-size: 11px; }
        table.bang-luong th { font-size: 10.5px; padding: 4px 3px; }
        table.bang-luong td { padding: 4px 4px; height: 22px; }
      }
    </style>
  </xsl:template>

</xsl:stylesheet>
