using CoffeeShop.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CoffeeShop")
?? throw new InvalidOperationException("Brakuje ustawienia ConnectionStrings:CoffeeShop.");

builder.Services.AddDbContext<CoffeeShopDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
