using Google.Protobuf.WellKnownTypes;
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
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
          
int customerid = int.Parse(textBox1.Text);

            // Store Customer Name from textbox
            string customername = textBox2.Text;

            // Store Phone Number from textbox
            string phone = textBox3.Text;

            // Store Address from textbox
            string adress = textBox4.Text;

            // SQL query to update customer record in customers table
            string query = "UPDATE customers SET CustomerName=@CustomerName, Phone=@Phone,Adress=@Adress WHERE CustomerID=@CustomerID";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add values to query parameters
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);
                    cmd.Parameters.AddWithValue("@CustomerName", customername);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Adress", adress);

                    // Execute UPDATE query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message after record update
            MessageBox.Show("Record Updated Successfully");

            // Refresh customer data in DataGridView
            CustomerData();
        }
        private void CustomerData()
        {
            // SQL query to select all records from customers table
            string query = "SELECT * FROM customers";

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
            // Convert Customer ID textbox value into integer
            int customerid = int.Parse(textBox1.Text);

            // Store Customer Name from textbox
            string customername = textBox2.Text;

            // Store Phone Number from textbox
            string phone = textBox3.Text;

            // Store Address from textbox
            string adress = textBox4.Text;

            // SQL query to update customer record in customers table
            string query = "UPDATE customers SET CustomerName=@CustomerName, Phone=@Phone,Adress=@Adress WHERE CustomerID=@CustomerID";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add values to query parameters
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);
                    cmd.Parameters.AddWithValue("@CustomerName", customername);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Adress", adress);

                    // Execute UPDATE query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message after record update
            MessageBox.Show("Record Updated Successfully");

            // Refresh customer data in DataGridView
            CustomerData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Convert Customer ID textbox value into integer
            int customerid = int.Parse(textBox1.Text);

            // Store Customer Name from textbox
            string customername = textBox2.Text;

            // SQL query to delete customer record from customers table
            string query = "DELETE FROM customers WHERE CustomerID=@CustomerID";

            // Create database connection
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                // Open database connection
                conn.Open();

                // Create MySQL command object
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add Customer ID value to query parameter
                    cmd.Parameters.AddWithValue("@CustomerID", customerid);

                    // Execute DELETE query
                    cmd.ExecuteNonQuery();
                }
            }

            // Show success message after record deletion
            MessageBox.Show("Record Deleted Successfully");

            // Refresh customer data in DataGridView
            CustomerData();
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            CustomerData();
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

