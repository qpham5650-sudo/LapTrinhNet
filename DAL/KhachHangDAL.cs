
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangMayTinh.DTO;
using QuanLyCuaHangMayTinh.Utils;

namespace QuanLyCuaHangMayTinh.DAL
{
    public class KhachHangDAL
    {
        public List<KhachHangDTO> LayDanhSach()
        {
            List<KhachHangDTO> danhSach = new List<KhachHangDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"SELECT MaKH, TenKH, SDT, DiaChi
                               FROM KhachHang";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        KhachHangDTO khachHang = new KhachHangDTO();

                        khachHang.MaKH = Convert.ToInt32(doc["MaKH"]);
                        khachHang.TenKH = doc["TenKH"].ToString() ?? "";

                        khachHang.SDT = doc["SDT"] == DBNull.Value
                            ? ""
                            : doc["SDT"].ToString() ?? "";

                        khachHang.DiaChi = doc["DiaChi"] == DBNull.Value
                            ? ""
                            : doc["DiaChi"].ToString() ?? "";

                        danhSach.Add(khachHang);
                    }
                }
            }

            return danhSach;
        }

        public bool ThemKhachHang(KhachHangDTO khachHang)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"INSERT INTO KhachHang
                               (TenKH, SDT, DiaChi)
                               VALUES
                               (@TenKH, @SDT, @DiaChi)";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@TenKH", khachHang.TenKH);
                    lenh.Parameters.AddWithValue("@SDT",
                        string.IsNullOrWhiteSpace(khachHang.SDT)
                        ? (object)DBNull.Value : khachHang.SDT);

                    lenh.Parameters.AddWithValue("@DiaChi",
                        string.IsNullOrWhiteSpace(khachHang.DiaChi)
                        ? (object)DBNull.Value : khachHang.DiaChi);

                    return lenh.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SuaKhachHang(KhachHangDTO khachHang)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"UPDATE KhachHang
                               SET TenKH = @TenKH,
                                   SDT = @SDT,
                                   DiaChi = @DiaChi
                               WHERE MaKH = @MaKH";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@TenKH", khachHang.TenKH);
                    lenh.Parameters.AddWithValue("@SDT",
                        string.IsNullOrWhiteSpace(khachHang.SDT)
                        ? (object)DBNull.Value : khachHang.SDT);

                    lenh.Parameters.AddWithValue("@DiaChi",
                        string.IsNullOrWhiteSpace(khachHang.DiaChi)
                        ? (object)DBNull.Value : khachHang.DiaChi);

                    lenh.Parameters.AddWithValue("@MaKH", khachHang.MaKH);

                    return lenh.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaKhachHang(int maKH)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = "DELETE FROM KhachHang WHERE MaKH = @MaKH";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@MaKH", maKH);

                    return lenh.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<KhachHangDTO> TimKhachHang(string tuKhoa)
        {
            List<KhachHangDTO> danhSach = new List<KhachHangDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = @"SELECT MaKH, TenKH, SDT, DiaChi
                               FROM KhachHang
                               WHERE TenKH LIKE @TuKhoa
                                  OR SDT LIKE @TuKhoa";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                    using (SqlDataReader doc = lenh.ExecuteReader())
                    {
                        while (doc.Read())
                        {
                            KhachHangDTO khachHang = new KhachHangDTO();

                            khachHang.MaKH = Convert.ToInt32(doc["MaKH"]);
                            khachHang.TenKH = doc["TenKH"].ToString() ?? "";

                            khachHang.SDT = doc["SDT"] == DBNull.Value
                                ? ""
                                : doc["SDT"].ToString() ?? "";

                            khachHang.DiaChi = doc["DiaChi"] == DBNull.Value
                                ? ""
                                : doc["DiaChi"].ToString() ?? "";

                            danhSach.Add(khachHang);
                        }
                    }
                }
            }

            return danhSach;
        }
    }
}
