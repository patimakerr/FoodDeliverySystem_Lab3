using System;
using System.Collections.Generic;
using System.Linq;

namespace FoodDeliverySystem_Lab3.Models
{
    public class Order
    {
        private static int _nextId = 1;
        private List<OrderItem> _items;
        private decimal _discount;
        private string _status;

        public int Id { get; private set; }
        public Customer Customer { get; private set; }
        public string DeliveryType { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
        public string Status => _status;
        public decimal Subtotal => _items.Sum(item => item.TotalPrice);
        public decimal Total => (Subtotal - _discount) + GetDeliveryFee();

        public Order(Customer customer, string deliveryType)
        {
            Id = _nextId++;
            Customer = customer;
            DeliveryType = deliveryType;
            CreatedAt = DateTime.Now;
            _items = new List<OrderItem>();
            _status = "Создан";
            _discount = 0;
        }

        public void AddItem(MenuItem menuItem, int quantity = 1)
        {
            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть положительным");

            var existingItem = _items.FirstOrDefault(item => item.MenuItem.Id == menuItem.Id);
            if (existingItem != null)
            {
                _items.Remove(existingItem);
                _items.Add(new OrderItem(menuItem, existingItem.Quantity + quantity));
            }
            else
            {
                _items.Add(new OrderItem(menuItem, quantity));
            }
        }

        public void RemoveItem(int menuItemId)
        {
            var item = _items.FirstOrDefault(i => i.MenuItem.Id == menuItemId);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public void ApplyDiscount(decimal discountAmount)
        {
            if (discountAmount < 0 || discountAmount > Subtotal)
                throw new ArgumentException("Неверная сумма скидки");

            _discount = discountAmount;
        }

        public void UpdateStatus(string newStatus)
        {
            var validStatuses = new[] { "Создан", "Готовится", "Доставляется", "Доставлен", "Отменен" };
            if (!validStatuses.Contains(newStatus))
                throw new ArgumentException("Неверный статус");

            _status = newStatus;
        }

        private decimal GetDeliveryFee()
        {
            return DeliveryType switch
            {
                "Экспресс" => 5.00m,
                "Стандартная" => 2.50m,
                "Самовывоз" => 0.00m,
                _ => 3.00m
            };
        }

        public virtual void DisplayOrderInfo()
        {
            Console.WriteLine($"\n Заказ #{Id} ");
            Console.WriteLine($"Клиент: {Customer.Name}");
            Console.WriteLine($"Статус: {Status}");
            Console.WriteLine($"Тип доставки: {DeliveryType}");
            Console.WriteLine($"Создан: {CreatedAt:HH:mm dd/MM/yyyy}");
            Console.WriteLine($"Позиции:");

            foreach (var item in _items)
            {
                Console.WriteLine($"  - {item.MenuItem.Name} x{item.Quantity}: ${item.TotalPrice:F2}");
            }

            Console.WriteLine($"Промежуточный итог: ${Subtotal:F2}");
            Console.WriteLine($"Скидка: ${_discount:F2}");
            Console.WriteLine($"Стоимость доставки: ${GetDeliveryFee():F2}");
            Console.WriteLine($"ОБЩАЯ СУММА: ${Total:F2}");
        }

        public void DisplayShortInfo()
        {
            Console.WriteLine($"Заказ #{Id} | {Customer.Name} | {Status} | ${Total:F2}");
        }

        public override string ToString()
        {
            return $"Заказ #{Id}: {Status} | Итого: ${Total:F2} | Позиций: {_items.Count}";
        }
    }
}