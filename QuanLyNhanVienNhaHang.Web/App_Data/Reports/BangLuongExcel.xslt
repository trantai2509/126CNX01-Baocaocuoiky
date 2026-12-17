<?xml version="1.0" encoding="utf-8"?>
<!--
  BangLuongExcel.xslt - Bảng lương tháng → Excel 2003 XML (SpreadsheetML), mở trực tiếp bằng Excel.

  ĐẦU VÀO: Luong.xml hoặc bản sao làm giàu của một tháng do BaoCaoBUS tạo (xem PhieuLuong.xslt).
  THAM SỐ: thang, nam (trống = bảng lương cuối cùng trong file), tenNhaHang, ngayIn.
  KẾT QUẢ: <?mso-application progid="Excel.Sheet"?> + Workbook gồm Styles và MỘT Worksheet "Bang luong MM-yyyy"
           (tên không dấu, ≤ 31 ký tự). Dòng 1 tiêu đề, dòng 2 thông tin, dòng 3 tiêu đề cột (cố định khi cuộn),
           mỗi nhân viên một dòng (sắp theo bộ phận rồi mã NV), dòng cuối TỔNG CỘNG dùng công thức
           ss:Formula="=SUM(R[-n]C:R[-1]C)" với n = số nhân viên. Số liệu ghi dạng Number, định dạng "#,##0".
