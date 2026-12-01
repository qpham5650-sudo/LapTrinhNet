
using System.Collections.Generic;
using QuanLyCuaHangMayTinh.DAL;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.BUS
{
    public class KhachHangBUS
    {
        private KhachHangDAL dal = new KhachHangDAL();

        public List<KhachHangDTO> LayDanhSach()
        {
            return dal.LayDanhSach();
        }

        public bool ThemKhachHang(KhachHangDTO khachHang)
        {
            if (string.IsNullOrWhiteSpace(khachHang.TenKH))
                return false;

            return dal.ThemKhachHang(khachHang);
        }

        public bool SuaKhachHang(KhachHangDTO khachHang)
        {
            if (khachHang.MaKH <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(khachHang.TenKH))
                return false;

            return dal.SuaKhachHang(khachHang);
        }

        public bool XoaKhachHang(int maKH)
        {
            if (maKH <= 0)
                return false;

            return dal.XoaKhachHang(maKH);
        }

        public List<KhachHangDTO> TimKhachHang(string tuKhoa)
        {
            return dal.TimKhachHang(tuKhoa);
        }
    }
}
