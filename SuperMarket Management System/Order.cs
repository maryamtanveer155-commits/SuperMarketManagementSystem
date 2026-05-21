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
    public partial class Order : Form
    {
        public Order()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            // Convert Order ID textbox value into integer
            int orderid = int.Parse(textBox1.Text);

            // Convert Customer ID textbox value into integer
            int customerid = int.Parse(textBox2.Text);

            // Convert Product ID textbox value into integer
            int productid = int.Parse(textBox3.Text);

            // Convert Quantity textbox value into decimal
            decimal quantity = decimal.Parse(textBox4.Text);

            // Convert Amount textbox value into decimal
            decimal amount = decimal.Parse(textBox5.Text);

            // SQL query to insert order record into orders table
            string query = "Insert Into orders (OrderID, CustomerID, ProductID, Quantity, Amount) Values (@OrderID, @CustomerID, @ProductID,@Quantity, @Amount)";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add values to query parameters
                    cmd.Parameters.AddWithValue("@OrderID", orderid);
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Amount", amount);

                    // Execute INSERT query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message after record insertion
            MessageBox.Show("Record Inserted Successfully");

            // Refresh order data in DataGridView
            OrderData();
        }
        private void OrderData()
        {
            // SQL query to select all records from orders table
            string query = "SELECT * FROM orders";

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
            // Convert Order ID textbox value into integer
            int orderid = int.Parse(textBox1.Text);

            // Convert Customer ID textbox value into integer
            int customerid = int.Parse(textBox2.Text);

            // Convert Product ID textbox value into integer
            int productid = int.Parse(textBox3.Text);

            // Convert Quantity textbox value into decimal
            decimal quantity = decimal.Parse(textBox4.Text);

            // Convert Amount textbox value into decimal
            decimal amount = decimal.Parse(textBox5.Text);

            // SQL query to update order record in orders table
            string query = "Update orders SET CustomerID= @CustomerID,ProductID= @ProductID,Quantity=@Quantity,Amount= @Amount WHERE OrderID=@OrderID";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add values to query parameters
                    cmd.Parameters.AddWithValue("@OrderID", orderid);
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);
                    cmd.Parameters.AddWithValue("@ProductID", productid);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Amount", amount);

                    // Execute UPDATE query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message after record update
            MessageBox.Show("Record Updated Successfully");

            // Refresh order data in DataGridView
            OrderData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Convert Order ID textbox value into integer
            int orderid = int.Parse(textBox1.Text);

            // SQL query to delete order record from orders table
            string query = "DELETE FROM orders WHERE OrderID=@OrderID";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add Order ID value to query parameter
                    cmd.Parameters.AddWithValue("@OrderID", orderid);

                    // Execute DELETE query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message after record deletion
            MessageBox.Show("Record Deleted Successfully");

            // Refresh order data in DataGridView
            OrderData();
        }

        private void Order_Load(object sender, EventArgs e)
        {
            OrderData();
        
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }
    }
}
