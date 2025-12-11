using System.Collections.Generic;

namespace restaurant_ordering_system.Models
{
    public class MenuItem
    {
        public int Id { get; set; }            // Unique ID for the pizza
        public string Name { get; set; }       // Name of the pizza
        public string Description { get; set; }// Description of the pizza
        public decimal Price { get; set; }     // Price of the pizza

        // Optional: Predefined menu items
        public static List<MenuItem> GetMenu()
        {
            return new List<MenuItem>
            {
                new MenuItem { Id = 1, Name = "Margherita", Description = "Classic cheese and tomato", Price = 50 },
                new MenuItem { Id = 2, Name = "Pepperoni", Description = "Pepperoni with cheese", Price = 70 },
                new MenuItem { Id = 3, Name = "Mushroom", Description = "Mushrooms and cheese", Price = 65 },
                new MenuItem { Id = 4, Name = "Vegetarian", Description = "Mixed veggies and cheese", Price = 60 }
            };
        }
    }
}
