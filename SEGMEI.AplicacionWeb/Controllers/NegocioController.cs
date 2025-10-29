using Microsoft.AspNetCore.Mvc;

namespace SEGMEI.AplicacionWeb.Controllers
{
    public class NegocioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
