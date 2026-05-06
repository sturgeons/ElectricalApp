namespace ElectricalApp
{
    partial class UserForm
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
            txtPwd = new TextBox();
            flowButtons = new FlowLayoutPanel();
            btnCancel = new Button();
            btnLogin = new Button();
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
            panelHeader.Size = new Size(448, 56);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(224, 242, 254);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(448, 56);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "管理员登录";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(226, 232, 240);
            panelMain.Controls.Add(panelCard);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 56);
            panelMain.Margin = new Padding(0);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(28, 24, 28, 24);
            panelMain.Size = new Size(448, 324);
            panelMain.TabIndex = 1;
            // 
            // panelCard
            // 
            panelCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelCard.BackColor = Color.FromArgb(248, 250, 252);
            panelCard.Controls.Add(flowButtons);
            panelCard.Controls.Add(txtPwd);
            panelCard.Controls.Add(lblPwd);
            panelCard.Controls.Add(lblHint);
            panelCard.Location = new Point(28, 24);
            panelCard.Name = "panelCard";
            panelCard.Padding = new Padding(28, 26, 28, 22);
            panelCard.Size = new Size(392, 276);
            panelCard.TabIndex = 0;
            // 
            // lblHint
            // 
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHint.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblHint.Location = new Point(28, 26);
            lblHint.Margin = new Padding(0, 0, 0, 8);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(336, 44);
            lblHint.TabIndex = 0;
            lblHint.Text = "请输入管理员密码以解锁参数、打印等受保护功能。";
            // 
            // lblPwd
            // 
            lblPwd.AutoSize = true;
            lblPwd.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblPwd.ForeColor = Color.FromArgb(30, 41, 59);
            lblPwd.Location = new Point(28, 86);
            lblPwd.Name = "lblPwd";
            lblPwd.Size = new Size(50, 24);
            lblPwd.TabIndex = 1;
            lblPwd.Text = "密码";
            // 
            // txtPwd
            // 
            txtPwd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPwd.BorderStyle = BorderStyle.FixedSingle;
            txtPwd.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtPwd.Location = new Point(28, 118);
            txtPwd.Margin = new Padding(0, 0, 0, 16);
            txtPwd.Name = "txtPwd";
            txtPwd.Size = new Size(336, 34);
            txtPwd.TabIndex = 2;
            // 
            // flowButtons
            // 
            flowButtons.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            flowButtons.BackColor = Color.Transparent;
            flowButtons.Controls.Add(btnCancel);
            flowButtons.Controls.Add(btnLogin);
            flowButtons.FlowDirection = FlowDirection.RightToLeft;
            flowButtons.Location = new Point(84, 198);
            flowButtons.Margin = new Padding(0);
            flowButtons.Name = "flowButtons";
            flowButtons.Padding = new Padding(0, 8, 0, 0);
            flowButtons.Size = new Size(304, 56);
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
            btnCancel.Size = new Size(108, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "取消";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnLogin
            // 
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(8, 47, 58);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 90, 110);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogin.ForeColor = Color.White;
            btnLogin.Margin = new Padding(0, 3, 0, 3);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(132, 40);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "登录";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // UserForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 232, 240);
            CancelButton = btnCancel;
            ClientSize = new Size(448, 380);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "管理员登录";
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
        private TextBox txtPwd;
        private FlowLayoutPanel flowButtons;
        private Button btnCancel;
        private Button btnLogin;
    }
}
