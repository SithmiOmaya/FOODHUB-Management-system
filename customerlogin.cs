using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gehara
{
    public partial class customerlogin : Form
    {
        string connectionString = "Data Source=LAPTOP-O7I0OUQ6;Initial Catalog=FoodHubDB2;Integrated Security=True";
        public customerlogin()
        {
            InitializeComponent();
        }

        private void customerlogin_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Customer
                                (CustomerName, NIC, DateOfBirth, ContactNumber,
                                 LocationNo, Lane, Street, City)
                                VALUES
                                (@Name, @NIC, @DOB, @Contact,
                                 @LocationNo, @Lane, @Street, @City)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@NIC", txtNIC.Text);
                    cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                    cmd.Parameters.AddWithValue("@LocationNo", txtLocationNo.Text);
                    cmd.Parameters.AddWithValue("@Lane", txtLane.Text);
                    cmd.Parameters.AddWithValue("@Street", txtStreet.Text);
                    cmd.Parameters.AddWithValue("@City", txtCity.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            MessageBox.Show("Customer Saved Successfully!");
            LoadCustomers();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Customer";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomer.DataSource = dt;
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomer.SelectedRows.Count > 0)
            {
                int customerID = Convert.ToInt32(dgvCustomer.SelectedRows[0].Cells["CustomerID"].Value);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Customer WHERE CustomerID=@CustomerID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }

                MessageBox.Show("Customer Deleted Successfully!");
                LoadCustomers();
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }

        }
        private void CustomerLogin_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OrderPlacement orderForm = new OrderPlacement();
            orderForm.Show();

            
            this.Hide();
        }
    }
}
