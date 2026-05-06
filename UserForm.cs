using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtPwd.Text.Trim() != AdminPwd)
            {
                MessageBox.Show("密码错误!");
                return;
            }
            IsAdmin = true;
            MessageBox.Show("登录成功!");
            this.Close();
        }
    }
}
