using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class SubmitController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Claim claim)
        {
            if (ModelState.IsValid)
            {
                // ✅ Assign a claim number (using Id as a simple counter for now)
                claim.Id = new Random().Next(1000, 9999);

                // Save claim into TrackController's in-memory list
                TrackController.AddClaim(claim);

                // ✅ Show confirmation page with claim details
                return View("Confirmation", claim);
            }

            return View(claim);
        }
    }
}
