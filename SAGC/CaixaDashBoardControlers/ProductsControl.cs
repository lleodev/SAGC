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
    public partial class ProductsControl : UserControl
    {
        public ProductsControl()
        {
            InitializeComponent();
        }

        private void ProductsControl_Load(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                UserQuery user = new UserQuery();
                List<Product> productList = user.GetAllProducts();
                Product.UpdateListViewProduct(ProductList, productList);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao listar Produtos");
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
    }
}
