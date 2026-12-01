using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangMayTinh.DTO;
using QuanLyCuaHangMayTinh.Utils;

namespace QuanLyCuaHangMayTinh.DAL
{
    public class SanPhamDAL
    {
        public List<SanPhamDTO> LayDanhSach()
        {
            List<SanPhamDTO> danhSach = new List<SanPhamDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"SELECT MaSP, TenSP, MaDanhMuc, DonGia, SoLuong, MoTa
                               FROM SanPham";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        SanPhamDTO sanPham = new SanPhamDTO();

                        sanPham.MaSP = Convert.ToInt32(doc["MaSP"]);
                        sanPham.TenSP = doc["TenSP"].ToString() ?? "";
                        sanPham.MaDanhMuc = Convert.ToInt32(doc["MaDanhMuc"]);
                        sanPham.DonGia = Convert.ToDecimal(doc["DonGia"]);
                        sanPham.SoLuong = Convert.ToInt32(doc["SoLuong"]);
                        sanPham.MoTa = doc["MoTa"] == DBNull.Value
                            ? ""
                            : doc["MoTa"].ToString() ?? "";

                        danhSach.Add(sanPham);
                    }
                }
            }

            return danhSach;
        }

        public bool ThemSanPham(SanPhamDTO sanPham)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"INSERT INTO SanPham
                               (TenSP, MaDanhMuc, DonGia, SoLuong, MoTa)
                               VALUES
                               (@Ten, @DanhMuc, @Gia, @SoLuong, @MoTa)";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@Ten", sanPham.TenSP);
                    lenh.Parameters.AddWithValue("@DanhMuc", sanPham.MaDanhMuc);
                    lenh.Parameters.AddWithValue("@Gia", sanPham.DonGia);
                    lenh.Parameters.AddWithValue("@SoLuong", sanPham.SoLuong);
                    lenh.Parameters.AddWithValue("@MoTa", sanPham.MoTa);

                    return lenh.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SuaSanPham(SanPhamDTO sanPham)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"UPDATE SanPham
                               SET TenSP = @Ten,
                                   MaDanhMuc = @DanhMuc,
                                   DonGia = @Gia,
                                   SoLuong = @SoLuong,
                                   MoTa = @MoTa
                               WHERE MaSP = @Ma";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@Ten", sanPham.TenSP);
                    lenh.Parameters.AddWithValue("@DanhMuc", sanPham.MaDanhMuc);
                    lenh.Parameters.AddWithValue("@Gia", sanPham.DonGia);
                    lenh.Parameters.AddWithValue("@SoLuong", sanPham.SoLuong);
                    lenh.Parameters.AddWithValue("@MoTa", sanPham.MoTa);
                    lenh.Parameters.AddWithValue("@Ma", sanPham.MaSP);

                    return lenh.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaSanPham(int maSP)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = "DELETE FROM SanPham WHERE MaSP = @Ma";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@Ma", maSP);

                    return lenh.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<SanPhamDTO> TimSanPham(string tuKhoa)
        {
            List<SanPhamDTO> danhSach = new List<SanPhamDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"SELECT MaSP, TenSP, MaDanhMuc, DonGia, SoLuong, MoTa
                               FROM SanPham
                               WHERE TenSP LIKE @TuKhoa";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                    using (SqlDataReader doc = lenh.ExecuteReader())
                    {
                        while (doc.Read())
                        {
                            SanPhamDTO sanPham = new SanPhamDTO();

                            sanPham.MaSP = Convert.ToInt32(doc["MaSP"]);
                            sanPham.TenSP = doc["TenSP"].ToString() ?? "";
                            sanPham.MaDanhMuc = Convert.ToInt32(doc["MaDanhMuc"]);
                            sanPham.DonGia = Convert.ToDecimal(doc["DonGia"]);
                            sanPham.SoLuong = Convert.ToInt32(doc["SoLuong"]);
                            sanPham.MoTa = doc["MoTa"] == DBNull.Value
                                ? ""
                                : doc["MoTa"].ToString() ?? "";

                            danhSach.Add(sanPham);
                        }
                    }
                }
            }

            return danhSach;
        }
    }
}