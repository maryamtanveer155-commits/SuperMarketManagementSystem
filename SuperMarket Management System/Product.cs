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
    public partial class Product : Form
    {
        public Product()
        {
            InitializeComponent();
        }

        
            private void btnInsert_Click(object sender, EventArgs e)
        {
            // Convert Product ID textbox value into integer
            int productid = int.Parse(textBox1.Text);

            // Store Product Name from textbox
            string productname = textBox2.Text;

            // Store Category from textbox
            string category = textBox3.Text;

            // Convert Price textbox value into decimal
            decimal price = decimal.Parse(textBox4.Text);

            // SQL query to insert record into products table
            string query = "INSERT INTO products (ProductID, ProductName, Category, Price) VALUES (@ProductID, @ProductName, @Category, @Price)";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add values to query parameters
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@ProductName", productname);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Price", price);

                    // Execute INSERT query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message
            MessageBox.Show("Record Inserted Successfully");

            // Refresh DataGridView data
            ProductData();
        }

        private void ProductData()
        {
            // SQL query to select all records from products table
            string query = "SELECT * FROM products";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Create DataAdapter object
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        // Create DataTable to store data
                        DataTable dataTable = new DataTable();

                        // Fill DataTable with database records
                        adapter.Fill(dataTable);

                        // Display data in DataGridView
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Convert Product ID textbox value into integer
            int productid = int.Parse(textBox1.Text);

            // Store Product Name from textbox
            string productname = textBox2.Text;

            // Store Category from textbox
            string category = textBox3.Text;

            // Convert Price textbox value into decimal
            decimal price = decimal.Parse(textBox4.Text);

            // SQL query to update product record
            string query = "UPDATE products SET ProductName=@ProductName, Category=@Category, Price=@Price WHERE ProductID=@ProductID";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add values to query parameters
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@ProductName", productname);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Price", price);

                    // Execute UPDATE query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message
            MessageBox.Show("Record Updated Successfully");

            // Refresh DataGridView
            ProductData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Convert Product ID textbox value into integer
            int productid = int.Parse(textBox1.Text);

            // SQL query to delete product record
            string query = "DELETE FROM products WHERE ProductID=@ProductID";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add Product ID parameter
                    cmd.Parameters.AddWithValue("@ProductID", productid);

                    // Execute DELETE query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message
            MessageBox.Show("Record Deleted Successfully");

            // Refresh DataGridView
            ProductData();
        }
      

        private void Product_Load(object sender, EventArgs e)
        {
            ProductData();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = ""; 
            textBox3.Text = "";
            textBox4.Text = "";
        }
    }
}
