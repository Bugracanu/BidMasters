using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BidMasters.Data;
using BidMasters.Hubs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddHostedService<BidMasters.Services.AuctionWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.MapHub<AuctionHub>("/auctionHub");

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!context.Auctions.Any())
    {
        context.Auctions.AddRange(
            new BidMasters.Models.Auction { Title = "Antika Saat", Description = "19. yüzyıldan kalma çalışır durumda.", StartingPrice = 500, EndTime = DateTime.Now.AddDays(2) },
            new BidMasters.Models.Auction { Title = "Oyun Konsolu", Description = "Sıfır ayarında, kutulu.", StartingPrice = 1200, EndTime = DateTime.Now.AddHours(5) }
        );
        context.SaveChanges();
    }
}


app.Run();
