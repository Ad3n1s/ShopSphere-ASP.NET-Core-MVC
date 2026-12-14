using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;
using TeFlamurat.Data;
using TeFlamurat.Models;

namespace TeFlamurat.Controllers
{
    public class CategoryController : Controller
    {

        private readonly AppDbContext dbContext;  


        public IActionResult Index()
        {
            return RedirectToAction("Lule");
        }

        public IActionResult Lule(string ask)
        {
            

            var getcart = HttpContext.Session.GetString("Cart");

            var isornot = string.IsNullOrEmpty(getcart) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(getcart) ?? new Dictionary<int, int>();

            ViewBag.CartActive = isornot.Count > 0;

            

            if(ask == "expensive")
            {
                var categories = dbContext.items.Where(x => x.CategorieId == 1).OrderByDescending(x => x.ItemPrice).ToList();
                return View(categories);
            }
            else if(ask == "cheap")
            {
                var categories = dbContext.items.Where(x => x.CategorieId == 1).OrderBy(x => x.ItemPrice).ToList();
                return View(categories);
            }
            else if(ask == "newest")
            {
                var categories = dbContext.items.Where(x => x.CategorieId == 1).OrderByDescending(x => x.Id).ToList();
                return View(categories);
            }
            else
            {
                var categories = dbContext.items.Where(x => x.CategorieId == 1).ToList();
                return View(categories);
            }
        }

        public IActionResult Maica()
        {
            var getcart = HttpContext.Session.GetString("Cart");

            var isornot = string.IsNullOrEmpty(getcart) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(getcart) ?? new Dictionary<int, int>();

            ViewBag.CartActive = isornot.Count > 0;

            var categories = dbContext.items.Where(x => x.CategorieId == 2).ToList();

            return View(categories);
        }

        public CategoryController(AppDbContext context)
        {
            dbContext = context;
        }
    }
}
