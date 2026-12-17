<?xml version="1.0" encoding="utf-8"?>
<!--
  PhieuLuong.xslt - PHIẾU LƯƠNG THÁNG (XSLT 1.0 → HTML, xem trong WebBrowser/IE11 hoặc in ra giấy A4).

  ĐẦU VÀO: Luong.xml, hoặc (cách BaoCaoBUS dùng) một "bản sao làm giàu" chỉ chứa bảng lương của tháng cần in:
    <DanhSachBangLuong>
      <BangLuong Thang="10" Nam="2026" TrangThai="TamTinh|DaChot|DaThanhToan" BangChuTong="(tổng thực lĩnh bằng chữ)">
        <NgayTinh>2026-11-01T09:00:00</NgayTinh>  <NgayChot>…</NgayChot>?  <NguoiChot>…</NguoiChot>?
        <ChiTietLuong MaNV="NV001" BangChu="Hai mươi triệu … đồng">
          HoTen, TenBoPhan, LoaiHinh, LuongCoBan, LuongTheoGio, NgayCongChuan, NgayCong, SoGioLam, SoGioTangCa,
          SoLanDiMuon, SoPhutDiMuon, SoNgayNghiCoPhep, SoNgayNghiKhongPhep, LuongNgayCong, TienTangCa, PhuCap,
          PhuCapCaDem, ThuongChuyenCan, ThuongKhac, PhatDiMuon, PhatNghiKhongPhep, BaoHiem, KhauTruKhac,
          TongThuNhap, TongKhauTru, ThucLinh, GhiChu?          (đúng cấu trúc Luong.xml / Luong.xsd)
        </ChiTietLuong>
      </BangLuong>
    </DanhSachBangLuong>
    • Thuộc tính BangChu KHÔNG có trong Luong.xml: BaoCaoBUS sao chép phần tử BangLuong của tháng rồi gắn
      BangChu = BaoCaoBUS.DocSoThanhChu(ThucLinh) vào từng ChiTietLuong (và BangChuTong vào BangLuong).
      Khi áp dụng thẳng lên Luong.xml (màn hình Công cụ XML) không có BangChu thì dòng "Bằng chữ" được ẩn.

  THAM SỐ: thang, nam   kỳ lương; để trống = bảng lương cuối cùng trong file.
           maNV         '' = tất cả nhân viên (mỗi phiếu một trang in nhờ page-break-after), khác rỗng = một nhân viên.
           tenNhaHang, diaChi, soDienThoai   thông tin đầu trang;  ngayIn   "dd/MM/yyyy HH:mm".
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:include href="KieuChung.xslt"/>
  <xsl:output method="html" encoding="utf-8" indent="no" doctype-system="about:legacy-compat"/>

  <xsl:param name="thang" select="''"/>
  <xsl:param name="nam" select="''"/>
  <xsl:param name="maNV" select="''"/>
  <xsl:param name="tenNhaHang" select="''"/>
  <xsl:param name="diaChi" select="''"/>
  <xsl:param name="soDienThoai" select="''"/>
  <xsl:param name="ngayIn" select="''"/>

  <xsl:variable name="coKy" select="string($thang) != '' and string($nam) != ''"/>
  <xsl:variable name="bang"
      select="(//BangLuong[$coKy and number(@Thang) = number($thang) and number(@Nam) = number($nam)]
               | (//BangLuong[not($coKy)])[last()])[1]"/>
  <xsl:variable name="dsPhieu" select="$bang/ChiTietLuong[string($maNV) = '' or @MaNV = $maNV]"/>
  <xsl:variable name="ky">
    <xsl:choose>
      <xsl:when test="$bang"><xsl:value-of select="concat(format-number($bang/@Thang, '00'), '/', $bang/@Nam)"/></xsl:when>
      <xsl:when test="$coKy"><xsl:value-of select="concat(format-number($thang, '00'), '/', $nam)"/></xsl:when>
    </xsl:choose>
  </xsl:variable>

  <!-- ============================== KHUNG TRANG ============================== -->

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta http-equiv="X-UA-Compatible" content="IE=edge"/>
        <meta charset="utf-8"/>
        <title>
          <xsl:value-of select="concat('Phiếu lương tháng ', $ky)"/>
          <xsl:if test="count($dsPhieu) = 1"><xsl:value-of select="concat(' - ', $dsPhieu/HoTen)"/></xsl:if>
        </title>
        <xsl:call-template name="CssChung"/>
        <xsl:call-template name="CssPhieuLuong"/>
      </head>
      <body>
        <xsl:choose>
          <xsl:when test="$dsPhieu">
            <!-- Nhiều phiếu: xếp theo bộ phận rồi mã nhân viên để tiện phát phiếu. -->
            <xsl:apply-templates select="$dsPhieu" mode="phieu">
              <xsl:sort select="TenBoPhan" lang="vi"/>
              <xsl:sort select="@MaNV"/>
            </xsl:apply-templates>
          </xsl:when>
          <xsl:otherwise>
            <div class="trang phieu">
              <xsl:call-template name="DauTrang">
                <xsl:with-param name="tenNhaHang" select="$tenNhaHang"/>
                <xsl:with-param name="diaChi" select="$diaChi"/>
                <xsl:with-param name="soDienThoai" select="$soDienThoai"/>
                <xsl:with-param name="ngayIn" select="$ngayIn"/>
                <xsl:with-param name="loaiChungTu" select="'Phiếu lương'"/>
              </xsl:call-template>
              <h1 class="tieu-de">PHIẾU LƯƠNG<xsl:if test="$ky != ''"> THÁNG <xsl:value-of select="$ky"/></xsl:if></h1>
              <div class="thong-bao">
                <xsl:choose>
                  <xsl:when test="not($bang)">
                    <xsl:text>Chưa có bảng lương</xsl:text>
                    <xsl:if test="$ky != ''"> tháng <xsl:value-of select="$ky"/></xsl:if>
                    <xsl:text>. Hãy tính lương trước khi in phiếu lương.</xsl:text>
                  </xsl:when>
                  <xsl:when test="string($maNV) = ''">Bảng lương tháng <xsl:value-of select="$ky"/> chưa có nhân viên nào.</xsl:when>
                  <xsl:otherwise>Bảng lương tháng <xsl:value-of select="$ky"/> không có nhân viên <xsl:value-of select="$maNV"/>.</xsl:otherwise>
                </xsl:choose>
              </div>
            </div>
          </xsl:otherwise>
        </xsl:choose>
      </body>
    </html>
  </xsl:template>

  <!-- ============================== MỘT PHIẾU LƯƠNG ============================== -->

  <xsl:template match="ChiTietLuong" mode="phieu">
    <xsl:variable name="bl" select=".."/>
    <xsl:variable name="kyPhieu" select="concat(format-number($bl/@Thang, '00'), '/', $bl/@Nam)"/>
    <xsl:variable name="soNgayThang">
      <xsl:call-template name="SoNgayTrongThang">
        <xsl:with-param name="thang" select="number($bl/@Thang)"/>
        <xsl:with-param name="nam" select="number($bl/@Nam)"/>
      </xsl:call-template>
    </xsl:variable>
    <!-- Nhân viên bán thời gian hưởng lương theo giờ. -->
    <xsl:variable name="theoGio" select="LoaiHinh = 'BanThoiGian' or (number(LuongCoBan) = 0 and number(LuongTheoGio) &gt; 0)"/>

    <div>
      <xsl:attribute name="class">
        <xsl:text>trang phieu</xsl:text>
        <xsl:if test="position() != last()"> ngat-trang</xsl:if>
      </xsl:attribute>

      <xsl:call-template name="DauTrang">
        <xsl:with-param name="tenNhaHang" select="$tenNhaHang"/>
        <xsl:with-param name="diaChi" select="$diaChi"/>
        <xsl:with-param name="soDienThoai" select="$soDienThoai"/>
        <xsl:with-param name="ngayIn" select="$ngayIn"/>
        <xsl:with-param name="loaiChungTu" select="'Phiếu lương'"/>
      </xsl:call-template>

      <h1 class="tieu-de">PHIẾU LƯƠNG THÁNG <xsl:value-of select="$kyPhieu"/></h1>
      <div class="phu-de">
        <xsl:value-of select="concat('Kỳ lương từ 01/', $kyPhieu, ' đến ', $soNgayThang, '/', $kyPhieu, ' · ')"/>
        <xsl:call-template name="NhanTrangThaiBangLuong">
          <xsl:with-param name="ma" select="$bl/@TrangThai"/>
        </xsl:call-template>
      </div>

      <!-- Thông tin nhân viên -->
      <h2 class="muc">Thông tin nhân viên</h2>
      <table class="thong-tin">
        <tr>
          <td class="nhan-tt">Mã nhân viên</td>
          <td class="gia-tri-tt dam"><xsl:value-of select="@MaNV"/></td>
          <td class="nhan-tt">Bộ phận</td>
          <td class="gia-tri-tt"><xsl:value-of select="TenBoPhan"/></td>
        </tr>
        <tr>
          <td class="nhan-tt">Họ và tên</td>
          <td class="gia-tri-tt ho-ten"><xsl:value-of select="HoTen"/></td>
          <td class="nhan-tt">Loại hình</td>
          <td class="gia-tri-tt">
            <xsl:call-template name="TenLoaiHinh"><xsl:with-param name="ma" select="LoaiHinh"/></xsl:call-template>
          </td>
        </tr>
        <tr>
          <xsl:choose>
            <xsl:when test="$theoGio">
              <td class="nhan-tt">Lương theo giờ</td>
              <td class="gia-tri-tt"><xsl:call-template name="Tien"><xsl:with-param name="so" select="LuongTheoGio"/></xsl:call-template> đ/giờ</td>
            </xsl:when>
            <xsl:otherwise>
              <td class="nhan-tt">Lương cơ bản</td>
              <td class="gia-tri-tt"><xsl:call-template name="Tien"><xsl:with-param name="so" select="LuongCoBan"/></xsl:call-template> đ/tháng</td>
            </xsl:otherwise>
          </xsl:choose>
          <td class="nhan-tt">Ngày công chuẩn</td>
          <td class="gia-tri-tt"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="NgayCongChuan"/></xsl:call-template> ngày</td>
        </tr>
      </table>

      <!-- Chấm công -->
      <h2 class="muc">Chấm công trong tháng</h2>
      <table class="o-so cham-cong">
        <tr>
          <td class="o">
            <div class="nhan-o">Ngày công</div>
            <div class="gia-tri">
              <xsl:call-template name="SoLe"><xsl:with-param name="so" select="NgayCong"/></xsl:call-template>
              <span class="phu"> / <xsl:call-template name="SoLe"><xsl:with-param name="so" select="NgayCongChuan"/></xsl:call-template></span>
            </div>
          </td>
          <td class="khe"></td>
          <td class="o">
            <div class="nhan-o">Giờ làm</div>
            <div class="gia-tri"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="SoGioLam"/></xsl:call-template><span class="phu"> giờ</span></div>
          </td>
          <td class="khe"></td>
          <td class="o">
            <div class="nhan-o">Giờ tăng ca</div>
            <div class="gia-tri"><xsl:call-template name="SoLe"><xsl:with-param name="so" select="SoGioTangCa"/></xsl:call-template><span class="phu"> giờ</span></div>
          </td>
          <td class="khe"></td>
          <td>
            <xsl:attribute name="class">o<xsl:if test="number(SoLanDiMuon) &gt; 0"> o-vang</xsl:if></xsl:attribute>
            <div class="nhan-o">Đi muộn</div>
            <div class="gia-tri"><xsl:value-of select="SoLanDiMuon"/><span class="phu"> lần</span></div>
            <div class="phu-dong"><xsl:value-of select="SoPhutDiMuon"/> phút</div>
          </td>
          <td class="khe"></td>
          <td class="o">
            <div class="nhan-o">Nghỉ có phép</div>
            <div class="gia-tri"><xsl:value-of select="SoNgayNghiCoPhep"/><span class="phu"> ngày</span></div>
          </td>
          <td class="khe"></td>
          <td>
            <xsl:attribute name="class">o<xsl:if test="number(SoNgayNghiKhongPhep) &gt; 0"> o-do</xsl:if></xsl:attribute>
            <div class="nhan-o">Nghỉ không phép</div>
            <div class="gia-tri"><xsl:value-of select="SoNgayNghiKhongPhep"/><span class="phu"> ngày</span></div>
          </td>
        </tr>
      </table>

      <!-- Thu nhập / khấu trừ (hai cột) -->
      <h2 class="muc">Chi tiết thu nhập và khấu trừ (đơn vị: đồng)</h2>
      <table class="bang luong-ct">
        <colgroup>
          <col style="width: 35%"/><col style="width: 15%"/><col style="width: 35%"/><col style="width: 15%"/>
        </colgroup>
        <thead>
          <tr>
            <th colspan="2">CÁC KHOẢN THU NHẬP</th>
            <th colspan="2" class="th-tru">CÁC KHOẢN KHẤU TRỪ</th>
          </tr>
        </thead>
        <tbody>
          <tr>
            <td>1. Lương ngày công
              <span class="dien-giai">
                <xsl:choose>
                  <xsl:when test="$theoGio">
                    <xsl:text>(</xsl:text>
                    <xsl:call-template name="SoLe"><xsl:with-param name="so" select="SoGioLam"/></xsl:call-template>
                    <xsl:text> giờ)</xsl:text>
                  </xsl:when>
                  <xsl:otherwise>
                    <xsl:text>(</xsl:text>
                    <xsl:call-template name="SoLe"><xsl:with-param name="so" select="NgayCong"/></xsl:call-template>
                    <xsl:text>/</xsl:text>
                    <xsl:call-template name="SoLe"><xsl:with-param name="so" select="NgayCongChuan"/></xsl:call-template>
                    <xsl:text> ngày)</xsl:text>
                  </xsl:otherwise>
                </xsl:choose>
              </span>
            </td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="LuongNgayCong"/></xsl:call-template></td>
            <td class="cot-tru">1. Phạt đi muộn <span class="dien-giai">(<xsl:value-of select="SoLanDiMuon"/> lần)</span></td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="PhatDiMuon"/></xsl:call-template></td>
          </tr>
          <tr class="chan">
            <td>2. Tăng ca
              <span class="dien-giai">(<xsl:call-template name="SoLe"><xsl:with-param name="so" select="SoGioTangCa"/></xsl:call-template> giờ)</span>
            </td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="TienTangCa"/></xsl:call-template></td>
            <td class="cot-tru">2. Phạt nghỉ không phép <span class="dien-giai">(<xsl:value-of select="SoNgayNghiKhongPhep"/> ngày)</span></td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="PhatNghiKhongPhep"/></xsl:call-template></td>
          </tr>
          <tr>
            <td>3. Phụ cấp</td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="PhuCap"/></xsl:call-template></td>
            <td class="cot-tru">3. Bảo hiểm <span class="dien-giai">(BHXH, BHYT, BHTN)</span></td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="BaoHiem"/></xsl:call-template></td>
          </tr>
          <tr class="chan">
            <td>4. Phụ cấp ca đêm</td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="PhuCapCaDem"/></xsl:call-template></td>
            <td class="cot-tru">4. Khấu trừ khác <span class="dien-giai">(tạm ứng, bồi thường…)</span></td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="KhauTruKhac"/></xsl:call-template></td>
          </tr>
          <tr>
            <td>5. Thưởng chuyên cần</td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="ThuongChuyenCan"/></xsl:call-template></td>
            <td class="cot-tru"></td>
            <td></td>
          </tr>
          <tr class="chan">
            <td>6. Thưởng khác</td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="ThuongKhac"/></xsl:call-template></td>
            <td class="cot-tru"></td>
            <td></td>
          </tr>
          <tr class="tong-cong">
            <td>TỔNG THU NHẬP</td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="TongThuNhap"/></xsl:call-template></td>
            <td class="cot-tru">TỔNG KHẤU TRỪ</td>
            <td class="so"><xsl:call-template name="Tien"><xsl:with-param name="so" select="TongKhauTru"/></xsl:call-template></td>
          </tr>
        </tbody>
      </table>

      <!-- Thực lĩnh -->
      <table class="thuc-linh">
        <tr>
          <td class="tl-nhan">
            <xsl:text>THỰC LĨNH</xsl:text>
            <div class="tl-phu">= Tổng thu nhập − Tổng khấu trừ</div>
          </td>
          <td class="tl-so">
            <xsl:call-template name="Tien"><xsl:with-param name="so" select="ThucLinh"/></xsl:call-template>
            <span class="tl-dv"> đ</span>
          </td>
        </tr>
        <xsl:if test="normalize-space(@BangChu) != ''">
          <tr>
            <td colspan="2" class="tl-chu">Bằng chữ: <i><xsl:value-of select="@BangChu"/></i></td>
          </tr>
        </xsl:if>
      </table>

      <!-- Ghi chú -->
      <div class="ghi-chu">
        <div class="gc-tieu-de">Ghi chú</div>
        <ul>
          <xsl:if test="normalize-space(GhiChu) != ''">
            <li><xsl:value-of select="GhiChu"/></li>
          </xsl:if>
          <xsl:choose>
            <xsl:when test="$bl/@TrangThai = 'TamTinh'">
              <li>Bảng lương tháng <xsl:value-of select="$kyPhieu"/> đang ở trạng thái <b>tạm tính</b>; số liệu có thể thay đổi cho đến khi được chốt.</li>
            </xsl:when>
            <xsl:otherwise>
              <li>
                <xsl:text>Bảng lương đã chốt</xsl:text>
                <xsl:if test="normalize-space($bl/NgayChot) != ''">
                  <xsl:text> ngày </xsl:text>
                  <xsl:call-template name="NgayGio"><xsl:with-param name="giaTri" select="$bl/NgayChot"/></xsl:call-template>
                </xsl:if>
                <xsl:if test="normalize-space($bl/NguoiChot) != ''"> bởi <xsl:value-of select="$bl/NguoiChot"/></xsl:if>
                <xsl:if test="$bl/@TrangThai = 'DaThanhToan'">; đã thanh toán cho nhân viên</xsl:if>
                <xsl:text>.</xsl:text>
              </li>
            </xsl:otherwise>
          </xsl:choose>
          <li>Mọi thắc mắc về lương vui lòng phản hồi bộ phận kế toán trong vòng 03 ngày làm việc kể từ ngày nhận phiếu.</li>
          <li>Phiếu lương là thông tin cá nhân, vui lòng không chia sẻ cho người khác.</li>
        </ul>
      </div>

      <xsl:call-template name="ChuKy">
        <xsl:with-param name="chucDanh1" select="'Người lập phiếu'"/>
        <xsl:with-param name="chucDanh2" select="'Người nhận lương'"/>
        <xsl:with-param name="ngayIn" select="$ngayIn"/>
        <xsl:with-param name="ten2" select="string(HoTen)"/>
      </xsl:call-template>

      <xsl:call-template name="ChanTrang">
        <xsl:with-param name="nguon" select="'Luong.xml'"/>
      </xsl:call-template>
    </div>
  </xsl:template>

  <!-- ============================== CSS RIÊNG ============================== -->

  <xsl:template name="CssPhieuLuong">
    <style type="text/css">
      .trang.phieu { max-width: 820px; }
      .phu-de .nhan { vertical-align: 1px; }

      table.thong-tin { width: 100%; border: 1px solid #E2E8F0; }
      table.thong-tin td { padding: 6px 10px; border-bottom: 1px solid #E2E8F0; vertical-align: middle; }
      td.nhan-tt { width: 17%; color: #64748B; background: #F8FAFC; white-space: nowrap; }
      td.gia-tri-tt { width: 33%; }
      td.ho-ten { font-weight: 700; font-size: 14px; color: #0F172A; }

      table.cham-cong td.o { width: 16%; padding: 7px 10px; }
      table.cham-cong .nhan-o { white-space: normal; font-size: 10.5px; }
      table.cham-cong .gia-tri { font-size: 17px; }
      .gia-tri .phu { font-size: 11px; font-weight: 400; color: #64748B; }
      .phu-dong { font-size: 11px; color: #64748B; }
      table.o-so td.o.o-vang { border-left-color: #F59E0B; }
      table.o-so td.o.o-do { border-left-color: #DC2626; }

      table.luong-ct th.th-tru { background: #334155; border-color: #1E293B; }
      table.luong-ct td.cot-tru { border-left: 2px solid #CBD5E1; }
      table.luong-ct tr.tong-cong td.cot-tru { border-left: 2px solid #CBD5E1; }
      .dien-giai { color: #64748B; font-size: 11.5px; }

      table.thuc-linh { width: 100%; margin-top: 14px; border: 2px solid #EA580C; background: #FFF7ED; }
      table.thuc-linh td { padding: 10px 16px; vertical-align: middle; }
      td.tl-nhan { font-size: 18px; font-weight: 700; color: #9A3412; letter-spacing: 1px; white-space: nowrap; }
      .tl-phu { font-size: 11px; font-weight: 400; color: #9A3412; letter-spacing: 0; }
      td.tl-so { text-align: right; font-size: 28px; font-weight: 700; color: #C2410C; white-space: nowrap; }
      .tl-dv { font-size: 16px; }
      td.tl-chu { border-top: 1px dashed #FDBA74; color: #7C2D12; padding-top: 8px; }

      .ghi-chu { margin-top: 12px; font-size: 12px; color: #475569; }
      .ghi-chu ul { margin: 3px 0 0; padding-left: 18px; }
      .ghi-chu li { margin: 1px 0; }
      .gc-tieu-de { font-weight: 700; color: #334155; }

      @media print {
        body { font-size: 12px; }
        .trang.phieu h1.tieu-de { margin-top: 14px; }
        table.chu-ky { margin-top: 16px; }
        table.chu-ky tr.cho-ky td { height: 62px; }
      }
    </style>
  </xsl:template>

</xsl:stylesheet>
