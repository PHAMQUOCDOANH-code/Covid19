namespace Covid19.GUI
{
    partial class frmThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            label1 = new Label();
            cboTinhTrang = new ComboBox();
            btnTimKiem = new Button();
            pnlBaoCao = new Panel();
            groupBox1.SuspendLayout();
            SuspendLayout();

            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cboTinhTrang);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(800, 110);
            groupBox1.TabStop = false;
            groupBox1.Text = "Thống kê theo tình trạng";

            label1.AutoSize = true;
            label1.Location = new Point(220, 33);
            label1.Name = "label1";
            label1.Text = "Tình Trạng";

            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.Location = new Point(320, 30);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(220, 23);

            btnTimKiem.Location = new Point(350, 68);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 28);
            btnTimKiem.Text = "Tìm kiếm";

            pnlBaoCao.Dock = DockStyle.Fill;
            pnlBaoCao.Name = "pnlBaoCao";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 600);
            Controls.Add(pnlBaoCao);
            Controls.Add(groupBox1);
            Name = "frmThongKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox groupBox1;
        private Label label1;
        private ComboBox cboTinhTrang;
        private Button btnTimKiem;
        private Panel pnlBaoCao;
    }
}