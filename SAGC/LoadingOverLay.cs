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
    public partial class LoadingOverLay : Form
    {
        public LoadingOverLay()
        {
            InitializeComponent();
        }

        private void LoadingOverLay_Load(object sender, EventArgs e)
        {

        }

        public void HideDialog()
        {
            this.Hide();
        }
    }
}
