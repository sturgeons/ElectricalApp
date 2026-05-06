using System;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;
using ElectricalApp.Helpers;

namespace ElectricalApp
{
    public partial class PasswordForm : Form
    {
        private readonly string _expectedPwd;

        /// <summary>验证是否通过（确定且密码正确）。</summary>
        public bool IsVerified { get; private set; }

        public PasswordForm()
        {
            InitializeComponent();
            _expectedPwd = ConfigurationManager.AppSettings["AdminPwd"]?.Trim() ?? "8888";
            ApplyChrome();
            txtPassword.PasswordChar = '\u25CF';
            Load += (_, _) => txtPassword.Focus();
        }

        private void ApplyChrome()
        {
            panelHeader.BackColor = HomeUiTheme.HeaderBg;
            lblTitle.ForeColor = HomeUiTheme.HeaderText;
            panelMain.BackColor = HomeUiTheme.AppBg;
            panelCard.BackColor = HomeUiTheme.CardBg;
            btnOk.BackColor = HomeUiTheme.HeaderBg;
            btnOk.ForeColor = Color.White;
            btnOk.Cursor = Cursors.Hand;
            btnCancel.BackColor = HomeUiTheme.CardBg;
            btnCancel.Cursor = Cursors.Hand;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text.Trim() != _expectedPwd)
            {
                MessageBox.Show("密码错误，请重试。", "密码验证", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.SelectAll();
                txtPassword.Focus();
                return;
            }
            IsVerified = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            IsVerified = false;
        }
    }
}
