using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SAGC.Services
{
    internal class Product
    {
        public string Id { set; get; }
        public string Name { set; get; }
        public int Price { set; get; }
        public float Weight { set; get; }
        public int quant { set; get; }

        public Product(string id, string name, int price, float weight)
        {
            this.Id = id;
            this.Name = name;
            this.Price = price;
            this.Weight = weight;
            this.quant = 1;
        }

        public static void UpdateListViewProduct(ListView list)
        {
            list.Items.Clear();
            foreach (Product product in Sale.GetProducts())
            {
                ListViewItem row = new ListViewItem(product.Id);
                row.SubItems.Add(product.Name);
                row.SubItems.Add(product.Price.ToString());
                row.SubItems.Add(product.Weight.ToString());
                row.SubItems.Add("x" + product.quant);
                list.Items.Add(row);
            }
        }

        public static void UpdateListViewProduct(ListView list, List<Product> products)
        {
            list.Items.Clear();
            foreach (Product product in products)
            {
                ListViewItem row = new ListViewItem(product.Id);
                row.SubItems.Add(product.Name);
                row.SubItems.Add(product.Price.ToString());
                row.SubItems.Add("Moderado");
                row.SubItems.Add(product.Weight.ToString());
                list.Items.Add(row);
            }
        }
    }

    internal static class Sale
    {
        private static readonly List<Product> Products = new List<Product>();
        public static int Total;

        public static void AddProduct(Product product)
        {
            int index = Sale.Products.FindIndex(p => p.Id == product.Id);
            if (index != -1)
                Sale.Products[index].quant++;
            else
                Sale.Products.Add(product);
            Sale.Total += product.Price;
        }

        public static void RemoveProduct(int index)
        {
            Sale.Total -= Sale.Products[index].Price;
            Sale.Products.RemoveAt(index);
        }

        public static void ClearList()
        {
            Sale.Products.Clear();
            Sale.Total = 0;
        }
        public static List<Product> GetProducts()
        {
            return Sale.Products;
        }
    }
}
