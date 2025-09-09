using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using System.Collections.Generic;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class TrackController : Controller
    {
        // Temporary in-memory data
        private static List<Claim> claims = new List<Claim>();

        public IActionResult Index()
        {
            return View(claims); // Pass claims to the view
        }

        // This can be called by your SubmitController after a claim is created
        public static void AddClaim(Claim claim)
        {
            claims.Add(claim);
        }
    }
}
