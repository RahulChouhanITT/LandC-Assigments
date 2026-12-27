namespace OrderManagement
{
    internal static class OrderCalculator
    {
        public static decimal CalculateDiscount(decimal subtotal, string discountCode)
        {
            decimal discount = 0;

            if (discountCode == "SAVE10")
            {
                discount = subtotal * 0.10m;
            }
            else if (discountCode == "SAVE20")
            {
                discount = subtotal * 0.20m;
            }
            else if (discountCode == "WELCOME")
            {
                discount = subtotal * 0.05m;
            }

            return discount;
        }
    }
}
