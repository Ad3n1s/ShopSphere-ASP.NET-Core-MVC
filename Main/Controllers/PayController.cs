using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net.Mail;
using System.Text.Json;
using TeFlamurat.Data;
using TeFlamurat.Models;
using System.Net;


namespace TeFlamurat.Controllers
{
    public class PayController : Controller
    {
        private readonly AppDbContext dbContext;
        public PayController(AppDbContext dbcontext_)
        {
            dbContext = dbcontext_;
        }
        public async Task<IActionResult> Index()
        {
            var getcart = HttpContext.Session.GetString("Cart");

            var isornot = string.IsNullOrEmpty(getcart) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(getcart) ?? new Dictionary<int, int>();

            ViewBag.CartActive = isornot.Count > 0;

            ViewBag.Cart = isornot;

            var final = await dbContext.items.Where(i => isornot.Keys.Contains(i.Id)).ToListAsync();

            return View(final);
        }


        public string GenerateOrderCode()
        {
            string code = "";
            int[] numbers = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Random random = new Random();
            for (int i = 0; i < 6; i++) { 
                var ran = random.Next(0, numbers.Length);
                code += $"{numbers[ran]}";
            }
            return code;
        }


        public string GenerateAccessToken()
        {
            string token = "";
            string[] chars = {
    "0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
    "a", "b", "c", "d", "e", "f", "g", "h", "i", "j",
    "k", "l", "m", "n", "o", "p", "q", "r", "s", "t",
    "u", "v", "w", "x", "y", "z",
    "A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
    "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
    "U", "V", "W", "X", "Y", "Z"
};
            Random random = new Random();
            for (int i = 0; i < 17; i++)
            {
                var ran = random.Next(0, chars.Length);
                token += $"{chars[ran]}";
            }
            return token;
        }

        public async Task<IActionResult> Success(int id, string token)
        {
            var find = dbContext.Orders.Where(x => x.Id == id);

            if (find.IsNullOrEmpty()) {
                return RedirectToAction("Failed");
            }

            var check = dbContext.Orders.Where(x => x.Id == id).FirstOrDefault();

            if (check.AccessToken == token)
            {

                var list = await dbContext.OrderItems.Where(x => x.OrderId == id).ToListAsync();

                Dictionary<Item, int> items = new Dictionary<Item, int>();

                foreach (var item in list)
                {

                    items.Add(dbContext.items.FirstOrDefault(x => x.Id == item.ItemId), item.Quantity);
                }

                ViewBag.OrderId = id;
                ViewBag.OrderPlaced = dbContext.Orders.FirstOrDefault(x => x.Id == id).OrderPlaced;

                return View(items);
            }
            else
            {

                return RedirectToAction("Failed");
            }
            
        }


