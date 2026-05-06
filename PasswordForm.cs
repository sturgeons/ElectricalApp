using System;
using System.Windows.Forms;
using System.Drawing;

namespace ElectricalApp
{
    public partial class PasswordForm : Form
    {
        private TextBox txtPassword;
        private Button btnOk;
        private Button btnCancel;
        
        // 验证结果
        public bool IsVerified { get; private set; } = false;
        
        // 默认密码，可在此处修改
        private const string DefaultPassword = "123456";

        public PasswordForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "密码验证";
            this.Size = new Size(300, 180);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void InitializeComponent()
        {
            this.txtPassword = new TextBox();
            this.btnOk = new Button();
            this.btnCancel = new Button();
            this.SuspendLayout();

            // Label
            Label lblTip = new Label();
            lblTip.Text = "请输入密码：";
            lblTip.Location = new Point(30, 30);
            lblTip.AutoSize = true;
            this.Controls.Add(lblTip);

            // txtPassword
            this.txtPassword.Location = new Point(30, 60);
            this.txtPassword.Size = new Size(220, 25);
            this.txtPassword.PasswordChar = '*';
            this.Controls.Add(this.txtPassword);

            // btnOk
            this.btnOk.Text = "确定";
            this.btnOk.Location = new Point(50, 100);
            this.btnOk.Size = new Size(80, 30);
            this.btnOk.Click += BtnOk_Click;
            this.Controls.Add(this.btnOk);

            // btnCancel
            this.btnCancel.Text = "取消";
            this.btnCancel.Location = new Point(150, 100);
            this.btnCancel.Size = new Size(80, 30);
            this.btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(this.btnCancel);
            
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == DefaultPassword)
            {
                IsVerified = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("密码错误，请重试！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.SelectAll();
                txtPassword.Focus();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            IsVerified = false;
            this.Close();
        }
    }
}
