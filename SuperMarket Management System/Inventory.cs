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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SuperMarket_Management_System
{
    public partial class Inventory : Form
    {
        public Inventory()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            // Convert Inventory ID textbox value into integer
            int iid = int.Parse(textBox1.Text);

            // Convert Product ID textbox value into integer
            int productid = int.Parse(textBox2.Text);

            // Convert Stock Added textbox value into decimal
            decimal stockadded = decimal.Parse(textBox3.Text);

            // Convert Stock Removed textbox value into decimal
            decimal stockremoved = decimal.Parse(textBox4.Text);

            // SQL query to insert inventory record into inventory table
            string query = "Insert Into inventory (IID, ProductID, StockAdded, StockRemoved) Values (@IID, @ProductID, @StockAdded,@StockRemoved)";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add values to query parameters
                    cmd.Parameters.AddWithValue("@IID", iid);
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@StockAdded", stockadded);
                    cmd.Parameters.AddWithValue("@StockRemoved", stockremoved);

                    // Execute INSERT query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message after record insertion
            MessageBox.Show("Record Inserted Successfully");

            // Refresh inventory data in DataGridView
            InventoryData();
        }
        private void InventoryData()
        {
            // SQL query to select all records from inventory table
string query = "SELECT * FROM inventory";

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
            // Convert Inventory ID textbox value into integer
            int iid = int.Parse(textBox1.Text);

            // Convert Product ID textbox value into integer
            int productid = int.Parse(textBox2.Text);

            // Convert Stock Added textbox value into decimal
            decimal stockadded = decimal.Parse(textBox3.Text);

            // Convert Stock Removed textbox value into decimal
            decimal stockremoved = decimal.Parse(textBox4.Text);

            // SQL query to update inventory record in inventory table
            string query = "Update Inventory SET ProductID=@ProductID,StockAdded=@StockAdded,StockRemoved=@StockRemoved WHERE IID=@IID";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add values to query parameters
                    cmd.Parameters.AddWithValue("@IID", iid);
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@StockAdded", stockadded);
                    cmd.Parameters.AddWithValue("@StockRemoved", stockremoved);

                    // Execute UPDATE query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message after record update
            MessageBox.Show("Record Updated Successfully");

            // Refresh inventory data in DataGridView
            InventoryData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Convert Inventory ID textbox value into integer
            int iid = int.Parse(textBox1.Text);

            // SQL query to delete inventory record from inventory table
            string query = "DELETE FROM inventory WHERE IID=@IID";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add Inventory ID value to query parameter
                    cmd.Parameters.AddWithValue("@IID", iid);

                    // Execute DELETE query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message after record deletion
            MessageBox.Show("Record Deleted Successfully");

            // Refresh inventory data in DataGridView
            InventoryData();
        }

        private void Inventory_Load(object sender, EventArgs e)
        {
            InventoryData();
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
