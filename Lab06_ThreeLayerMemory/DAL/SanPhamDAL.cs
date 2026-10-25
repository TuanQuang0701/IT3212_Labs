using System.Collections.Generic;
using Labs.DTO;

namespace Labs.DAL
{
    public class SanPhamDAL
    {
        internal readonly List<string> Categories = new List<string>
        {
            "Thiết bị",
            "Văn phòng"
        };
        internal readonly List<SanPham> Products = new List<SanPham>
        {
            new SanPham
            {
                Ma = "SP01",
                Ten = "Bàn phím",
                DanhMuc = "Thiết bị",
                DonGia = 150000,
                SoLuong = 4
            },
            new SanPham
            {
                Ma = "SP02",
                Ten = "Chuột",
                DanhMuc = "Thiết bị",
                DonGia = 100000,
                SoLuong = 6
            },
            new SanPham
            {
                Ma = "SP03",
                Ten = "Sổ tay",
                DanhMuc = "Văn phòng",
                DonGia = 25000,
                SoLuong = 12
            }
        };
    }
}
