using Microsoft.AspNetCore.Mvc;
using ProyectoIngenieriaMVC.Models;

namespace ProyectoIngenieriaMVC.Controllers
{
    public class UsuarioController : Controller
    {
        public static List<Usuario> lista = new List<Usuario>();

        private bool EstaLogueado()
        {
            return HttpContext.Session.GetString("admin") == "true";
        }

        public IActionResult Index()
        {
            if (!EstaLogueado()) return RedirectToAction("Login", "Account");

            return View(lista);
        }

        public IActionResult Crear()
        {
            if (!EstaLogueado()) return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public IActionResult Crear(Usuario u)
        {
            u.Id = lista.Count + 1;
            lista.Add(u);
            return RedirectToAction("Index");
        }

        public IActionResult Editar(int id)
        {
            if (!EstaLogueado()) return RedirectToAction("Login", "Account");

            var usuario = lista.FirstOrDefault(x => x.Id == id);
            return View(usuario);
        }

        [HttpPost]
        public IActionResult Editar(Usuario u)
        {
            var usuario = lista.FirstOrDefault(x => x.Id == u.Id);
            usuario.Nombre = u.Nombre;
            usuario.Correo = u.Correo;

            return RedirectToAction("Index");
        }

        public IActionResult Eliminar(int id)
        {
            var usuario = lista.FirstOrDefault(x => x.Id == id);
            lista.Remove(usuario);

            return RedirectToAction("Index");
        }
    }
}