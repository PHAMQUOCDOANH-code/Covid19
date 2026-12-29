using Covid19.BLL;
using Microsoft.Reporting.WinForms;

namespace Covid19.GUI
{
    public partial class frmThongKe : Form
    {
        private readonly ReportViewer viewer = new() { Dock = DockStyle.Fill };

        public frmThongKe()
        {
            InitializeComponent();
            pnlBaoCao.Controls.Add(viewer);

            Load += (s, e) =>
            {
                cboTinhTrang.DisplayMember = "TenTT";
                cboTinhTrang.ValueMember = "MaTT";
                cboTinhTrang.DataSource = new TinhTrangBLL().LayTatCa();
            };
            btnTimKiem.Click += btnTimKiem_Click;
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            try
            {
                var ds = new BenhNhanBLL().LayTheoTinhTrang((int)cboTinhTrang.SelectedValue!);

                viewer.LocalReport.ReportPath =
                    Path.Combine(AppContext.BaseDirectory, "Reports", "rptBenhNhan.rdlc");
                viewer.LocalReport.DataSources.Clear();
                viewer.LocalReport.DataSources.Add(new ReportDataSource("dsBenhNhan", ds));
                viewer.LocalReport.SetParameters(new ReportParameter("pTinhTrang", cboTinhTrang.Text));
                viewer.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.GetBaseException().Message);
            }
        }
    }
}