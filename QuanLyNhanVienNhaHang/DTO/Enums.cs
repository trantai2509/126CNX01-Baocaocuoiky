namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>Giới tính. Lưu trong XML dưới dạng mã: Nam | Nu.</summary>
    public enum GioiTinh
    {
        Nam,
        Nu
    }

    /// <summary>
    /// Loại hình làm việc: ToanThoiGian (hưởng lương tháng theo ngày công)
    /// hoặc BanThoiGian (hưởng lương theo giờ làm thực tế).
    /// </summary>
    public enum LoaiHinhLamViec
    {
        ToanThoiGian,
        BanThoiGian
    }

    /// <summary>Tình trạng làm việc của nhân viên.</summary>
    public enum TrangThaiNhanVien
    {
        DangLam,
        TamNghi,
        DaNghiViec
    }

    /// <summary>Kết quả chấm công của một ca làm đã được phân.</summary>
    public enum TrangThaiChamCong
    {
        DungGio,
        DiMuon,
        VeSom,
        DiMuonVeSom,
        NghiCoPhep,
        NghiKhongPhep
    }

    /// <summary>Vòng đời của bảng lương tháng: TamTinh → DaChot → DaThanhToan.</summary>
    public enum TrangThaiBangLuong
    {
        TamTinh,
        DaChot,
        DaThanhToan
    }

    /// <summary>Vai trò của tài khoản đăng nhập, dùng để phân quyền.</summary>
    public enum VaiTro
    {
        QuanTri,
        QuanLy,
        KeToan
    }
}
