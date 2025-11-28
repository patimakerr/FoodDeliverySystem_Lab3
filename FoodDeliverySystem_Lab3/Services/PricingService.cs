using FoodDeliverySystem_Lab3.Models;

namespace FoodDeliverySystem_Lab3.Services
{
    public class PricingService
    {
        public decimal CalculateTotal(Order order)
        {
            return order.Total;
        }

        public decimal CalculateTotal(Order order, decimal taxRate)
        {
            return order.Total * (1 + taxRate);
        }

        public void ApplySeasonalDiscount(Order order, string season)
        {
            decimal discount = 0;
            switch (season.ToLower())
            {
                case "лето":
                    discount = order.Subtotal * 0.1m;
                    break;
                case "зима":
                    discount = order.Subtotal * 0.15m;
                    break;
                case "весна":
                    discount = order.Subtotal * 0.05m;
                    break;
            }

            if (discount > 0)
            {
                order.ApplyDiscount(discount);
            }
        }
    }
}