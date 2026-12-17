<?xml version="1.0" encoding="utf-8"?>
<!--
  DanhSachNhanVien.xslt - DANH SÁCH NHÂN VIÊN nhóm theo bộ phận (XSLT 1.0 → HTML).

  ĐẦU VÀO: NhanVien.xml (DanhSachNhanVien/NhanVien[@MaNV, @MaBP]).
  THAM SỐ: maBP           '' = mọi bộ phận, khác rỗng = chỉ bộ phận đó.
           thuMucDuLieu   URI file:/// của thư mục Data, có dấu "/" cuối; tên bộ phận và trưởng bộ phận đọc bằng
                          document(concat($thuMucDuLieu, 'BoPhan.xml')). Để trống thì BoPhan.xml được tìm cạnh file
                          XML đầu vào (đối số thứ hai của document() là gốc tài liệu đầu vào).
           tenNhaHang, diaChi, soDienThoai, ngayIn.
  Nhóm Muenchian theo @MaBP (sắp theo mã bộ phận), trong nhóm sắp theo mã nhân viên; ngày dd/MM/yyyy cắt bằng substring.
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:include href="KieuChung.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="no" doctype-system="about:legacy-compat"/>

  <xsl:param name="maBP" select="''"/>
  <xsl:param name="thuMucDuLieu" select="''"/>
  <xsl:param name="tenNhaHang" select="''"/>
  <xsl:param name="diaChi" select="''"/>
  <xsl:param name="soDienThoai" select="''"/>
  <xsl:param name="ngayIn" select="''"/>

  <xsl:key name="nvTheoBoPhan" match="NhanVien" use="@MaBP"/>
  <xsl:key name="nvTheoMa" match="NhanVien" use="@MaNV"/>

  <xsl:variable name="dsBoPhan" select="document(concat($thuMucDuLieu, 'BoPhan.xml'), /)/DanhSachBoPhan/BoPhan"/>
  <xsl:variable name="dsNV" select="/DanhSachNhanVien/NhanVien[string($maBP) = '' or @MaBP = $maBP]"/>
  <xsl:variable name="dsDauNhom" select="$dsNV[generate-id() = generate-id(key('nvTheoBoPhan', @MaBP)[1])]"/>
  <xsl:variable name="soCot" select="10"/>

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta http-equiv="X-UA-Compatible" content="IE=edge"/>
        <meta charset="utf-8"/>
        <title>Danh sách nhân viên</title>
        <xsl:call-template name="CssChung"/>
        <style type="text/css">
          table.o-so td.o { width: 20%; }
          table.ds-nv { font-size: 12.5px; }
          table.ds-nv td.ten { font-weight: 600; white-space: nowrap; }
          table.ds-nv tr.nhom td { padding: 7px 8px; }
          .nhom-phu { font-weight: 400; color: #C2410C; }
          @media print { table.ds-nv { font-size: 11px; } table.ds-nv td { padding: 4px 5px; } }
        </style>
      </head>
      <body>
        <div class="trang rong">
          <xsl:call-template name="DauTrang">
            <xsl:with-param name="tenNhaHang" select="$tenNhaHang"/>
            <xsl:with-param name="diaChi" select="$diaChi"/>
            <xsl:with-param name="soDienThoai" select="$soDienThoai"/>
            <xsl:with-param name="ngayIn" select="$ngayIn"/>
            <xsl:with-param name="loaiChungTu" select="'Danh sách nhân viên'"/>
          </xsl:call-template>

          <h1 class="tieu-de">DANH SÁCH NHÂN VIÊN</h1>
          <div class="phu-de">
            <xsl:choose>
              <xsl:when test="string($maBP) != ''">
                <xsl:text>Bộ phận: </xsl:text>
                <b><xsl:value-of select="$dsBoPhan[@MaBP = $maBP]/TenBoPhan"/></b>
                <xsl:value-of select="concat(' (', $maBP, ')')"/>
              </xsl:when>
              <xsl:otherwise>Tất cả bộ phận</xsl:otherwise>
            </xsl:choose>
            <xsl:value-of select="concat(' · ', count($dsNV), ' nhân viên')"/>
          </div>

          <table class="o-so">
            <tr>
              <td class="o"><div class="nhan-o">Tổng số nhân viên</div><div class="gia-tri"><xsl:value-of select="count($dsNV)"/></div></td>
              <td class="khe"></td>
              <td class="o"><div class="nhan-o">Đang làm</div><div class="gia-tri"><xsl:value-of select="count($dsNV[TrangThai = 'DangLam'])"/></div></td>
              <td class="khe"></td>
              <td class="o"><div class="nhan-o">Tạm nghỉ</div><div class="gia-tri"><xsl:value-of select="count($dsNV[TrangThai = 'TamNghi'])"/></div></td>
              <td class="khe"></td>
              <td class="o"><div class="nhan-o">Đã nghỉ việc</div><div class="gia-tri"><xsl:value-of select="count($dsNV[TrangThai = 'DaNghiViec'])"/></div></td>
              <td class="khe"></td>
              <td class="o">
                <div class="nhan-o">Toàn / bán thời gian</div>
                <div class="gia-tri"><xsl:value-of select="concat(count($dsNV[LoaiHinh = 'ToanThoiGian']), ' / ', count($dsNV[LoaiHinh = 'BanThoiGian']))"/></div>
              </td>
            </tr>
          </table>

          <table class="bang ds-nv">
            <thead>
              <tr>
                <th style="width: 38px">STT</th>
                <th style="width: 62px">Mã NV</th>
                <th>Họ và tên</th>
                <th style="width: 64px">Giới tính</th>
                <th style="width: 86px">Ngày sinh</th>
                <th style="width: 100px">Điện thoại</th>
                <th>Chức vụ</th>
                <th style="width: 108px">Loại hình</th>
                <th style="width: 92px">Ngày vào làm</th>
                <th style="width: 104px">Trạng thái</th>
              </tr>
            </thead>
            <tbody>
              <xsl:choose>
                <xsl:when test="$dsNV">
                  <xsl:for-each select="$dsDauNhom">
                    <xsl:sort select="@MaBP"/>
                    <xsl:variable name="ma" select="string(@MaBP)"/>
                    <xsl:variable name="nhom" select="key('nvTheoBoPhan', $ma)"/>
                    <xsl:variable name="bp" select="$dsBoPhan[@MaBP = $ma]"/>
                    <!-- key() tra trong tài liệu của nút ngữ cảnh (NhanVien.xml), giá trị khóa lấy từ BoPhan.xml. -->
                    <xsl:variable name="truong" select="key('nvTheoMa', string($bp/TruongBoPhan))"/>
                    <tr class="nhom">
                      <td colspan="{$soCot}">
                        <xsl:number value="position()" format="I"/>
                        <xsl:text>. </xsl:text>
                        <xsl:choose>
                          <xsl:when test="$bp"><xsl:value-of select="$bp/TenBoPhan"/></xsl:when>
                          <xsl:otherwise>Bộ phận không xác định</xsl:otherwise>
                        </xsl:choose>
                        <xsl:value-of select="concat(' (', $ma, ')')"/>
                        <span class="nhom-phu">
                          <xsl:value-of select="concat(' · ', count($nhom), ' nhân viên')"/>
                          <xsl:if test="$truong"><xsl:value-of select="concat(' · Trưởng bộ phận: ', $truong/HoTen)"/></xsl:if>
                        </span>
                      </td>
                    </tr>
                    <xsl:for-each select="$nhom">
                      <xsl:sort select="@MaNV"/>
                      <tr>
                        <xsl:if test="position() mod 2 = 0"><xsl:attribute name="class">chan</xsl:attribute></xsl:if>
                        <td class="giua"><xsl:value-of select="position()"/></td>
                        <td class="giua"><xsl:value-of select="@MaNV"/></td>
                        <td class="ten"><xsl:value-of select="HoTen"/></td>
                        <td class="giua"><xsl:call-template name="TenGioiTinh"><xsl:with-param name="ma" select="GioiTinh"/></xsl:call-template></td>
                        <td class="giua"><xsl:call-template name="Ngay"><xsl:with-param name="giaTri" select="NgaySinh"/></xsl:call-template></td>
                        <td class="giua"><xsl:value-of select="SoDienThoai"/></td>
                        <td><xsl:value-of select="ChucVu"/></td>
                        <td><xsl:call-template name="TenLoaiHinh"><xsl:with-param name="ma" select="LoaiHinh"/></xsl:call-template></td>
                        <td class="giua"><xsl:call-template name="Ngay"><xsl:with-param name="giaTri" select="NgayVaoLam"/></xsl:call-template></td>
                        <td class="giua"><xsl:call-template name="NhanTrangThaiNhanVien"><xsl:with-param name="ma" select="TrangThai"/></xsl:call-template></td>
                      </tr>
                    </xsl:for-each>
                  </xsl:for-each>
                  <tr class="tong-cong">
                    <td colspan="{$soCot}">
                      <xsl:value-of select="concat('TỔNG CỘNG: ', count($dsNV), ' nhân viên thuộc ', count($dsDauNhom), ' bộ phận')"/>
                      <span class="nhom-phu">
                        <xsl:value-of select="concat(' · Đang làm ', count($dsNV[TrangThai = 'DangLam']),
                                                     ' · Tạm nghỉ ', count($dsNV[TrangThai = 'TamNghi']),
                                                     ' · Đã nghỉ việc ', count($dsNV[TrangThai = 'DaNghiViec']))"/>
                      </span>
                    </td>
                  </tr>
                </xsl:when>
                <xsl:otherwise>
                  <tr class="trong"><td colspan="{$soCot}">Không có nhân viên nào.</td></tr>
                </xsl:otherwise>
              </xsl:choose>
            </tbody>
          </table>

          <xsl:call-template name="ChuKy">
            <xsl:with-param name="chucDanh1" select="'Người lập danh sách'"/>
            <xsl:with-param name="chucDanh2" select="'Quản lý nhà hàng'"/>
            <xsl:with-param name="ngayIn" select="$ngayIn"/>
          </xsl:call-template>

          <xsl:call-template name="ChanTrang">
            <xsl:with-param name="nguon" select="'NhanVien.xml, BoPhan.xml'"/>
          </xsl:call-template>
        </div>
      </body>
    </html>
  </xsl:template>

</xsl:stylesheet>
