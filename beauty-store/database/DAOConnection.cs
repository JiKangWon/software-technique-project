using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace beauty_store.database
{
    internal class DAOConnection
    {
        public static SqlConnection GetConnection()
        {
            SqlConnection connection = null;
            try{
                string connectionString = @"Data Source=LAPTOP-MRP876OS\SQLEXPRESS;Initial Catalog=BEAUTY_STORE;Integrated Security=True;TrustServerCertificate=True";
                connection = new SqlConnection(connectionString);
            }
            catch(Exception e){
                MessageBox.Show(e.ToString());
            }
            return connection;
        }
        public static void closeConnection(SqlConnection connection)
        {
            if(connection != null)
            {
                connection.Close();
            }
        }
    }
}
