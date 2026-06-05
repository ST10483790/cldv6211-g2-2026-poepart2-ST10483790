using EventEase.Data;
using Microsoft.EntityFrameworkCore;
using EventEase.Services;
using EventEase.Models;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<BlobService>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var context =
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.EventTypes.Any())
    {
        context.EventTypes.AddRange(
            new EventType { Name = "Wedding" },
            new EventType { Name = "Conference" },
            new EventType { Name = "Birthday" },
            new EventType { Name = "Corporate" },
            new EventType { Name = "Concert" }
        );

        context.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();