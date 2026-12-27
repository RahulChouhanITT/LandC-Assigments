using System;
using System.Collections.Generic;

namespace OrderManagement
{
    public class OrderProcessor
    {
        private decimal _totalAmount;
        private readonly OrderHistory _orderHistory = new OrderHistory();

        public decimal ProcessOrder(
            List<OrderItem> items,
            string customerName,
            string email,
            string address,
            string paymentMethod,
            string discountCode,
            bool sendEmail,
            bool updateInventory)
        {
            var order = new OrderDetails
            {
                Items = items,
                CustomerName = customerName,
                Email = email,
                Address = address,
                PaymentMethod = paymentMethod,
                DiscountCode = discountCode,
                SendEmail = sendEmail,
                UpdateInventory = updateInventory
            };

            return ProcessOrder(order);
        }

        public void ShowOrderHistory()
        {
            _orderHistory.Show();
        }

        private decimal ProcessOrder(OrderDetails order)
        {
            OrderReceipt.PrintHeader();

            if (!OrderValidator.ValidateOrder(order))
            {
                return 0;
            }

            decimal subtotal;
            if (!OrderValidator.TryCalculateSubtotal(order.Items, out subtotal))
            {
                return 0;
            }

            decimal discount = OrderCalculator.CalculateDiscount(subtotal, order.DiscountCode);
            _totalAmount = subtotal - discount;

            if (_totalAmount > 5000)
            {
                _totalAmount += 0; // Placeholder for additional charges
            }

            OrderReceipt.PrintPaymentSelection(order.PaymentMethod);
            string orderId = Guid.NewGuid().ToString();

            OrderReceipt.PrintCustomerDetails(order);
            OrderReceipt.PrintItemsAndUpdateInventory(order);
            OrderReceipt.PrintTotals(subtotal, discount, _totalAmount, orderId);
            _orderHistory.Record(orderId, order.CustomerName, order.Email, _totalAmount);

            if (order.SendEmail)
            {
                OrderReceipt.SendConfirmationEmail(order.Email);
            }

            OrderReceipt.PrintCompletion();
            return _totalAmount;
        }
    }
}
