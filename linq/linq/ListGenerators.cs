using System;
using System.Collections.Generic;
using System.Text;

namespace linq
{
    public class ListGenerators
    {
        public static List<Product> GetProductList()
        {
            return new List<Product>
            {
                new Product { ProductName = "Chai", Category = "Beverages", UnitPrice = 18.00m, UnitsInStock = 39 },
                new Product { ProductName = "Chang", Category = "Beverages", UnitPrice = 19.00m, UnitsInStock = 17 },
                new Product { ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.00m, UnitsInStock = 13 },
                new Product { ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22.00m, UnitsInStock = 53 },
                new Product { ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.35m, UnitsInStock = 0 },
                new Product { ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25.00m, UnitsInStock = 0 },
                new Product { ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30.00m, UnitsInStock = 15 },
                new Product { ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40.00m, UnitsInStock = 6 }
            };
        }

        public static List<Customer> GetCustomerList()
        {
            return new List<Customer>
            {
                new Customer { CustomerID = "ALFKI", CompanyName = "Alfreds Futterkiste" },
                new Customer { CustomerID = "ANATR", CompanyName = "Ana Trujillo Emparedados y helados" },
                new Customer { CustomerID = "ANTON", CompanyName = "Antonio Moreno Taquería" }
            };
        }

        public static List<Order> GetOrderList()
        {
            return new List<Order>
            {
                new Order { CustomerID = "ALFKI", OrderDate = new DateTime(1997, 9, 4), Freight = 59.99m, ShipRegion = "WA" },
                new Order { CustomerID = "ANATR", OrderDate = new DateTime(1996, 9, 18), Freight = 13.25m, ShipRegion = "WA" },
                new Order { CustomerID = "ALFKI", OrderDate = new DateTime(1997, 10, 3), Freight = 65.83m, ShipRegion = "WA" },
                new Order { CustomerID = "ANTON", OrderDate = new DateTime(1999, 1, 12), Freight = 143.94m, ShipRegion = "OR" }
            };
        }
    }
}
