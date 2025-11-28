namespace FoodDeliverySystem_Lab3.Models
{
    public class OrderItem
    {
        public MenuItem MenuItem { get; set; }
        public int Quantity { get; set; }

        public decimal TotalPrice => MenuItem.Price * Quantity;

        public OrderItem(MenuItem menuItem, int quantity)
        {
            MenuItem = menuItem;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"{MenuItem.Name} x{Quantity} = ${TotalPrice:F2}";
        }
    }
}