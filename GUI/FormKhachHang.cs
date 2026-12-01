
using System;
using System.Windows.Forms;
using QuanLyCuaHangMayTinh.BUS;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.GUI
{
    public class FormKhachHang : Form
    {
        private KhachHangBUS bus = new KhachHangBUS();

        private DataGridView dgvKhachHang = new DataGridView();

        private TextBox txtTenKH = new TextBox();
        private TextBox txtSDT = new TextBox();
        private TextBox txtDiaChi = new TextBox();
        private TextBox txtTimKiem = new TextBox();

        private Button btnThem = new Button();
        private Button btnSua = new Button();
        private Button btnXoa = new Button();
        private Button btnLamMoi = new Button();
        private Button btnTim = new Button();

        private int maKH = 0;

        public FormKhachHang()
        {
            TaoGiaoDien();
            TaiDanhSach();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Quản lý khách hàng";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTen = new Label();
            lblTen.Text = "Tên khách hàng:";
            lblTen.SetBounds(20, 20, 120, 25);

            txtTenKH.SetBounds(150, 20, 250, 25);

            Label lblSDT = new Label();
            lblSDT.Text = "Số điện thoại:";
            lblSDT.SetBounds(20, 60, 120, 25);

            txtSDT.SetBounds(150, 60, 250, 25);

            Label lblDiaChi = new Label();
            lblDiaChi.Text = "Địa chỉ:";
            lblDiaChi.SetBounds(430, 20, 100, 25);

            txtDiaChi.SetBounds(530, 20, 250, 65);

            btnThem.Text = "Thêm";
            btnThem.SetBounds(800, 20, 80, 35);
            btnThem.Click += BtnThem_Click;

            btnSua.Text = "Sửa";
            btnSua.SetBounds(890, 20, 80, 35);
            btnSua.Click += BtnSua_Click;

            btnXoa.Text = "Xóa";
            btnXoa.SetBounds(800, 65, 80, 35);
            btnXoa.Click += BtnXoa_Click;

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.SetBounds(890, 65, 80, 35);
            btnLamMoi.Click += BtnLamMoi_Click;

            Label lblTim = new Label();
            lblTim.Text = "Tìm khách hàng:";
            lblTim.SetBounds(20, 130, 120, 25);

            txtTimKiem.SetBounds(150, 130, 300, 25);

            btnTim.Text = "Tìm";
            btnTim.SetBounds(460, 125, 80, 35);
            btnTim.Click += BtnTim_Click;

            dgvKhachHang.SetBounds(20, 190, 950, 330);
            dgvKhachHang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.CellClick += DgvKhachHang_CellClick;

            this.Controls.Add(lblTen);
            this.Controls.Add(txtTenKH);

            this.Controls.Add(lblSDT);
            this.Controls.Add(txtSDT);

            this.Controls.Add(lblDiaChi);
            this.Controls.Add(txtDiaChi);

            this.Controls.Add(btnThem);
            this.Controls.Add(btnSua);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnLamMoi);

            this.Controls.Add(lblTim);
            this.Controls.Add(txtTimKiem);
            this.Controls.Add(btnTim);

            this.Controls.Add(dgvKhachHang);
        }

        private void TaiDanhSach()
        {
            dgvKhachHang.DataSource = null;
            dgvKhachHang.DataSource = bus.LayDanhSach();
        }

        private KhachHangDTO LayDuLieu()
        {
            KhachHangDTO khachHang = new KhachHangDTO();

            khachHang.MaKH = maKH;
            khachHang.TenKH = txtTenKH.Text.Trim();
            khachHang.SDT = txtSDT.Text.Trim();
            khachHang.DiaChi = txtDiaChi.Text.Trim();

            return khachHang;
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                KhachHangDTO khachHang = LayDuLieu();

                bool ketQua = bus.ThemKhachHang(khachHang);

                if (ketQua)
                {
                    MessageBox.Show("Thêm khách hàng thành công!");
                    TaiDanhSach();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Thêm khách hàng thất bại! Vui lòng kiểm tra tên khách hàng.");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi xảy ra khi thêm khách hàng!");
            }
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (maKH == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            try
            {
                KhachHangDTO khachHang = LayDuLieu();

                bool ketQua = bus.SuaKhachHang(khachHang);

                if (ketQua)
                {
                    MessageBox.Show("Sửa khách hàng thành công!");
                    TaiDanhSach();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Sửa khách hàng thất bại!");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi xảy ra khi sửa khách hàng!");
            }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (maKH == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            DialogResult ketQuaXacNhan = MessageBox.Show(
                "Bạn có muốn xóa khách hàng này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQuaXacNhan == DialogResult.Yes)
            {
                try
                {
                    bool ketQua = bus.XoaKhachHang(maKH);

                    if (ketQua)
                    {
                        MessageBox.Show("Xóa khách hàng thành công!");
                        TaiDanhSach();
                        LamMoi();
                    }
                    else
                    {
                        MessageBox.Show("Xóa khách hàng thất bại!");
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Không thể xóa khách hàng này! Có thể khách hàng đang có hóa đơn liên quan.");
                }
            }
        }

        private void BtnTim_Click(object? sender, EventArgs e)
        {
            dgvKhachHang.DataSource = null;
            dgvKhachHang.DataSource =
                bus.TimKhachHang(txtTimKiem.Text.Trim());
        }

        private void BtnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoi();
            TaiDanhSach();
        }

        private void DgvKhachHang_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow dong = dgvKhachHang.Rows[e.RowIndex];

                maKH = Convert.ToInt32(dong.Cells["MaKH"].Value);

                txtTenKH.Text =
                    dong.Cells["TenKH"].Value?.ToString() ?? "";

                txtSDT.Text =
                    dong.Cells["SDT"].Value?.ToString() ?? "";

                txtDiaChi.Text =
                    dong.Cells["DiaChi"].Value?.ToString() ?? "";
            }
        }

        private void LamMoi()
        {
            maKH = 0;

            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtTimKiem.Clear();

            dgvKhachHang.ClearSelection();
        }
    }
}
