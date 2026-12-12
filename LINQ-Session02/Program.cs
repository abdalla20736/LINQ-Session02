namespace LINQ_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = new List<Product>() { new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18.00m, UnitsInStock = 39 },
            new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19.00m, UnitsInStock = 17 },
            new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.00m, UnitsInStock = 13 },
            new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22.00m, UnitsInStock = 53 },
            new Product { ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.35m, UnitsInStock = 0 },
            new Product { ProductID = 6, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25.00m, UnitsInStock = 120 },
            new Product { ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30.00m, UnitsInStock = 15 },
            new Product { ProductID = 8, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40.00m, UnitsInStock = 6 },
            new Product { ProductID = 9, ProductName = "Mishi Kobe Niku", Category = "Meat/Poultry", UnitPrice = 97.00m, UnitsInStock = 29 },
            new Product { ProductID = 10, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31.00m, UnitsInStock = 31 },
            new Product { ProductID = 11, ProductName = "Queso Cabrales", Category = "Dairy Products", UnitPrice = 21.00m, UnitsInStock = 22 },
            new Product { ProductID = 12, ProductName ="Queso Manchego La Pastora", Category ="Dairy Products", UnitPrice=38.00m , UnitsInStock=86 },
            };
            var customers = new List<Customer>() { 
                new Customer { CustomerID = 1, CompanyName = "Alfreds Futterkiste", Country = "Germany", Orders = new List<Order> { new Order { OrderID = 1, Total = 100 }, new Order { OrderID = 2, Total = 200 } } },
                new Customer { CustomerID = 2, CompanyName = "Ana Trujillo Emparedados y helados", Country = "Mexico", Orders = new List<Order> { new Order { OrderID = 3, Total = 150 }, new Order { OrderID = 4, Total = 250 } } },
                new Customer { CustomerID = 3, CompanyName = "Antonio Moreno Taquería", Country = "Mexico", Orders = new List<Order> { new Order { OrderID = 5, Total = 300 }, new Order { OrderID = 6, Total = 400 } } },

            };



            //1. Get top 3 most expensive products
            var top3ExpensiveProducts = products.OrderByDescending(p => p.UnitPrice).Take(3);
            //2. show page 2 of products, with page size = 5
            var pageSize = 5;
            var pageNum = 2;
            var page2Products = products.Skip(pageSize * (pageNum - 1)).Take(pageSize);
            //3. Take products from the list as long as Their UnitPrice is less than
            //$25 (list is ordered by price).
            var takeuntil25 = products.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            //4. Check if ALL products in the "Seafood" category are in stock
            var allSeafoodInStock = products.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            //5. Check if the ID list contains 9
            int[] ids = { 3, 9, 13, 18 };
            var isId9Present = ids.Contains(9);
            //6. Group all products by Category and print each group with its
            //product count.
            var groupedProducts = products.GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() });
            //7. Group products by Category and project only product names per
            //group
            var groupedProductNames = products.GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, ProductNames = g.Select(p => p.ProductName) });
            //8. Find all categories that have MORE THAN 3 products
            var allCategoriesWithMoreThan3Products = products.GroupBy(p => p.Category)
                .Where(g => g.Count() > 3)
                .Select(g => g.Key);
            //9. Using QUERY SYNTAX, group customers by Country, and for each
            //group select { Country, Count, TotalOrderValue }.
            var groupedCustomers = from c in customers
                                   group c by c.Country into g
                                   select new { Country = g.Key, Count = g.Count(), TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total)) };
            //10. Calculate the total number of units in stock across all products
            var totalUnitsInStock = products.Sum(p => p.UnitsInStock);
            //11. Find the CHEAPEST and MOST EXPENSIVE product prices
            var cheapestProductPrice = products.Min(p => p.UnitPrice);
            var mostExpensiveProductPrice = products.Max(p => p.UnitPrice);
            //12. Get a distinct list of all product categories
            var distinctCategories = products.Select(p => p.Category).Distinct();
            //13. find product IDs that are in setA but NOT in setB
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var productIDsInSetANotInSetB = setA.Except(setB);
            //14. Find countries that appear in list1 but NOT in list2
            //(case-insensitive).
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var countriesInList1NotInList2 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            //15. Build a Dictionary<int, Product> keyed by ProductID. Then
            //retrieve and print the product with ID = 18.
            Dictionary<int, Product> productDictionary = products.ToDictionary(p => p.ProductID);
            var product18 = productDictionary.GetValueOrDefault(18);
            //16. Get the first product whose price is greater than $50.
            var firstProductOver50 = products.FirstOrDefault(p => p.UnitPrice > 50);
            //17. Try to get the first product with a price > $500. it returns null
            //instead of throwing.
            var firstProductOver500 = products.FirstOrDefault(p => p.UnitPrice > 500);
            //18. Generate a multiplication table row for 7
            var multiplicationTableRow7 = Enumerable.Range(1, 10).Select(i => 7 * i);
            //19. Generate even numbers between 1 and 30.
            var evenNumbers = Enumerable.Range(1, 30).Where(x => x % 2 == 0);
            //20. Concatenate the first 3 product names with the first 3
            //customer company names into a single sequence.
            var concatenatedNames = products.Take(3).Select(p => p.ProductName)
                .Concat(customers.Take(3).Select(c => c.CompanyName));
            //21. Pair each product with a customer (by position) and produce
            //a string "ProductName sold to CompanyName".
            var pairedProductsAndCustomers = products.Zip(customers, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");

        }
    }
}
