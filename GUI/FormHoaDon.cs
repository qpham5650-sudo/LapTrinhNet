
using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangMayTinh.BUS;
using QuanLyCuaHangMayTinh.DTO;

namespace QuanLyCuaHangMayTinh.GUI
{
    public class FormHoaDon : Form
    {
        private HoaDonBUS bus = new HoaDonBUS();

        private TextBox txtTimKiem = new TextBox();

        private DateTimePicker dtpTuNgay = new DateTimePicker();
        private DateTimePicker dtpDenNgay = new DateTimePicker();

        private Button btnTimKiem = new Button();
        private Button btnLocNgay = new Button();
        private Button btnLamMoi = new Button();

        private DataGridView dgvHoaDon = new DataGridView();
        private DataGridView dgvChiTiet = new DataGridView();

        private Label lblTongHoaDon = new Label();
        private Label lblTongTien = new Label();
        private Label lblMaHoaDon = new Label();

        private List<HoaDonHienThiDTO> danhSachHoaDon =
            new List<HoaDonHienThiDTO>();

        public FormHoaDon()
        {
            TaoGiaoDien();

            dgvHoaDon.SelectionChanged +=
                DgvHoaDon_SelectionChanged;

            TaiDanhSachHoaDon();
        }

        private void TaoGiaoDien()
        {
            this.Text = "Quản lý hóa đơn";
            this.Size = new Size(1200, 780);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "QUẢN LÝ HÓA ĐƠN";
            lblTieuDe.Font = new Font(
                "Arial", 18, FontStyle.Bold);
            lblTieuDe.SetBounds(20, 15, 400, 35);

            Label lblTimKiem = new Label();
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.SetBounds(20, 65, 80, 25);

            txtTimKiem.SetBounds(105, 62, 230, 30);

            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.SetBounds(350, 60, 100, 35);
            btnTimKiem.Click += BtnTimKiem_Click;

            Label lblTuNgay = new Label();
            lblTuNgay.Text = "Từ ngày:";
            lblTuNgay.SetBounds(480, 65, 65, 25);

            dtpTuNgay.SetBounds(545, 62, 145, 30);
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.ShowCheckBox = true;
            dtpTuNgay.Checked = false;

            Label lblDenNgay = new Label();
            lblDenNgay.Text = "Đến ngày:";
            lblDenNgay.SetBounds(710, 65, 75, 25);

            dtpDenNgay.SetBounds(785, 62, 145, 30);
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.ShowCheckBox = true;
            dtpDenNgay.Checked = false;

            btnLocNgay.Text = "Lọc ngày";
            btnLocNgay.SetBounds(950, 60, 100, 35);
            btnLocNgay.Click += BtnLocNgay_Click;

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.SetBounds(1060, 60, 100, 35);
            btnLamMoi.Click += BtnLamMoi_Click;

            Label lblDanhSach = new Label();
            lblDanhSach.Text = "DANH SÁCH HÓA ĐƠN";
            lblDanhSach.Font = new Font(
                "Arial", 11, FontStyle.Bold);
            lblDanhSach.SetBounds(20, 115, 300, 25);

            dgvHoaDon.SetBounds(20, 145, 1140, 250);
            dgvHoaDon.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.MultiSelect = false;
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.RowHeadersVisible = false;

            lblTongHoaDon.SetBounds(20, 405, 250, 25);
            lblTongTien.SetBounds(300, 405, 350, 25);

            Label lblChiTiet = new Label();
            lblChiTiet.Text = "CHI TIẾT HÓA ĐƠN";
            lblChiTiet.Font = new Font(
                "Arial", 11, FontStyle.Bold);
            lblChiTiet.SetBounds(20, 440, 300, 25);

            lblMaHoaDon.Text = "Hóa đơn: Chưa chọn";
            lblMaHoaDon.SetBounds(20, 470, 300, 25);

            dgvChiTiet.SetBounds(20, 505, 1140, 210);
            dgvChiTiet.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.RowHeadersVisible = false;

            this.Controls.Add(lblTieuDe);
            this.Controls.Add(lblTimKiem);
            this.Controls.Add(txtTimKiem);
            this.Controls.Add(btnTimKiem);
            this.Controls.Add(lblTuNgay);
            this.Controls.Add(dtpTuNgay);
            this.Controls.Add(lblDenNgay);
            this.Controls.Add(dtpDenNgay);
            this.Controls.Add(btnLocNgay);
            this.Controls.Add(btnLamMoi);
            this.Controls.Add(lblDanhSach);
            this.Controls.Add(dgvHoaDon);
            this.Controls.Add(lblTongHoaDon);
            this.Controls.Add(lblTongTien);
            this.Controls.Add(lblChiTiet);
            this.Controls.Add(lblMaHoaDon);
            this.Controls.Add(dgvChiTiet);
        }

