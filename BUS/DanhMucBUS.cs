using System.Collections.Generic;
using QuanLyCuaHangMayTinh.DTO;
using QuanLyCuaHangMayTinh.DAL;

namespace QuanLyCuaHangMayTinh.BUS
{
    public class DanhMucBUS
    {
        private DanhMucDAL danhMucDAL = new DanhMucDAL();

        public List<DanhMucDTO> LayDanhSach()
        {
            return danhMucDAL.LayDanhSach();
        }

        public bool ThemDanhMuc(DanhMucDTO danhMuc)
        {
            if (string.IsNullOrWhiteSpace(danhMuc.TenDanhMuc))
            {
                return false;
            }

            return danhMucDAL.ThemDanhMuc(danhMuc);
        }

        public bool SuaDanhMuc(DanhMucDTO danhMuc)
        {
            if (string.IsNullOrWhiteSpace(danhMuc.TenDanhMuc))
            {
                return false;
            }

            return danhMucDAL.SuaDanhMuc(danhMuc);
        }

        public bool XoaDanhMuc(int maDanhMuc)
        {
            if (maDanhMuc <= 0)
            {
                return false;
            }

            return danhMucDAL.XoaDanhMuc(maDanhMuc);
        }
    }
}