using SAGC.Database;
using SAGC.Services;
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
    public partial class CaixaDashBoard : Form
    {

        public CaixaDashBoard()
        {
            InitializeComponent();
            Navigate_To(new OverViewControl());
        }

        private void Navigate_To(UserControl userControl)
        {
            PanelContainer.Controls.Clear();
            userControl.Dock = DockStyle.Fill;
            PanelContainer.Controls.Add(userControl);
        }

        private void HighLightBtn(string selected)
        {
            foreach (Button Btn in PanelBtn.Controls.OfType<Button>())
            {
                if (Btn.Name == "BtnLogout")
                    continue;
                if (Btn.Name == selected)
                {
                    Btn.BackColor = Color.Black;
                    Btn.ForeColor = Color.White;
                }
                else
                {
                    Btn.BackColor = Color.WhiteSmoke;
                    Btn.ForeColor = Color.FromArgb(0050);
                }
            }

        }

        private void NavBar_Click(object sender, EventArgs e)
        {
            Button NavBtn = (Button)sender;
            if (NavBtn.Name == "BtnOverView")
            {
                HighLightBtn("BtnOverView");
                Navigate_To(new OverViewControl());
            }
            else if (NavBtn.Name == "BtnProducts")
            {
                HighLightBtn("BtnProducts");
                Navigate_To(new ProductsControl());
            }
            else if (NavBtn.Name == "BtnSale")
            {
                HighLightBtn("BtnSale");
                Navigate_To(new SaleControl());
            }
        }


        private async void CaixaDashBoard_Load(object sender, EventArgs e)
        {
            LbDisplayname.Text = Session.username;
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
            Session.id = null;
            Session.username = null;
            Session.firstname = null;
            Session.lastname = null;
        }
    }
}
