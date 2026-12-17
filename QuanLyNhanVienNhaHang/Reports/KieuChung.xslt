<?xml version="1.0" encoding="utf-8"?>
<!--
  KieuChung.xslt - Thư viện XSLT 1.0 dùng chung cho mọi báo cáo HTML (được nhúng bằng xsl:include).
    • xsl:decimal-format "vn": số kiểu Việt Nam, ví dụ format-number(7500000, '#.##0', 'vn') = "7.500.000",
      format-number(24.5, '#.##0,##', 'vn') = "24,5".
    • CSS chung: font Segoe UI, màu nhấn #EA580C, viền #E2E8F0, dòng kẻ sọc, nhãn trạng thái, khối chữ ký,
      bản in (@media print).
    • Template định dạng tiền, số lẻ, ngày (yyyy-MM-dd → dd/MM/yyyy), tên trạng thái tiếng Việt,
      đầu trang nhà hàng, khối chữ ký, số ngày trong tháng, ngày kế tiếp, thứ trong tuần.
  Các báo cáo hiển thị trong WebBrowser của WinForms (nhân IE11, nhờ thẻ X-UA-Compatible IE=edge) nên chỉ dùng
  bảng (table) + CSS cơ bản; không dùng flex/grid/JavaScript.
  File này không dùng độc lập: tự nó không có template khớp phần tử nào (chỉ có template đặt tên).
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:decimal-format name="vn" decimal-separator="," grouping-separator="."/>

  <!-- ============================== ĐỊNH DẠNG SỐ ============================== -->

  <!-- Số tiền (đồng): 7500000 → 7.500.000. Giá trị không phải số → 0. -->
  <xsl:template name="Tien">
    <xsl:param name="so"/>
    <xsl:choose>
      <xsl:when test="number($so) = number($so)">
        <xsl:value-of select="format-number($so, '#.##0', 'vn')"/>
      </xsl:when>
      <xsl:otherwise>0</xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- Số thập phân tối đa 2 chữ số lẻ: 24.5 → 24,5; 26 → 26. -->
  <xsl:template name="SoLe">
    <xsl:param name="so"/>
    <xsl:choose>
      <xsl:when test="number($so) = number($so)">
        <xsl:value-of select="format-number($so, '#.##0,##', 'vn')"/>
      </xsl:when>
      <xsl:otherwise>0</xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- ============================== NGÀY GIỜ ============================== -->

  <!-- yyyy-MM-dd hoặc yyyy-MM-ddTHH:mm:ss → dd/MM/yyyy (cắt chuỗi bằng substring). -->
  <xsl:template name="Ngay">
    <xsl:param name="giaTri"/>
    <xsl:if test="string-length($giaTri) &gt;= 10">
      <xsl:value-of select="concat(substring($giaTri, 9, 2), '/', substring($giaTri, 6, 2), '/', substring($giaTri, 1, 4))"/>
    </xsl:if>
  </xsl:template>

  <!-- yyyy-MM-ddTHH:mm:ss → dd/MM/yyyy HH:mm. -->
  <xsl:template name="NgayGio">
    <xsl:param name="giaTri"/>
    <xsl:call-template name="Ngay">
      <xsl:with-param name="giaTri" select="$giaTri"/>
    </xsl:call-template>
    <xsl:if test="string-length($giaTri) &gt;= 16">
      <xsl:value-of select="concat(' ', substring($giaTri, 12, 5))"/>
    </xsl:if>
  </xsl:template>

  <!-- Số ngày của tháng (có xét năm nhuận). -->
  <xsl:template name="SoNgayTrongThang">
    <xsl:param name="thang"/>
    <xsl:param name="nam"/>
    <xsl:choose>
      <xsl:when test="number($thang) = 2">
        <xsl:choose>
          <xsl:when test="($nam mod 4 = 0 and $nam mod 100 != 0) or $nam mod 400 = 0">29</xsl:when>
          <xsl:otherwise>28</xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:when test="number($thang) = 4 or number($thang) = 6 or number($thang) = 9 or number($thang) = 11">30</xsl:when>
      <xsl:otherwise>31</xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- Ngày kế tiếp của một ngày viết dạng số yyyyMMdd: 20261031 → 20261101, 20261231 → 20270101. -->
  <xsl:template name="NgayKeTiep">
    <xsl:param name="so"/>
    <xsl:variable name="nam" select="floor($so div 10000)"/>
    <xsl:variable name="thang" select="floor($so div 100) mod 100"/>
    <xsl:variable name="ngay" select="$so mod 100"/>
    <xsl:variable name="soNgay">
      <xsl:call-template name="SoNgayTrongThang">
        <xsl:with-param name="thang" select="$thang"/>
        <xsl:with-param name="nam" select="$nam"/>
      </xsl:call-template>
    </xsl:variable>
    <xsl:choose>
      <xsl:when test="$ngay &lt; number($soNgay)"><xsl:value-of select="$so + 1"/></xsl:when>
      <xsl:when test="$thang &lt; 12"><xsl:value-of select="$nam * 10000 + ($thang + 1) * 100 + 1"/></xsl:when>
      <xsl:otherwise><xsl:value-of select="($nam + 1) * 10000 + 101"/></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- Ngày liền trước của một ngày yyyyMMdd: 20261101 → 20261031, 20270101 → 20261231. -->
  <xsl:template name="NgayTruoc">
    <xsl:param name="so"/>
    <xsl:variable name="nam" select="floor($so div 10000)"/>
    <xsl:variable name="thang" select="floor($so div 100) mod 100"/>
    <xsl:variable name="ngay" select="$so mod 100"/>
    <xsl:choose>
      <xsl:when test="$ngay &gt; 1"><xsl:value-of select="$so - 1"/></xsl:when>
      <xsl:when test="$thang &gt; 1">
        <xsl:variable name="soNgayThangTruoc">
          <xsl:call-template name="SoNgayTrongThang">
            <xsl:with-param name="thang" select="$thang - 1"/>
            <xsl:with-param name="nam" select="$nam"/>
          </xsl:call-template>
        </xsl:variable>
        <xsl:value-of select="$nam * 10000 + ($thang - 1) * 100 + number($soNgayThangTruoc)"/>
      </xsl:when>
      <xsl:otherwise><xsl:value-of select="($nam - 1) * 10000 + 1231"/></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- yyyyMMdd (số) → "yyyy-MM-dd" (dạng ngày trong file XML). -->
  <xsl:template name="ChuoiNgayXml">
    <xsl:param name="so"/>
    <xsl:variable name="s" select="string($so)"/>
    <xsl:value-of select="concat(substring($s, 1, 4), '-', substring($s, 5, 2), '-', substring($s, 7, 2))"/>
  </xsl:template>

  <!-- yyyyMMdd (số) → "dd/MM/yyyy". -->
  <xsl:template name="NgayTuSo">
    <xsl:param name="so"/>
    <xsl:variable name="s" select="string($so)"/>
    <xsl:value-of select="concat(substring($s, 7, 2), '/', substring($s, 5, 2), '/', substring($s, 1, 4))"/>
  </xsl:template>

  <!--
    Thứ trong tuần của ngày yyyyMMdd theo thuật toán Sakamoto: 0 = Chủ nhật, 1 = Thứ 2 ... 6 = Thứ 7.
    Bảng hiệu chỉnh theo tháng {0,3,2,5,0,3,5,1,4,6,2,4} được viết thành chuỗi "032503514624".
  -->
  <xsl:template name="ThuTrongTuan">
    <xsl:param name="so"/>
    <xsl:variable name="thang" select="floor($so div 100) mod 100"/>
    <xsl:variable name="ngay" select="$so mod 100"/>
    <xsl:variable name="nam" select="floor($so div 10000) - ($thang &lt; 3)"/>
    <xsl:variable name="hieuChinh" select="number(substring('032503514624', $thang, 1))"/>
    <xsl:value-of select="($nam + floor($nam div 4) - floor($nam div 100) + floor($nam div 400) + $hieuChinh + $ngay) mod 7"/>
  </xsl:template>

  <!-- 0..6 → "Chủ nhật", "Thứ 2" ... "Thứ 7". -->
  <xsl:template name="TenThu">
    <xsl:param name="thu"/>
    <xsl:choose>
      <xsl:when test="number($thu) = 0">Chủ nhật</xsl:when>
      <xsl:otherwise><xsl:value-of select="concat('Thứ ', number($thu) + 1)"/></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- ============================== MÃ → CHỮ TIẾNG VIỆT ============================== -->

  <xsl:template name="TenGioiTinh">
    <xsl:param name="ma"/>
    <xsl:choose>
      <xsl:when test="$ma = 'Nam'">Nam</xsl:when>
      <xsl:when test="$ma = 'Nu'">Nữ</xsl:when>
      <xsl:otherwise><xsl:value-of select="$ma"/></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="TenLoaiHinh">
    <xsl:param name="ma"/>
    <xsl:choose>
      <xsl:when test="$ma = 'ToanThoiGian'">Toàn thời gian</xsl:when>
      <xsl:when test="$ma = 'BanThoiGian'">Bán thời gian</xsl:when>
      <xsl:otherwise><xsl:value-of select="$ma"/></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- Nhãn màu cho trạng thái nhân viên: Đang làm (xanh lá), Tạm nghỉ (vàng), Đã nghỉ việc (xám). -->
  <xsl:template name="NhanTrangThaiNhanVien">
    <xsl:param name="ma"/>
    <xsl:choose>
      <xsl:when test="$ma = 'DangLam'"><span class="nhan nhan-xanh">Đang làm</span></xsl:when>
      <xsl:when test="$ma = 'TamNghi'"><span class="nhan nhan-vang">Tạm nghỉ</span></xsl:when>
      <xsl:when test="$ma = 'DaNghiViec'"><span class="nhan nhan-xam">Đã nghỉ việc</span></xsl:when>
      <xsl:otherwise><span class="nhan nhan-xam"><xsl:value-of select="$ma"/></span></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- Nhãn màu cho trạng thái bảng lương: Tạm tính (vàng), Đã chốt (xanh dương), Đã thanh toán (xanh lá). -->
  <xsl:template name="NhanTrangThaiBangLuong">
    <xsl:param name="ma"/>
    <xsl:choose>
      <xsl:when test="$ma = 'TamTinh'"><span class="nhan nhan-vang">Tạm tính</span></xsl:when>
      <xsl:when test="$ma = 'DaChot'"><span class="nhan nhan-lam">Đã chốt</span></xsl:when>
      <xsl:when test="$ma = 'DaThanhToan'"><span class="nhan nhan-xanh">Đã thanh toán</span></xsl:when>
      <xsl:otherwise><span class="nhan nhan-xam"><xsl:value-of select="$ma"/></span></xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- ============================== KHỐI GIAO DIỆN ============================== -->

  <!-- Đầu trang: tên, địa chỉ, điện thoại nhà hàng (bên trái) + loại chứng từ, ngày in (bên phải). -->
  <xsl:template name="DauTrang">
    <xsl:param name="tenNhaHang"/>
    <xsl:param name="diaChi"/>
    <xsl:param name="soDienThoai"/>
    <xsl:param name="ngayIn"/>
    <xsl:param name="loaiChungTu"/>
    <table class="dau-trang">
      <tr>
        <td class="dt-trai">
          <div class="ten-nha-hang"><xsl:value-of select="$tenNhaHang"/></div>
          <div class="dong-phu">
            <xsl:value-of select="$diaChi"/>
            <xsl:if test="normalize-space($diaChi) != '' and normalize-space($soDienThoai) != ''"> · </xsl:if>
            <xsl:if test="normalize-space($soDienThoai) != ''">ĐT: <xsl:value-of select="$soDienThoai"/></xsl:if>
          </div>
        </td>
        <td class="dt-phai">
          <div class="loai-chung-tu"><xsl:value-of select="$loaiChungTu"/></div>
          <xsl:if test="normalize-space($ngayIn) != ''">
            <div class="dong-phu">Ngày in: <xsl:value-of select="$ngayIn"/></div>
          </xsl:if>
        </td>
      </tr>
    </table>
  </xsl:template>

  <!--
    Khối chữ ký 2 hoặc 3 người (chucDanh3 rỗng = 2 người). Dòng "Ngày ... tháng ... năm ..." lấy từ
    ngayIn (dd/MM/yyyy HH:mm), đặt phía trên người ký cuối cùng theo thói quen trình bày văn bản Việt Nam.
  -->
  <xsl:template name="ChuKy">
    <xsl:param name="chucDanh1"/>
    <xsl:param name="chucDanh2"/>
    <xsl:param name="chucDanh3" select="''"/>
    <xsl:param name="ngayIn" select="''"/>
    <!-- Họ tên in sẵn dưới chỗ ký (không bắt buộc), ví dụ tên nhân viên dưới "Người nhận lương". -->
    <xsl:param name="ten1" select="''"/>
    <xsl:param name="ten2" select="''"/>
    <xsl:param name="ten3" select="''"/>
    <xsl:variable name="soNguoi" select="2 + (normalize-space($chucDanh3) != '')"/>
    <table class="chu-ky">
      <tr class="dong-ngay">
        <td colspan="{$soNguoi - 1}"></td>
        <td>
          <xsl:choose>
            <xsl:when test="string-length($ngayIn) &gt;= 10">
              <xsl:value-of select="concat('Ngày ', substring($ngayIn, 1, 2), ' tháng ', substring($ngayIn, 4, 2), ' năm ', substring($ngayIn, 7, 4))"/>
            </xsl:when>
            <xsl:otherwise>Ngày ..... tháng ..... năm ..........</xsl:otherwise>
          </xsl:choose>
        </td>
      </tr>
      <tr>
        <td><div class="chuc-danh"><xsl:value-of select="$chucDanh1"/></div><div class="huong-dan">(Ký, ghi rõ họ tên)</div></td>
        <td><div class="chuc-danh"><xsl:value-of select="$chucDanh2"/></div><div class="huong-dan">(Ký, ghi rõ họ tên)</div></td>
        <xsl:if test="$soNguoi = 3">
          <td><div class="chuc-danh"><xsl:value-of select="$chucDanh3"/></div><div class="huong-dan">(Ký, ghi rõ họ tên)</div></td>
        </xsl:if>
      </tr>
      <tr class="cho-ky">
        <td></td><td></td>
        <xsl:if test="$soNguoi = 3"><td></td></xsl:if>
      </tr>
      <xsl:if test="normalize-space(concat($ten1, $ten2, $ten3)) != ''">
        <tr class="ten-ky">
          <td><xsl:value-of select="$ten1"/></td>
          <td><xsl:value-of select="$ten2"/></td>
          <xsl:if test="$soNguoi = 3"><td><xsl:value-of select="$ten3"/></td></xsl:if>
        </tr>
      </xsl:if>
    </table>
  </xsl:template>

  <!-- Dòng cuối trang: nguồn dữ liệu (minh họa luồng XML → XSLT → HTML). -->
  <xsl:template name="ChanTrang">
    <xsl:param name="nguon"/>
    <div class="chan-trang">
      Báo cáo được tạo tự động bằng XSLT từ dữ liệu <xsl:value-of select="$nguon"/> · Hệ thống quản lý nhân viên nhà hàng
    </div>
  </xsl:template>

  <!-- ============================== CSS CHUNG ============================== -->

  <xsl:template name="CssChung">
    <style type="text/css">
      html, body { margin: 0; padding: 0; }
      body {
        background: #F1F5F9; color: #0F172A;
        font-family: "Segoe UI", Tahoma, Arial, sans-serif; font-size: 13px; line-height: 1.45;
        -webkit-print-color-adjust: exact; print-color-adjust: exact;
      }
      .trang {
        background: #FFFFFF; max-width: 860px; margin: 24px auto; padding: 30px 40px 34px;
        border: 1px solid #E2E8F0; border-top: 4px solid #EA580C;
        box-shadow: 0 6px 24px rgba(15, 23, 42, 0.08);
      }
      .trang.rong { max-width: 1240px; padding: 24px 28px 30px; }
      .ngat-trang { page-break-after: always; }

      table { border-collapse: collapse; }
      table.dau-trang { width: 100%; border-bottom: 1px solid #E2E8F0; }
      table.dau-trang td { vertical-align: bottom; padding: 0 0 12px 0; }
      td.dt-phai { text-align: right; white-space: nowrap; padding-left: 16px; }
      .ten-nha-hang { font-size: 17px; font-weight: 700; color: #EA580C; text-transform: uppercase; letter-spacing: 0.6px; }
      .dong-phu { color: #475569; font-size: 12px; margin-top: 2px; }
      .loai-chung-tu { font-size: 11px; font-weight: 700; color: #94A3B8; text-transform: uppercase; letter-spacing: 1.4px; }

      h1.tieu-de { margin: 22px 0 4px; text-align: center; font-size: 22px; font-weight: 700; letter-spacing: 0.5px; color: #0F172A; }
      .phu-de { text-align: center; color: #475569; margin: 0 0 18px; }
      h2.muc {
        margin: 18px 0 8px; padding-bottom: 4px; border-bottom: 2px solid #FED7AA;
        font-size: 12px; font-weight: 700; color: #9A3412; text-transform: uppercase; letter-spacing: 0.6px;
      }

      table.bang { width: 100%; }
      table.bang th {
        background: #EA580C; color: #FFFFFF; font-weight: 600; padding: 7px 6px;
        border: 1px solid #C2410C; text-align: center; vertical-align: middle;
      }
      table.bang td { padding: 6px; border: 1px solid #E2E8F0; vertical-align: middle; }
      table.bang tr.chan td { background: #F8FAFC; }
      table.bang tr.nhom td { background: #FFF7ED; color: #9A3412; font-weight: 700; border-top: 2px solid #FDBA74; }
      table.bang tr.cong-nhom td { background: #F8FAFC; color: #334155; font-weight: 600; }
      table.bang tr.tong-cong td { background: #FFEDD5; color: #0F172A; font-weight: 700; border-top: 2px solid #EA580C; }
      table.bang tr.trong td { padding: 26px; text-align: center; color: #94A3B8; font-style: italic; }
      .so { text-align: right; white-space: nowrap; }
      .giua { text-align: center; }
      .dam { font-weight: 600; }
      .mo { color: #94A3B8; }
      .nho { font-size: 11px; }

      .nhan { display: inline-block; padding: 0 9px; border-radius: 10px; font-size: 11px; font-weight: 600; line-height: 19px; white-space: nowrap; }
      .nhan-xanh { background: #DCFCE7; color: #166534; }
      .nhan-vang { background: #FEF3C7; color: #92400E; }
      .nhan-do { background: #FEE2E2; color: #991B1B; }
      .nhan-lam { background: #DBEAFE; color: #1E40AF; }
      .nhan-xam { background: #E2E8F0; color: #475569; }

      table.o-so { width: 100%; border-collapse: separate; border-spacing: 0; margin: 0 0 16px; }
      table.o-so td.o { background: #FFFFFF; border: 1px solid #E2E8F0; border-left: 4px solid #EA580C; padding: 8px 12px; vertical-align: top; }
      table.o-so td.khe { width: 10px; border: none; padding: 0; }
      .o-so .nhan-o { color: #475569; font-size: 11px; text-transform: uppercase; letter-spacing: 0.4px; white-space: nowrap; }
      .o-so .gia-tri { font-size: 18px; font-weight: 700; color: #0F172A; margin-top: 2px; white-space: nowrap; }

      table.chu-ky { width: 100%; margin-top: 26px; page-break-inside: avoid; }
      table.chu-ky td { text-align: center; vertical-align: top; padding: 0 6px; }
      table.chu-ky tr.dong-ngay td { font-style: italic; color: #334155; padding-bottom: 6px; }
      table.chu-ky tr.cho-ky td { height: 78px; }
      table.chu-ky tr.ten-ky td { font-weight: 700; color: #0F172A; }
      .nhan-cam { background: #FFEDD5; color: #9A3412; }
      .chuc-danh { font-weight: 700; font-size: 12px; text-transform: uppercase; letter-spacing: 0.3px; }
      .huong-dan { font-style: italic; color: #64748B; font-size: 11.5px; }

      .chu-thich { color: #475569; font-size: 12px; }
      .thong-bao { margin: 30px 0 10px; padding: 18px 20px; background: #FFF7ED; border: 1px solid #FED7AA; color: #9A3412; text-align: center; }
      .chan-trang { margin-top: 24px; padding-top: 8px; border-top: 1px solid #E2E8F0; color: #94A3B8; font-size: 11px; text-align: center; }

      @media print {
        body { background: #FFFFFF; }
        .trang, .trang.rong { max-width: none; margin: 0; padding: 0; border: none; box-shadow: none; }
        table.bang thead { display: table-header-group; }
        table.bang tr { page-break-inside: avoid; }
        .chan-trang { display: none; }
      }
    </style>
  </xsl:template>

</xsl:stylesheet>
