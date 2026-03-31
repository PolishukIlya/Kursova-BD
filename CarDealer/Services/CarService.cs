using MySql.Data.MySqlClient;
using System;

namespace CarDealerApp.Services
{
    public class CarService
    {
        public void ShowCars()
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT * FROM Cars WHERE Status='Available'";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["CarID"]} | {reader["Brand"]} {reader["Model"]} | {reader["Price"]}");
                }
            }
        }

        public void ShowAllCars()
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT * FROM Cars";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["CarID"]} | {reader["Brand"]} {reader["Model"]} | {reader["Price"]} | {reader["Status"]}");
                }
            }
        }

        public void AddCar()
        {
            Console.Write("Brand: ");
            string brand = Console.ReadLine();

            Console.Write("Model: ");
            string model = Console.ReadLine();

            Console.Write("Year: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            using (var conn = DbConnection.GetConnection())
            {
                string query = "INSERT INTO Cars (Brand, Model, Year, EngineType, Price) VALUES (@b,@m,@y,'Petrol',@p)";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@b", brand);
                cmd.Parameters.AddWithValue("@m", model);
                cmd.Parameters.AddWithValue("@y", year);
                cmd.Parameters.AddWithValue("@p", price);

                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("Авто додано!");
        }
    }
}
