namespace ElectricalApp
{
    partial class PasswordForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitle = new Label();
            panelMain = new Panel();
            panelCard = new Panel();
            lblHint = new Label();
            lblPwd = new Label();
            txtPassword = new TextBox();
            flowButtons = new FlowLayoutPanel();
            btnCancel = new Button();
            btnOk = new Button();
            panelHeader.SuspendLayout();
            panelMain.SuspendLayout();
            panelCard.SuspendLayout();
            flowButtons.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(420, 52);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(224, 242, 254);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 52);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "密码验证";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(226, 232, 240);
            panelMain.Controls.Add(panelCard);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 52);
            panelMain.Margin = new Padding(0);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(24, 20, 24, 20);
            panelMain.Size = new Size(420, 308);
            panelMain.TabIndex = 1;
            // 
            // panelCard
            // 
            panelCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelCard.BackColor = Color.FromArgb(248, 250, 252);
            panelCard.Controls.Add(flowButtons);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(lblPwd);
            panelCard.Controls.Add(lblHint);
            panelCard.Location = new Point(24, 20);
            panelCard.Name = "panelCard";
            panelCard.Padding = new Padding(24, 22, 24, 20);
            panelCard.Size = new Size(372, 268);
            panelCard.TabIndex = 0;
            // 
            // lblHint
            // 
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHint.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblHint.Location = new Point(24, 22);
            lblHint.Margin = new Padding(0, 0, 0, 8);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(324, 36);
            lblHint.TabIndex = 0;
            lblHint.Text = "请输入管理员密码（与「修改用户」登录相同）。";
            // 
            // lblPwd
            // 
            lblPwd.AutoSize = true;
            lblPwd.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblPwd.ForeColor = Color.FromArgb(30, 41, 59);
            lblPwd.Location = new Point(24, 78);
            lblPwd.Name = "lblPwd";
            lblPwd.Size = new Size(50, 24);
            lblPwd.TabIndex = 1;
            lblPwd.Text = "密码";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.Location = new Point(24, 108);
            txtPassword.Margin = new Padding(0, 0, 0, 12);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(324, 34);
            txtPassword.TabIndex = 2;
            // 
            // flowButtons
            // 
            flowButtons.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            flowButtons.BackColor = Color.Transparent;
            flowButtons.Controls.Add(btnCancel);
            flowButtons.Controls.Add(btnOk);
            flowButtons.FlowDirection = FlowDirection.RightToLeft;
            flowButtons.Location = new Point(68, 192);
            flowButtons.Margin = new Padding(0);
            flowButtons.Name = "flowButtons";
            flowButtons.Padding = new Padding(0, 8, 0, 0);
            flowButtons.Size = new Size(292, 56);
            flowButtons.TabIndex = 3;
            flowButtons.WrapContents = false;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.Margin = new Padding(12, 3, 0, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "取消";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // btnOk
            // 
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatAppearance.MouseDownBackColor = Color.FromArgb(8, 47, 58);
            btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 90, 110);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnOk.ForeColor = Color.White;
            btnOk.Margin = new Padding(0, 3, 0, 3);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(120, 40);
            btnOk.TabIndex = 0;
            btnOk.Text = "确定";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += BtnOk_Click;
            // 
            // PasswordForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 232, 240);
            CancelButton = btnCancel;
            ClientSize = new Size(420, 360);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "密码验证";
            panelHeader.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            flowButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelMain;
        private Panel panelCard;
        private Label lblHint;
        private Label lblPwd;
        private TextBox txtPassword;
        private FlowLayoutPanel flowButtons;
        private Button btnCancel;
        private Button btnOk;
    }
}
