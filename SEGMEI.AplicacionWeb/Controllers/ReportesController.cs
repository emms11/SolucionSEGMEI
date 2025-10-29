using Microsoft.AspNetCore.Mvc;

namespace SEGMEI.AplicacionWeb.Controllers
{
    public class ReportesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
