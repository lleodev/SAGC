using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SAGC.Database
{
    public class DataBase
    {
        private SqlConnection _connection { get; set; }
        private readonly string _connectionString = 
            @"Server=localhost\MSSQLSERVER01;
            Database=SAGC;
            Integrated Security=True;
            TrustServerCertificate=True;";

        public SqlConnection _init() 
        {
            _connection = new SqlConnection(_connectionString);
            return _connection;
        }

        public void TestConnection()
        {
            try
            {
                using (SqlConnection test = this._init())
                {
                    test.Open();
                    MessageBox.Show("Sistema conectado ao Banco de Dados");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
