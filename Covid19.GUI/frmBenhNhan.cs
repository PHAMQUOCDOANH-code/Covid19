using Covid19.BLL;

namespace Covid19.GUI
{
    public partial class frmBenhNhan : Form
    {
        private readonly BenhNhanBLL bnBLL = new();
        private readonly TinhTrangBLL ttBLL = new();

        public frmBenhNhan()
        {
            InitializeComponent();
            TaoCot();

            Load += (s, e) => NapLai();
            Shown += (s, e) => dgvBenhNhan.ClearSelection();
            dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;
            btnCapNhat.Click += btnCapNhat_Click;
            btnThoat.Click += (s, e) => Close();
            mnuThoat.Click += (s, e) => Close();
            mnuThongKe.Click += (s, e) => { using var f = new frmThongKe(); f.ShowDialog(); };
        }

        private void TaoCot()
        {
            dgvBenhNhan.AutoGenerateColumns = false;
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenhNhan.Columns.Clear();
            ThemCot("MaBN", "Mã BN");
            ThemCot("TenBN", "Tên BN");
            ThemCot("TenTT", "Tình Trạng");
            ThemCot("F", "F");
        }

        private void ThemCot(string thuocTinh, string tieuDe) =>
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
            { Name = thuocTinh, DataPropertyName = thuocTinh, HeaderText = tieuDe });

        private void NapLai()
        {
            try
            {
                cboTinhTrang.DisplayMember = "TenTT";
                cboTinhTrang.ValueMember = "MaTT";
                cboTinhTrang.DataSource = ttBLL.LayTatCa();

                var ds = bnBLL.LayTatCa();
                var dsNguon = new List<string> { "" };
                dsNguon.AddRange(ds.Select(b => b.MaBN));
                cboLayNhiem.DataSource = dsNguon;

                dgvBenhNhan.DataSource = ds;
                dgvBenhNhan.ClearSelection();

                txtMaBN.Clear();
                txtTenBN.Clear();
                txtGhiChu.Clear();
                cboTinhTrang.SelectedIndex = 0;
                cboLayNhiem.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void dgvBenhNhan_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvBenhNhan.Rows[e.RowIndex].DataBoundItem is not BenhNhanDTO bn) return;

            txtMaBN.Text = bn.MaBN;
            txtTenBN.Text = bn.TenBN;
            cboTinhTrang.SelectedValue = bn.MaTT;
            txtGhiChu.Text = bn.GhiChu;
            cboLayNhiem.SelectedIndex = Math.Max(0, cboLayNhiem.FindStringExact(bn.BNTXG));
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            try
            {
                var bn = new BenhNhanDTO
                {
                    MaBN = txtMaBN.Text,
                    TenBN = txtTenBN.Text,
                    MaTT = (int)cboTinhTrang.SelectedValue!,
                    GhiChu = txtGhiChu.Text,
                    BNTXG = cboLayNhiem.Text
                };
                var kq = bnBLL.CapNhat(bn);
                MessageBox.Show(kq.ThongBao, "Thông báo");
                if (kq.ThanhCong) NapLai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}