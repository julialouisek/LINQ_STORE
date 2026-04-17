using LINQ_STORE.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//alla LINQ-queries/metoder ligger här
namespace LINQ_STORE
{
    public class GetInfo
    {
        public static void GetAllElectronics()
        {
            using (var ctx = new WebshopDbContext())
            {
                var sortElectronics = ctx.Products
                    .Where(p => p.Category.Name == "Electronics")
                    .OrderByDescending(p => p.Price);

                //LOOP


                foreach (var product in sortElectronics)
                {
                    Console.WriteLine($"\n{product.Name} & {product.Price}");
                }
            }
        }

        public static void SupplierStockQuantity()
        {
            using (var ctx = new WebshopDbContext())
            {
                var listSuppliers = ctx.Products
                    .Where(p => p.StockQuantity < 10)
                    .GroupBy(p => p.Supplier.Name)
                    .Select(g => new
                    {
                        g.Key,
                        items = g.Select(p => new //ny samling
                        {
                            p.Name,
                            p.StockQuantity
                        })

                    });



                foreach (var stock in listSuppliers)
                {
                    Console.WriteLine($"\n{stock.Key}");

                    foreach (var item in stock.items)
                    {
                        Console.WriteLine($"\n{item.Name} : {item.StockQuantity} pcs");
                    }
                }

            }

        }

        public static void CalculateTotalOrderValueFromPastMonth()
        {
            using (var ctx = new WebshopDbContext())
            {
                var calculateTotal = ctx.Orders
                    .Where(o => o.OrderDate >= DateTime.Now.AddMonths(-1))
                    .Sum(o => o.TotalAmount);

                Console.WriteLine("\nTotal order value from last month:");
                Console.WriteLine($"{calculateTotal} SEK");
            }
        }

        public static void BestSellers()
        {
            using (var ctx = new WebshopDbContext())
            {
                var findTop3 = ctx.OrderDetails
                    .GroupBy(od => od.Product.Name)
                    .Select(g => new
                    {
                        ProductName = g.Key,
                        TotalQuantitySold = g.Sum(od => od.Quantity)

                    })
                    .OrderByDescending(od => od.TotalQuantitySold)
                    .Take(3);

                foreach (var item in findTop3)
                {
                    Console.WriteLine($"\n{item.ProductName} : {item.TotalQuantitySold} pcs");
                }
            }
        }

        public static void ListAllCategoriesAndProducts()
        {
            using (var ctx = new WebshopDbContext())
            {
                var listAll = ctx.Categories
                    .Select(c => new
                    {
                        CategoryName = c.Name,
                        AllProducts = c.Products.Count()
                    });

                foreach (var item in listAll)
                {
                    Console.WriteLine($"\n{item.CategoryName} : {item.AllProducts} pcs");
                }
            }
        }

        public static void OrdersWithCustomerInfoAboveAmount()
        {
            using (var ctx = new WebshopDbContext())
            {
                var aboveAmount = ctx.Orders
                    .Where(o => o.TotalAmount > 1000)
                    .Select(o => new
                    {
                        o.Customer.Name,
                        o.Customer.Email,
                        o.Customer.Phone,
                        o.Customer.Address,

                        o.OrderDate,
                        o.TotalAmount,
                        o.Status,

                        CustomerDetails = o.OrderDetails.Select(cd => new
                        {
                            cd.Product.Name,
                            cd.Quantity,
                            cd.UnitPrice,


                        })
                    });

                foreach (var item in aboveAmount)
                {
                    Console.WriteLine("\n-><-><-><-><-><-><-><-><-><-><-><-><-><-><-");
                    Console.WriteLine($"\n Name: {item.Name}\n E-mail: {item.Email}\n Phone: {item.Phone}\n Adress: {item.Address}\n Order date: {item.OrderDate}\n Total Ammount: {item.TotalAmount}\n Order status: {item.Status}");

                    foreach (var detail in item.CustomerDetails)
                    {
                        Console.WriteLine($"\n Product: {detail.Name}\n Quantity: {detail.Quantity} pcs\n Price: {detail.UnitPrice} kr");
                    }
                }

            }
        }
    }

}
