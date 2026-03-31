using Microsoft.AspNetCore.Mvc;
using TurCamacari.Models.EntrarModels;

namespace TurCamacari.Controllers
{
    public class EntrarController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registro(RegistroViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            return RedirectToAction("Confirmar");
        }

        [HttpGet]
        public IActionResult Confirmar()
        {
            return View();
        }

        [HttpGet]
        public IActionResult EsqueciSenha()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EsqueciSenha(EsqueciSenhaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            return RedirectToAction("ConfirmarEmail");
        }

        [HttpGet]
        public IActionResult ConfirmarEmail()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RedefinirSenha(string token)
        {
            var model = new RedefinirSenhaViewModel
            {
                Token = token
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RedefinirSenha(RedefinirSenhaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            return RedirectToAction("SenhaRedefinida");
        }

        [HttpGet]
        public IActionResult SenhaRedefinida()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AcessoNegado()
        {
            return View();
        }
    }
}