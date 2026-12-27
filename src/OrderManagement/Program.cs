using System;
using System.Collections.Generic;

namespace OrderManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var items = new List<OrderItem>
            {
                new OrderItem
                {
                    ProductName = "Laptop",
                    Price = 50000,
                    Quantity = 1,
                    AvailableStock = 5
                },
                new OrderItem
                {
                    ProductName = "Mouse",
                    Price = 1000,
                    Quantity = 2,
                    AvailableStock = 10
                }
            };

            var processor = new OrderProcessor();

            decimal total = processor.ProcessOrder(
                items,
                "Rahul",
                "rahul@example.com",
                "Patna, Bihar",
                "UPI",
                "SAVE10",
                true,
                true);

            Console.WriteLine("Returned Total: " + total);
            processor.ShowOrderHistory();
            Console.ReadLine();
        }
    }
}
