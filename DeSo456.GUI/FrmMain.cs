using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using DeSo456.BUS; // hoặc DeSo456.BUS.Services (tùy nơi bạn đặt interface/class)
using DeSo456.BUS.Services;
using DeSo456.DAL.Models; // DiaPhuong, TrangThai

namespace DeSo456.GUI
{
    public partial class FrmMain : Form
    {
        private readonly IDiaPhuongService _dpService;
        private readonly ITrangThaiService _ttService;

        // toggle cho F1: lần đầu giảm dần (true), tiếp toggle
        private bool _sortDescending = true;

        public FrmMain()
        {
            InitializeComponent();
            _dpService = new DiaPhuongService();
            _ttService = new TrangThaiService();

            // gán event handlers (nếu bạn không gán trong designer)
            this.Load += FrmMain_Load;
            dgvTinhHinh.SelectionChanged += dgvTinhHinh_SelectionChanged;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            mnuSapXep.Click += mnuSapXep_Click;
            mnuNhomNguyCo.Click += mnuNhomNguyCo_Click;
            mnuXuatSaoKe.Click += mnuXuatSaoKe_Click;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Thiết lập combobox dạng DropDownList
            cbTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTrangThaiDetail.DropDownStyle = ComboBoxStyle.DropDownList;

            LoadTrangThaiCombo();
            LoadGrid();
            ResetInputFields();
        }

        // 1. Load tất cả trạng thái vào combobox
        private void LoadTrangThaiCombo()
        {
            // Lấy dữ liệu từ service
            var list = _ttService.GetAll()?.ToList();

            if (list == null || list.Count == 0)
            {
                // Không có dữ liệu → clear combo và thoát
                cbTrangThai.DataSource = null;
                cbTrangThaiDetail.DataSource = null;
                return;
            }

            // ComboBox chính
            cbTrangThai.DataSource = list;
            cbTrangThai.DisplayMember = "TenTT";
            cbTrangThai.ValueMember = "MaTT";

            // Chỉ set SelectedIndex khi Items.Count > 0
            if (cbTrangThai.Items.Count > 0)
                cbTrangThai.SelectedIndex = 0;

            // ComboBox chi tiết
            cbTrangThaiDetail.DataSource = list.ToList(); // copy riêng
            cbTrangThaiDetail.DisplayMember = "TenTT";
            cbTrangThaiDetail.ValueMember = "MaTT";
            if (cbTrangThaiDetail.Items.Count > 0)
                cbTrangThaiDetail.SelectedIndex = 0;
        }



        // 1. Hiển thị tất cả DiaPhuong + TenTT
        private void LoadGrid()
        {
            var data = _dpService.GetAllWithTrangThai().ToList();

            // bind to grid
            dgvTinhHinh.DataSource = data;

            // Thiết lập tên cột nếu cần (tên cột tương ứng với projection)
            if (dgvTinhHinh.Columns["MaDP"] != null) dgvTinhHinh.Columns["MaDP"].HeaderText = "Mã ĐP";
            if (dgvTinhHinh.Columns["TenDP"] != null) dgvTinhHinh.Columns["TenDP"].HeaderText = "Tên ĐP";
            if (dgvTinhHinh.Columns["SoCaNhiemMoi"] != null) dgvTinhHinh.Columns["SoCaNhiemMoi"].HeaderText = "Số ca nhiễm mới";
            if (dgvTinhHinh.Columns["TrangThai"] != null) dgvTinhHinh.Columns["TrangThai"].HeaderText = "Trạng thái";
            if (dgvTinhHinh.Columns["MaTT"] != null) dgvTinhHinh.Columns["MaTT"].Visible = false;
        }

        // Reset input về mặc định như lúc load form
        private void ResetInputFields()
        {
            txtMaDP.Text = "";
            txtTenDP.Text = "";
            txtSoCa.Text = "0";
            if (cbTrangThaiDetail.Items.Count > 0) cbTrangThaiDetail.SelectedIndex = 0;
            txtMaDP.Enabled = true;
        }

        // 2. Khi click vào dòng trên DataGridView -> thể hiện lại thông tin
        private void dgvTinhHinh_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTinhHinh.CurrentRow == null) return;

            var row = dgvTinhHinh.CurrentRow;
            if (row.Cells["MaDP"].Value == null) return;

