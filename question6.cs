using System;
using MySql.Data.MySqlClient;

namespace lab8prem
{
    class Question6
    {
        static void Main()
        {
            string conString = "server=localhost;database=bank;uid=root;pwd=;";
            MySqlConnection con = new MySqlConnection(conString);

            try
            {
                con.Open();
                Console.WriteLine("Database Connected\n");

                // ── DISPLAY ALL CUSTOMERS BEFORE UPDATE ────────────────────
                Console.WriteLine("Records BEFORE Update:");
                DisplayAll(con);

                // ── UPDATE ADDRESS WHERE ACCOUNT_NO = 1234 ─────────────────
                string updateQuery =
                    "UPDATE customer SET address = @addr WHERE account_no = @acc";

                MySqlCommand updateCmd = new MySqlCommand(updateQuery, con);
                updateCmd.Parameters.AddWithValue("@addr", "Kathmandu");
                updateCmd.Parameters.AddWithValue("@acc", 1234);

                int rows = updateCmd.ExecuteNonQuery();

                if (rows > 0)
                    Console.WriteLine("Address updated to 'Kathmandu' for Account No 1234\n");
                else
                    Console.WriteLine("No record found with Account No 1234\n");

                // ── DISPLAY ALL CUSTOMERS AFTER UPDATE ─────────────────────
                Console.WriteLine("Records AFTER Update:");
                DisplayAll(con);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
                Console.WriteLine("Connection Closed.");
            }

            Console.ReadKey();
        }

        static void DisplayAll(MySqlConnection con)
        {
            string selectQuery = "SELECT * FROM customer";
            MySqlCommand cmd = new MySqlCommand(selectQuery, con);
            MySqlDataReader dr = cmd.ExecuteReader();

            Console.WriteLine("─────────────────────────────────────────────────────");
            Console.WriteLine("  {0,-12} {1,-15} {2,-15} {3}",
                              "Account No", "Name", "Address", "Deposit");
            Console.WriteLine("─────────────────────────────────────────────────────");

            while (dr.Read())
            {
                Console.WriteLine("  {0,-12} {1,-15} {2,-15} {3}",
                    dr["account_no"],
                    dr["name"],
                    dr["address"],
                    dr["deposit_amount"]);
            }

            Console.WriteLine("─────────────────────────────────────────────────────\n");
            dr.Close();
        }
    }
}