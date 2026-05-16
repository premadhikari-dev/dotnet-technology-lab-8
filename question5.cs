using System;
using MySql.Data.MySqlClient;

namespace lab8prem
{
    class Question5
    {
        static void Main()
        {
            string conString = "server=localhost;database=bank;uid=root;pwd=;";
            MySqlConnection con = new MySqlConnection(conString);

            try
            {
                con.Open();
                Console.WriteLine("Database Connected\n");

                // ── INSERT 3 CUSTOMERS ─────────────────────────────────────
                for (int i = 1; i <= 3; i++)
                {
                    Console.WriteLine("Enter Customer " + i + " Details:");

                    Console.Write("  Account No    : ");
                    int accNo = int.Parse(Console.ReadLine());

                    Console.Write("  Name          : ");
                    string name = Console.ReadLine();

                    Console.Write("  Address       : ");
                    string address = Console.ReadLine();

                    Console.Write("  Deposit Amount: ");
                    double deposit = double.Parse(Console.ReadLine());

                    string insertQuery =
                        "INSERT INTO customer (account_no, name, address, deposit_amount) " +
                        "VALUES (@acc, @name, @addr, @dep)";

                    MySqlCommand insertCmd = new MySqlCommand(insertQuery, con);
                    insertCmd.Parameters.AddWithValue("@acc", accNo);
                    insertCmd.Parameters.AddWithValue("@name", name);
                    insertCmd.Parameters.AddWithValue("@addr", address);
                    insertCmd.Parameters.AddWithValue("@dep", deposit);
                    insertCmd.ExecuteNonQuery();

                    Console.WriteLine("  Customer " + i + " Inserted.\n");
                }

                Console.WriteLine("3 Records Inserted Successfully!\n");

                // ── DELETE WHERE DEPOSIT < 500 ─────────────────────────────
                string deleteQuery = "DELETE FROM customer WHERE deposit_amount < 500";
                MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, con);
                int deletedRows = deleteCmd.ExecuteNonQuery();
                Console.WriteLine(deletedRows + " Record(s) Deleted (Deposit < 500)\n");

                // ── DISPLAY REMAINING RECORDS ──────────────────────────────
                string selectQuery = "SELECT * FROM customer";
                MySqlCommand selectCmd = new MySqlCommand(selectQuery, con);
                MySqlDataReader dr = selectCmd.ExecuteReader();

                Console.WriteLine("Remaining Records:");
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

                Console.WriteLine("─────────────────────────────────────────────────────");
                dr.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
                Console.WriteLine("\nConnection Closed.");
            }

            Console.ReadKey();
        }
    }
}