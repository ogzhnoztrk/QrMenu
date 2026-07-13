using Microsoft.AspNetCore.Mvc;
using QM.WebDashboard.Models;

namespace QM.WebDashboard.Controllers
{
    public class PagesController : Controller
    {
        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult ErrorPage(ErrorModel errorModel)
        {
            return View(errorModel);
        }
    }
}
