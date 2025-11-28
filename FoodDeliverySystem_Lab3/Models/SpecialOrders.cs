using System;

namespace FoodDeliverySystem_Lab3.Models
{
    public class ExpressOrder : Order
    {
        public DateTime GuaranteedDeliveryTime { get; set; }

        public ExpressOrder(Customer customer, DateTime deliveryTime)
            : base(customer, "Экспресс")
        {
            GuaranteedDeliveryTime = deliveryTime;
        }

        public bool IsOnTime()
        {
            return DateTime.Now <= GuaranteedDeliveryTime;
        }

        public TimeSpan GetRemainingTime()
        {
            return GuaranteedDeliveryTime - DateTime.Now;
        }

        public override void DisplayOrderInfo()
        {
            base.DisplayOrderInfo();
            Console.WriteLine($"Гарантированное время доставки: {GuaranteedDeliveryTime:HH:mm}");
            Console.WriteLine($"Оставшееся время: {GetRemainingTime():hh\\:mm}");
            Console.WriteLine($"Успеет вовремя: {(IsOnTime() ? "Да" : "Нет")}");
        }
    }

    public class GroupOrder : Order
    {
        public string GroupName { get; set; }
        public int ParticipantCount { get; set; }

        public GroupOrder(Customer customer, string groupName, int participants)
            : base(customer, "Стандартная")
        {
            GroupName = groupName;
            ParticipantCount = participants;
        }

        public void SplitBill()
        {
            var amountPerPerson = Total / ParticipantCount;
            Console.WriteLine($"Разделение счета для {GroupName}:");
            Console.WriteLine($"Общая сумма: ${Total:F2}");
            Console.WriteLine($"Количество участников: {ParticipantCount}");
            Console.WriteLine($"Каждый человек платит: ${amountPerPerson:F2}");
        }

        public override void DisplayOrderInfo()
        {
            base.DisplayOrderInfo();
            Console.WriteLine($"Группа: {GroupName}");
            Console.WriteLine($"Количество участников: {ParticipantCount}");
        }
    }
}