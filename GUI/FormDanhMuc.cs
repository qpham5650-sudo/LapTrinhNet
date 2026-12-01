using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangMayTinh.BUS;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.GUI
{
    public class FormDanhMuc : Form
    {
        private DanhMucBUS danhMucBUS = new DanhMucBUS();

        private DataGridView bangDanhMuc = new DataGridView();
        private TextBox txtTenDanhMuc = new TextBox();

        private Button btnThem = new Button();
        private Button btnSua = new Button();
        private Button btnXoa = new Button();
        private Button btnLamMoi = new Button();

        public FormDanhMuc()
        {
            TaoGiaoDien();
        }

        private void TaoGiaoDien()
        {
            Text = "Quản lý danh mục";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "QUẢN LÝ DANH MỤC";
            lblTieuDe.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTieuDe.Location = new Point(280, 20);
            lblTieuDe.Size = new Size(350, 40);

            Label lblTen = new Label();
            lblTen.Text = "Tên danh mục:";
            lblTen.Location = new Point(40, 90);
            lblTen.Size = new Size(120, 30);

            txtTenDanhMuc.Location = new Point(160, 85);
            txtTenDanhMuc.Size = new Size(250, 30);

            btnThem.Text = "Thêm";
            btnThem.Location = new Point(430, 85);
            btnThem.Size = new Size(90, 35);
            btnThem.Click += (s, e) => ThemDanhMuc();

            btnSua.Text = "Sửa";
            btnSua.Location = new Point(530, 85);
            btnSua.Size = new Size(90, 35);
            btnSua.Click += (s, e) => SuaDanhMuc();

            btnXoa.Text = "Xóa";
            btnXoa.Location = new Point(630, 85);
            btnXoa.Size = new Size(90, 35);
            btnXoa.Click += (s, e) => XoaDanhMuc();

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Location = new Point(730, 85);
            btnLamMoi.Size = new Size(100, 35);
            btnLamMoi.Click += (s, e) => LamMoi();

            bangDanhMuc.Location = new Point(40, 150);
            bangDanhMuc.Size = new Size(800, 350);
            bangDanhMuc.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            bangDanhMuc.ReadOnly = true;
            bangDanhMuc.AllowUserToAddRows = false;
            bangDanhMuc.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            bangDanhMuc.MultiSelect = false;

            bangDanhMuc.CellClick += BangDanhMuc_CellClick;

            Controls.Add(lblTieuDe);
            Controls.Add(lblTen);
            Controls.Add(txtTenDanhMuc);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(bangDanhMuc);

            Load += (s, e) => TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            try
            {
                bangDanhMuc.DataSource = danhMucBUS.LayDanhSach();

                bangDanhMuc.Columns["MaDanhMuc"].HeaderText =
                    "Mã danh mục";

                bangDanhMuc.Columns["TenDanhMuc"].HeaderText =
                    "Tên danh mục";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh mục: " + ex.Message,
                    "Lỗi"
                );
            }
        }

        private void ThemDanhMuc()
        {
            string ten = txtTenDanhMuc.Text.Trim();

            if (string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                return;
            }

            try
            {
                DanhMucDTO danhMuc = new DanhMucDTO();
                danhMuc.TenDanhMuc = ten;

                if (danhMucBUS.ThemDanhMuc(danhMuc))
                {
                    MessageBox.Show("Thêm danh mục thành công!");

                    TaiDanhSach();
                    txtTenDanhMuc.Clear();
                }
                else
                {
                    MessageBox.Show("Không thể thêm danh mục!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm danh mục: " + ex.Message);
            }
        }

        private void SuaDanhMuc()
        {
            if (bangDanhMuc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!");
                return;
            }

            string tenMoi = txtTenDanhMuc.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenMoi))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục mới!");
                return;
            }

            try
            {
                DanhMucDTO danhMuc = new DanhMucDTO();

                danhMuc.MaDanhMuc = Convert.ToInt32(
                    bangDanhMuc.CurrentRow.Cells["MaDanhMuc"].Value
                );

                danhMuc.TenDanhMuc = tenMoi;

                if (danhMucBUS.SuaDanhMuc(danhMuc))
                {
                    MessageBox.Show("Sửa danh mục thành công!");

                    TaiDanhSach();
                    txtTenDanhMuc.Clear();
                }
                else
                {
                    MessageBox.Show("Không thể sửa danh mục!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa danh mục: " + ex.Message);
            }
        }

        private void XoaDanhMuc()
        {
            if (bangDanhMuc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!");
                return;
            }

            int maDanhMuc = Convert.ToInt32(
                bangDanhMuc.CurrentRow.Cells["MaDanhMuc"].Value
            );

            string tenDanhMuc =
                bangDanhMuc.CurrentRow.Cells["TenDanhMuc"].Value?.ToString() ?? "";

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa danh mục " + tenDanhMuc + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (danhMucBUS.XoaDanhMuc(maDanhMuc))
                {
                    MessageBox.Show("Xóa danh mục thành công!");

                    TaiDanhSach();
                    txtTenDanhMuc.Clear();
                }
                else
                {
                    MessageBox.Show("Không thể xóa danh mục!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa danh mục này.\n" +
                    "Có thể danh mục đang được sử dụng bởi sản phẩm.\n\n" +
                    ex.Message,
                    "Lỗi xóa"
                );
            }
        }

        private void BangDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtTenDanhMuc.Text =
                    bangDanhMuc.Rows[e.RowIndex]
                    .Cells["TenDanhMuc"].Value?.ToString() ?? "";
            }
        }

        private void LamMoi()
        {
            txtTenDanhMuc.Clear();
            TaiDanhSach();
        }
    }
}
