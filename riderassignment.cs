using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace gehara
{
    public partial class riderassignment : Form
    {
        string connectionString = "Data Source=LAPTOP-O7I0OUQ6;Initial Catalog=FoodHubDB2;Integrated Security=True";
        public riderassignment()
        {
            InitializeComponent();
            LoadRiders();
        }
        private void LoadRiders()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Rider";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRiders.DataSource = dt;
            }
        }
        private void riderassignment_Load(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
           
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Rider
                (FirstName, MiddleName, LastName, NIC, DateOfBirth,
                 ContactNumber, LicenseNumber,
                 LocationNo, Lane, Street, City)
                VALUES
                (@FirstName, @MiddleName, @LastName, @NIC, @DOB,
                 @Contact, @License,
                 @LocationNo, @Lane, @Street, @City)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@NIC", txtNIC.Text);
                    cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                    cmd.Parameters.AddWithValue("@License", txtLicense.Text);
                    cmd.Parameters.AddWithValue("@LocationNo", txtLocationNo.Text);
                    cmd.Parameters.AddWithValue("@Lane", txtLane.Text);
                    cmd.Parameters.AddWithValue("@Street", txtStreet.Text);
                    cmd.Parameters.AddWithValue("@City", txtCity.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                MessageBox.Show("Rider Inserted Successfully!");
                LoadRiders();
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Rider SET
                    FirstName=@FirstName,
                    MiddleName=@MiddleName,
                    LastName=@LastName,
                    NIC=@NIC,
                    DateOfBirth=@DOB,
                    ContactNumber=@Contact,
                    LicenseNumber=@License,
                    LocationNo=@LocationNo,
                    Lane=@Lane,
                    Street=@Street,
                    City=@City
                    WHERE RiderID=@RiderID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@RiderID", txtRiderID.Text);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@NIC", txtNIC.Text);
                cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value.Date);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@License", txtLicense.Text);
                cmd.Parameters.AddWithValue("@LocationNo", txtLocationNo.Text);
                cmd.Parameters.AddWithValue("@Lane", txtLane.Text);
                cmd.Parameters.AddWithValue("@Street", txtStreet.Text);
                cmd.Parameters.AddWithValue("@City", txtCity.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Rider Updated Successfully!");
            LoadRiders();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Rider WHERE RiderID=@RiderID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@RiderID", txtRiderID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Rider Deleted!");
            LoadRiders();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRiders.Rows[e.RowIndex];

                txtRiderID.Text = row.Cells["RiderID"].Value.ToString();
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtMiddleName.Text = row.Cells["MiddleName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtNIC.Text = row.Cells["NIC"].Value.ToString();
                dtpDOB.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
                txtContact.Text = row.Cells["ContactNumber"].Value.ToString();
                txtLicense.Text = row.Cells["LicenseNumber"].Value.ToString();
                txtLocationNo.Text = row.Cells["LocationNo"].Value.ToString();
                txtLane.Text = row.Cells["Lane"].Value.ToString();
                txtStreet.Text = row.Cells["Street"].Value.ToString();
                txtCity.Text = row.Cells["City"].Value.ToString();
            }
        }
        

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
