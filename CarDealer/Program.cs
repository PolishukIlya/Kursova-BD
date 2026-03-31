using CarDealerApp.Menus;
using CarDealerApp.Services;
using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        DbConnection.TestConnection();

        Console.WriteLine("--------------------------------");

        AuthMenu menu = new AuthMenu();
        menu.Start();
    }
}