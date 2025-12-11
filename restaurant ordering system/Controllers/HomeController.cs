using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using MySql.Data.MySqlClient;
using restaurant_ordering_system.Models;

namespace restaurant_ordering_system.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;
        private readonly ILogger<HomeController> _logger;

        // ✅ Constructor properly initializes logger and connection string
        // Inside HomeController.cs

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration)
        {
            _logger = logger;

            // REPLACE the old configuration line with the working hardcoded string
            _connectionString = "server=localhost;port=3306;database=restaurant;uid=root;pwd=;";
        }

        // Public pages
        public IActionResult Index()
        {
            return View();
        }
        // Add this inside HomeController.cs

        [HttpGet]
        public IActionResult MyOrders()
        {
            // 1. Check if user is logged in
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            var orders = new List<PizzaOrder>();

            // 2. Connect to database
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                // Note: In a real app, you should filter by Username (WHERE Username = @User)
                // currently your SubmitOrder does not save the username.
                string sql = "SELECT * FROM pizzaorders ORDER BY OrderId DESC";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new PizzaOrder
                        {
                            // Assuming you have an Id column, otherwise remove that line
                            // Id = reader.GetInt32("Id"), 
                            Size = reader.GetString("Size"),
                            Toppings = reader.GetString("Toppings"),
                            Quantity = reader.GetInt32("Quantity"),
                            TotalPrice = reader.GetDecimal("TotalPrice")
                        });
                    }
                }
            }

            return View(orders);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Sign_in()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ✅ Dashboard - protected page
        public IActionResult Dashboard()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View();
        }

        // ✅ Menu - protected page
        public IActionResult Menu()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

          

            return View();
        }

        public IActionResult Confirmation(Order order)
        {
            return View(order);
        }


        // ✅ Add menu item - GET
        [HttpGet]
        public IActionResult AddMenuItem()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            return View();
        }

        // ✅ Add menu item - POST
        [HttpPost]
        public IActionResult AddMenuItem(string Name, string Description, decimal BasePrice, IFormFile ImageFile)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            if (ImageFile == null || ImageFile.Length == 0)
            {
                ViewBag.Error = "Please select an image.";
                return View();
            }

            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            string uniqueFileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
            string filePath = Path.Combine(uploadFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                ImageFile.CopyTo(fileStream);
            }

            string imagePath = "/images/" + uniqueFileName;

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string query = "INSERT INTO Menu (Name, Description, BasePrice, ImagePath) VALUES (@Name, @Description, @BasePrice, @ImagePath)";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@Description", Description);
            cmd.Parameters.AddWithValue("@BasePrice", BasePrice);
            cmd.Parameters.AddWithValue("@ImagePath", imagePath);
            cmd.ExecuteNonQuery();

            return RedirectToAction("Menu");
        }

        // ✅ Submit pizza order
        [HttpPost]
        public IActionResult SubmitOrder(string size, string[] toppings, int quantity)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            if (quantity <= 0)
                quantity = 1;

            decimal basePrice = size switch
            {
                "small" => 5.00m,
                "medium" => 7.50m,
                "large" => 10.00m,
                _ => 5.00m
            };
            decimal toppingPrice = toppings.Length * 1.00m;
            decimal total = (basePrice + toppingPrice) * quantity;
            string toppingList = string.Join(",", toppings);

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"INSERT INTO pizzaorders(Size, Toppings, Quantity, TotalPrice)
                           VALUES(@Size, @Toppings, @Quantity, @TotalPrice)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Size", size);
            cmd.Parameters.AddWithValue("@Toppings", toppingList);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            cmd.Parameters.AddWithValue("@TotalPrice", total);
            cmd.ExecuteNonQuery();

            var order = new PizzaOrder
            {
                Size = size,
                Toppings = toppingList,
                Quantity = quantity,
                TotalPrice = total
            };

            return View("OrderSummary", order);
        }
    }
}
