using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;

class Program
{
    static void Main()
    {
        Console.WriteLine("SQL SERVER DATA");

        string sqlConnection =
        "Server=172.29.21.205,1433;Database=StoreDB;User Id=sa;Password=StrongPass123!;TrustServerCertificate=True;";

        using (SqlConnection conn = new SqlConnection(sqlConnection))
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Customers", conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine($"{reader["CustomerId"]} - {reader["Name"]}");
            }
        }

        Console.WriteLine("\nMARIADB DATA");

        string mysqlConnection =
        "server=172.29.21.205;port=3306;database=StoreDB;user=root;password=root123";

        using (MySqlConnection conn = new MySqlConnection(mysqlConnection))
        {
            conn.Open();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM Customers", conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine($"{reader["CustomerId"]} - {reader["Name"]}");
            }
        }
    }
}