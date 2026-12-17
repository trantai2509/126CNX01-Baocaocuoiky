-- ============================================================================
-- DỮ LIỆU MẪU CHI NHÁNH 2 (QLNV_SenVang_BranchSync) — NHÀ HÀNG SEN VÀNG
-- Ghi chú: Hệ thống tự đồng bộ dữ liệu thực từ Data\*.xml vào Primary DB
-- và khởi tạo dữ liệu Chi nhánh 2 nếu trống qua SqlDbManager.cs.
-- ============================================================================

USE [QLNV_SenVang_BranchSync];
GO

IF NOT EXISTS (SELECT 1 FROM dbo.BoPhan WHERE MaBP = N'BP09')
BEGIN
    INSERT INTO dbo.BoPhan (MaBP, TenBoPhan, MoTa, MaTruongBoPhan)
    VALUES
        (N'BP01', N'Phục vụ', N'Đón khách, order món, phục vụ bàn', N'NV002'),
        (N'BP02', N'Bếp', N'Sơ chế, chế biến món ăn, bảo đảm VSATTP', N'NV006'),
        (N'BP09', N'Chi nhánh 2 - Sảnh Quận 3', N'Tổ phục vụ và điều phối sảnh chi nhánh Quận 3', N'NV201');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CaLam WHERE MaCa = N'CA05')
BEGIN
    INSERT INTO dbo.CaLam (MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa)
    VALUES
        (N'CA01', N'Ca sáng', N'06:00', N'14:00', 1.00, 16, N'#F59E0B', N'Phục vụ bữa sáng và trưa'),
        (N'CA05', N'Ca tiệc tối CN2', N'18:00', N'23:00', 1.25, 10, N'#EC4899', N'Ca cao điểm chi nhánh Quận 3');
END;
GO
