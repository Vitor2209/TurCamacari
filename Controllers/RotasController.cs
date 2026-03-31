using Microsoft.AspNetCore.Mvc;

namespace TurCamacari.Controllers
{
    public class RotasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}