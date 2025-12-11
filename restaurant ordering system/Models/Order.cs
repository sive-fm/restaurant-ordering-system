using System.ComponentModel.DataAnnotations;

namespace restaurant_ordering_system.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string Username { get; set; }

        [Required]
        public string PizzaName { get; set; }

        [Required]
        public string Size { get; set; }

        public string Toppings { get; set; }

        public decimal Price { get; set; }
    }
}

