using CarDealerApp.Services;
using System;

namespace CarDealerApp.Menus
{
    public class ClientMenu
    {
        private int clientId;

        public ClientMenu(int id)
        {
            clientId = id;
        }

        public void Show()
        {
            CarService carService = new CarService();
            SalesService salesService = new SalesService();

            while (true)
            {
                Console.WriteLine("\n=== КЛІЄНТ ===");
                Console.WriteLine("1. Список авто");
                Console.WriteLine("2. Мої покупки");
                Console.WriteLine("0. Назад");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        carService.ShowCars();

                        Console.Write("Введіть ID авто для покупки (0 - назад): ");
                        int carId = int.Parse(Console.ReadLine());

                        if (carId != 0)
                            salesService.BuyCar(carId, clientId);
                        break;

                    case 2:
                        salesService.ShowClientSales(clientId);
                        break;

                    case 0:
                        return;
                }
            }
        }
    }
}