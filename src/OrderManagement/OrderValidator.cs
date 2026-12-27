using System;
using System.Collections.Generic;

namespace OrderManagement
{
    internal static class OrderValidator
    {
        public static bool ValidateOrder(OrderDetails order)
        {
            if (order.Items == null || order.Items.Count == 0)
            {
                Console.WriteLine("Order items cannot be empty.");
                return false;
            }

            if (string.IsNullOrEmpty(order.CustomerName))
            {
                Console.WriteLine("Customer name is required.");
                return false;
            }

            if (string.IsNullOrEmpty(order.Email))
            {
                Console.WriteLine("Email is required.");
                return false;
            }

            if (string.IsNullOrEmpty(order.Address))
            {
                Console.WriteLine("Address is required.");
                return false;
            }

            if (order.PaymentMethod != "Cash" &&
                order.PaymentMethod != "Card" &&
                order.PaymentMethod != "UPI")
            {
                Console.WriteLine("Invalid payment method.");
                return false;
            }

            return true;
        }

        public static bool TryCalculateSubtotal(List<OrderItem> items, out decimal subtotal)
        {
            subtotal = 0;

            foreach (var item in items)
            {
                if (item.Quantity <= 0 || item.Price <= 0)
                {
                    Console.WriteLine("Invalid product details.");
                    return false;
                }

                if (item.Quantity > item.AvailableStock)
                {
                    Console.WriteLine("Insufficient stock for " + item.ProductName);
                    return false;
                }

                subtotal += item.Price * item.Quantity;
            }

            return true;
        }
    }
}
