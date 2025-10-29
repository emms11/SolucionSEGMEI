using Microsoft.AspNetCore.Mvc;

namespace SEGMEI.AplicacionWeb.Controllers
{
    public class CategoriasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
