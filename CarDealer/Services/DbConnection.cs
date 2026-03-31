using MySql.Data.MySqlClient;
using System;

namespace CarDealerApp.Services
{
    public static class DbConnection
    {
        private static string connectionString = "server=localhost;user=root;password=1234;database=cardealerdb;";

        public static MySqlConnection GetConnection()
        {
            var connection = new MySqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public static void TestConnection()
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    Console.WriteLine("Підключення до БД успішне!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка підключення до БД:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}