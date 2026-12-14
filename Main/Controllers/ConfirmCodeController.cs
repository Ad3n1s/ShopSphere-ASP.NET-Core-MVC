using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;
using TeFlamurat.Data;
using TeFlamurat.Models;
using System.Text.Json;
using static System.Net.WebRequestMethods;
using Microsoft.AspNetCore.RateLimiting;

namespace TeFlamurat.Controllers
{
    public class ConfirmCodeController : Controller
    {
        private readonly AppDbContext _database;

        private readonly Order order;

        public ConfirmCodeController(AppDbContext _db)
        {
            _database = _db;
        }

        [HttpPost]
        public async Task<IActionResult> Verify(string code1, string code2, string code3, string code4, string code5, string code6)
        {
            var order = HttpContext.Session.GetString("PendingOrder");
            if (order == null) {
                return RedirectToAction("Failed", "Pay");
            }
            Order? o = JsonSerializer.Deserialize<Order>(order);
            var verifycode = code1+code2+code3+code4+code5+code6;

            var cc = HttpContext.Session.GetString("Code");

            var verificationCode = JsonSerializer.Deserialize<string>(cc);

            if(verifycode == verificationCode)
            {
                _database.Orders.Add(o);
                await _database.SaveChangesAsync();

                var link = $"https://localhost:7085/?id={o.Id}&token={o.AccessToken}";

                using (SmtpClient smpt = new SmtpClient("smtp.gmail.com", 587))
                {
                    smpt.Credentials = new NetworkCredential(
                        "xxxxxxxxx@gmail.com",
                        "xxxxxxxx"
                    );

                    smpt.EnableSsl = true;

                    var mail = new MailMessage();
                    mail.IsBodyHtml = true;

                    

                    mail.From = new MailAddress("xxxxxxxxx@gmail.com");

                    mail.To.Add(o.Email);

                    mail.Subject = $"Konfirmimi i porosisë - #{o.Id}";

                    mail.Body = ConfrimOrderEmail(o.Emri.Split(" ")[0], link);

                    await smpt.SendMailAsync(mail);

                }

                HttpContext.Session.Remove("PendingOrder");
                HttpContext.Session.Remove("Code");
                HttpContext.Session.Remove("Cart");

                return RedirectToAction("Success", "Pay", new { id = o.Id, token=o.AccessToken});
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [EnableRateLimiting("ResendCodeLimit")]
        public async Task<IActionResult> Resend()
        {
            var code = HttpContext.Session.GetString("Code");

            if (code == null)
            {
                return BadRequest();
            }

            var c = JsonSerializer.Deserialize<string>(code);

            

            var info = HttpContext.Session.GetString("PendingOrder");

            if(info == null)
            {
                return BadRequest();
            }

            var o = JsonSerializer.Deserialize<Order>(info);


            using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.Credentials = new NetworkCredential(
                    "xxxxxxxx@gmail.com",
                    "xxxxxxxxxx"
                );

                smtp.EnableSsl = true;

                MailMessage mail = new MailMessage();

                mail.From = new MailAddress("xxxxxxxxx@gmail.com");
                mail.To.Add(o.Email);

                mail.Subject = "Konfirmimi i porosis";

                mail.Body = SendCode(o.Emri.Split(" ")[0], c);
                await smtp.SendMailAsync(mail);
                return Ok();
            }

            throw new Exception("Something went wrong");
        }
        public async Task<IActionResult> Index()
        {
            var getcart = HttpContext.Session.GetString("Cart");

            var isornot = string.IsNullOrEmpty(getcart) ? new Dictionary<int, int>() : JsonSerializer.Deserialize<Dictionary<int, int>>(getcart) ?? new Dictionary<int, int>();

            ViewBag.CartActive = isornot.Count > 0;

            var order = HttpContext.Session.GetString("PendingOrder");

            if (order == null)
            {
                return RedirectToAction("Lule", "Category");
            }

            Order? o = JsonSerializer.Deserialize<Order>(order);

            if (o == null)
            {
                return RedirectToAction("Lule", "Category");
            }

            return View(true);
        }

        string ConfrimOrderEmail(string name, string url)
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

                <tr>
                <td align="center" style="padding:30px 20px;">
                    <img src="https://i.imgur.com/yKJPJhK_d.webp?maxwidth=760&fidelity=grand"
                        width="100"
                        alt="ShopSphere">
                </td>
                </tr>

                <tr>
                <td style="padding:25px 30px; color:#252B32;">

                    <h2 style="font-family:Arial;">
                        Përshëndetje, {name}!
                    </h2>

                    <p style="font-size:16px; line-height:1.7; font-family:Arial;">
                        Faleminderit për porosinë tuaj në Te ShopSphere!
                    </p>

                    <p style="font-size:16px; line-height:1.7; font-family:Arial;">
                        Porosia juaj është pranuar me sukses dhe pritet të arrijë
                        brenda disa ditëve të ardhshme.
                    </p>

                    <p style="font-size:16px; line-height:1.7; font-family:Arial;">
                        Për të parë të gjithë artikujt e porosisë suaj,
                        ju lutemi klikoni në linkun më poshtë:
                    </p>

                    <p style="margin:25px 0;">
                        <a href="{url}"
                        style="background-color:#626D4C;
                        color:white;
                        padding:13px 22px;
                        text-decoration:none;
                        border-radius:6px;
                        font-size:16px;
                        font-weight:bold;
                        font-family:Arial;
                        display:inline-block;">
                            Shiko porosinë time
                        </a>
                    </p>

                    <p style="font-size:16px; line-height:1.7; font-family:Arial;">
                        Vlerësojmë besimin tuaj dhe ju falënderojmë
                        që zgjodhët dyqanin tonë!
                    </p>

                </td>
                </tr>

                <tr>
                <td align="center"
                style="background-color:#626D4C; padding:1px; color:white;">
                    <h3 style="margin:0;"></h3>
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
