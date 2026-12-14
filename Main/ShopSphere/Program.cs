using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TeFlamurat.Data;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddRateLimiter(option =>
{
    option.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    option.AddFixedWindowLimiter("SearchLimit", rate =>
    {
        rate.Window = TimeSpan.FromSeconds(60);
        rate.PermitLimit = 15;
        rate.AutoReplenishment = true;
    });

    option.AddFixedWindowLimiter("ResendCodeLimit", rate =>
    {
        rate.Window = TimeSpan.FromSeconds(180);
        rate.PermitLimit = 1;
        rate.AutoReplenishment = true;
    });

    option.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        context.HttpContext.Response.ContentType = "text/html";

        await context.HttpContext.Response.WriteAsync(
            "<h1>Keni provuar shum kerkesa!</h1><p>Ju lutem pritni.</p>",
            token
        );
    };
});


builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});



var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.UseRateLimiter();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
