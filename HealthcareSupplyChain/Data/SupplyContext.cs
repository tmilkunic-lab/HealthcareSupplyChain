using Microsoft.EntityFrameworkCore;

using HealthcareSupplyChain.Models;
public class SupplyContext : DbContext
{
    public SupplyContext(DbContextOptions<SupplyContext> options) : base(options) { }

    public DbSet<Item> Items => Set<Item>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<CostCenter> CostCenters => Set<CostCenter>();
    public DbSet<ParLocation> ParLocations => Set<ParLocation>();
    public DbSet<ParAssignment> ParAssignments => Set<ParAssignment>();
    public DbSet<InventoryTxn> InventoryTxns => Set<InventoryTxn>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // ParAssignment composite key
        b.Entity<ParAssignment>().HasKey(pa => new { pa.ParLocationCode, pa.ItemNumber });

        b.Entity<ParAssignment>()
            .HasOne(pa => pa.ParLocation)
            .WithMany(p => p.ParAssignments)
            .HasForeignKey(pa => pa.ParLocationCode)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<ParAssignment>()
            .HasOne(pa => pa.Item)
            .WithMany(i => i.ParAssignments)
            .HasForeignKey(pa => pa.ItemNumber)
            .OnDelete(DeleteBehavior.Cascade);

        // Item → Supplier (optional)
        b.Entity<Item>()
            .HasOne(i => i.Supplier)
            .WithMany(s => s.Items)
            .HasForeignKey(i => i.SupplierCode)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
