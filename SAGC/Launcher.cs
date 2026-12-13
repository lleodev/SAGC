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
    public partial class Launcher : Form
    {
        public Launcher()
        {
            InitializeComponent();
        }

        private void loading_Tick(object sender, EventArgs e)
        {
            if (SplashProgress.Value == 100)
            {
                loading.Stop();
                Login login = new Login();
                login.Show();
                this.Hide();
            }
            else
            {
                SplashProgress.Increment(10);
            }
        }
    }
}
