using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;
using TeFlamurat.Data;

namespace TeFlamurat.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext dbContext;

        public CartController(AppDbContext dbcontext_)
        {
            dbContext = dbcontext_;
        }
        public async Task<IActionResult> Index()
        {
            var getcart = HttpContext.Session.GetString("Cart");

            var isornot = string.IsNullOrEmpty(getcart) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(getcart) ?? new Dictionary<int, int>();
            ViewBag.Cart = isornot;
            ViewBag.CartActive = false;

            var final = await dbContext.items.Where(i => isornot.Keys.Contains(i.Id)).ToListAsync();
            return View(final);
        }


        [HttpPost]
        public IActionResult Add(int id, int quantity)
        {
            var cartJson = HttpContext.Session.GetString("Cart");

            var cart = string.IsNullOrEmpty(cartJson)
                ? new Dictionary<int, int>()
                : JsonSerializer.Deserialize<Dictionary<int, int>>(cartJson)
                    ?? new Dictionary<int, int>();

            if (cart.ContainsKey(id))
            {
                cart[id]+= quantity;
            }
            else
            {
                cart[id] = quantity;
            }

            HttpContext.Session.SetString(
                "Cart",
                JsonSerializer.Serialize(cart)
            );

            if (cart.ContainsKey(id))
            {
                return Ok("Item Added To Cart");
            }
            else
            {
                return BadRequest("Item Failed to be added");
            }
        }

        [HttpPost]
        public IActionResult Remove(int id) {
            var cartJson = HttpContext.Session.GetString("Cart");

            var cart = string.IsNullOrEmpty(cartJson);
            if (cart)
            {
                return RedirectToAction("Index", "Home");
            }

            else
            {
                var cart2 = JsonSerializer.Deserialize<Dictionary<int, int>>(cartJson)
               ?? new Dictionary<int, int>();
                cart2.Remove(id);
                HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart2));
                return RedirectToAction("Index", "Cart");
            }

        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int change)
        {
            var cartJson = HttpContext.Session.GetString("Cart");

            if (string.IsNullOrEmpty(cartJson))
                return RedirectToAction("Index");

            var cart = JsonSerializer.Deserialize<Dictionary<int, int>>(cartJson)
                       ?? new Dictionary<int, int>();

            if (!cart.ContainsKey(id))
                return RedirectToAction("Index");

            cart[id] += change;

            if (cart[id] <= 0)
                cart.Remove(id);

            HttpContext.Session.SetString(
                "Cart",
                JsonSerializer.Serialize(cart)
            );

            return RedirectToAction("Index");
        }
    }
}
