using System.Collections.Generic;

namespace OrderManagement
{
    internal sealed class OrderDetails
    {
        public List<OrderItem> Items { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string PaymentMethod { get; set; }
        public string DiscountCode { get; set; }
        public bool SendEmail { get; set; }
        public bool UpdateInventory { get; set; }
    }
}
