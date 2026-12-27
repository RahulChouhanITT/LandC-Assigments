using System;
using System.Collections.Generic;
using System.IO;

namespace OrderManagement
{
    internal sealed class OrderHistory
    {
        private readonly List<string> _orders = new List<string>();

        public void Record(string orderId, string customerName, string email, decimal total)
        {
            _orders.Add(orderId + " - " + customerName + " - " + total);

            File.AppendAllText(
                "order-history.txt",
                orderId + "," + customerName + "," +
                email + "," + total + Environment.NewLine);
        }

        public void Show()
        {
            Console.WriteLine("ORDER HISTORY");

            foreach (var order in _orders)
            {
                Console.WriteLine(order);
            }
        }
    }
}
