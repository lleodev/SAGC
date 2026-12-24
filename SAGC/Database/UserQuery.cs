using Microsoft.Data.SqlClient;
using SAGC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SAGC.Database
{
    internal class UserQuery
    {
        private readonly DataBase db = new DataBase();

        public void Login(string username, string password)
        {
            using (SqlConnection connection = db._init())
            {
                connection.Open();
                string query = @"SELECT ID, USERNAME, FIRST_NAME, LAST_NAME, 
                                 PASSWORD FROM CAIXA_OPERATOR WHERE USERNAME = @Username;";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string Password = reader["PASSWORD"].ToString();
                            if (Password != password)
                                throw new Exception("Username ou Senha errado");
                            Session.id = reader["ID"].ToString();
                            Session.username = reader["USERNAME"].ToString();
                            Session.firstname = reader["FIRST_NAME"].ToString();
                            Session.lastname = reader["LAST_NAME"].ToString();
                        }
                        else
                        {
                            throw new Exception("Username ou Senha errado");
                        }
                    }
                }
            }
        }

        public Product FindProductById(string id)
        {
            DataBase db = new DataBase();

            using (SqlConnection conn = db._init())
            {
                conn.Open();
                string query = @"SELECT * FROM PRODUCTS WHERE ID = @id;";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Product product = new Product(
                                reader["ID"].ToString(),
                                reader["NAME"].ToString(),
                                int.Parse(reader["PRICE"].ToString()),
                                float.Parse(reader["WEIGHT"].ToString())
                                );
                            return product;
                        }
                        else
                        {
                            throw new Exception("Produto não encontrado");
                        }
                    }
                }
            }
        }

        public List<Product> GetAllProducts()
        {
            DataBase db = new DataBase();
            List<Product> productList = new List<Product>();

            using (SqlConnection conn = db._init())
            {
                conn.Open();
                string query = @"SELECT * FROM PRODUCTS;";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productList.Add(new Product(
                                reader["ID"].ToString(),
                                reader["NAME"].ToString(),
                                int.Parse(reader["Price"].ToString()),
                                float.Parse(reader["WEIGHT"].ToString())
                            ));
                        }
                        return productList;
                    }
                }
            }
        }

        public List<Product> SearchProductByName()
        {
            List<Product> productList = new List<Product>();

            return productList;
        }

        public void CreateSellChecOut(List<Product> products)
        {

        }
    }
}
