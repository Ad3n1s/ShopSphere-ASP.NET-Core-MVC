using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;
using TeFlamurat.Data;
using TeFlamurat.Models;

namespace TeFlamurat.Controllers
{
    public class SearchController : Controller
    {
        private readonly AppDbContext _dbContext;
        public SearchController(AppDbContext db)
        {
            _dbContext = db;
        }


        [EnableRateLimiting("SearchLimit")]
        public IActionResult Index(string search)
        {
            var getcart = HttpContext.Session.GetString("Cart");

            var isornot = string.IsNullOrEmpty(getcart) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(getcart) ?? new Dictionary<int, int>();

            ViewBag.CartActive = isornot.Count > 0;

            ViewBag.Search = search;

            if (string.IsNullOrWhiteSpace(search))
            {
                List<Item> list = new List<Item>(); 
                return View(list);
            }

            var find = _dbContext.items
                .Where(x => x.ItemName.Contains(search)).Take(10);

            

            return View(find.ToList());
        }
    }
}
