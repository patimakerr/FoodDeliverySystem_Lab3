using System;
using System.Collections.Generic;
using System.Linq;
using FoodDeliverySystem_Lab3.Models;

namespace FoodDeliverySystem_Lab3.Services
{
    public class OrderService
    {
        private List<Order> _orders = new List<Order>();

        public OrderService()
        {
            _orders = new List<Order>();
        }

        public Order CreateOrder(Customer customer, string deliveryType)
        {
            var order = new Order(customer, deliveryType);
            _orders.Add(order);
            Console.WriteLine($" Создан заказ #{order.Id} для {customer.Name}");
            return order;
        }

        public ExpressOrder CreateExpressOrder(Customer customer, DateTime deliveryTime)
        {
            var order = new ExpressOrder(customer, deliveryTime);
            _orders.Add(order);
            Console.WriteLine($" Создан ЭКСПРЕСС заказ #{order.Id}");
            return order;
        }

        public GroupOrder CreateGroupOrder(Customer customer, string groupName, int participants)
        {
            var order = new GroupOrder(customer, groupName, participants);
            _orders.Add(order);
            Console.WriteLine($" Создан ГРУППОВОЙ заказ #{order.Id} для {groupName}");
            return order;
        }

        public Order GetOrder(int orderId)
        {
            return _orders.FirstOrDefault(o => o.Id == orderId);
        }

        public List<Order> GetAllOrders()
        {
            return _orders;
        }

        public void DisplayAllOrders()
        {
            if (_orders.Count == 0)
            {
                Console.WriteLine("Заказы не найдены.");
                return;
            }

            Console.WriteLine("\n=== ВСЕ ЗАКАЗЫ ===");
            foreach (var order in _orders)
            {
                order.DisplayShortInfo();
            }
        }

        public void ProcessOrder(int orderId)
        {
            var order = GetOrder(orderId);
            if (order != null)
            {
                order.UpdateStatus("Готовится");
                order.UpdateStatus("Доставляется");
            }
        }

        public void CompleteOrder(int orderId)
        {
            var order = GetOrder(orderId);
            if (order != null)
            {
                order.UpdateStatus("Доставлен");
            }
        }

        public void CancelOrder(int orderId)
        {
            var order = GetOrder(orderId);
            if (order != null)
            {
                order.UpdateStatus("Отменен");
            }
        }
    }
}