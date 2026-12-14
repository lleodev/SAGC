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
            ListViewItem[] data = { 
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
                new ListViewItem(new string[] { "163726262", "Arroz Tio Lucas", "12000", "Pouco", "5Kg" }),
            };
            ProductList.Items.AddRange(data);
        }
    }
}
