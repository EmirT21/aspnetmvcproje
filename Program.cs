using hizmetkapýnýzda.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var optionsBuilder = new DbContextOptionsBuilder<HizmetDbContext>();
optionsBuilder.UseSqlServer("Server=DESKTOP-9JJVS4E\\MSSQLSERVER01;Database=hizmetdb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");

using var context = new HizmetDbContext(optionsBuilder.Options);

// Veritabanýný oluþtur (tablo yoksa)
context.Database.EnsureCreated();

Console.WriteLine("Veritabaný hazýr!");



var app = builder.Build();

// Middleware vs
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
