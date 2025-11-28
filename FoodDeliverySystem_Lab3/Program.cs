using System;
using FoodDeliverySystem_Lab3.Models;
using FoodDeliverySystem_Lab3.Services;

namespace FoodDeliverySystem_Lab3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Система управления заказами доставки еды");

            // Демонстрация работы системы
            DemonstrateSystem();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void DemonstrateSystem()
        {
            // Создание тестовых данных
            var customer = new Customer(1, "Иван Иванов", "555-1234", "ул. Главная, 123");
            var pizza = new MenuItem(1, "Пицца Маргарита", 12.99m, "Основное");
            var cola = new MenuItem(2, "Кола", 2.50m, "Напитки");
            var pasta = new MenuItem(3, "Паста Карбонара", 10.99m, "Основное");

            // Сервисы
            var orderService = new OrderService();
            var pricingService = new PricingService();
            var notificationService = new NotificationService();
            var deliveryService = new DeliveryService();

            Console.WriteLine("\n1. Создание стандартного заказа (Инкапсуляция)");
            var order = orderService.CreateOrder(customer, "Стандартная");
            order.AddItem(pizza, 2);
            order.AddItem(cola, 1);
            order.ApplyDiscount(3.00m);
            order.DisplayOrderInfo();

            Console.WriteLine("\n2. Создание экспресс заказа (Наследование)");
            var expressOrder = orderService.CreateExpressOrder(customer, DateTime.Now.AddMinutes(30));
            expressOrder.AddItem(pasta, 1);
            expressOrder.DisplayOrderInfo();

            Console.WriteLine("\n3. Демонстрация полиморфизма доставки");
            deliveryService.ShowDeliveryOptions(order);

            Console.WriteLine("\n4. Система уведомлений");
            notificationService.SendOrderConfirmation(order);
            order.UpdateStatus("Готовится");
            notificationService.SendStatusUpdate(order, "Готовится");

            Console.WriteLine("\n5. Применение сезонной скидки");
            pricingService.ApplySeasonalDiscount(order, "лето");
            order.DisplayOrderInfo();
        }
    }
}