            txtMaDP.Text = row.Cells["MaDP"].Value.ToString();
            txtTenDP.Text = row.Cells["TenDP"].Value?.ToString() ?? "";
            txtSoCa.Text = row.Cells["SoCaNhiemMoi"].Value?.ToString() ?? "0";
            // set cb theo MaTT nếu có
            if (row.Cells["MaTT"] != null && row.Cells["MaTT"].Value != null)
            {
                int maTT = Convert.ToInt32(row.Cells["MaTT"].Value);
                try { cbTrangThaiDetail.SelectedValue = maTT; }
                catch { /* ignore */ }
            }
            txtMaDP.Enabled = false;
        }

        // 3. Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Validation: bắt buộc nhập Mã ĐP, tên ĐP, số ca
            if (string.IsNullOrWhiteSpace(txtMaDP.Text) ||
                string.IsNullOrWhiteSpace(txtTenDP.Text) ||
                string.IsNullOrWhiteSpace(txtSoCa.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mã ĐP 3 ký tự
            string ma = txtMaDP.Text.Trim();
            if (ma.Length != 3)
            {
                MessageBox.Show("Mã ĐP phải là 3 kí tự", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Số ca >= 0
            if (!int.TryParse(txtSoCa.Text.Trim(), out int soCa) || soCa < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số nguyên >= 0", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dp = new DiaPhuong
            {
                MaDP = ma,
                TenDP = txtTenDP.Text.Trim(),
                SoCaNhiemMoi = soCa,
                MaTT = Convert.ToInt32(cbTrangThaiDetail.SelectedValue)
            };

            bool ok = _dpService.Add(dp, out string msg);
            if (ok)
            {
                MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid();                  // cập nhật lại DataGridView
                ResetInputFields();          // xóa về mặc định
            }
            else
            {
                // nếu service trả về msg chi tiết, hiển thị
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Chỉnh sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaDP.Text.Trim();
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng chọn mã ĐP cần sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exist = _dpService.GetById(ma);
            if (exist == null)
            {
                MessageBox.Show("Không tìm thấy thông tin địa phương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy giá trị mới
            string ten = txtTenDP.Text.Trim();
            if (!int.TryParse(txtSoCa.Text.Trim(), out int soCa) || soCa < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số nguyên >= 0", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int newMaTT = Convert.ToInt32(cbTrangThaiDetail.SelectedValue);
            int oldMaTT = exist.MaTT;

            // Nếu trạng thái thay đổi -> yêu cầu YES/NO trước khi thực hiện cập nhật
            if (oldMaTT != newMaTT)
            {
                string oldTTName = _ttService.GetById(oldMaTT)?.TenTT ?? oldMaTT.ToString();
                string newTTName = _ttService.GetById(newMaTT)?.TenTT ?? newMaTT.ToString();

                var dr = MessageBox.Show($"Địa phương có sự thay dổi về từ {oldTTName} -> {newTTName}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.No) return;
            }

            // chuẩn bị entity mới
            var dpUpdate = new DiaPhuong
            {
                MaDP = ma,
                TenDP = ten,
                SoCaNhiemMoi = soCa,
                MaTT = newMaTT
            };

            bool updated = _dpService.Update(dpUpdate, out string updateMsg, out int returnedOldMaTT);
            if (updated)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid();               // cập nhật DataGridView
                ResetInputFields();       // xóa về mặc định
            }
            else
            {
                MessageBox.Show(updateMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5.1 Menu Sắp xếp (F1) - giảm dần / tăng dần xen kẽ
        private void mnuSapXep_Click(object sender, EventArgs e)
        {
            var data = _dpService.GetSortedByCases(_sortDescending).ToList();
            dgvTinhHinh.DataSource = data;
            _sortDescending = !_sortDescending;
        }

        // 5.2 Menu các địa phương nhóm nguy cơ (F2)
        private void mnuNhomNguyCo_Click(object sender, EventArgs e)
        {
            var data = _dpService.GetNonNormal().ToList();
            dgvTinhHinh.DataSource = data;
        }

        // 5.3 Menu Xuất sao kê (Ctrl + R)
        private void mnuXuatSaoKe_Click(object sender, EventArgs e)
        {
            var data = _dpService.GetAllWithTrangThai().ToList();
            using (var frm = new FrmReport())
            {
                frm.SetData(data); // truyền list dynamic
                frm.ShowDialog();
            }
        }
    }
}
