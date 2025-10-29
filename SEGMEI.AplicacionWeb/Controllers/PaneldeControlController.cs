using Microsoft.AspNetCore.Mvc;

namespace SEGMEI.AplicacionWeb.Controllers
{
    public class PaneldeControlController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
