<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" doctype-system="about:legacy-compat" />

  <xsl:template match="/NhaHangSenVang">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Báo cáo nhân sự phân cấp — Nhà hàng Sen Vàng</title>
        <style>
          * { box-sizing: border-box; font-family: 'Segoe UI', Arial, sans-serif; }
          body { margin: 24px; background: #F8FAFC; color: #0F172A; }
          .header { background: #1E293B; color: #FFFFFF; padding: 20px 24px; border-radius: 10px; border-left: 6px solid #EA580C; }
          .header h1 { margin: 0 0 6px 0; font-size: 20px; }
          .header p { margin: 0; font-size: 13px; color: #CBD5E1; }
          .summary { display: flex; gap: 16px; margin: 18px 0; }
          .kpi { flex: 1; background: #FFFFFF; border: 1px solid #E2E8F0; border-radius: 8px; padding: 14px 16px; }
          .kpi .lbl { font-size: 12px; color: #64748B; text-transform: uppercase; letter-spacing: .5px; }
          .kpi .val { font-size: 22px; font-weight: 700; color: #EA580C; margin-top: 4px; }
          .dept { background: #FFFFFF; border: 1px solid #E2E8F0; border-radius: 10px; margin-bottom: 18px; overflow: hidden; }
          .dept-head { background: #FFF7ED; padding: 12px 16px; border-bottom: 1px solid #FED7AA; display: flex; justify-content: space-between; align-items: center; }
          .dept-title { font-size: 15px; font-weight: 700; color: #9A3412; }
          .dept-meta { font-size: 12px; color: #7C2D12; }
          table { width: 100%; border-collapse: collapse; font-size: 13px; }
          th { background: #F8FAFC; color: #475569; font-weight: 600; text-align: left; padding: 9px 12px; border-bottom: 1px solid #E2E8F0; }
          td { padding: 8px 12px; border-bottom: 1px solid #F1F5F9; vertical-align: top; }
          .badge { display: inline-block; padding: 2px 8px; border-radius: 999px; font-size: 11px; font-weight: 600; background: #DCFCE7; color: #166534; }
          .badge-warn { background: #FEF3C7; color: #92400E; }
          .badge-off { background: #FEE2E2; color: #991B1B; }
          .ca-chip { display: inline-block; margin: 2px 4px 2px 0; padding: 2px 7px; border-radius: 4px; background: #EFF6FF; color: #1D4ED8; font-size: 11px; }
          .right { text-align: right; }
          @media print { body { background: #FFFFFF; margin: 12px; } }
        </style>
      </head>
      <body>
        <div class="header">
          <h1>NHÀ HÀNG SEN VÀNG — BÁO CÁO NHÂN SỰ &amp; LỊCH CA PHÂN CẤP (XML/SQL -&gt; XSLT)</h1>
          <p>Nguồn dữ liệu: <xsl:value-of select="@Nguon" /> · Thời gian xuất: <xsl:value-of select="@ThoiGianXuat" /></p>
        </div>

        <div class="summary">
          <div class="kpi">
            <div class="lbl">Số bộ phận</div>
            <div class="val"><xsl:value-of select="@TongBoPhan" /></div>
          </div>
          <div class="kpi">
            <div class="lbl">Tổng nhân sự</div>
            <div class="val"><xsl:value-of select="@TongNhanVien" /></div>
          </div>
          <div class="kpi">
            <div class="lbl">Tổng quỹ lương cơ bản</div>
            <div class="val"><xsl:value-of select="format-number(sum(BoPhan/DanhSachNhanVien/NhanVien/LuongCoBan), '#,##0')" /> đ</div>
          </div>
        </div>

        <xsl:for-each select="BoPhan">
          <div class="dept">
            <div class="dept-head">
              <span class="dept-title"><xsl:value-of select="@MaBP" /> — <xsl:value-of select="@TenBoPhan" /></span>
              <span class="dept-meta"> &#160;|&#160; Quân số: <xsl:value-of select="@SoNhanVien" /> · Trưởng bộ phận: <xsl:value-of select="@MaTruongBoPhan" /></span>
            </div>
            <table>
              <thead>
                <tr>
                  <th style="width:80px;">Mã NV</th>
                  <th style="width:180px;">Họ và tên</th>
                  <th style="width:170px;">Chức vụ</th>
                  <th style="width:110px;">Loại hình</th>
                  <th style="width:120px;" class="right">Mức lương</th>
                  <th style="width:105px;">Trạng thái</th>
                  <th>Lịch ca gần đây</th>
                </tr>
              </thead>
              <tbody>
                <xsl:for-each select="DanhSachNhanVien/NhanVien">
                  <tr>
                    <td><b><xsl:value-of select="@MaNV" /></b></td>
                    <td><xsl:value-of select="HoTen" /></td>
                    <td><xsl:value-of select="ChucVu" /></td>
                    <td>
                      <xsl:choose>
                        <xsl:when test="LoaiHinh = 'ToanThoiGian'">Toàn thời gian</xsl:when>
                        <xsl:otherwise>Bán thời gian</xsl:otherwise>
                      </xsl:choose>
                    </td>
                    <td class="right">
                      <xsl:choose>
                        <xsl:when test="LoaiHinh = 'ToanThoiGian'">
                          <xsl:value-of select="format-number(LuongCoBan, '#,##0')" /> đ/tháng
                        </xsl:when>
                        <xsl:otherwise>
                          <xsl:value-of select="format-number(LuongTheoGio, '#,##0')" /> đ/giờ
                        </xsl:otherwise>
                      </xsl:choose>
                    </td>
                    <td>
                      <xsl:choose>
                        <xsl:when test="@TrangThai = 'DangLam'"><span class="badge">Đang làm</span></xsl:when>
                        <xsl:when test="@TrangThai = 'TamNghi'"><span class="badge badge-warn">Tạm nghỉ</span></xsl:when>
                        <xsl:otherwise><span class="badge badge-off">Đã nghỉ</span></xsl:otherwise>
                      </xsl:choose>
                    </td>
                    <td>
                      <xsl:for-each select="LichCaGanDay/Ca">
                        <span class="ca-chip"><xsl:value-of select="@Ngay" /> · <xsl:value-of select="." /></span>
                      </xsl:for-each>
                    </td>
                  </tr>
                </xsl:for-each>
                <xsl:if test="count(DanhSachNhanVien/NhanVien) = 0">
                  <tr><td colspan="7" style="color:#64748B; text-align:center;">(Chưa có nhân viên trong bộ phận này)</td></tr>
                </xsl:if>
              </tbody>
            </table>
          </div>
        </xsl:for-each>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
