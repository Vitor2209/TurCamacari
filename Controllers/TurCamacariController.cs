using Microsoft.AspNetCore.Mvc;

namespace TurCamacari.Controllers
{
    public class TurCamacariController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AgendaCultural()
        {
            return View();
        }

        public IActionResult GaleriaViva()
        {
            return View();
        }

        public IActionResult Gastronomia()
        {
            return View();
        }
    }
}