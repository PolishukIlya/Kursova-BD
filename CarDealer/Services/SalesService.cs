using MySql.Data.MySqlClient;
using System;

namespace CarDealerApp.Services
{
    public class SalesService
    {
        public void BuyCar(int carId, int clientId)
        {
            string paymentMethod;

            using (var conn = DbConnection.GetConnection())
            {
                Console.WriteLine("Оберіть спосіб оплати:");
                Console.WriteLine("1. Готівка (Cash)");
                Console.WriteLine("2. Картка (Card)");

                int choice = int.Parse(Console.ReadLine());

                paymentMethod = choice == 2 ? "Card" : "Cash";

                string query = @"INSERT INTO Sales (CarID, ClientID, FinalPrice, PaymentMethod)
                         SELECT CarID, @client, Price, @method
                         FROM Cars WHERE CarID=@car";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@client", clientId);
                cmd.Parameters.AddWithValue("@car", carId);
                cmd.Parameters.AddWithValue("@method", paymentMethod);

                cmd.ExecuteNonQuery();

                int saleId = (int)cmd.LastInsertedId;

                string priceQuery = "SELECT Price FROM Cars WHERE CarID=@car";
                MySqlCommand priceCmd = new MySqlCommand(priceQuery, conn);
                priceCmd.Parameters.AddWithValue("@car", carId);

                decimal price = Convert.ToDecimal(priceCmd.ExecuteScalar());

                string paymentQuery = @"INSERT INTO Payments (SaleID, Amount, Method)
                                VALUES (@sale, @amount, @method)";

                MySqlCommand paymentCmd = new MySqlCommand(paymentQuery, conn);
                paymentCmd.Parameters.AddWithValue("@sale", saleId);
                paymentCmd.Parameters.AddWithValue("@amount", price);
                paymentCmd.Parameters.AddWithValue("@method", paymentMethod);

                paymentCmd.ExecuteNonQuery();

                string update = "UPDATE Cars SET Status='Sold' WHERE CarID=@car";
                MySqlCommand cmd2 = new MySqlCommand(update, conn);
                cmd2.Parameters.AddWithValue("@car", carId);
                cmd2.ExecuteNonQuery();
            }

            Console.WriteLine($"Покупка завершена! Метод оплати: {paymentMethod}");
        }

        public void ShowSalesReport(DateTime dateFrom, DateTime dateTo)
        {
            using (var conn = DbConnection.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand("GetSalesReport", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("dateFrom", dateFrom.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("dateTo", dateTo.ToString("yyyy-MM-dd"));

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Console.WriteLine("Звіт з продажів:");
                        Console.WriteLine($"Загальна кількість продажів: {reader["TotalSales"]}");
                        Console.WriteLine($"Загальна виручка: {reader["TotalRevenue"]}");
                        Console.WriteLine($"Середня ціна продажу: {reader["AverageSalePrice"]}");
                    }
                    else
                    {
                        Console.WriteLine("Дані відсутні.");
                    }
                }
            }
        }

        public void ShowClientSales(int clientId)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = @"
            SELECT s.SaleID, c.Brand, c.Model, s.FinalPrice, s.SaleDate
            FROM Sales s
            JOIN Cars c ON s.CarID = c.CarID
            WHERE s.ClientID = @client";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@client", clientId);

                var reader = cmd.ExecuteReader();

                Console.WriteLine("\n--- Мої покупки ---");

                if (!reader.HasRows)
                {
                    Console.WriteLine("У вас ще немає покупок.");
                    return;
                }

                while (reader.Read())
                {
                    Console.WriteLine(
                        $"{reader["SaleID"]} | {reader["Brand"]} {reader["Model"]} | " +
                        $"{reader["FinalPrice"]} | {reader["SaleDate"]}"
                    );
                }
            }
        }
    }
}