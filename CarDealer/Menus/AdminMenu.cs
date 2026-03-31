using CarDealerApp.Services;
using System;

namespace CarDealerApp.Menus
{
    public class AdminMenu
    {
        public void Show()
        {
            CarService carService = new CarService();
            AuthService authService = new AuthService();
            SalesService salesService = new SalesService();

            while (true)
            {
                Console.WriteLine("\n--- Панель адміністратора ---");
                Console.WriteLine("1. Додати авто");
                Console.WriteLine("2. Показати список авто");
                Console.WriteLine("3. Показати список клієнтів");
                Console.WriteLine("4. Показати звіт з продажів");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Невірний ввід. Спробуйте ще раз.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        carService.AddCar();
                        break;
                    case 2:
                        carService.ShowCars();
                        break;
                    case 3:
                        ShowClients();
                        break;
                    case 4:
                        ShowSalesReport(salesService);
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        private void ShowClients()
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT ClientID, FullName, Phone, Email FROM Clients";
                var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                Console.WriteLine("\nСписок клієнтів:");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["ClientID"]} | {reader["FullName"]} | {reader["Phone"]} | {reader["Email"]}");
                }
            }
        }

        private void ShowSalesReport(SalesService salesService)
        {
            Console.Write("Введіть початкову дату (yyyy-mm-dd): ");
            DateTime dateFrom = DateTime.Parse(Console.ReadLine());

            Console.Write("Введіть кінцеву дату (yyyy-mm-dd): ");
            DateTime dateTo = DateTime.Parse(Console.ReadLine());

            salesService.ShowSalesReport(dateFrom, dateTo);
        }
    }
}