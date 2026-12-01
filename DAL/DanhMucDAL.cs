using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangMayTinh.DTO;
using QuanLyCuaHangMayTinh.Utils;

namespace QuanLyCuaHangMayTinh.DAL
{
    public class DanhMucDAL
    {
        public List<DanhMucDTO> LayDanhSach()
        {
            List<DanhMucDTO> danhSach = new List<DanhMucDTO>();

            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = "SELECT MaDanhMuc, TenDanhMuc FROM DanhMuc";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        DanhMucDTO danhMuc = new DanhMucDTO();

                        danhMuc.MaDanhMuc = Convert.ToInt32(doc["MaDanhMuc"]);
                        danhMuc.TenDanhMuc = doc["TenDanhMuc"].ToString() ?? "";

                        danhSach.Add(danhMuc);
                    }
                }
            }

            return danhSach;
        }

        public bool ThemDanhMuc(DanhMucDTO danhMuc)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = "INSERT INTO DanhMuc (TenDanhMuc) VALUES (@Ten)";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@Ten", danhMuc.TenDanhMuc);

                    return lenh.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SuaDanhMuc(DanhMucDTO danhMuc)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = "UPDATE DanhMuc SET TenDanhMuc = @Ten WHERE MaDanhMuc = @Ma";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@Ten", danhMuc.TenDanhMuc);
                    lenh.Parameters.AddWithValue("@Ma", danhMuc.MaDanhMuc);

                    return lenh.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaDanhMuc(int maDanhMuc)
        {
            using (SqlConnection ketNoi = CSDL.TaoKetNoi())
            {
                ketNoi.Open();

                string sql = "DELETE FROM DanhMuc WHERE MaDanhMuc = @Ma";

                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@Ma", maDanhMuc);

                    return lenh.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}