// Import MySQL library for database connectivity
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket_Management_System
{
internal class DatabaseConnection
    {
        // Create MySQL connection object
        private MySqlConnection connection;

        // Constructor
        public DatabaseConnection()
        {
            // Connection string containing server, database name, username and password
            string connectionString = "Server=127.0.0.1;Database=marketdb;Uid=root;Pwd=password123;";

            // Initialize connection object
            connection = new MySqlConnection(connectionString);
        }

        // Method to return database connection
        public MySqlConnection GetConnection()
        {
            return connection;
        }
    }
}

    