-->
<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns="urn:schemas-microsoft-com:office:spreadsheet"
    xmlns:o="urn:schemas-microsoft-com:office:office"
    xmlns:x="urn:schemas-microsoft-com:office:excel"
    xmlns:ss="urn:schemas-microsoft-com:office:spreadsheet"
    xmlns:html="http://www.w3.org/TR/REC-html40">

  <xsl:output method="xml" encoding="utf-8" indent="yes"/>

  <xsl:param name="thang" select="''"/>
  <xsl:param name="nam" select="''"/>
  <xsl:param name="tenNhaHang" select="''"/>
  <xsl:param name="ngayIn" select="''"/>

  <xsl:variable name="coKy" select="string($thang) != '' and string($nam) != ''"/>
  <xsl:variable name="bang"
      select="(//BangLuong[$coKy and number(@Thang) = number($thang) and number(@Nam) = number($nam)]
               | (//BangLuong[not($coKy)])[last()])[1]"/>
  <xsl:variable name="dsCT" select="$bang/ChiTietLuong"/>
  <xsl:variable name="n" select="count($dsCT)"/>
  <xsl:variable name="ky" select="concat(format-number($bang/@Thang, '00'), '/', $bang/@Nam)"/>
  <xsl:variable name="tenSheet">
    <xsl:choose>
      <xsl:when test="$bang"><xsl:value-of select="concat('Bang luong ', format-number($bang/@Thang, '00'), '-', $bang/@Nam)"/></xsl:when>
      <xsl:otherwise>Bang luong</xsl:otherwise>
    </xsl:choose>
  </xsl:variable>
  <xsl:variable name="tenTrangThai">
    <xsl:choose>
      <xsl:when test="$bang/@TrangThai = 'TamTinh'">Tạm tính</xsl:when>
      <xsl:when test="$bang/@TrangThai = 'DaChot'">Đã chốt</xsl:when>
      <xsl:when test="$bang/@TrangThai = 'DaThanhToan'">Đã thanh toán</xsl:when>
      <xsl:otherwise><xsl:value-of select="$bang/@TrangThai"/></xsl:otherwise>
    </xsl:choose>
  </xsl:variable>
  <!-- Tổng số cột (để trộn ô tiêu đề). -->
  <xsl:variable name="soCot" select="25"/>

  <xsl:template match="/">
    <xsl:processing-instruction name="mso-application">progid="Excel.Sheet"</xsl:processing-instruction>
    <Workbook>
      <DocumentProperties xmlns="urn:schemas-microsoft-com:office:office">
        <Title><xsl:value-of select="concat('Bảng lương tháng ', $ky)"/></Title>
        <Author>Hệ thống quản lý nhân viên nhà hàng</Author>
        <Company><xsl:value-of select="$tenNhaHang"/></Company>
      </DocumentProperties>
      <ExcelWorkbook xmlns="urn:schemas-microsoft-com:office:excel">
        <ProtectStructure>False</ProtectStructure>
        <ProtectWindows>False</ProtectWindows>
      </ExcelWorkbook>
      <xsl:call-template name="KieuExcel"/>
      <Worksheet ss:Name="{$tenSheet}">
        <Table x:FullColumns="1" x:FullRows="1" ss:DefaultRowHeight="16">
          <Column ss:Width="32"/>   <!-- STT -->
          <Column ss:Width="50"/>   <!-- Mã NV -->
          <Column ss:Width="150"/>  <!-- Họ tên -->
          <Column ss:Width="80"/>   <!-- Bộ phận -->
          <Column ss:Width="86"/>   <!-- Loại hình -->
          <Column ss:Width="56"/>   <!-- Ngày công -->
          <Column ss:Width="56"/>   <!-- Giờ làm -->
          <Column ss:Width="50"/>   <!-- Giờ TC -->
          <Column ss:Width="50"/>   <!-- Đi muộn -->
          <Column ss:Width="50"/>   <!-- Nghỉ có phép -->
          <Column ss:Width="56"/>   <!-- Nghỉ không phép -->
          <Column ss:Width="86"/>   <!-- Lương ngày công -->
          <Column ss:Width="76"/>   <!-- Tăng ca -->
          <Column ss:Width="76"/>   <!-- Phụ cấp -->
          <Column ss:Width="76"/>   <!-- Phụ cấp ca đêm -->
          <Column ss:Width="70"/>   <!-- Thưởng chuyên cần -->
          <Column ss:Width="70"/>   <!-- Thưởng khác -->
          <Column ss:Width="90"/>   <!-- Tổng thu nhập -->
          <Column ss:Width="66"/>   <!-- Phạt đi muộn -->
          <Column ss:Width="66"/>   <!-- Phạt nghỉ KP -->
          <Column ss:Width="76"/>   <!-- Bảo hiểm -->
          <Column ss:Width="70"/>   <!-- Khấu trừ khác -->
          <Column ss:Width="82"/>   <!-- Tổng khấu trừ -->
          <Column ss:Width="92"/>   <!-- Thực lĩnh -->
          <Column ss:Width="160"/>  <!-- Ghi chú -->

          <Row ss:Height="24">
            <Cell ss:MergeAcross="{$soCot - 1}" ss:StyleID="TieuDe">
              <Data ss:Type="String"><xsl:value-of select="concat('BẢNG LƯƠNG THÁNG ', $ky)"/></Data>
            </Cell>
          </Row>
          <Row>
            <Cell ss:MergeAcross="{$soCot - 1}" ss:StyleID="PhuDe">
              <Data ss:Type="String">
                <xsl:value-of select="concat($tenNhaHang, ' · Trạng thái: ', $tenTrangThai, ' · Số nhân viên: ', $n)"/>
                <xsl:if test="normalize-space($ngayIn) != ''"><xsl:value-of select="concat(' · Ngày xuất: ', $ngayIn)"/></xsl:if>
              </Data>
            </Cell>
          </Row>
          <Row ss:Height="34">
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'STT'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Mã NV'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Họ và tên'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Bộ phận'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Loại hình'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Ngày công'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Giờ làm'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Giờ tăng ca'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Đi muộn (lần)'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Nghỉ có phép'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Nghỉ không phép'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Lương ngày công'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Tăng ca'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Phụ cấp'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Phụ cấp ca đêm'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Thưởng chuyên cần'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Thưởng khác'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Tổng thu nhập'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Phạt đi muộn'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Phạt nghỉ không phép'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Bảo hiểm'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Khấu trừ khác'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Tổng khấu trừ'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Thực lĩnh'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Ghi chú'"/></xsl:call-template>
          </Row>

          <xsl:for-each select="$dsCT">
            <xsl:sort select="TenBoPhan" lang="vi"/>
            <xsl:sort select="@MaNV"/>
            <Row>
              <Cell ss:StyleID="Giua"><Data ss:Type="Number"><xsl:value-of select="position()"/></Data></Cell>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="@MaNV"/><xsl:with-param name="kieu" select="'Giua'"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="HoTen"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="TenBoPhan"/></xsl:call-template>
              <xsl:call-template name="O_Chu">
                <xsl:with-param name="chu">
                  <xsl:choose>
                    <xsl:when test="LoaiHinh = 'BanThoiGian'">Bán thời gian</xsl:when>
                    <xsl:otherwise>Toàn thời gian</xsl:otherwise>
                  </xsl:choose>
                </xsl:with-param>
              </xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="NgayCong"/><xsl:with-param name="kieu" select="'SoLe'"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="SoGioLam"/><xsl:with-param name="kieu" select="'SoLe'"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="SoGioTangCa"/><xsl:with-param name="kieu" select="'SoLe'"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="SoLanDiMuon"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="SoNgayNghiCoPhep"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="SoNgayNghiKhongPhep"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="LuongNgayCong"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="TienTangCa"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="PhuCap"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="PhuCapCaDem"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="ThuongChuyenCan"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="ThuongKhac"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="TongThuNhap"/><xsl:with-param name="kieu" select="'TienDam'"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="PhatDiMuon"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="PhatNghiKhongPhep"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="BaoHiem"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="KhauTruKhac"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="TongKhauTru"/><xsl:with-param name="kieu" select="'TienDam'"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="ThucLinh"/><xsl:with-param name="kieu" select="'ThucLinh'"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="GhiChu"/></xsl:call-template>
            </Row>
          </xsl:for-each>

          <!-- Dòng tổng: ô A..E trộn, các cột số dùng công thức SUM trên n dòng phía trên. -->
          <Row ss:Height="20">
            <Cell ss:MergeAcross="4" ss:StyleID="TongChu">
              <Data ss:Type="String"><xsl:value-of select="concat('TỔNG CỘNG (', $n, ' nhân viên)')"/></Data>
            </Cell>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/NgayCong"/><xsl:with-param name="kieu" select="'TongSoLe'"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/SoGioLam"/><xsl:with-param name="kieu" select="'TongSoLe'"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/SoGioTangCa"/><xsl:with-param name="kieu" select="'TongSoLe'"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/SoLanDiMuon"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/SoNgayNghiCoPhep"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/SoNgayNghiKhongPhep"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/LuongNgayCong"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/TienTangCa"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/PhuCap"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/PhuCapCaDem"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/ThuongChuyenCan"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/ThuongKhac"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/TongThuNhap"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/PhatDiMuon"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/PhatNghiKhongPhep"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/BaoHiem"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/KhauTruKhac"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/TongKhauTru"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsCT/ThucLinh"/></xsl:call-template>
            <Cell ss:StyleID="TongChu"/>
          </Row>
        </Table>
        <xsl:call-template name="TuyChonSheet"/>
      </Worksheet>
    </Workbook>
  </xsl:template>

  <!-- ============================== Ô ============================== -->

  <xsl:template name="O_Dau">
    <xsl:param name="chu"/>
    <Cell ss:StyleID="Dau"><Data ss:Type="String"><xsl:value-of select="$chu"/></Data></Cell>
  </xsl:template>

  <xsl:template name="O_Chu">
    <xsl:param name="chu"/>
    <xsl:param name="kieu" select="'Chu'"/>
    <Cell ss:StyleID="{$kieu}"><Data ss:Type="String"><xsl:value-of select="$chu"/></Data></Cell>
  </xsl:template>

  <!-- Ô số: giá trị không phải số được ghi 0 để Excel không báo lỗi khi mở. -->
  <xsl:template name="O_So">
    <xsl:param name="so"/>
    <xsl:param name="kieu" select="'Tien'"/>
    <Cell ss:StyleID="{$kieu}">
      <Data ss:Type="Number">
        <xsl:choose>
          <xsl:when test="number($so) = number($so)"><xsl:value-of select="number($so)"/></xsl:when>
          <xsl:otherwise>0</xsl:otherwise>
        </xsl:choose>
      </Data>
    </Cell>
  </xsl:template>

  <!-- Ô tổng: công thức =SUM(R[-n]C:R[-1]C) + giá trị tính sẵn (Excel tự tính lại khi mở). -->
  <xsl:template name="O_Tong">
    <xsl:param name="ds"/>
    <xsl:param name="kieu" select="'TongTien'"/>
    <xsl:choose>
      <xsl:when test="$n &gt; 0">
        <Cell ss:StyleID="{$kieu}" ss:Formula="{concat('=SUM(R[-', $n, ']C:R[-1]C)')}">
          <Data ss:Type="Number"><xsl:value-of select="format-number(sum($ds), '0.####')"/></Data>
        </Cell>
      </xsl:when>
      <xsl:otherwise>
        <Cell ss:StyleID="{$kieu}"><Data ss:Type="Number">0</Data></Cell>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- ============================== KIỂU & TÙY CHỌN ============================== -->

  <xsl:template name="KieuExcel">
    <Styles>
      <Style ss:ID="Default" ss:Name="Normal">
        <Alignment ss:Vertical="Center"/>
        <Font ss:FontName="Segoe UI" ss:Size="10" ss:Color="#0F172A"/>
      </Style>
      <Style ss:ID="TieuDe">
        <Alignment ss:Horizontal="Left" ss:Vertical="Center"/>
        <Font ss:FontName="Segoe UI" ss:Size="14" ss:Bold="1" ss:Color="#EA580C"/>
      </Style>
      <Style ss:ID="PhuDe">
        <Alignment ss:Horizontal="Left" ss:Vertical="Center"/>
        <Font ss:FontName="Segoe UI" ss:Size="10" ss:Italic="1" ss:Color="#475569"/>
      </Style>
      <Style ss:ID="Dau">
        <Alignment ss:Horizontal="Center" ss:Vertical="Center" ss:WrapText="1"/>
        <Borders>
          <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#C2410C"/>
          <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#C2410C"/>
          <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#C2410C"/>
          <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#C2410C"/>
        </Borders>
        <Font ss:FontName="Segoe UI" ss:Size="10" ss:Bold="1" ss:Color="#FFFFFF"/>
        <Interior ss:Color="#EA580C" ss:Pattern="Solid"/>
      </Style>
      <Style ss:ID="Chu">
        <Alignment ss:Vertical="Center"/>
        <Borders><xsl:call-template name="VienMong"/></Borders>
      </Style>
      <Style ss:ID="Giua">
        <Alignment ss:Horizontal="Center" ss:Vertical="Center"/>
        <Borders><xsl:call-template name="VienMong"/></Borders>
      </Style>
      <Style ss:ID="Tien">
        <Alignment ss:Vertical="Center"/>
        <Borders><xsl:call-template name="VienMong"/></Borders>
        <NumberFormat ss:Format="#,##0"/>
      </Style>
      <Style ss:ID="SoLe">
        <Alignment ss:Vertical="Center"/>
        <Borders><xsl:call-template name="VienMong"/></Borders>
        <NumberFormat ss:Format="#,##0.00"/>
      </Style>
      <Style ss:ID="TienDam">
        <Alignment ss:Vertical="Center"/>
        <Borders><xsl:call-template name="VienMong"/></Borders>
        <Font ss:FontName="Segoe UI" ss:Size="10" ss:Bold="1" ss:Color="#0F172A"/>
        <NumberFormat ss:Format="#,##0"/>
      </Style>
      <Style ss:ID="ThucLinh">
        <Alignment ss:Vertical="Center"/>
        <Borders><xsl:call-template name="VienMong"/></Borders>
        <Font ss:FontName="Segoe UI" ss:Size="10" ss:Bold="1" ss:Color="#9A3412"/>
        <Interior ss:Color="#FFF7ED" ss:Pattern="Solid"/>
        <NumberFormat ss:Format="#,##0"/>
      </Style>
      <Style ss:ID="TongChu">
        <Alignment ss:Horizontal="Center" ss:Vertical="Center"/>
        <Borders><xsl:call-template name="VienTong"/></Borders>
        <Font ss:FontName="Segoe UI" ss:Size="10" ss:Bold="1" ss:Color="#0F172A"/>
        <Interior ss:Color="#FFEDD5" ss:Pattern="Solid"/>
      </Style>
      <Style ss:ID="TongTien">
        <Alignment ss:Vertical="Center"/>
        <Borders><xsl:call-template name="VienTong"/></Borders>
        <Font ss:FontName="Segoe UI" ss:Size="10" ss:Bold="1" ss:Color="#0F172A"/>
        <Interior ss:Color="#FFEDD5" ss:Pattern="Solid"/>
        <NumberFormat ss:Format="#,##0"/>
      </Style>
      <Style ss:ID="TongSoLe">
        <Alignment ss:Vertical="Center"/>
        <Borders><xsl:call-template name="VienTong"/></Borders>
        <Font ss:FontName="Segoe UI" ss:Size="10" ss:Bold="1" ss:Color="#0F172A"/>
        <Interior ss:Color="#FFEDD5" ss:Pattern="Solid"/>
        <NumberFormat ss:Format="#,##0.00"/>
      </Style>
    </Styles>
  </xsl:template>

  <xsl:template name="VienMong">
    <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#E2E8F0"/>
    <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#E2E8F0"/>
    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#E2E8F0"/>
    <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#E2E8F0"/>
  </xsl:template>

  <xsl:template name="VienTong">
    <Border ss:Position="Bottom" ss:LineStyle="Continuous" ss:Weight="2" ss:Color="#EA580C"/>
    <Border ss:Position="Left" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#FDBA74"/>
    <Border ss:Position="Right" ss:LineStyle="Continuous" ss:Weight="1" ss:Color="#FDBA74"/>
    <Border ss:Position="Top" ss:LineStyle="Continuous" ss:Weight="2" ss:Color="#EA580C"/>
  </xsl:template>

  <!-- Khổ ngang, vừa một trang theo chiều rộng, cố định 3 dòng đầu (dòng tiêu đề cột là dòng 3). -->
  <xsl:template name="TuyChonSheet">
    <WorksheetOptions xmlns="urn:schemas-microsoft-com:office:excel">
      <PageSetup>
        <Layout x:Orientation="Landscape"/>
        <Header x:Margin="0.3"/>
        <Footer x:Margin="0.3"/>
        <PageMargins x:Bottom="0.6" x:Left="0.4" x:Right="0.4" x:Top="0.6"/>
      </PageSetup>
      <FitToPage/>
      <Print>
        <FitHeight>0</FitHeight>
        <PaperSizeIndex>9</PaperSizeIndex>
      </Print>
      <Selected/>
      <FreezePanes/>
      <FrozenNoSplit/>
      <SplitHorizontal>3</SplitHorizontal>
      <TopRowBottomPane>3</TopRowBottomPane>
      <ActivePane>2</ActivePane>
      <Panes>
        <Pane><Number>3</Number></Pane>
        <Pane><Number>2</Number><ActiveRow>0</ActiveRow></Pane>
      </Panes>
      <ProtectObjects>False</ProtectObjects>
      <ProtectScenarios>False</ProtectScenarios>
    </WorksheetOptions>
  </xsl:template>

</xsl:stylesheet>
