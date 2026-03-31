using Microsoft.AspNetCore.Mvc;

namespace TurCamacari.Controllers
{
    public class UsuarioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Favoritos()
        {
            return View();
        }

        public IActionResult MeusFeedbacks()
        {
            return View();
        }

        public IActionResult ConquistasUsuario()
        {
            return View();
        }
    }
}