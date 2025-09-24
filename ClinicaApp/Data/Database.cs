using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicaApp.Data
{
    public static class Database
    {
      
            private static string connectionString =
                "server=localhost;port=3306;database=clinica_db;user=root;password=;SslMode=none;";

            public static MySqlConnection GetConnection()
            {
                return new MySqlConnection(connectionString);
            }
        }
    }

