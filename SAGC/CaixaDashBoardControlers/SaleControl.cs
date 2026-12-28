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
    public partial class SaleControl : UserControl
    {
        private readonly ScannerService _scanner = new ScannerService();

        public SaleControl()
        {
            InitializeComponent();
            
        }

        private void ProductList_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private async void SaleControl_Load(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                Lbtotal.Text = Sale.Total.ToString() + "Kz";
                _scanner.BarcodeReceived += Scanner_BarcodeReceived;
                await _scanner.ConnectionAsync("caixa-01");
                Sale.Total = 0;
                Product.UpdateListViewProduct(ProductList);
                Lbtotal.Text = Sale.Total.ToString() + "Kz";

            }
            catch (Exception ex) {
                MessageBox.Show("Occorreu algum erro na conexão: " + ex.Message);
            } 
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void Scanner_BarcodeReceived(BarcodeScannedEvent data)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Scanner_BarcodeReceived(data)));
                return;
            }
            try
            {
                UserQuery user = new UserQuery();
                Product product = user.FindProductById(data.Barcode);
                Sale.AddProduct(product);
                Product.UpdateListViewProduct(ProductList);
                Lbtotal.Text = Sale.Total.ToString() + "Kz";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDone_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadingOverLay loading = new LoadingOverLay();
            try
            {
                if (Sale.GetProducts().Count > 0)
                {
                    UserQuery user = new UserQuery();
                    user.CreateSellChecOut();
                    ProductList.Clear();
                    Sale.ClearList();
                    loading.StartPosition = FormStartPosition.CenterParent;
                    loading.ShowDialog();
                }
                else
                    MessageBox.Show("Nenhum produto escaneado!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: Não foi possivel concluir a compra!"+ ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                loading.HideDialog();
                
            }
        }
    }
}
