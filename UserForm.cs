using System;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;
using ElectricalApp.Helpers;

namespace ElectricalApp
{
    public partial class UserForm : Form
    {
        private readonly string AdminPwd;

        public static bool IsAdmin { get; set; } = false;

        public UserForm()
        {
            InitializeComponent();
            AdminPwd = ConfigurationManager.AppSettings["AdminPwd"] ?? @"8888";
            ApplyLoginChrome();
            txtPwd.PasswordChar = '\u25CF';
            Load += (_, _) => txtPwd.Focus();
        }

        private void ApplyLoginChrome()
        {
            panelHeader.BackColor = HomeUiTheme.HeaderBg;
            lblTitle.ForeColor = HomeUiTheme.HeaderText;
            panelMain.BackColor = HomeUiTheme.AppBg;
            panelCard.BackColor = HomeUiTheme.CardBg;
            btnLogin.BackColor = HomeUiTheme.HeaderBg;
            btnLogin.ForeColor = Color.White;
            btnLogin.Cursor = Cursors.Hand;
            btnCancel.BackColor = HomeUiTheme.CardBg;
            btnCancel.Cursor = Cursors.Hand;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtPwd.Text.Trim() != AdminPwd)
            {
                MessageBox.Show("密码错误，请重试。", "管理员登录", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPwd.SelectAll();
                txtPwd.Focus();
                return;
            }
            IsAdmin = true;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

