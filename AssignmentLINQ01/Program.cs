using System;
using System.Collections.Generic;
using System.Linq;

namespace AssignmentLINQ01
{ 
        class Program
        {
            static void Main(string[] args)
            {
                List<Product> products = GetProducts();
                List<Customer> customers = GetCustomers();

                #region Q1
                var seafoodProducts = products
                    .Where(p => p.Category == "Seafood");

                foreach (var p in seafoodProducts)
                    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
                #endregion

                #region Q2
                var productNames = products.Select(p => p.ProductName);

                foreach (var name in productNames)
                    Console.WriteLine(name);
                #endregion

                #region Q3
                var sortedByPrice = products.OrderBy(p => p.UnitPrice);

                foreach (var p in sortedByPrice)
                    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
                #endregion

                #region Q4
                var between10and30 = products
                    .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
                #endregion

                #region Q5
                var condimentsInStock = products
                    .Where(p => p.Category == "Condiments" && p.UnitsInStock > 0);
                #endregion

                #region Q6
                var anonType = products.Select(p => new
                {
                    Name = p.ProductName,
                    Price = p.UnitPrice,
                    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
                });

                foreach (var item in anonType)
                    Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");
                #endregion

                #region Q7
                var withIndex = products.Select((p, i) => new
                {
                    Index = i + 1,
                    Name = p.ProductName
                });

                foreach (var item in withIndex)
                    Console.WriteLine($"{item.Index}. {item.Name}");
                #endregion

                #region Q8
                var sortedCategoryPrice = products
                    .OrderBy(p => p.Category)
                    .ThenByDescending(p => p.UnitPrice);
                #endregion

                #region Q9
                var beveragesSorted = products
                    .Where(p => p.Category == "Beverages")
                    .OrderByDescending(p => p.UnitsInStock);

                foreach (var p in beveragesSorted)
                    Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
                #endregion

                #region Q10
                var orders1997 =
                    from c in customers
                    from o in c.Orders
                    where o.OrderDate.Year >= 1997
                    select new
                    {
                        c.CustomerID,
                        o.OrderDate
                    };

                foreach (var item in orders1997)
                    Console.WriteLine($"{item.CustomerID} - {item.OrderDate}");
                #endregion

                #region Q11
                var positionWithName = products.Select((p, i) => new
                {
                    Position = i + 1,
                    Name = p.ProductName
                });

                foreach (var item in positionWithName)
                    Console.WriteLine($"{item.Position} - {item.Name}");
                #endregion

                #region Q12
                string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

                var sortedWords = Arr
                    .OrderBy(w => w.Length)
                    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

                foreach (var word in sortedWords)
                    Console.WriteLine(word);
                #endregion

                #region Q13
                string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

                var result = digits
                    .Where(d => d.Length > 1 && d[1] == 'i')
                    .Reverse();

                foreach (var d in result)
                    Console.WriteLine(d);
                #endregion
            }


            static List<Product> GetProducts()
            {
                return new List<Product>
            {
                new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 10 },
                new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 0 },
                new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 5 },
                new Product { ProductID = 4, ProductName = "Chef Anton", Category = "Condiments", UnitPrice = 22, UnitsInStock = 3 },
                new Product { ProductID = 5, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 2 },
                new Product { ProductID = 6, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 8 }
            };
            }

            static List<Customer> GetCustomers()
            {
                return new List<Customer>
            {
                new Customer
                {
                    CustomerID = "C1",
                    CompanyName = "ABC",
                    Country = "Germany",
                    Orders = new List<Order>
                    {
                        new Order { OrderDate = new DateTime(1998,1,1), Total = 100 }
                    }
                },
                new Customer
                {
                    CustomerID = "C2",
                    CompanyName = "XYZ",
                    Country = "France",
                    Orders = new List<Order>
                    {
                        new Order { OrderDate = new DateTime(1996,5,1), Total = 200 }
                    }
                }
            };
            }
        }


        public class Product
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public string Category { get; set; }
            public decimal UnitPrice { get; set; }
            public int UnitsInStock { get; set; }
        }

        public class Customer
        {
            public string CustomerID { get; set; }
            public string CompanyName { get; set; }
            public string Country { get; set; }
            public List<Order> Orders { get; set; }
        }

        public class Order
        {
            public DateTime OrderDate { get; set; }
            public decimal Total { get; set; }
        }
    }

