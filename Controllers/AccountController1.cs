using Microsoft.AspNetCore.Mvc;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Register() => View();
        public IActionResult Login() => View();
        public IActionResult Logout()
        {
            // Temporary: just redirect to home
            return RedirectToAction("Index", "Home");
        }
    }
}
