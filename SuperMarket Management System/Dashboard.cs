using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperMarket_Management_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();

        }
        // Dashboard form load event 
        private void Dashboard_Load(object sender, EventArgs e)

        {
            // Call methods to display counts
            Display1();
            Display2();
            Display3();
        }

        // Method to display total products count
        private void Display1()
        {
            // Database connection string
            string connectionString = "Server=127.0.0.1;Database=marketdb;Uid=root;Pwd=password123;";

            // Create database connection
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    // Open database connection
                    connection.Open();

                    // SQL query to count total products
                    string query = "SELECT COUNT(*) FROM products";

                    // Create command object
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        // Execute query and store result
                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        // Display count in label
                        lblCount1.Text = "Total Products: " + count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    // Show error message if exception occurs
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        // Method to display total customers count
        private void Display2()
        {
            // Database connection string
            string connectionString = "Server=127.0.0.1;Database=marketdb;Uid=root;Pwd=password123;";

            // Create database connection
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    // Open database connection
                    connection.Open();

                    // SQL query to count total customers
                    string query = "SELECT COUNT(*) FROM customers";

                    // Create command object
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        // Execute query and store result
                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        // Display count in label
                        lblCount2.Text = "Total Customers: " + count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    // Show error message if exception occurs
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        // Method to display total orders count
        private void Display3()
        {
            // Database connection string
            string connectionString = "Server=127.0.0.1;Database=marketdb;Uid=root;Pwd=password123;";

            // Create database connection
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    // Open database connection
                    connection.Open();

                    // SQL query to count total orders
                    string query = "SELECT COUNT(*) FROM orders";

                    // Create command object
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        // Execute query and store result
                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        // Display count in label
                        lblCount3.Text = "Total Orders: " + count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    // Show error message if exception occurs
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
        
      