using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace StoreWinFormsApp
{
    public partial class Form1 : Form
    {

        string sqlServerConnection =
        "Server=172.29.21.205,1433;Database=StoreDB;User Id=sa;Password=StrongPass123!;TrustServerCertificate=True;";

        string mariaConnection =
        "server=172.29.21.205;port=3306;database=StoreDB;user=root;password=root123;";

        public Form1()
        {
            InitializeComponent();

            cbDatabase.Items.Add("SQL Server");
            cbDatabase.Items.Add("MariaDB");

            cbDatabase.SelectedIndex = 0;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {

            if (cbDatabase.SelectedItem!.ToString() == "SQL Server")
            {
                using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                {

                    SqlDataAdapter da =
                    new SqlDataAdapter("SELECT * FROM Customers", conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvCustomers.DataSource = dt;
                }
            }

            else
            {
                using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                {

                    MySqlDataAdapter da =
                    new MySqlDataAdapter("SELECT * FROM Customers", conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvCustomers.DataSource = dt;
                }
            }

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {

            if (cbDatabase.SelectedItem!.ToString() == "SQL Server")
            {

                using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                {

                    conn.Open();

                    string query =
                    "INSERT INTO Customers(Name,Email,Phone) VALUES(@n,@e,@p)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@p", txtPhone.Text);

                    cmd.ExecuteNonQuery();
                }
            }

            else
            {

                using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                {

                    conn.Open();

                    string query =
                    "INSERT INTO Customers(Name,Email,Phone) VALUES(@n,@e,@p)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@p", txtPhone.Text);

                    cmd.ExecuteNonQuery();
                }
            }

            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells[0].Value);

            if (cbDatabase.SelectedItem!.ToString() == "SQL Server")
            {

                using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                {

                    conn.Open();

                    string query =
                    "UPDATE Customers SET Name=@n,Email=@e,Phone=@p WHERE CustomerId=@id";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@p", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }

            else
            {

                using (MySqlConnection conn = new MySqlConnection(mariaConnection))
                {

                    conn.Open();

                    string query =
                    "UPDATE Customers SET Name=@n,Email=@e,Phone=@p WHERE CustomerId=@id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@p", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }

            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells[0].Value);

            if (cbDatabase.SelectedItem!.ToString() == "SQL Server")
            {
                using (SqlConnection conn = new SqlConnection(sqlServerConnection))
                {
                    conn.Open();

                    // Delete OrderDetails
                    string q1 =
                    @"DELETE FROM OrderDetails
              WHERE OrderId IN
              (SELECT OrderId FROM Orders WHERE CustomerId=@id)";

                    SqlCommand cmd1 = new SqlCommand(q1, conn);
                    cmd1.Parameters.AddWithValue("@id", id);
                    cmd1.ExecuteNonQuery();

                    // Delete Orders
                    string q2 =
                    "DELETE FROM Orders WHERE CustomerId=@id";

                    SqlCommand cmd2 = new SqlCommand(q2, conn);
                    cmd2.Parameters.AddWithValue("@id", id);
                    cmd2.ExecuteNonQuery();

                    // Delete Customer
                    string q3 =
                    "DELETE FROM Customers WHERE CustomerId=@id";

                    SqlCommand cmd3 = new SqlCommand(q3, conn);
                    cmd3.Parameters.AddWithValue("@id", id);
                    cmd3.ExecuteNonQuery();
                }
            }

            LoadData();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {

                txtName.Text =
                dgvCustomers.Rows[e.RowIndex].Cells["Name"].Value.ToString();

                txtEmail.Text =
                dgvCustomers.Rows[e.RowIndex].Cells["Email"].Value.ToString();

                txtPhone.Text =
                dgvCustomers.Rows[e.RowIndex].Cells["Phone"].Value.ToString();

            }

        }
    }
}