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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            // Check if username or password fields are empty or contain only spaces
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                // Show warning message if any field is empty
                MessageBox.Show(
                    "Please enter all fields.",          // Message text
                    "Validation Error",                  // Message box title
                    MessageBoxButtons.OK,                // Display OK button
                    MessageBoxIcon.Warning               // Warning icon
                );

                // Stop further execution of the code
                return;
            }

            // Store correct login credentials (hardcoded)
            // In real applications, credentials should be stored securely in a database
            string correctUsername = "admin";
            string correctPassword = "password123";

            // Check whether entered username and password match the correct credentials
            if (textBox1.Text == correctUsername && textBox2.Text == correctPassword)
            {
                // Create object of Market form
                Market mt = new Market();

                // Open the Market form after successful login
                mt.Show();
            }
            else
            {
                // Show error message if login credentials are incorrect
                MessageBox.Show(
                    "Invalid username or password.",    // Error message
                    "Login Failed",                     // Message box title
                    MessageBoxButtons.OK,               // Display OK button
                    MessageBoxIcon.Error                // Error icon
                );
            }
        }

    }
}
