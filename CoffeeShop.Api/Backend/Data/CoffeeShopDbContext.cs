using Microsoft.EntityFrameworkCore;
using CoffeeShop.Api.Models;

namespace CoffeeShop.Api.Data;
public class CoffeeShopDbContext(DbContextOptions<CoffeeShopDbContext> options)
: DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Ordered> OrderItems => Set<Ordered>();
}
