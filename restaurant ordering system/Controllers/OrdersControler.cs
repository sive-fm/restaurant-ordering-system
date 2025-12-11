using Microsoft.AspNetCore.Mvc;
using restaurant_ordering_system.Models;
using MySql.Data.MySqlClient;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace restaurant_ordering_system.Controllers
{
    public class OrderController : Controller
    {
        private readonly string connString = "server=localhost;uid=root;pwd=;database=restaurant;";

        // GET /Order/Menu
        public IActionResult Menu()
        {
            // Load pizzas from database
            List<MenuItem> pizzas = new List<MenuItem>();
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = new MySqlCommand("SELECT * FROM menu", conn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                pizzas.Add(new MenuItem
                {
                    Id = rd.GetInt32("Id"),
                    Name = rd.GetString("Name"),
                    Price = rd.GetDecimal("Price")
                });
            }
            return View(pizzas);
        }

        // POST /Order/OrderNow
        [HttpPost]
        public IActionResult OrderNow(string PizzaName, string Size, string[] toppings)
        {
            string username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            // Get pizza base price from menu
            decimal basePrice = 0;
            using (var conn = new MySqlConnection(connString))
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT Price FROM menu WHERE Name=@name LIMIT 1", conn);
                cmd.Parameters.AddWithValue("@name", PizzaName);
                var result = cmd.ExecuteScalar();
                if (result != null)
                    basePrice = (decimal)result;
            }

            // Calculate toppings price
            int toppingCount = toppings?.Length ?? 0;
            decimal totalPrice = basePrice + (toppingCount * 5);

            // Combine toppings into a string
            string toppingStr = toppings != null ? string.Join(", ", toppings) : "";

            // Insert order into database
            using (var conn = new MySqlConnection(connString))
            {
                conn.Open();
                var cmd = new MySqlCommand(
                    "INSERT INTO orders (Username, PizzaName, Size, Toppings, Price) VALUES (@u, @p, @s, @t, @price)",
                    conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", PizzaName);
                cmd.Parameters.AddWithValue("@s", Size);
                cmd.Parameters.AddWithValue("@t", toppingStr);
                cmd.Parameters.AddWithValue("@price", totalPrice);
                cmd.ExecuteNonQuery();
            }

            TempData["msg"] = "Order placed successfully!";
            return RedirectToAction("MyOrders", "Order");
        }

        // GET /Order/MyOrders
        public IActionResult MyOrders()
        {
            string user = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(user))
                return RedirectToAction("Login", "Account");

            List<Order> orders = new List<Order>();
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = new MySqlCommand("SELECT * FROM orders WHERE Username=@u", conn);
            cmd.Parameters.AddWithValue("@u", user);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                orders.Add(new Order
                {
                    Id = rd.GetInt32("Id"),
                    Username = rd.GetString("Username"),
                    PizzaName = rd.GetString("PizzaName"),
                    Size = rd.GetString("Size"),
                    Toppings = rd.GetString("Toppings"),
                    Price = rd.GetDecimal("Price")
                });
            }

            return View(orders);
        }

        // POST /Order/CancelOrder
        [HttpPost]
        public IActionResult CancelOrder(int id)
        {
            using var conn = new MySqlConnection(connString);
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM orders WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            TempData["msg"] = "Order cancelled successfully!";
            return RedirectToAction("MyOrders", "Order");
        }
    }
}
