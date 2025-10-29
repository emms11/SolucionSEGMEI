using Microsoft.AspNetCore.Mvc;

namespace SEGMEI.AplicacionWeb.Controllers
{
    public class ReportarFallaController : Controller
    {
        public IActionResult SolicitudesDeMantenimiento()
        {
            return View();
        }

        public IActionResult HistorialDeMantenimientos()
        {
            return View();
        }
    }
}
