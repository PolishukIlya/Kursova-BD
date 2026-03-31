using CarDealerApp.Services;
using System;

namespace CarDealerApp.Menus
{
    public class AuthMenu
    {
        public void Start()
        {
            AuthService auth = new AuthService();

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Вхід");
                Console.WriteLine("2. Реєстрація");
                Console.WriteLine("0. Вихід");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Login(auth);
                        break;
                    case 2:
                        Register(auth);
                        break;
                    case 0:
                        return;
                }
            }
        }

        private void Login(AuthService auth)
        {
            Console.Write("Логін (email або admin): ");
            string login = Console.ReadLine();

            Console.Write("Пароль: ");
            string pass = Console.ReadLine();

            var result = auth.Login(login, pass);

            if (result.role == "client")
            {
                new ClientMenu(result.userId).Show();
            }
            else if (result.role == "admin")
            {
                new AdminMenu().Show();
            }
            else
            {
                Console.WriteLine("❌ Невірні дані");
            }
        }

        private void Register(AuthService auth)
        {
            Console.Write("ПІБ: ");
            string name = Console.ReadLine();

            Console.Write("Телефон: ");
            string phone = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Пароль: ");
            string pass = Console.ReadLine();

            if (auth.Register(name, phone, email, pass))
            {
                Console.WriteLine("Реєстрація успішна!");
            }
        }
    }
}