        private void TaiDanhSachHoaDon()
        {
            danhSachHoaDon = bus.LayDanhSachHoaDon();

            HienThiDanhSachHoaDon(danhSachHoaDon);
        }

        private void HienThiDanhSachHoaDon(
            List<HoaDonHienThiDTO> danhSach)
        {
            dgvHoaDon.DataSource = null;
            dgvHoaDon.DataSource = danhSach;

            if (dgvHoaDon.Columns.Count > 0)
            {
                dgvHoaDon.Columns["MaHD"].HeaderText =
                    "Mã hóa đơn";

                dgvHoaDon.Columns["TenKH"].HeaderText =
                    "Khách hàng";

                dgvHoaDon.Columns["TenNV"].HeaderText =
                    "Nhân viên";

                dgvHoaDon.Columns["NgayLap"].HeaderText =
                    "Ngày lập";

                dgvHoaDon.Columns["TongTien"].HeaderText =
                    "Tổng tiền";

                dgvHoaDon.Columns["NgayLap"].DefaultCellStyle.Format =
                    "dd/MM/yyyy HH:mm";

                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format =
                    "N0";
            }

            lblTongHoaDon.Text =
                "Tổng số hóa đơn: " + danhSach.Count;

            decimal tongTien = danhSach.Sum(
                x => x.TongTien);

            lblTongTien.Text =
                "Tổng tiền: " + tongTien.ToString("N0") + " VNĐ";

            if (danhSach.Count == 0)
            {
                dgvChiTiet.DataSource = null;
                lblMaHoaDon.Text = "Hóa đơn: Chưa chọn";
            }
        }

        private void DgvHoaDon_SelectionChanged(
            object? sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                return;
            }

            if (dgvHoaDon.CurrentRow.DataBoundItem
                is not HoaDonHienThiDTO hoaDon)
            {
                return;
            }

            HienThiChiTietHoaDon(hoaDon);
        }

        private void HienThiChiTietHoaDon(
            HoaDonHienThiDTO hoaDon)
        {
            List<ChiTietHoaDonHienThiDTO> danhSach =
                bus.LayChiTietHoaDon(hoaDon.MaHD);

            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = danhSach;

            if (dgvChiTiet.Columns.Count > 0)
            {
                dgvChiTiet.Columns["MaCTHD"].HeaderText =
                    "Mã chi tiết";

                dgvChiTiet.Columns["MaHD"].Visible = false;

                dgvChiTiet.Columns["MaSP"].HeaderText =
                    "Mã sản phẩm";

                dgvChiTiet.Columns["TenSP"].HeaderText =
                    "Tên sản phẩm";

                dgvChiTiet.Columns["SoLuong"].HeaderText =
                    "Số lượng";

                dgvChiTiet.Columns["DonGia"].HeaderText =
                    "Đơn giá";

                dgvChiTiet.Columns["ThanhTien"].HeaderText =
                    "Thành tiền";

                dgvChiTiet.Columns["DonGia"].DefaultCellStyle.Format =
                    "N0";

                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format =
                    "N0";
            }

            lblMaHoaDon.Text =
                "Hóa đơn đang xem: " + hoaDon.MaHD;
        }

        private void BtnTimKiem_Click(
            object? sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            List<HoaDonHienThiDTO> ketQua =
                danhSachHoaDon.Where(x =>
                    x.MaHD.ToString().Contains(tuKhoa) ||
                    x.TenKH.Contains(
                        tuKhoa,
                        StringComparison.OrdinalIgnoreCase)
                ).ToList();

            HienThiDanhSachHoaDon(ketQua);
        }

        private void BtnLocNgay_Click(
            object? sender, EventArgs e)
        {
            if (dtpTuNgay.Checked &&
                dtpDenNgay.Checked &&
                dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc!");

                return;
            }

            List<HoaDonHienThiDTO> ketQua =
                danhSachHoaDon.Where(x =>
                {
                    bool hopLe = true;

                    if (dtpTuNgay.Checked)
                    {
                        hopLe = hopLe &&
                            x.NgayLap.Date >= dtpTuNgay.Value.Date;
                    }

                    if (dtpDenNgay.Checked)
                    {
                        hopLe = hopLe &&
                            x.NgayLap.Date <= dtpDenNgay.Value.Date;
                    }

                    return hopLe;
                }).ToList();

            HienThiDanhSachHoaDon(ketQua);
        }

        private void BtnLamMoi_Click(
            object? sender, EventArgs e)
        {
            txtTimKiem.Clear();

            dtpTuNgay.Checked = false;
            dtpDenNgay.Checked = false;

            TaiDanhSachHoaDon();
        }
    }
}
