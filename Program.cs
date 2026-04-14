using G_NET_42_LINQ_1.Models;

namespace G_NET_42_LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Data Source
            List<Product> ProductList = new List<Product>
            {
                new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
                new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
                new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
                new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22, UnitsInStock = 53 },
                new Product { ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.35m, UnitsInStock = 0 },
                new Product { ProductID = 6, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25, UnitsInStock = 120 },
                new Product { ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30, UnitsInStock = 15 },
                new Product { ProductID = 8, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40, UnitsInStock = 6 },
                new Product { ProductID = 9, ProductName = "Mishi Kobe Niku", Category = "Meat/Poultry", UnitPrice = 97, UnitsInStock = 29 },
                new Product { ProductID = 10, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 20 },
                new Product { ProductID = 11, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 24 },
                new Product { ProductID = 12, ProductName = "Tofu", Category = "Produce", UnitPrice = 23.25m, UnitsInStock = 35 },
                new Product { ProductID = 13, ProductName = "Genen Shouyu", Category = "Condiments", UnitPrice = 15.5m, UnitsInStock = 39 },
                new Product { ProductID = 14, ProductName = "Pavlova", Category = "Confections", UnitPrice = 17.45m, UnitsInStock = 29 },
                new Product { ProductID = 15, ProductName = "Alice Mutton", Category = "Meat/Poultry", UnitPrice = 39, UnitsInStock = 0 }
            };
            #endregion

            #region Assignment1
            #region Q2
            //var result = ProductList.Select(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Q3
            //var result = ProductList.OrderBy(p => p.UnitPrice)
            //                        .Select(p => new { p.ProductName, p.UnitPrice});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Q6
            //var result = ProductList
            //            .Select(p => new
            //            {
            //                Name = p.ProductName,
            //                Price = p.UnitPrice,
            //                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //            });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");
            //} 
            #endregion

            #region Q7
            //var result = ProductList;
            //for (int i = 0; i < ProductList.Count; i++)
            //{
            //    Console.WriteLine($"{i + 1}. {ProductList[i].ProductName}");
            //} 
            #endregion

            #region Q8
            //var sorted = ProductList
            //            .OrderBy(p => p.Category)
            //            .ThenByDescending(p => p.UnitPrice);

            //foreach (var product in sorted)
            //{
            //    Console.WriteLine($"{product.Category} - {product.ProductName} - {product.UnitPrice}");
            //} 
            #endregion

            #region Q11
            //var result = ProductList
            //            .Select((p, index) => new
            //            {
            //                Position = index + 1,
            //                Name = p.ProductName
            //            }); 

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Position}. {item.Name}");
            //} 
            #endregion

            #region Q12
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = Arr
            //                .OrderBy(w => w.Length)
            //                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in sortedWords)
            //{
            //    Console.WriteLine(word);
            //} 
            #endregion
            #endregion

            #region Q1
            //var top3 = ProductList
            //            .OrderByDescending(p => p.UnitPrice)
            //            .Take(3);

            //foreach (var p in top3)
            //    Console.WriteLine 
            #endregion($"{p.ProductName} - {p.UnitPrice}");

            #region Q2
            //var page2 = ProductList
            //            .Skip(5)
            //            .Take(5);

            //foreach (var p in page2)
            //    Console.WriteLine(p.ProductName); 
            #endregion

            #region Q3
            //var result = ProductList
            //                .OrderBy(p => p.UnitPrice)
            //                .TakeWhile(p => p.UnitPrice < 25);

            //foreach (var p in result)
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}"); 
            #endregion

            #region Q4
            //bool allInStock = ProductList
            //                .Where(p => p.Category == "Seafood")
            //                .All(p => p.UnitsInStock > 0);

            //Console.WriteLine(allInStock); 
            #endregion

            #region Q5
            //int[] ids = { 3, 9, 13, 18 };
            //Console.WriteLine(ids.Contains(9));
            #endregion

            #region Q6
            //var groups = ProductList.GroupBy(p => p.Category);
            //foreach (var g in groups)
            //    Console.WriteLine($"{g.Key} - {g.Count()}");
            #endregion

            #region Q7 
            //var groups2 = ProductList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        Names = g.Select(p => p.ProductName)
            //    });

            //foreach (var g in groups2)
            //{
            //    Console.WriteLine(g.Category);
            //    foreach (var name in g.Names)
            //        Console.WriteLine("  " + name);
            //}
            #endregion

            #region Q8 
            //var cats = ProductList
            //    .GroupBy(p => p.Category)
            //    .Where(g => g.Count() > 3);

            //foreach (var g in cats)
            //    Console.WriteLine(g.Key);
            #endregion

            #region Q9 
            //var result2 =
            //    from c in CustomerList
            //    group c by c.Country into g
            //    select new
            //    {
            //        Country = g.Key,
            //        Count = g.Count(),
            //        TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
            //    };

            //foreach (var item in result2)
            //    Console.WriteLine($"{item.Country} - {item.Count} - {item.TotalOrderValue}");
            #endregion

            #region Q10 
            //int total = ProductList.Sum(p => p.UnitsInStock);
            //Console.WriteLine(total);
            #endregion

            #region Q11 
            //Console.WriteLine(ProductList.Min(p => p.UnitPrice));
            //Console.WriteLine(ProductList.Max(p => p.UnitPrice));
            #endregion

            #region Q12 
            //var categories = ProductList.Select(p => p.Category).Distinct();
            //foreach (var c in categories)
            //    Console.WriteLine(c);
            #endregion

            #region Q16
            //var product = ProductList
            //                .First(p => p.UnitPrice > 50);

            //Console.WriteLine($"{product.ProductName} - {product.UnitPrice}"); 
            #endregion

            #region Q17
            //var product = ProductList
            //                .FirstOrDefault(p => p.UnitPrice > 500);

            //if (product != null)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            //else
            //{
            //    Console.WriteLine("No product found");
            //} 
            #endregion
        }
    }
}
