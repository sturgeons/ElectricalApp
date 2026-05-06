namespace ElectricalApp
{
    partial class PrintCode
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox2 = new GroupBox();
            txtCertNo = new TextBox();
            label8 = new Label();
            txtProductCode = new TextBox();
            label9 = new Label();
            txtFactoryCode = new TextBox();
            label20 = new Label();
            txtRoofCode = new TextBox();
            label1 = new Label();
            txtName = new TextBox();
            label48 = new Label();
            btnPrintCode = new Button();
            btnClose = new Button();
            txtPrintCount = new TextBox();
            label17 = new Label();
            panel9 = new Panel();
            label2 = new Label();
            btnNextPage = new Button();
            btnPrevPage = new Button();
            lblPageInfo = new Label();
            dgvData = new DataGridView();
            groupBox2.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(0, 192, 192);
            groupBox2.Controls.Add(txtCertNo);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(txtProductCode);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtFactoryCode);
            groupBox2.Controls.Add(label20);
            groupBox2.Controls.Add(txtRoofCode);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtName);
            groupBox2.Controls.Add(label48);
            groupBox2.Controls.Add(btnPrintCode);
            groupBox2.Controls.Add(btnClose);
            groupBox2.Controls.Add(txtPrintCount);
            groupBox2.Controls.Add(label17);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Font = new Font("Microsoft YaHei UI", 19F);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1966, 352);
            groupBox2.TabIndex = 57;
            groupBox2.TabStop = false;
            groupBox2.Text = "打印条码";
            // 
            // txtCertNo
            // 
            txtCertNo.Enabled = false;
            txtCertNo.Font = new Font("Microsoft YaHei UI", 19F);
            txtCertNo.Location = new Point(368, 258);
            txtCertNo.Name = "txtCertNo";
            txtCertNo.Size = new Size(231, 48);
            txtCertNo.TabIndex = 74;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft YaHei UI", 15F);
            label8.Location = new Point(223, 272);
            label8.Name = "label8";
            label8.Size = new Size(139, 32);
            label8.TabIndex = 73;
            label8.Text = "行驶认证号";
            // 
            // txtProductCode
            // 
            txtProductCode.Enabled = false;
            txtProductCode.Font = new Font("Microsoft YaHei UI", 19F);
            txtProductCode.Location = new Point(368, 200);
            txtProductCode.Name = "txtProductCode";
            txtProductCode.Size = new Size(231, 48);
            txtProductCode.TabIndex = 69;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft YaHei UI", 15F);
            label9.Location = new Point(248, 215);
            label9.Name = "label9";
            label9.Size = new Size(114, 32);
            label9.TabIndex = 65;
            label9.Text = "产品代号";
            // 
            // txtFactoryCode
            // 
            txtFactoryCode.Enabled = false;
            txtFactoryCode.Font = new Font("Microsoft YaHei UI", 19F);
            txtFactoryCode.Location = new Point(368, 146);
            txtFactoryCode.Name = "txtFactoryCode";
            txtFactoryCode.Size = new Size(231, 48);
            txtFactoryCode.TabIndex = 70;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Microsoft YaHei UI", 15F);
            label20.Location = new Point(248, 158);
            label20.Name = "label20";
            label20.Size = new Size(114, 32);
            label20.TabIndex = 66;
            label20.Text = "工厂代号";
            // 
            // txtRoofCode
            // 
            txtRoofCode.Enabled = false;
            txtRoofCode.Font = new Font("Microsoft YaHei UI", 19F);
            txtRoofCode.Location = new Point(368, 92);
            txtRoofCode.Name = "txtRoofCode";
            txtRoofCode.Size = new Size(231, 48);
            txtRoofCode.TabIndex = 71;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 15F);
            label1.Location = new Point(248, 103);
            label1.Name = "label1";
            label1.Size = new Size(114, 32);
            label1.TabIndex = 67;
            label1.Text = "顶棚代号";
            // 
            // txtName
            // 
            txtName.Enabled = false;
            txtName.Font = new Font("Microsoft YaHei UI", 19F);
            txtName.Location = new Point(368, 38);
            txtName.Name = "txtName";
            txtName.Size = new Size(231, 48);
            txtName.TabIndex = 72;
            // 
            // label48
            // 
            label48.AutoSize = true;
            label48.Font = new Font("Microsoft YaHei UI", 15F);
            label48.Location = new Point(290, 49);
            label48.Name = "label48";
            label48.Size = new Size(64, 32);
            label48.TabIndex = 68;
            label48.Text = "名称";
            // 
            // btnPrintCode
            // 
            btnPrintCode.Font = new Font("Microsoft YaHei UI", 19F);
            btnPrintCode.Location = new Point(1069, 99);
            btnPrintCode.Name = "btnPrintCode";
            btnPrintCode.Size = new Size(211, 50);
            btnPrintCode.TabIndex = 51;
            btnPrintCode.Text = "确认打印";
            btnPrintCode.UseVisualStyleBackColor = true;
            btnPrintCode.Click += btnPrintCode_Click;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Microsoft YaHei UI", 15F);
            btnClose.Location = new Point(1576, 104);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(128, 46);
            btnClose.TabIndex = 55;
            btnClose.Text = "关闭";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // txtPrintCount
            // 
            txtPrintCount.Font = new Font("Microsoft YaHei UI", 19F);
            txtPrintCount.Location = new Point(850, 99);
            txtPrintCount.Name = "txtPrintCount";
            txtPrintCount.Size = new Size(165, 48);
            txtPrintCount.TabIndex = 32;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Microsoft YaHei UI", 15F);
            label17.Location = new Point(730, 110);
            label17.Name = "label17";
            label17.Size = new Size(114, 32);
            label17.TabIndex = 31;
            label17.Text = "打印数量";
            // 
            // panel9
            // 
            panel9.BackColor = Color.FromArgb(0, 192, 192);
            panel9.Controls.Add(label2);
            panel9.Controls.Add(btnNextPage);
            panel9.Controls.Add(btnPrevPage);
            panel9.Controls.Add(lblPageInfo);
            panel9.Dock = DockStyle.Top;
            panel9.Location = new Point(0, 352);
            panel9.Name = "panel9";
            panel9.Size = new Size(1966, 90);
            panel9.TabIndex = 58;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 19F);
            label2.Location = new Point(0, 49);
            label2.Name = "label2";
            label2.Size = new Size(210, 41);
            label2.TabIndex = 56;
            label2.Text = "打印记录列表";
            // 
            // btnNextPage
            // 
            btnNextPage.Font = new Font("Microsoft YaHei UI", 15F);
            btnNextPage.Location = new Point(1641, 24);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(128, 46);
            btnNextPage.TabIndex = 55;
            btnNextPage.Text = "下一页";
            btnNextPage.UseVisualStyleBackColor = true;
            btnNextPage.Click += btnNextPage_Click;
            // 
            // btnPrevPage
            // 
            btnPrevPage.Font = new Font("Microsoft YaHei UI", 15F);
            btnPrevPage.Location = new Point(1076, 24);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(128, 46);
            btnPrevPage.TabIndex = 55;
            btnPrevPage.Text = "上一页";
            btnPrevPage.UseVisualStyleBackColor = true;
            btnPrevPage.Click += btnPrevPage_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Font = new Font("Microsoft YaHei UI", 15F);
            lblPageInfo.Location = new Point(1253, 31);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(350, 32);
            lblPageInfo.TabIndex = 48;
            lblPageInfo.Text = "第1页 / 共5页 | 总条数：1000";
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Dock = DockStyle.Fill;
            dgvData.Location = new Point(0, 442);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(1966, 618);
            dgvData.TabIndex = 59;
            // 
            // PrintCode
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1966, 1060);
            Controls.Add(dgvData);
            Controls.Add(panel9);
            Controls.Add(groupBox2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PrintCode";
            Text = "打印条码";
            Load += PrintCode_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private Button btnPrintCode;
        private TextBox txtPrintCount;
        private Label label17;
        private Panel panel9;
        private Button btnNextPage;
        private Button btnPrevPage;
        private Label lblPageInfo;
        private Label label2;
        private DataGridView dgvData;
        private Button btnClose;
        private TextBox txtProductCode;
        private Label label9;
        private TextBox txtFactoryCode;
        private Label label20;
        private TextBox txtRoofCode;
        private Label label1;
        private TextBox txtName;
        private Label label48;
        private TextBox txtCertNo;
        private Label label8;
    }
}