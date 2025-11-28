using System;
using FoodDeliverySystem_Lab3.Models;

namespace FoodDeliverySystem_Lab3.Services
{
    public interface IDeliveryCalculator
    {
        decimal CalculateFee(Order order);
        TimeSpan EstimateDeliveryTime(string address);
        string GetDeliveryType();
    }

    public class StandardDelivery : IDeliveryCalculator
    {
        public decimal CalculateFee(Order order)
        {
            return 2.50m;
        }

        public TimeSpan EstimateDeliveryTime(string address)
        {
            return TimeSpan.FromMinutes(45);
        }

        public string GetDeliveryType()
        {
            return "Стандартная доставка";
        }
    }

    public class ExpressDelivery : IDeliveryCalculator
    {
        public decimal CalculateFee(Order order)
        {
            return 5.00m;
        }

        public TimeSpan EstimateDeliveryTime(string address)
        {
            return TimeSpan.FromMinutes(20);
        }

        public string GetDeliveryType()
        {
            return "Экспресс доставка";
        }
    }

    public class FreeDelivery : IDeliveryCalculator
    {
        public decimal CalculateFee(Order order)
        {
            return order.Subtotal > 25.00m ? 0.00m : 2.00m;
        }

        public TimeSpan EstimateDeliveryTime(string address)
        {
            return TimeSpan.FromMinutes(60);
        }

        public string GetDeliveryType()
        {
            return "Бесплатная доставка";
        }
    }

    public class DeliveryService
    {
        public void ShowDeliveryOptions(Order order)
        {
            IDeliveryCalculator[] calculators = {
                new StandardDelivery(),
                new ExpressDelivery(),
                new FreeDelivery()
            };

            Console.WriteLine("Доступные варианты доставки:");
            foreach (var calculator in calculators)
            {
                var fee = calculator.CalculateFee(order);
                var time = calculator.EstimateDeliveryTime(order.Customer.Address);
                Console.WriteLine($"  {calculator.GetDeliveryType()}: ${fee:F2} - {time.TotalMinutes} мин");
            }
        }

        public decimal CalculateBestDeliveryPrice(Order order)
        {
            IDeliveryCalculator[] calculators = {
                new StandardDelivery(),
                new ExpressDelivery(),
                new FreeDelivery()
            };

            return calculators.Min(calc => calc.CalculateFee(order));
        }
    }
}