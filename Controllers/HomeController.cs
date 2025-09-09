using Microsoft.AspNetCore.Mvc;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Privacy() => View();
        public IActionResult Submit()
        {
            return View();
        }

        public IActionResult Track()
        {
            return View();
        }

    }
}
