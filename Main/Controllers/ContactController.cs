using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace TeFlamurat.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            var getcart = HttpContext.Session.GetString("Cart");

            var isornot = string.IsNullOrEmpty(getcart) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(getcart) ?? new Dictionary<int, int>();

            ViewBag.CartActive = isornot.Count > 0;

            return View();
        }
    }
}
