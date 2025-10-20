namespace DeSo456.GUI
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTinhHinh;
        private System.Windows.Forms.TextBox txtMaDP;
        private System.Windows.Forms.TextBox txtTenDP;
        private System.Windows.Forms.TextBox txtSoCa;
        private System.Windows.Forms.ComboBox cbTrangThai;
        private System.Windows.Forms.ComboBox cbTrangThaiDetail;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXep;
        private System.Windows.Forms.ToolStripMenuItem mnuNhomNguyCo;
        private System.Windows.Forms.ToolStripMenuItem mnuXuatSaoKe;
        private System.Windows.Forms.GroupBox groupBoxDetail;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvTinhHinh = new System.Windows.Forms.DataGridView();
            this.txtMaDP = new System.Windows.Forms.TextBox();
            this.txtTenDP = new System.Windows.Forms.TextBox();
            this.txtSoCa = new System.Windows.Forms.TextBox();
            this.cbTrangThai = new System.Windows.Forms.ComboBox();
            this.cbTrangThaiDetail = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuSapXep = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhomNguyCo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuXuatSaoKe = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBoxDetail = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTinhHinh)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.groupBoxDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTinhHinh
            // 
            this.dgvTinhHinh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTinhHinh.ColumnHeadersHeight = 46;
            this.dgvTinhHinh.Location = new System.Drawing.Point(12, 40);
            this.dgvTinhHinh.MultiSelect = false;
            this.dgvTinhHinh.Name = "dgvTinhHinh";
            this.dgvTinhHinh.RowHeadersWidth = 82;
            this.dgvTinhHinh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTinhHinh.Size = new System.Drawing.Size(600, 300);
            this.dgvTinhHinh.TabIndex = 0;
            // 
            // txtMaDP
            // 
            this.txtMaDP.Location = new System.Drawing.Point(120, 30);
            this.txtMaDP.Name = "txtMaDP";
            this.txtMaDP.Size = new System.Drawing.Size(100, 31);
            this.txtMaDP.TabIndex = 4;
            // 
            // txtTenDP
            // 
            this.txtTenDP.Location = new System.Drawing.Point(120, 70);
            this.txtTenDP.Name = "txtTenDP";
            this.txtTenDP.Size = new System.Drawing.Size(100, 31);
            this.txtTenDP.TabIndex = 5;
            // 
            // txtSoCa
            // 
            this.txtSoCa.Location = new System.Drawing.Point(120, 110);
            this.txtSoCa.Name = "txtSoCa";
            this.txtSoCa.Size = new System.Drawing.Size(100, 31);
            this.txtSoCa.TabIndex = 6;
            // 
            // cbTrangThai
            // 
            this.cbTrangThai.Location = new System.Drawing.Point(0, 0);
            this.cbTrangThai.Name = "cbTrangThai";
            this.cbTrangThai.Size = new System.Drawing.Size(121, 33);
            this.cbTrangThai.TabIndex = 0;
            // 
            // cbTrangThaiDetail
            // 
            this.cbTrangThaiDetail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTrangThaiDetail.Location = new System.Drawing.Point(120, 150);
            this.cbTrangThaiDetail.Name = "cbTrangThaiDetail";
            this.cbTrangThaiDetail.Size = new System.Drawing.Size(121, 33);
            this.cbTrangThaiDetail.TabIndex = 7;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(620, 250);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 2;
            this.btnThem.Text = "Thêm";
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(720, 250);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 3;
            this.btnSua.Text = "Sửa";
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSapXep,
            this.mnuNhomNguyCo,
            this.mnuXuatSaoKe});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1029, 42);
            this.menuStrip1.TabIndex = 4;
            // 
            // mnuSapXep
            // 
            this.mnuSapXep.Name = "mnuSapXep";
            this.mnuSapXep.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuSapXep.Size = new System.Drawing.Size(356, 38);
            this.mnuSapXep.Text = "Sắp xếp theo số ca nhiễm (F1)";
            // 
            // mnuNhomNguyCo
            // 
            this.mnuNhomNguyCo.Name = "mnuNhomNguyCo";
            this.mnuNhomNguyCo.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.mnuNhomNguyCo.Size = new System.Drawing.Size(411, 38);
            this.mnuNhomNguyCo.Text = "Các địa phương nhóm nguy cơ (F2)";
            // 
            // mnuXuatSaoKe
            // 
            this.mnuXuatSaoKe.Name = "mnuXuatSaoKe";
            this.mnuXuatSaoKe.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.mnuXuatSaoKe.Size = new System.Drawing.Size(245, 38);
            this.mnuXuatSaoKe.Text = "Xuất sao kê (Ctrl+R)";
            // 
            // groupBoxDetail
            // 
            this.groupBoxDetail.Controls.Add(this.label1);
            this.groupBoxDetail.Controls.Add(this.label2);
            this.groupBoxDetail.Controls.Add(this.label3);
            this.groupBoxDetail.Controls.Add(this.label4);
            this.groupBoxDetail.Controls.Add(this.txtMaDP);
            this.groupBoxDetail.Controls.Add(this.txtTenDP);
            this.groupBoxDetail.Controls.Add(this.txtSoCa);
            this.groupBoxDetail.Controls.Add(this.cbTrangThaiDetail);
            this.groupBoxDetail.Location = new System.Drawing.Point(620, 40);
            this.groupBoxDetail.Name = "groupBoxDetail";
            this.groupBoxDetail.Size = new System.Drawing.Size(300, 200);
            this.groupBoxDetail.TabIndex = 1;
            this.groupBoxDetail.TabStop = false;
            this.groupBoxDetail.Text = "Thông tin địa phương";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(10, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã ĐP:";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(10, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên ĐP:";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(10, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số ca nhiễm mới:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(10, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "Trạng thái:";
            // 
            // FrmMain
            // 
            this.ClientSize = new System.Drawing.Size(1029, 459);
            this.Controls.Add(this.dgvTinhHinh);
            this.Controls.Add(this.groupBoxDetail);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmMain";
            this.Text = "Quản lý tình hình dịch bệnh";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTinhHinh)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBoxDetail.ResumeLayout(false);
            this.groupBoxDetail.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
