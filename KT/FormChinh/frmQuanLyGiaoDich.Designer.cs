namespace FormChinh
{
    partial class frmQuanLyGiaoDich
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuGuiTien = new ToolStripMenuItem();
            mnuSoDu = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            grpThongTin = new GroupBox();
            cboSTK = new ComboBox();
            cboGD = new ComboBox();
            txtSoTien = new TextBox();
            txtNoiDung = new TextBox();
            btnThemMoi = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dgvGiaoDich = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colLoaiGD = new DataGridViewTextBoxColumn();
            colSoTien = new DataGridViewTextBoxColumn();
            colNoiDung = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(370, 27);
            label1.Name = "label1";
            label1.Size = new Size(281, 32);
            label1.TabIndex = 0;
            label1.Text = "THÔNG TIN GIAO DỊCH";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(978, 33);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuChucNang
            // 
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuGuiTien, mnuSoDu, mnuBaoCao });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(116, 29);
            mnuChucNang.Text = "Chức Năng";
            // 
            // mnuGuiTien
            // 
            mnuGuiTien.Name = "mnuGuiTien";
            mnuGuiTien.ShortcutKeys = Keys.F1;
            mnuGuiTien.Size = new Size(320, 34);
            mnuGuiTien.Text = "Các giao dịch Gửi Tiền";
            mnuGuiTien.Click += mnuGuiTien_Click;
            // 
            // mnuSoDu
            // 
            mnuSoDu.Name = "mnuSoDu";
            mnuSoDu.ShortcutKeys = Keys.F2;
            mnuSoDu.Size = new Size(320, 34);
            mnuSoDu.Text = "Số Dư Cuối Kỳ";
            mnuSoDu.Click += mnuSoDu_Click;
            // 
            // mnuBaoCao
            // 
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.ShortcutKeys = Keys.Control | Keys.R;
            mnuBaoCao.Size = new Size(320, 34);
            mnuBaoCao.Text = "Xuất Báo cáo";
            mnuBaoCao.Click += mnuBaoCao_Click;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(cboSTK);
            grpThongTin.Controls.Add(cboGD);
            grpThongTin.Controls.Add(txtSoTien);
            grpThongTin.Controls.Add(txtNoiDung);
            grpThongTin.Controls.Add(btnThemMoi);
            grpThongTin.Controls.Add(label5);
            grpThongTin.Controls.Add(label4);
            grpThongTin.Controls.Add(label3);
            grpThongTin.Controls.Add(label2);
            grpThongTin.Location = new Point(12, 97);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(255, 400);
            grpThongTin.TabIndex = 4;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin giao dịch";
            // 
            // cboSTK
            // 
            cboSTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSTK.FormattingEnabled = true;
            cboSTK.Location = new Point(88, 44);
            cboSTK.Name = "cboSTK";
            cboSTK.Size = new Size(150, 33);
            cboSTK.TabIndex = 10;
            cboSTK.SelectedIndexChanged += cboSTK_SelectedIndexChanged;
            // 
            // cboGD
            // 
            cboGD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGD.FormattingEnabled = true;
            cboGD.Location = new Point(88, 89);
            cboGD.Name = "cboGD";
            cboGD.Size = new Size(150, 33);
            cboGD.TabIndex = 9;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(88, 133);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(150, 31);
            txtSoTien.TabIndex = 8;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(24, 223);
            txtNoiDung.MinimumSize = new Size(100, 100);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(214, 100);
            txtNoiDung.TabIndex = 5;
            // 
            // btnThemMoi
            // 
            btnThemMoi.Location = new Point(24, 360);
            btnThemMoi.Name = "btnThemMoi";
            btnThemMoi.Size = new Size(112, 34);
            btnThemMoi.TabIndex = 4;
            btnThemMoi.Text = "Thêm mới";
            btnThemMoi.UseVisualStyleBackColor = true;
            btnThemMoi.Click += btnThemMoi_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 195);
            label5.Name = "label5";
            label5.Size = new Size(87, 25);
            label5.TabIndex = 3;
            label5.Text = "Nội dung";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 136);
            label4.Name = "label4";
            label4.Size = new Size(67, 25);
            label4.TabIndex = 2;
            label4.Text = "Số tiền";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 89);
            label3.Name = "label3";
            label3.Size = new Size(37, 25);
            label3.TabIndex = 1;
            label3.Text = "GD";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 44);
            label2.Name = "label2";
            label2.Size = new Size(57, 25);
            label2.TabIndex = 0;
            label2.Text = "Số TK";
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Columns.AddRange(new DataGridViewColumn[] { colID, colLoaiGD, colSoTien, colNoiDung });
            dgvGiaoDich.Location = new Point(291, 108);
            dgvGiaoDich.MultiSelect = false;
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.RowHeadersVisible = false;
            dgvGiaoDich.RowHeadersWidth = 62;
            dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.Size = new Size(654, 389);
            dgvGiaoDich.TabIndex = 5;
            dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;
            // 
            // colID
            // 
            colID.HeaderText = "ID";
            colID.MinimumWidth = 8;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colLoaiGD
            // 
            colLoaiGD.HeaderText = "Loại GD";
            colLoaiGD.MinimumWidth = 8;
            colLoaiGD.Name = "colLoaiGD";
            colLoaiGD.ReadOnly = true;
            // 
            // colSoTien
            // 
            colSoTien.HeaderText = "Số tiền";
            colSoTien.MinimumWidth = 8;
            colSoTien.Name = "colSoTien";
            colSoTien.ReadOnly = true;
            // 
            // colNoiDung
            // 
            colNoiDung.HeaderText = "Nội dung";
            colNoiDung.MinimumWidth = 8;
            colNoiDung.Name = "colNoiDung";
            colNoiDung.ReadOnly = true;
            // 
            // frmQuanLyGiaoDich
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 594);
            Controls.Add(dgvGiaoDich);
            Controls.Add(grpThongTin);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmQuanLyGiaoDich";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += frmQuanLyGiaoDich_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuGuiTien;
        private ToolStripMenuItem mnuSoDu;
        private ToolStripMenuItem mnuBaoCao;
        private GroupBox grpThongTin;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnThemMoi;
        private TextBox txtNoiDung;
        private TextBox txtSoTien;
        private ComboBox cboGD;
        private ComboBox cboSTK;
        private DataGridView dgvGiaoDich;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colLoaiGD;
        private DataGridViewTextBoxColumn colSoTien;
        private DataGridViewTextBoxColumn colNoiDung;
    }
}
