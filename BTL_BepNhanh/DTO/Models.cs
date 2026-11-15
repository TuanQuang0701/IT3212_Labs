namespace BepNhanh.DTO
{
    public sealed class TaiKhoan
    {
        public int Id { get; }
        public string HoTen { get; }
        public string VaiTro { get; }
        public int NhaHangId { get; }
        internal TaiKhoan(int id, string hoTen, string vaiTro, int nhaHangId)
        { Id = id; HoTen = hoTen; VaiTro = vaiTro; NhaHangId = nhaHangId; }
    }

    public sealed class DongGio
    {
        public int MonId { get; set; }
        public string Ten { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien => Gia * SoLuong;
    }
}
