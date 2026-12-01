
using System;

namespace QuanLyCuaHangMayTinh.DTO
{
    public class PhieuNhapDTO
    {
        public int MaPN { get; set; }

        public int MaNCC { get; set; }

        public int MaNV { get; set; }

        public string TenNCC { get; set; } = "";

        public string TenNV { get; set; } = "";

        public DateTime NgayNhap { get; set; }

        public decimal TongTien { get; set; }
    }
}
