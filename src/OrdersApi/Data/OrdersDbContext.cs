using Microsoft.EntityFrameworkCore;
using OrdersApi.Models;

namespace OrdersApi.Data;

public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options) { }
    public DbSet<Order> Orders => Set<Order>(); // creates Orders table
    public DbSet<OrderItem> OrderItems => Set<OrderItem>(); //create OrderItems table

    // define relationship between the two tables created
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>("OrderNumberSeq").StartsAt(1).IncrementsBy(1);
        modelBuilder.Entity<Order>(b =>
        {
            b.Property(o => o.OrderNumber).HasDefaultValueSql("NEXT VALUE FOR OrderNumberSeq");
            b.HasMany(o => o.Items).WithOne().OnDelete(DeleteBehavior.Cascade);
            b.Navigation(o => o.Items).AutoInclude();
        });
        base.OnModelCreating(modelBuilder);
    }

}
