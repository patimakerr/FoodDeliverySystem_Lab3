using System;
using FoodDeliverySystem_Lab3.Models;

namespace FoodDeliverySystem_Lab3.Services
{
    public class NotificationService
    {
        public void SendOrderConfirmation(Order order)
        {
            Console.WriteLine($" Заказ #{order.Id} подтвержден для {order.Customer.Name}");
            Console.WriteLine($"   Общая сумма: ${order.Total:F2}");
        }

        public void SendStatusUpdate(Order order, string newStatus)
        {
            Console.WriteLine($" Статус заказа #{order.Id} изменен на: {newStatus}");
        }
    }
}