namespace ElectricalApp
{
    partial class BarCode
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
            btnSave = new Button();
            txtCertNo = new TextBox();
            label8 = new Label();
            txtProductCode = new TextBox();
            label9 = new Label();
            txtFactoryCode = new TextBox();
            label20 = new Label();
            label1 = new Label();
            txtName = new TextBox();
            label48 = new Label();
            label2 = new Label();
            txtRoofCode = new TextBox();
            cbbCameraProgram = new ComboBox();
            btnClose = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Microsoft YaHei UI", 19F);
            btnSave.Location = new Point(186, 504);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(310, 95);
            btnSave.TabIndex = 65;
            btnSave.Text = "保存";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtCertNo
            // 
            txtCertNo.Font = new Font("Microsoft YaHei UI", 19F);
            txtCertNo.Location = new Point(306, 308);
            txtCertNo.Name = "txtCertNo";
            txtCertNo.Size = new Size(231, 48);
            txtCertNo.TabIndex = 60;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft YaHei UI", 15F);
            label8.Location = new Point(161, 322);
            label8.Name = "label8";
            label8.Size = new Size(139, 32);
            label8.TabIndex = 54;
            label8.Text = "行驶认证号";
            // 
            // txtProductCode
            // 
            txtProductCode.Font = new Font("Microsoft YaHei UI", 19F);
            txtProductCode.Location = new Point(306, 226);
            txtProductCode.Name = "txtProductCode";
            txtProductCode.Size = new Size(231, 48);
            txtProductCode.TabIndex = 61;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft YaHei UI", 15F);
            label9.Location = new Point(186, 241);
            label9.Name = "label9";
            label9.Size = new Size(114, 32);
            label9.TabIndex = 55;
            label9.Text = "产品代号";
            // 
            // txtFactoryCode
            // 
            txtFactoryCode.Font = new Font("Microsoft YaHei UI", 19F);
            txtFactoryCode.Location = new Point(306, 150);
            txtFactoryCode.Name = "txtFactoryCode";
            txtFactoryCode.Size = new Size(231, 48);
            txtFactoryCode.TabIndex = 62;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Microsoft YaHei UI", 15F);
            label20.Location = new Point(186, 162);
            label20.Name = "label20";
            label20.Size = new Size(114, 32);
            label20.TabIndex = 56;
            label20.Text = "工厂代号";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 15F);
            label1.Location = new Point(161, 392);
            label1.Name = "label1";
            label1.Size = new Size(114, 32);
            label1.TabIndex = 58;
            label1.Text = "相机程序";
            // 
            // txtName
            // 
            txtName.Font = new Font("Microsoft YaHei UI", 19F);
            txtName.Location = new Point(306, 12);
            txtName.Name = "txtName";
            txtName.Size = new Size(231, 48);
            txtName.TabIndex = 64;
            // 
            // label48
            // 
            label48.AutoSize = true;
            label48.Font = new Font("Microsoft YaHei UI", 15F);
            label48.Location = new Point(228, 23);
            label48.Name = "label48";
            label48.Size = new Size(64, 32);
            label48.TabIndex = 59;
            label48.Text = "名称";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 15F);
            label2.Location = new Point(186, 90);
            label2.Name = "label2";
            label2.Size = new Size(114, 32);
            label2.TabIndex = 57;
            label2.Text = "顶棚代号";
            // 
            // txtRoofCode
            // 
            txtRoofCode.Font = new Font("Microsoft YaHei UI", 19F);
            txtRoofCode.Location = new Point(306, 79);
            txtRoofCode.Name = "txtRoofCode";
            txtRoofCode.Size = new Size(231, 48);
            txtRoofCode.TabIndex = 63;
            // 
            // cbbCameraProgram
            // 
            cbbCameraProgram.Font = new Font("Microsoft YaHei UI", 16F);
            cbbCameraProgram.FormattingEnabled = true;
            cbbCameraProgram.Items.AddRange(new object[] { "请选择相机程序", "J01有窗", "J01无窗" });
            cbbCameraProgram.Location = new Point(306, 392);
            cbbCameraProgram.Name = "cbbCameraProgram";
            cbbCameraProgram.Size = new Size(231, 43);
            cbbCameraProgram.TabIndex = 66;
            cbbCameraProgram.Text = "J01有窗";
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Microsoft YaHei UI", 15F);
            btnClose.Location = new Point(579, 553);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(128, 46);
            btnClose.TabIndex = 67;
            btnClose.Text = "关闭";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Microsoft YaHei UI", 15F);
            btnClear.Location = new Point(579, 448);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(128, 46);
            btnClear.TabIndex = 67;
            btnClear.Text = "清空";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // BarCode
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(747, 681);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
            Controls.Add(cbbCameraProgram);
            Controls.Add(btnSave);
            Controls.Add(txtCertNo);
            Controls.Add(label8);
            Controls.Add(txtProductCode);
            Controls.Add(label9);
            Controls.Add(txtFactoryCode);
            Controls.Add(label20);
            Controls.Add(txtRoofCode);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(label48);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BarCode";
            Text = "新增/编辑条码";
            Load += BarCode_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnSave;
        private TextBox txtCertNo;
        private Label label8;
        private TextBox txtProductCode;
        private Label label9;
        private TextBox txtFactoryCode;
        private Label label20;
        private Label label1;
        private TextBox txtName;
        private Label label48;
        private Label label2;
        private TextBox txtRoofCode;
        private ComboBox cbbCameraProgram;
        private Button btnClose;
        private Button btnClear;
    }
}