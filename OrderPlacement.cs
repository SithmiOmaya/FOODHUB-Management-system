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
    public partial class OrderPlacement : Form
    {
        string connectionString = "Data Source=LAPTOP-O7I0OUQ6;Initial Catalog=FoodHubDB2;Integrated Security=True";

        decimal selectedItemPrice = 0;

        public OrderPlacement()
        {
            InitializeComponent();
        }

        private void OrderPlacement_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadFoodItems();
            LoadOrders();

            cmbPaymentMethod.Items.Add("Cash");
            cmbPaymentMethod.Items.Add("Card");

            txtOrderTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT CustomerID, CustomerName, ContactNumber FROM Customer";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCustomer.DataSource = dt;
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "CustomerID";
            }
        }
        private void LoadFoodItems()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT ItemID, ItemName, Price FROM FoodItem";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbFoodItem.DataSource = dt;
                cmbFoodItem.DisplayMember = "ItemName";
                cmbFoodItem.ValueMember = "ItemID";
            }
        }

        private void cmbFoodItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView drv = cmbFoodItem.SelectedItem as DataRowView;
            if (drv != null)
            {
                selectedItemPrice = Convert.ToDecimal(drv["Price"]);
                CalculateTotal();
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }
        private void CalculateTotal()
        {
            if (int.TryParse(txtQuantity.Text, out int qty))
            {
                decimal total = qty * selectedItemPrice;
                lblTotalAmount.Text = "Rs." + total.ToString("0.00");
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    // Insert into Orders
                    string orderQuery = @"INSERT INTO Orders
                        (CustomerID, OrderDate, OrderTime, OrderStatus, PaymentMethod, TotalAmount)
                        OUTPUT INSERTED.OrderID
                        VALUES
                        (@CustomerID, @OrderDate, @OrderTime, 'Pending', @PaymentMethod, @TotalAmount)";

                    SqlCommand cmdOrder = new SqlCommand(orderQuery, con, transaction);
                    cmdOrder.Parameters.AddWithValue("@CustomerID", cmbCustomer.SelectedValue);
                    cmdOrder.Parameters.AddWithValue("@OrderDate", dtpOrderDate.Value.Date);
                    cmdOrder.Parameters.AddWithValue("@OrderTime", TimeSpan.Parse(txtOrderTime.Text));
                    cmdOrder.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.Text);
                    cmdOrder.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(lblTotalAmount.Text.Replace("Rs.", "")));

                    int orderID = (int)cmdOrder.ExecuteScalar();

                    // Insert into OrderDetails
                    string detailQuery = @"INSERT INTO OrderDetails
                        (OrderID, ItemID, Quantity)
                        VALUES
                        (@OrderID, @ItemID, @Quantity)";

                    SqlCommand cmdDetail = new SqlCommand(detailQuery, con, transaction);
                    cmdDetail.Parameters.AddWithValue("@OrderID", orderID);
                    cmdDetail.Parameters.AddWithValue("@ItemID", cmbFoodItem.SelectedValue);
                    cmdDetail.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));

                    cmdDetail.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show("Order Inserted Successfully!");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }

                con.Close();
            }
            LoadOrders();
        }
        private void LoadOrders()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT O.OrderID, C.CustomerName, O.OrderDate,
                                O.OrderStatus, O.TotalAmount
                                FROM Orders O
                                JOIN Customer C ON O.CustomerID = C.CustomerID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOrders.DataSource = dt;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT O.OrderID, C.CustomerName, O.OrderDate,
                                O.OrderStatus, O.TotalAmount
                                FROM Orders O
                                JOIN Customer C ON O.CustomerID = C.CustomerID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOrders.DataSource = dt;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                int orderID = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Orders WHERE OrderID=@OrderID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@OrderID", orderID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                MessageBox.Show("Order Deleted!");
                LoadOrders();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            riderassignment riderForm = new riderassignment();
            riderForm.Show();

            this.Hide();
        }
    }
}
