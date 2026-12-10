using InventoryMvcApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
    {
    }

    public DbSet<Equipment> Equipments => Set<Equipment>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Equipment>().HasIndex(e => e.AssetTag).IsUnique();
    }
}
