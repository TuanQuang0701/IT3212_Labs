using System;

namespace Labs.DTO
{
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string MaKhoa { get; set; }
        public decimal DiemTB { get; set; }
    }

    public class SanPham
    {
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string DanhMuc { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }

        public decimal ThanhTien
        {
            get
            {
                return DonGia * SoLuong;
            }
        }
    }
}