        public IActionResult Failed()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> PlaceOrder(PlaceOrderModel model) 
        {
            if (ModelState.IsValid) {
                double order_amount = 0;

                var getcart = HttpContext.Session.GetString("Cart");

                var isornot = string.IsNullOrEmpty(getcart) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(getcart) ?? new Dictionary<int, int>();

                if (isornot.Count == 0)
                {
                    return RedirectToAction("Failed");
                }

                var final = await dbContext.items.Where(i => isornot.Keys.Contains(i.Id)).ToListAsync();

                

                foreach (var item in final)
                {
                    var item_quantity = isornot.FirstOrDefault(x => x.Key == item.Id).Value;

                    if (item.Discount > 0)
                    {
                        
                        order_amount += (item.ItemPrice - (item.ItemPrice * item.Discount / 100)) * item_quantity;
                    }
                    else
                    {
                        order_amount += item.ItemPrice * item_quantity;
                    }
                }

                List<OrderItem> items = new List<OrderItem>();

                foreach(var item in isornot)
                {
                    items.Add(new OrderItem()
                    {
                        ItemId = item.Key,
                        Quantity = item.Value
                    });
                }


                Order newOrder = new Order()
                {
                    Emri = model.Emri,
                    Adresa = model.Adresa,
                    Qyteti = model.Qyteti,
                    PostalCode = model.Kodi,
                    Pagesa = model.Payment,
                    Shipping = model.Shipping,
                    Numri = model.Telefoni,
                    Email = model.Email,
                    TotalPorosis = Math.Round(order_amount, 2),
                    OrderPlaced = DateTime.UtcNow,
                    OrderItems = items,
                    AccessToken = GenerateAccessToken()
                };

                var orderConfirmationCode = GenerateOrderCode();

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(
                        "xxxxxx@gmail.com",
                        "xxxxxxxxxxxx"
                    );

                    smtp.EnableSsl = true;
                   
                    MailMessage mail = new MailMessage();

                    mail.From = new MailAddress("xxxxxxxxxx@gmail.com");
                    mail.To.Add(model.Email);
                    mail.IsBodyHtml = true;

                    mail.Subject = "Konfirmimi i porosis";
                    mail.Body = SendCode(model.Emri.Split(" ")[0], orderConfirmationCode);

                    await smtp.SendMailAsync(mail);
                }


                HttpContext.Session.SetString(
                    "PendingOrder",
                    JsonSerializer.Serialize(newOrder)
                );

                HttpContext.Session.SetString("Code", JsonSerializer.Serialize(orderConfirmationCode));

                return RedirectToAction("Index", "ConfirmCode");

            }
            else
            {
                return RedirectToAction("Failed");
            }
        }

        string SendCode(string firstname, string code)
        {
            return $"""
                                <!DOCTYPE html>
                <html>
                <body style="margin:0; padding:30px 10px; background-color:#F1F2EF; font-family:Arial,sans-serif;">

                <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                <td align="center">

                <table width="550" cellpadding="0" cellspacing="0"
                style="background-color:#FFFFFF; border-radius:10px; overflow:hidden;">

                <!-- HEADER -->
                <tr>
                <td align="center" style="padding:30px 20px;">
                    <img src="https://i.imgur.com/yKJPJhK_d.webp?maxwidth=760&fidelity=grand"
                        width="100"
                        alt="ShopSphere">
                </td>
                </tr>

                <tr>
                <td style="padding:25px 30px; color:#252B32;">

                    <h2 font-family:Arial>Përshëndetje, {firstname}!</h2>


                    <p style="font-size:16px; line-height:1.7; font-family:Arial">
                        Për të përfunduar porosinë tuaj në Te ShopSphere, ju kemi dërguar një kod verifikimi.
                        Kodi juaj i verifikimit është:
                    </p>
                    <p style="font-size:20px; line-height:1.7; font-weight:bold; font-family:Arial">
                    {code}
                    </p>

                Ju lutemi, shkruani këtë kod në faqen e verifikimit për të vazhduar me përfundimin e porosisë.

                Kodi është i vlefshëm për 5 minuta. Nëse nuk e keni kërkuar këtë kod, mund ta injoroni këtë email.
                    </p>

                    <p style="font-size:16px; line-height:1.7; font-family:Arial">
                        Vlerësojmë besimin tuaj dhe shpresojmë
                        që të kënaqeni me blerjen tuaj!
                    </p>

                </td>
                </tr>

                <tr>
                <td align="center"
                style="background-color:#626D4C; padding:1px; color:white;">

                    <h3 style="margin:0;">
                    </h3>

                </td>
                </tr>


                <tr>
                <td align="center" style="padding:25px 15px;">

                    <h2 style="color:#626D4C; margin:0;">
                        ShopSphere
                    </h2>

                    <p style="color:#626D4C; font-style:Arial; margin-bottom:0;">
                        Bej Shtepin tende me te bukur
                    </p>

                </td>
                </tr>

                </table>
                </td>
                </tr>
                </table>

                </body>
                </html>
                """;
        }
    }
}
