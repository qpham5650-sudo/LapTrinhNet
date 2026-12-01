
using System.Collections.Generic;
using QuanLyCuaHangMayTinh.DTO;
using QuanLyCuaHangMayTinh.DAL;

namespace QuanLyCuaHangMayTinh.BUS
{
    public class SanPhamBUS
    {
        private SanPhamDAL sanPhamDAL = new SanPhamDAL();

        public List<SanPhamDTO> LayDanhSach()
        {
            return sanPhamDAL.LayDanhSach();
        }

        public bool ThemSanPham(SanPhamDTO sanPham)
        {
            if (string.IsNullOrWhiteSpace(sanPham.TenSP))
                return false;

            if (sanPham.MaDanhMuc <= 0)
                return false;

            if (sanPham.DonGia < 0)
                return false;

            if (sanPham.SoLuong < 0)
                return false;

            return sanPhamDAL.ThemSanPham(sanPham);
        }

        public bool SuaSanPham(SanPhamDTO sanPham)
        {
            if (sanPham.MaSP <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(sanPham.TenSP))
                return false;

            if (sanPham.MaDanhMuc <= 0)
                return false;

            if (sanPham.DonGia < 0)
                return false;

            if (sanPham.SoLuong < 0)
                return false;

            return sanPhamDAL.SuaSanPham(sanPham);
        }

        public bool XoaSanPham(int maSP)
        {
            if (maSP <= 0)
                return false;

            return sanPhamDAL.XoaSanPham(maSP);
        }

        public List<SanPhamDTO> TimSanPham(string tuKhoa)
        {
            return sanPhamDAL.TimSanPham(tuKhoa);
        }
    }
}
