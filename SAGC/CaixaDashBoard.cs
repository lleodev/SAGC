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

        private void NavBar_Click(object sender, EventArgs e)
        {
            Button NavBtn = (Button)sender;
            if (NavBtn.Name == "BtnOverView")
            {
                Navigate_To(new OverViewControl());
            }
            else if (NavBtn.Name == "BtnProducts")
            {
                Navigate_To(new ProductsControl());
            }
            else if (NavBtn.Name == "BtnSale")
            {
                Navigate_To(new SaleControl());
            }
        }
    }
}
