using Microsoft.AspNetCore.Mvc;

namespace ProyectoIngenieriaMVC.Controllers
{
    public class AccountController : Controller
    {
        private string adminUser = "eduardo";
        private string adminPass = "1234";

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string usuario, string password)
        {
            if (usuario == adminUser && password == adminPass)
            {
                HttpContext.Session.SetString("admin", "true");
                return RedirectToAction("Index", "Usuario");
            }

            ViewBag.Error = "Credenciales incorrectas";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}