using Exam5.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=categories.db"));

var app = builder.Build();

// Додаємо категорії лише під час створення бази
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (context.Database.EnsureCreated())
    {
        context.Categories.AddRange(
            new CategoryEntity { Name = "Ноутбуки" },
            new CategoryEntity { Name = "Телефони" },
            new CategoryEntity { Name = "Монітори" }
        );
        context.SaveChanges();
    }
}

app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Category}/{action=Index}/{id?}");

app.Run();
