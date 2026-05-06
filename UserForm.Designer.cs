namespace ElectricalApp
{
    partial class UserForm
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
            txtPwd = new TextBox();
            label23 = new Label();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // txtPwd
            // 
            txtPwd.Font = new Font("Microsoft YaHei UI", 19F);
            txtPwd.Location = new Point(257, 106);
            txtPwd.Name = "txtPwd";
            txtPwd.Size = new Size(283, 48);
            txtPwd.TabIndex = 67;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Microsoft YaHei UI", 15F);
            label23.Location = new Point(102, 116);
            label23.Name = "label23";
            label23.Size = new Size(113, 32);
            label23.TabIndex = 66;
            label23.Text = "密       码";
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Microsoft YaHei UI", 19F);
            btnLogin.Location = new Point(257, 236);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(283, 91);
            btnLogin.TabIndex = 65;
            btnLogin.Text = "登录";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(752, 450);
            Controls.Add(txtPwd);
            Controls.Add(label23);
            Controls.Add(btnLogin);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserForm";
            Text = "管理员登录";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPwd;
        private Label label23;
        private Button btnLogin;
    }
}