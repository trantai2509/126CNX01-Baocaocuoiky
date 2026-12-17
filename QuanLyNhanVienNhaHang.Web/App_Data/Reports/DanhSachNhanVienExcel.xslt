<?xml version="1.0" encoding="utf-8"?>
<!--
  DanhSachNhanVienExcel.xslt - Danh sách nhân viên → Excel 2003 XML (SpreadsheetML).

  ĐẦU VÀO: NhanVien.xml.
  THAM SỐ: thuMucDuLieu (URI file:/// của thư mục Data, có "/" cuối; tên bộ phận đọc từ BoPhan.xml bằng document()),
           tenNhaHang, ngayIn.
  KẾT QUẢ: <?mso-application progid="Excel.Sheet"?> + một Worksheet "Danh sach nhan vien": dòng 1 tiêu đề, dòng 2 thông tin,
           dòng 3 tiêu đề cột (cố định khi cuộn), mỗi nhân viên một dòng (sắp theo mã bộ phận rồi mã NV; ngày ghi kiểu
           DateTime, CCCD/điện thoại kiểu String để giữ số 0 đầu), dòng TỔNG CỘNG với ss:Formula="=SUM(R[-n]C:R[-1]C)"
           cho các cột lương, phụ cấp.
-->
<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns="urn:schemas-microsoft-com:office:spreadsheet"
    xmlns:o="urn:schemas-microsoft-com:office:office"
    xmlns:x="urn:schemas-microsoft-com:office:excel"
    xmlns:ss="urn:schemas-microsoft-com:office:spreadsheet"
    xmlns:html="http://www.w3.org/TR/REC-html40">

  <xsl:output method="xml" encoding="utf-8" indent="yes"/>

  <xsl:param name="thuMucDuLieu" select="''"/>
  <xsl:param name="tenNhaHang" select="''"/>
  <xsl:param name="ngayIn" select="''"/>

  <xsl:variable name="dsBoPhan" select="document(concat($thuMucDuLieu, 'BoPhan.xml'), /)/DanhSachBoPhan/BoPhan"/>
  <xsl:variable name="dsNV" select="/DanhSachNhanVien/NhanVien"/>
  <xsl:variable name="n" select="count($dsNV)"/>
  <xsl:variable name="soCot" select="19"/>

  <xsl:template match="/">
    <xsl:processing-instruction name="mso-application">progid="Excel.Sheet"</xsl:processing-instruction>
    <Workbook>
      <DocumentProperties xmlns="urn:schemas-microsoft-com:office:office">
        <Title>Danh sách nhân viên</Title>
        <Author>Hệ thống quản lý nhân viên nhà hàng</Author>
        <Company><xsl:value-of select="$tenNhaHang"/></Company>
      </DocumentProperties>
      <ExcelWorkbook xmlns="urn:schemas-microsoft-com:office:excel">
        <ProtectStructure>False</ProtectStructure>
        <ProtectWindows>False</ProtectWindows>
      </ExcelWorkbook>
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
        <Style ss:ID="Ngay">
          <Alignment ss:Horizontal="Center" ss:Vertical="Center"/>
          <Borders><xsl:call-template name="VienMong"/></Borders>
          <NumberFormat ss:Format="dd/mm/yyyy"/>
        </Style>
        <Style ss:ID="Tien">
          <Alignment ss:Vertical="Center"/>
          <Borders><xsl:call-template name="VienMong"/></Borders>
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
      </Styles>

      <Worksheet ss:Name="Danh sach nhan vien">
        <Table x:FullColumns="1" x:FullRows="1" ss:DefaultRowHeight="16">
          <Column ss:Width="32"/>   <!-- STT -->
          <Column ss:Width="50"/>   <!-- Mã NV -->
          <Column ss:Width="150"/>  <!-- Họ tên -->
          <Column ss:Width="52"/>   <!-- Giới tính -->
          <Column ss:Width="70"/>   <!-- Ngày sinh -->
          <Column ss:Width="90"/>   <!-- CCCD -->
          <Column ss:Width="80"/>   <!-- Điện thoại -->
          <Column ss:Width="170"/>  <!-- Email -->
          <Column ss:Width="260"/>  <!-- Địa chỉ -->
          <Column ss:Width="44"/>   <!-- Mã BP -->
          <Column ss:Width="80"/>   <!-- Bộ phận -->
          <Column ss:Width="130"/>  <!-- Chức vụ -->
          <Column ss:Width="86"/>   <!-- Loại hình -->
          <Column ss:Width="72"/>   <!-- Ngày vào làm -->
          <Column ss:Width="86"/>   <!-- Lương cơ bản -->
          <Column ss:Width="70"/>   <!-- Lương theo giờ -->
          <Column ss:Width="76"/>   <!-- Phụ cấp -->
          <Column ss:Width="76"/>   <!-- Trạng thái -->
          <Column ss:Width="160"/>  <!-- Ghi chú -->

          <Row ss:Height="24">
            <Cell ss:MergeAcross="{$soCot - 1}" ss:StyleID="TieuDe"><Data ss:Type="String">DANH SÁCH NHÂN VIÊN</Data></Cell>
          </Row>
          <Row>
            <Cell ss:MergeAcross="{$soCot - 1}" ss:StyleID="PhuDe">
              <Data ss:Type="String">
                <xsl:value-of select="concat($tenNhaHang, ' · Tổng số: ', $n, ' nhân viên · Đang làm: ', count($dsNV[TrangThai = 'DangLam']))"/>
                <xsl:if test="normalize-space($ngayIn) != ''"><xsl:value-of select="concat(' · Ngày xuất: ', $ngayIn)"/></xsl:if>
              </Data>
            </Cell>
          </Row>
          <Row ss:Height="30">
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'STT'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Mã NV'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Họ và tên'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Giới tính'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Ngày sinh'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'CCCD'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Điện thoại'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Email'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Địa chỉ'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Mã BP'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Bộ phận'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Chức vụ'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Loại hình'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Ngày vào làm'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Lương cơ bản'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Lương theo giờ'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Phụ cấp'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Trạng thái'"/></xsl:call-template>
            <xsl:call-template name="O_Dau"><xsl:with-param name="chu" select="'Ghi chú'"/></xsl:call-template>
          </Row>

          <xsl:for-each select="$dsNV">
            <xsl:sort select="@MaBP"/>
            <xsl:sort select="@MaNV"/>
            <xsl:variable name="ma" select="string(@MaBP)"/>
            <Row>
              <Cell ss:StyleID="Giua"><Data ss:Type="Number"><xsl:value-of select="position()"/></Data></Cell>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="@MaNV"/><xsl:with-param name="kieu" select="'Giua'"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="HoTen"/></xsl:call-template>
              <xsl:call-template name="O_Chu">
                <xsl:with-param name="chu"><xsl:choose><xsl:when test="GioiTinh = 'Nu'">Nữ</xsl:when><xsl:otherwise><xsl:value-of select="GioiTinh"/></xsl:otherwise></xsl:choose></xsl:with-param>
                <xsl:with-param name="kieu" select="'Giua'"/>
              </xsl:call-template>
              <xsl:call-template name="O_Ngay"><xsl:with-param name="giaTri" select="NgaySinh"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="CCCD"/><xsl:with-param name="kieu" select="'Giua'"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="SoDienThoai"/><xsl:with-param name="kieu" select="'Giua'"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="Email"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="DiaChi"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="$ma"/><xsl:with-param name="kieu" select="'Giua'"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="$dsBoPhan[@MaBP = $ma]/TenBoPhan"/></xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="ChucVu"/></xsl:call-template>
              <xsl:call-template name="O_Chu">
                <xsl:with-param name="chu"><xsl:choose><xsl:when test="LoaiHinh = 'BanThoiGian'">Bán thời gian</xsl:when><xsl:otherwise>Toàn thời gian</xsl:otherwise></xsl:choose></xsl:with-param>
              </xsl:call-template>
              <xsl:call-template name="O_Ngay"><xsl:with-param name="giaTri" select="NgayVaoLam"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="LuongCoBan"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="LuongTheoGio"/></xsl:call-template>
              <xsl:call-template name="O_So"><xsl:with-param name="so" select="PhuCap"/></xsl:call-template>
              <xsl:call-template name="O_Chu">
                <xsl:with-param name="chu">
                  <xsl:choose>
                    <xsl:when test="TrangThai = 'DangLam'">Đang làm</xsl:when>
                    <xsl:when test="TrangThai = 'TamNghi'">Tạm nghỉ</xsl:when>
                    <xsl:when test="TrangThai = 'DaNghiViec'">Đã nghỉ việc</xsl:when>
                    <xsl:otherwise><xsl:value-of select="TrangThai"/></xsl:otherwise>
                  </xsl:choose>
                </xsl:with-param>
                <xsl:with-param name="kieu" select="'Giua'"/>
              </xsl:call-template>
              <xsl:call-template name="O_Chu"><xsl:with-param name="chu" select="GhiChu"/></xsl:call-template>
            </Row>
          </xsl:for-each>

          <Row ss:Height="20">
            <Cell ss:MergeAcross="13" ss:StyleID="TongChu">
              <Data ss:Type="String"><xsl:value-of select="concat('TỔNG CỘNG (', $n, ' nhân viên)')"/></Data>
            </Cell>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsNV/LuongCoBan"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsNV/LuongTheoGio"/></xsl:call-template>
            <xsl:call-template name="O_Tong"><xsl:with-param name="ds" select="$dsNV/PhuCap"/></xsl:call-template>
            <Cell ss:StyleID="TongChu"/>
            <Cell ss:StyleID="TongChu"/>
          </Row>
        </Table>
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
      </Worksheet>
    </Workbook>
  </xsl:template>

  <xsl:template name="O_Dau">
    <xsl:param name="chu"/>
    <Cell ss:StyleID="Dau"><Data ss:Type="String"><xsl:value-of select="$chu"/></Data></Cell>
  </xsl:template>

  <xsl:template name="O_Chu">
    <xsl:param name="chu"/>
    <xsl:param name="kieu" select="'Chu'"/>
    <Cell ss:StyleID="{$kieu}"><Data ss:Type="String"><xsl:value-of select="$chu"/></Data></Cell>
  </xsl:template>

  <xsl:template name="O_So">
    <xsl:param name="so"/>
    <Cell ss:StyleID="Tien">
      <Data ss:Type="Number">
        <xsl:choose>
          <xsl:when test="number($so) = number($so)"><xsl:value-of select="number($so)"/></xsl:when>
          <xsl:otherwise>0</xsl:otherwise>
        </xsl:choose>
      </Data>
    </Cell>
  </xsl:template>

  <!-- Ngày yyyy-MM-dd → ô DateTime "yyyy-MM-ddT00:00:00.000"; thiếu ngày → ô trống. -->
  <xsl:template name="O_Ngay">
    <xsl:param name="giaTri"/>
    <xsl:choose>
      <xsl:when test="string-length($giaTri) &gt;= 10">
        <Cell ss:StyleID="Ngay"><Data ss:Type="DateTime"><xsl:value-of select="concat(substring($giaTri, 1, 10), 'T00:00:00.000')"/></Data></Cell>
      </xsl:when>
      <xsl:otherwise><Cell ss:StyleID="Chu"/></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="O_Tong">
    <xsl:param name="ds"/>
    <xsl:choose>
      <xsl:when test="$n &gt; 0">
        <Cell ss:StyleID="TongTien" ss:Formula="{concat('=SUM(R[-', $n, ']C:R[-1]C)')}">
          <Data ss:Type="Number"><xsl:value-of select="format-number(sum($ds), '0.####')"/></Data>
        </Cell>
      </xsl:when>
      <xsl:otherwise><Cell ss:StyleID="TongTien"><Data ss:Type="Number">0</Data></Cell></xsl:otherwise>
    </xsl:choose>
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

</xsl:stylesheet>
