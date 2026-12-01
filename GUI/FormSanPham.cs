
using System;
using System.Windows.Forms;
using QuanLyCuaHangMayTinh.BUS;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.GUI
{
    public class FormSanPham : Form
    {
        private SanPhamBUS bus = new SanPhamBUS();
        private DanhMucBUS busDanhMuc = new DanhMucBUS();

        private DataGridView dgvSanPham = new DataGridView();

        private TextBox txtTenSP = new TextBox();
        private TextBox txtDonGia = new TextBox();
        private TextBox txtSoLuong = new TextBox();
        private TextBox txtMoTa = new TextBox();
        private TextBox txtTimKiem = new TextBox();

        private ComboBox cboDanhMuc = new ComboBox();

        private Button btnThem = new Button();
        private Button btnSua = new Button();
        private Button btnXoa = new Button();
        private Button btnLamMoi = new Button();
        private Button btnTim = new Button();

        private int maSP = 0;

        public FormSanPham()
        {
            TaoGiaoDien();
            TaiDanhMuc();
            TaiDanhSach();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Quản lý sản phẩm";
            this.Size = new System.Drawing.Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTen = new Label();
            lblTen.Text = "Tên sản phẩm:";
            lblTen.SetBounds(20, 20, 120, 25);

            txtTenSP.SetBounds(140, 20, 250, 25);

            Label lblDanhMuc = new Label();
            lblDanhMuc.Text = "Danh mục:";
            lblDanhMuc.SetBounds(20, 60, 120, 25);

            cboDanhMuc.SetBounds(140, 60, 250, 25);
            cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblGia = new Label();
            lblGia.Text = "Đơn giá:";
            lblGia.SetBounds(420, 20, 100, 25);

            txtDonGia.SetBounds(520, 20, 200, 25);

            Label lblSoLuong = new Label();
            lblSoLuong.Text = "Số lượng:";
            lblSoLuong.SetBounds(420, 60, 100, 25);

            txtSoLuong.SetBounds(520, 60, 200, 25);

            Label lblMoTa = new Label();
            lblMoTa.Text = "Mô tả:";
            lblMoTa.SetBounds(20, 100, 120, 25);

            txtMoTa.SetBounds(140, 100, 580, 60);
            txtMoTa.Multiline = true;

            btnThem.Text = "Thêm";
            btnThem.SetBounds(750, 20, 100, 35);
            btnThem.Click += BtnThem_Click;

            btnSua.Text = "Sửa";
            btnSua.SetBounds(750, 65, 100, 35);
            btnSua.Click += BtnSua_Click;

            btnXoa.Text = "Xóa";
            btnXoa.SetBounds(860, 20, 100, 35);
            btnXoa.Click += BtnXoa_Click;

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.SetBounds(860, 65, 100, 35);
            btnLamMoi.Click += BtnLamMoi_Click;

            Label lblTim = new Label();
            lblTim.Text = "Tìm sản phẩm:";
            lblTim.SetBounds(20, 180, 120, 25);

            txtTimKiem.SetBounds(140, 180, 300, 25);

            btnTim.Text = "Tìm";
            btnTim.SetBounds(450, 175, 100, 35);
            btnTim.Click += BtnTim_Click;

            dgvSanPham.SetBounds(20, 230, 940, 350);
            dgvSanPham.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.MultiSelect = false;
            dgvSanPham.ReadOnly = true;
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.CellClick += DgvSanPham_CellClick;

            this.Controls.Add(lblTen);
            this.Controls.Add(txtTenSP);

            this.Controls.Add(lblDanhMuc);
            this.Controls.Add(cboDanhMuc);

            this.Controls.Add(lblGia);
            this.Controls.Add(txtDonGia);

            this.Controls.Add(lblSoLuong);
            this.Controls.Add(txtSoLuong);

            this.Controls.Add(lblMoTa);
            this.Controls.Add(txtMoTa);

            this.Controls.Add(btnThem);
            this.Controls.Add(btnSua);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnLamMoi);

            this.Controls.Add(lblTim);
            this.Controls.Add(txtTimKiem);
            this.Controls.Add(btnTim);

            this.Controls.Add(dgvSanPham);
        }

        private void TaiDanhMuc()
        {
            cboDanhMuc.DataSource = busDanhMuc.LayDanhSach();
            cboDanhMuc.DisplayMember = "TenDanhMuc";
            cboDanhMuc.ValueMember = "MaDanhMuc";
        }

        private void TaiDanhSach()
        {
            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource = bus.LayDanhSach();
        }

        private SanPhamDTO LayDuLieu()
        {
            SanPhamDTO sanPham = new SanPhamDTO();

            sanPham.MaSP = maSP;
            sanPham.TenSP = txtTenSP.Text.Trim();
            sanPham.MaDanhMuc = Convert.ToInt32(cboDanhMuc.SelectedValue);
            sanPham.DonGia = decimal.Parse(txtDonGia.Text);
            sanPham.SoLuong = int.Parse(txtSoLuong.Text);
            sanPham.MoTa = txtMoTa.Text.Trim();

            return sanPham;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                SanPhamDTO sanPham = LayDuLieu();

                bool ketQua = bus.ThemSanPham(sanPham);

                MessageBox.Show(
                    ketQua ? "Thêm sản phẩm thành công!" : "Thêm sản phẩm thất bại!");

                TaiDanhSach();
                LamMoi();
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập đầy đủ và đúng dữ liệu!");
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try
            {
                SanPhamDTO sanPham = LayDuLieu();

                bool ketQua = bus.SuaSanPham(sanPham);

                MessageBox.Show(
                    ketQua ? "Sửa sản phẩm thành công!" : "Sửa sản phẩm thất bại!");

                TaiDanhSach();
                LamMoi();
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập đầy đủ và đúng dữ liệu!");
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (maSP == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            DialogResult ketQuaXacNhan = MessageBox.Show(
                "Bạn có muốn xóa sản phẩm này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQuaXacNhan == DialogResult.Yes)
            {
                bool ketQua = bus.XoaSanPham(maSP);

                MessageBox.Show(
                    ketQua ? "Xóa sản phẩm thành công!" : "Xóa sản phẩm thất bại!");

                TaiDanhSach();
                LamMoi();
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            TaiDanhSach();
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource = bus.TimSanPham(txtTimKiem.Text.Trim());
        }

        private void DgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow dong = dgvSanPham.Rows[e.RowIndex];

                maSP = Convert.ToInt32(dong.Cells["MaSP"].Value);

                txtTenSP.Text = dong.Cells["TenSP"].Value?.ToString();

                cboDanhMuc.SelectedValue =
                    Convert.ToInt32(dong.Cells["MaDanhMuc"].Value);

                txtDonGia.Text = dong.Cells["DonGia"].Value?.ToString();

                txtSoLuong.Text = dong.Cells["SoLuong"].Value?.ToString();

                txtMoTa.Text = dong.Cells["MoTa"].Value?.ToString();
            }
        }

        private void LamMoi()
        {
            maSP = 0;

            txtTenSP.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
            txtMoTa.Clear();
            txtTimKiem.Clear();

            if (cboDanhMuc.Items.Count > 0)
                cboDanhMuc.SelectedIndex = 0;
        }
    }
}

