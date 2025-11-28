using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoodDeliverySystem_Lab3.Models;
using FoodDeliverySystem_Lab3.Services;

namespace FoodDeliverySystem_Lab3.Tests
{
    [TestClass]
    public class OrderTests
    {
        [TestMethod]
        public void CreateOrderTest()
        {
            var customer = new Customer(1, "Тест", "123", "Адрес");

            var order = new Order(customer, "Стандартная");

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual("Создан", order.Status);
        }

        [TestMethod]
        public void AddItemToOrderTest()
        {
            var customer = new Customer(1, "Тест", "123", "Адрес");
            var pizza = new MenuItem(1, "Пицца", 10.0m, "Еда");
            var order = new Order(customer, "Стандартная");

            order.AddItem(pizza, 2);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(1, order.Items.Count);
        }

        [TestMethod]
        public void CalculateOrderTotalTest()
        {
            var customer = new Customer(1, "Тест", "123", "Адрес");
            var pizza = new MenuItem(1, "Пицца", 10.0m, "Еда");
            var order = new Order(customer, "Стандартная");

            order.AddItem(pizza, 2);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(order.Total > 0);
        }

        [TestMethod]
        public void ExpressOrderTest()
        {
            var customer = new Customer(1, "Тест", "123", "Адрес");
            var deliveryTime = DateTime.Now.AddMinutes(30);

            var expressOrder = new ExpressOrder(customer, deliveryTime);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(expressOrder.IsOnTime());
        }

        [TestMethod]
        public void ApplyDiscountTest()
        {
            var customer = new Customer(1, "Тест", "123", "Адрес");
            var pizza = new MenuItem(1, "Пицца", 10.0m, "Еда");
            var order = new Order(customer, "Стандартная");
            order.AddItem(pizza, 2);
            var initialTotal = order.Total;

            order.ApplyDiscount(5.0m);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(order.Total < initialTotal);
        }

        [TestMethod]
        public void UpdateOrderStatusTest()
        {
            var customer = new Customer(1, "Тест", "123", "Адрес");
            var order = new Order(customer, "Стандартная");

            order.UpdateStatus("Готовится");

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual("Готовится", order.Status);
        }

        [TestMethod]
        public void GroupOrderTest()
        {
            var customer = new Customer(1, "Тест", "123", "Адрес");

            var groupOrder = new GroupOrder(customer, "Офис", 4);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual("Офис", groupOrder.GroupName);
        }

        [TestMethod]
        public void OrderServiceTest()
        {
            var customer = new Customer(1, "Тест", "123", "Адрес");
            var orderService = new OrderService();

            var order = orderService.CreateOrder(customer, "Стандартная");

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNotNull(order);
        }

        [TestMethod]
        public void PricingServiceTest()
        {
            var customer = new Customer(1, "Тест", "123", "Адрес");
            var pizza = new MenuItem(1, "Пицца", 10.0m, "Еда");
            var order = new Order(customer, "Стандартная");
            order.AddItem(pizza, 1);
            var pricingService = new PricingService();

            var totalWithTax = pricingService.CalculateTotal(order, 0.1m);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(totalWithTax > order.Total);
        }
    }
}