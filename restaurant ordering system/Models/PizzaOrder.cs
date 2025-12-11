namespace restaurant_ordering_system.Models
{
    public class PizzaOrder
    {
        public int OrderID { get; set; }
        public string Size { get; set; }
        public string Toppings { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime OrderDate { get; private set; }

      
    }
}
