using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace DeSo456.GUI
{
    public partial class FrmReport : Form
    {
        private List<dynamic> _data;

        public FrmReport()
        {
            InitializeComponent();
        }

        public void SetData(List<dynamic> data)
        {
            _data = data;
        }

        private void FrmReport_Load(object sender, EventArgs e)
        {
            if (_data == null || _data.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Tạo DataTable cho ReportViewer
            var table = new DataTable();
            table.Columns.Add("MaDP", typeof(string));
            table.Columns.Add("TenDP", typeof(string));
            table.Columns.Add("SoCaNhiemMoi", typeof(int));
            table.Columns.Add("TrangThai", typeof(string));

            foreach (var r in _data)
            {
                string ma = "";
                string ten = "";
                int so = 0;
                string tt = "";

                // Nếu là DataRow
                if (r is DataRow dr)
                {
                    ma = dr["MaDP"]?.ToString() ?? "";
                    ten = dr["TenDP"]?.ToString() ?? "";
                    so = dr["SoCaNhiemMoi"] != DBNull.Value ? Convert.ToInt32(dr["SoCaNhiemMoi"]) : 0;
                    tt = dr["TrangThai"]?.ToString() ?? "";
                }
                else
                {
                    // Dùng reflection cho dynamic object hoặc anonymous object
                    var type = r.GetType();
                    var propMa = type.GetProperty("MaDP");
                    var propTen = type.GetProperty("TenDP");
                    var propSo = type.GetProperty("SoCaNhiemMoi");
                    var propTT = type.GetProperty("TrangThai");

                    ma = propMa?.GetValue(r)?.ToString() ?? "";
                    ten = propTen?.GetValue(r)?.ToString() ?? "";
                    so = propSo?.GetValue(r) != null ? Convert.ToInt32(propSo.GetValue(r)) : 0;
                    tt = propTT?.GetValue(r)?.ToString() ?? "";
                }

                table.Rows.Add(ma, ten, so, tt);
            }

            var rds = new ReportDataSource("DataSetTinhHinh", table);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.LocalReport.ReportEmbeddedResource = "DeSo456.GUI.Reports.ReportTinhHinh.rdlc";
            reportViewer1.RefreshReport();
        }

    }
}
