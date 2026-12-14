using Microsoft.EntityFrameworkCore;
using Day_8;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Day_8Context") ?? throw new InvalidOperationException("Connection string 'Day_8Context' not found.");

builder.Services.AddDbContext<Day_8Context>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Day_8Context")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
