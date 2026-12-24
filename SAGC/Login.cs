using SAGC.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SAGC
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                DataBase db = new DataBase();
                db._init();
                UserQuery user = new UserQuery();
                user.Login(TxtUsername.Text.Trim(), TxtPassword.Text.Trim());
                CaixaDashBoard DashBoard = new CaixaDashBoard();
                DashBoard.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                this.Cursor = Cursors.Default;
            }
        }

        private void BtnAdmin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminDashBoard Dashboard = new AdminDashBoard();
            Dashboard.Show();
            this.Hide();
        }
    }
}
