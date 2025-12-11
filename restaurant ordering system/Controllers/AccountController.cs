using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using restaurant_ordering_system;

namespace restaurant_ordering_system.Controllers
{
    public class AccountController : Controller
    {
        private string _connectionString = "server=localhost;port=3306;database=restaurant;uid=root;pwd=;";

        // Step 1: Ask if user has account (Redirect to Home)
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }

        // Step 2: Registration
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    var cmd = new MySqlCommand("INSERT INTO Users (Username, Password) VALUES (@username, @password)", conn);
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@password", user.Password);
                    cmd.ExecuteNonQuery();
                }
                TempData["Message"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }
            return View();
        }

        // Step 3: Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM Users WHERE Username=@username AND Password=@password", conn);
                cmd.Parameters.AddWithValue("@username", user.Username);
                cmd.Parameters.AddWithValue("@password", user.Password);

                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    HttpContext.Session.SetString("Username", user.Username);
                    return RedirectToAction("Dashboard");
                }
            }
            ModelState.AddModelError("", "Invalid username or password");
            return View();
        }

        // Dashboard
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("Username") == null)
                return RedirectToAction("Index");

            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View();
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
