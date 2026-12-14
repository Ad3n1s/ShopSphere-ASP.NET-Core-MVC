using Microsoft.AspNetCore.Mvc;

namespace TeFlamurat.Controllers
{
    public class PrivacyTermsController : Controller
    {
        public IActionResult PrivacyPolicy()
        {
            return View();
        }

        public IActionResult TermsOfService() { 
            return View();
        }
    }
}
