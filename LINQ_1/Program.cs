using LINQ_1.Models;
using static LINQ_1.Source;
namespace LINQ_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var seafood = ProductList.Where(p => p.Category == "Seafood");
            foreach (var product in seafood)
            {
                Console.WriteLine($"name: {product.ProductName} price: {product.UnitPrice}");
            }
            
            var names = ProductList.Select(p => p.ProductName);
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
            
            var sortedProds = ProductList.OrderBy(p => p.UnitPrice);
            foreach (var product in sortedProds)
            {
                Console.WriteLine($"name: {product.ProductName} price: {product.UnitPrice}");
            }
            
            var prods = ProductList.Where(p => p.UnitPrice > 10 && p.UnitPrice < 30);

            var inStock = prods.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            var anonymous = ProductList.Select(p => new { Name = p.ProductName, Price = p.UnitPrice, StockStatus = (p.UnitsInStock > 0 ? "Available" : "Out Of Stock") });
            foreach (var item in anonymous)
            {
                Console.WriteLine($"name: {item.Name} price: {item.Price} stock status: {item.StockStatus}");
            }

            var indexed = ProductList.Select((p, i) => $"{i+1}. {p.ProductName}");

            var sorted = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            var beverages = ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);
            foreach (var product in beverages)
            {
                Console.WriteLine($"name: {product.ProductName} stock: {product.UnitsInStock}");
            }

            var orders = from c in CustomerList
                         from o in c.Orders
                         where o.OrderDate.Year >= 1997
                         select new { c.CustomerID, o.OrderDate };
            var position = ProductList.Select((p, i) => $"{i} {p.ProductName}");

            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortedArr = Arr.OrderBy(s => s, new ComparerByLength()).ThenBy(s => s, StringComparer.OrdinalIgnoreCase);

            var secondLetterI = Arr.Where(s => s[1] == 'i').Reverse();
        }
    }
}
