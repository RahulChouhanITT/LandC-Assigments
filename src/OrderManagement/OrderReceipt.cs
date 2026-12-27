using System;

namespace OrderManagement
{
    internal static class OrderReceipt
    {
        public static void PrintHeader()
        {
            Console.WriteLine("================================");
            Console.WriteLine("       ORDER PROCESSING");
            Console.WriteLine("================================");
        }

        public static void PrintPaymentSelection(string paymentMethod)
        {
            if (paymentMethod == "Cash")
            {
                Console.WriteLine("Cash payment selected.");
            }
            else if (paymentMethod == "Card")
            {
                Console.WriteLine("Card payment selected.");
            }
            else if (paymentMethod == "UPI")
            {
                Console.WriteLine("UPI payment selected.");
            }
        }

        public static void PrintCustomerDetails(OrderDetails order)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Customer: " + order.CustomerName);
            Console.WriteLine("Email: " + order.Email);
            Console.WriteLine("Address: " + order.Address);
            Console.WriteLine("Payment: " + order.PaymentMethod);
            Console.WriteLine("--------------------------------");
        }

        public static void PrintItemsAndUpdateInventory(OrderDetails order)
        {
            foreach (var item in order.Items)
            {
                Console.WriteLine(
                    item.ProductName + " | " +
                    item.Quantity + " | " +
                    item.Price + " | " +
                    (item.Price * item.Quantity));

                if (order.UpdateInventory)
                {
                    item.AvailableStock =
                        item.AvailableStock - item.Quantity;
                }
            }
        }

        public static void PrintTotals(decimal subtotal, decimal discount, decimal total, string orderId)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Subtotal: " + subtotal);
            Console.WriteLine("Discount: " + discount);
            Console.WriteLine("Final Amount: " + total);
            Console.WriteLine("Order ID: " + orderId);
        }

        public static void SendConfirmationEmail(string email)
        {
            Console.WriteLine("Sending confirmation email to " + email);

            // Simulating email sending
            Console.WriteLine("Email sent successfully.");
        }

        public static void PrintCompletion()
        {
            Console.WriteLine("Order processed successfully.");
            Console.WriteLine("================================");
        }
    }
}
