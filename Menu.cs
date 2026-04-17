using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_STORE
{
    internal class Menu
    {
        internal static void WebshopMenu()
        {
            bool MenuIsRunning = true;
            while (MenuIsRunning)
            {
                Console.Clear();
                Console.WriteLine("<<<<<<LINQ STORE>>>>>>");
                Console.WriteLine();
                Console.WriteLine("Please make a choice: 1-7");
                Console.WriteLine();
                Console.WriteLine("1. Get all products from the -Electronics- category and sort them after highest price");
                Console.WriteLine("2. List all suppliers that have products with a stock quantity below 10 units ");
                Console.WriteLine("3. Calculate the total order value for all orders placed during the past month");
                Console.WriteLine("4. Find the 3 best-selling products based on OrderDetail data");
                Console.WriteLine("5. List all categories and the amount of products in each category");
                Console.WriteLine("6. Get all orders with associated customer information and order details where the total price exceeds 1000 SEK");
                Console.WriteLine("7. Exit");

                int input;
                if (!int.TryParse(Console.ReadLine(), out input))
                    continue;

                switch (input)
                {
                    case 1:
                        Console.Clear();
                        GetInfo.GetAllElectronics();
                        Pause();
                        break;
                    case 2:
                        Console.Clear();
                        GetInfo.SupplierStockQuantity();
                        Pause();
                        break;
                    case 3:
                        Console.Clear();
                        GetInfo.CalculateTotalOrderValueFromPastMonth();
                        Pause();
                        break;
                    case 4:
                        Console.Clear();
                        GetInfo.BestSellers();
                        Pause();
                        break;
                    case 5:
                        Console.Clear();
                        GetInfo.ListAllCategoriesAndProducts();
                        Pause();
                        break;
                    case 6:
                        Console.Clear();
                        GetInfo.OrdersWithCustomerInfoAboveAmount();
                        Pause();
                        break;
                    case 7:
                        Console.Clear();
                        MenuIsRunning = false;
                        Pause();
                        break;
                }


            }

        }

        internal static void Pause()
        {
            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }
    }
}
