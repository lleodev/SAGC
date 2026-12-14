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
            CaixaDashBoard DashBoard = new CaixaDashBoard();
            DashBoard.Show();
            this.Hide();
        }

        private void BtnAdmin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminDashBoard Dashboard = new AdminDashBoard();
            Dashboard.Show();
            this.Hide();
        }
    }
}
