using InventoryMvcApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Equipment> Equipments => Set<Equipment>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Equipment>(e =>
        {
            e.HasIndex(x => x.AssetTag).IsUnique();
            e.Property(x => x.UnitCost).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Category)
                .WithMany(c => c.Equipments)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BorrowRecord>(e =>
        {
            e.HasOne(x => x.Equipment)
                .WithMany(eq => eq.BorrowRecords)
                .HasForeignKey(x => x.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Borrower)
                .WithMany(b => b.BorrowRecords)
                .HasForeignKey(x => x.BorrowerId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
