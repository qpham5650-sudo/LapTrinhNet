
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangMayTinh.DTO;
using QuanLyCuaHangMayTinh.Utils;

namespace QuanLyCuaHangMayTinh.DAL
{
    public class NhapHangDAL
    {
        // Lấy danh sách nhà cung cấp
        public List<NhaCungCapDTO> LayDanhSachNhaCungCap()
        {
            List<NhaCungCapDTO> danhSach =
                new List<NhaCungCapDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"
                    SELECT MaNCC, TenNCC, SDT, DiaChi
                    FROM NhaCungCap
                    ORDER BY MaNCC DESC";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        NhaCungCapDTO ncc = new NhaCungCapDTO();

                        ncc.MaNCC = Convert.ToInt32(doc["MaNCC"]);
                        ncc.TenNCC = doc["TenNCC"].ToString() ?? "";
                        ncc.SDT = doc["SDT"] == DBNull.Value
                            ? ""
                            : doc["SDT"].ToString() ?? "";
                        ncc.DiaChi = doc["DiaChi"] == DBNull.Value
                            ? ""
                            : doc["DiaChi"].ToString() ?? "";

                        danhSach.Add(ncc);
                    }
                }
            }

            return danhSach;
        }

        // Lấy danh sách nhân viên
        public List<NhanVienDTO> LayDanhSachNhanVien()
        {
            List<NhanVienDTO> danhSach =
                new List<NhanVienDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"
                    SELECT MaNV, TenNV, SDT, DiaChi
                    FROM NhanVien
                    ORDER BY MaNV";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        NhanVienDTO nv = new NhanVienDTO();

                        nv.MaNV = Convert.ToInt32(doc["MaNV"]);
                        nv.TenNV = doc["TenNV"].ToString() ?? "";
                        nv.SDT = doc["SDT"] == DBNull.Value
                            ? ""
                            : doc["SDT"].ToString() ?? "";
                        nv.DiaChi = doc["DiaChi"] == DBNull.Value
                            ? ""
                            : doc["DiaChi"].ToString() ?? "";

                        danhSach.Add(nv);
                    }
                }
            }

            return danhSach;
        }

        // Lấy danh sách sản phẩm
        public List<SanPhamDTO> LayDanhSachSanPham()
        {
            List<SanPhamDTO> danhSach =
                new List<SanPhamDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"
                    SELECT MaSP, TenSP, MaDanhMuc,
                           DonGia, SoLuong, MoTa
                    FROM SanPham
                    ORDER BY MaSP";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        SanPhamDTO sp = new SanPhamDTO();

                        sp.MaSP = Convert.ToInt32(doc["MaSP"]);
                        sp.TenSP = doc["TenSP"].ToString() ?? "";
                        sp.MaDanhMuc = Convert.ToInt32(doc["MaDanhMuc"]);
                        sp.DonGia = Convert.ToDecimal(doc["DonGia"]);
                        sp.SoLuong = Convert.ToInt32(doc["SoLuong"]);
                        sp.MoTa = doc["MoTa"] == DBNull.Value
                            ? ""
                            : doc["MoTa"].ToString() ?? "";

                        danhSach.Add(sp);
                    }
                }
            }

            return danhSach;
        }

        // Lấy danh sách phiếu nhập
        public List<PhieuNhapDTO> LayDanhSachPhieuNhap()
        {
            List<PhieuNhapDTO> danhSach =
                new List<PhieuNhapDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"
                    SELECT
                        pn.MaPN,
                        pn.MaNCC,
                        pn.MaNV,
                        ncc.TenNCC,
                        nv.TenNV,
                        pn.NgayNhap,
                        pn.TongTien
                    FROM PhieuNhap pn
                    INNER JOIN NhaCungCap ncc
                        ON pn.MaNCC = ncc.MaNCC
                    INNER JOIN NhanVien nv
                        ON pn.MaNV = nv.MaNV
                    ORDER BY pn.MaPN DESC";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        PhieuNhapDTO pn = new PhieuNhapDTO();

                        pn.MaPN = Convert.ToInt32(doc["MaPN"]);
                        pn.MaNCC = Convert.ToInt32(doc["MaNCC"]);
                        pn.MaNV = Convert.ToInt32(doc["MaNV"]);
                        pn.TenNCC = doc["TenNCC"].ToString() ?? "";
                        pn.TenNV = doc["TenNV"].ToString() ?? "";
                        pn.NgayNhap = Convert.ToDateTime(doc["NgayNhap"]);
                        pn.TongTien = Convert.ToDecimal(doc["TongTien"]);

                        danhSach.Add(pn);
                    }
                }
            }

            return danhSach;
        }

        // Lấy chi tiết phiếu nhập
        public List<ChiTietPhieuNhapDTO> LayChiTietPhieuNhap(int maPN)
        {
            List<ChiTietPhieuNhapDTO> danhSach =
                new List<ChiTietPhieuNhapDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"
                    SELECT
                        ct.MaCTPN,
                        ct.MaPN,
                        ct.MaSP,
                        sp.TenSP,
                        ct.SoLuong,
                        ct.DonGia
                    FROM ChiTietPhieuNhap ct
                    INNER JOIN SanPham sp
                        ON ct.MaSP = sp.MaSP
                    WHERE ct.MaPN = @MaPN
                    ORDER BY ct.MaCTPN";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@MaPN", maPN);

                    using (SqlDataReader doc = lenh.ExecuteReader())
                    {
                        while (doc.Read())
                        {
                            ChiTietPhieuNhapDTO ct =
                                new ChiTietPhieuNhapDTO();

                            ct.MaCTPN = Convert.ToInt32(doc["MaCTPN"]);
                            ct.MaPN = Convert.ToInt32(doc["MaPN"]);
                            ct.MaSP = Convert.ToInt32(doc["MaSP"]);
                            ct.TenSP = doc["TenSP"].ToString() ?? "";
                            ct.SoLuong = Convert.ToInt32(doc["SoLuong"]);
                            ct.DonGia = Convert.ToDecimal(doc["DonGia"]);

                            danhSach.Add(ct);
                        }
                    }
                }
            }

            return danhSach;
        }
    }
}
