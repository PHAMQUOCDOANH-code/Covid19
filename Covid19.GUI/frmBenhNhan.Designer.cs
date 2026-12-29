using System.Drawing;
using System.Windows.Forms;

namespace Covid19.GUI
{
    partial class frmBenhNhan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuBieuDo = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            lblTieuDe = new Label();
            groupBox1 = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtMaBN = new TextBox();
            txtTenBN = new TextBox();
            cboTinhTrang = new ComboBox();
            txtGhiChu = new TextBox();
            cboLayNhiem = new ComboBox();
            btnCapNhat = new Button();
            btnThoat = new Button();
            dgvBenhNhan = new DataGridView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).BeginInit();
            SuspendLayout();

            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(884, 24);

            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuBieuDo, mnuThoat });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Text = "Chức năng";

            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.ShortcutKeys = Keys.Control | Keys.R;
            mnuThongKe.Text = "Thống Kê";

            mnuBieuDo.Name = "mnuBieuDo";
            mnuBieuDo.ShortcutKeys = Keys.Control | Keys.T;
            mnuBieuDo.Text = "Biểu đồ thống kê";

            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";

            lblTieuDe.Font = new Font("Segoe UI", 14F);
            lblTieuDe.ForeColor = Color.Red;
            lblTieuDe.Location = new Point(0, 32);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(884, 32);
            lblTieuDe.Text = "Thông Tin Ca Bệnh COVID-19 tại Việt Nam";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtMaBN);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTenBN);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cboTinhTrang);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cboLayNhiem);
            groupBox1.Controls.Add(btnCapNhat);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Location = new Point(12, 75);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(350, 394);
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin bệnh nhân";

            label1.AutoSize = true;
            label1.Location = new Point(12, 33);
            label1.Name = "label1";
            label1.Text = "Mã BN";

            txtMaBN.Location = new Point(110, 30);
            txtMaBN.Name = "txtMaBN";
            txtMaBN.Size = new Size(110, 23);

            label2.AutoSize = true;
            label2.Location = new Point(12, 68);
            label2.Name = "label2";
            label2.Text = "Tên BN";

            txtTenBN.Location = new Point(110, 65);
            txtTenBN.Name = "txtTenBN";
            txtTenBN.Size = new Size(225, 23);

            label3.AutoSize = true;
            label3.Location = new Point(12, 103);
            label3.Name = "label3";
            label3.Text = "Tình Trạng";

            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.Location = new Point(110, 100);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(225, 23);

            label4.AutoSize = true;
            label4.Location = new Point(12, 138);
            label4.Name = "label4";
            label4.Text = "Ghi Chú";

            txtGhiChu.Location = new Point(110, 135);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(225, 140);

            label5.AutoSize = true;
            label5.Location = new Point(12, 293);
            label5.Name = "label5";
            label5.Text = "Lây Nhiễm Từ";

            cboLayNhiem.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLayNhiem.Location = new Point(110, 290);
            cboLayNhiem.Name = "cboLayNhiem";
            cboLayNhiem.Size = new Size(225, 23);

            btnCapNhat.Location = new Point(110, 340);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(95, 30);
            btnCapNhat.Text = "Cập Nhật";

            btnThoat.Location = new Point(220, 340);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(95, 30);
            btnThoat.Text = "Thoát";

            dgvBenhNhan.Location = new Point(375, 82);
            dgvBenhNhan.Name = "dgvBenhNhan";
            dgvBenhNhan.Size = new Size(497, 387);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 481);
            Controls.Add(lblTieuDe);
            Controls.Add(groupBox1);
            Controls.Add(dgvBenhNhan);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmBenhNhan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thông tin bệnh nhân";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuBieuDo;
        private ToolStripMenuItem mnuThoat;
        private Label lblTieuDe;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtMaBN;
        private TextBox txtTenBN;
        private ComboBox cboTinhTrang;
        private TextBox txtGhiChu;
        private ComboBox cboLayNhiem;
        private Button btnCapNhat;
        private Button btnThoat;
        private DataGridView dgvBenhNhan;
    }
}