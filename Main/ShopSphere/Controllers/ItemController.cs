using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TeFlamurat.Data;
using TeFlamurat.Models;

namespace TeFlamurat.Controllers
{
    public class ItemController : Controller
    {
        private readonly AppDbContext dbContext;
        public async Task<IActionResult> Index(int id)
        {
            var getcart = HttpContext.Session.GetString("Cart");

            var isornot = string.IsNullOrEmpty(getcart) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(getcart) ?? new Dictionary<int, int>();

            ViewBag.CartActive = isornot.Count > 0;

            var find = await dbContext.items.FindAsync(id);

            if (find == null)
            {
                return NotFound();
            }

            var val = find.ItemName.Split(" ")[0];

            var fff = dbContext.items
                .Where(x => x.ItemName.Contains(val) && x.Id != find.Id)
                .Take(3)
                .ToList();

            var c = new List<Item>();

            c.Add(find);

            foreach (var i in fff)
            {
                c.Add(i);
            }

            return View(c);
        }

        public ItemController(AppDbContext context)
        {
            dbContext = context;
        }
    }
}
