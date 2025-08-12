using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Data;
public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> opts) : base(opts) { }
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        //builder.HasDefaultSchema("microservicedb");
        //builder.Entity<Product>().HasData(
        //    new Product { Id = 1, Name = "Widget", Price = 9.99m },
        //    new Product { Id = 2, Name = "Gadget", Price = 19.99m }
        //);
    }
}
