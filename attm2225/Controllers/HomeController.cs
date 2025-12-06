using attm2225.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using System.Configuration;
using System.Web;
using MySql.Data.MySqlClient;
using attm2225.Models;
using Microsoft.AspNetCore.Http;
namespace attm2225.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public string connectionString = "Server=localhost;Database=attm22;Uid=root;Pwd=;";
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public ActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public ActionResult Register(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO users(name, `group`, login, `password`) " +
                             "VALUES(@name, @group, @login, @password)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", model.Name);
                    cmd.Parameters.AddWithValue("@group", model.Group);
                    cmd.Parameters.AddWithValue("@login", model.Login);
                    cmd.Parameters.AddWithValue("@password", model.Password.GetHashCode()); // oddiy, hash YO‘Q

                    cmd.ExecuteNonQuery();
                }
            }

            ViewBag.Message = "Muvaffaqiyatli ro‘yxatdan o‘tdingiz!";
            return RedirectToAction("Login");
        }
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public ActionResult Login(string login, string password)
        {
            bool found = false;
            User user = null;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT id, name, `group`, login FROM users " +
                             "WHERE login=@login AND `password`=@password";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;
                            user = new User
                            {
                                Id = reader.GetInt32("id"),
                                Name = reader.GetString("name"),
                                Group = reader.GetString("group"),
                                Login = reader.GetString("login")
                            };
                        }
                    }
                }
            }

            if (!found)
            {
                ViewBag.Error = "Login yoki parol noto‘g‘ri!";
                return View();
            }

            // sodda usul: Session’da saqlab qo‘yamiz
             Session["UserName"] = user.Name;
             Session["UserLogin"] = user.Login;

            return RedirectToAction("Cabinet","Home");

        }

        public ActionResult Cabinet()
        {
            if (HttpContext.Session.GetString("UserLogin") == null)
                return RedirectToAction("Login");

            ViewBag.Name = HttpContext.Session.GetString("UserName");
            ViewBag.Login = HttpContext.Session.GetString("UserLogin");

            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
