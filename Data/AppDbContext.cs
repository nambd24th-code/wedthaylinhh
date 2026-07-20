using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using KemBenThanhWeb.Models;

namespace KemBenThanhWeb.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Blog> Blogs => Set<Blog>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();
    public DbSet<CustomerAccount> Customers => Set<CustomerAccount>();
    public DbSet<SiteSettings> SiteSettings => Set<SiteSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Value converter + comparer so List<string> columns (Product.Images, Review.Images)
        // can be stored as a single JSON text column in SQL Server.
        var stringListComparer = new ValueComparer<List<string>>(
            (a, b) => (a ?? new()).SequenceEqual(b ?? new()),
            v => (v ?? new()).Aggregate(0, (h, s) => HashCode.Combine(h, s.GetHashCode())),
            v => v == null ? new List<string>() : v.ToList());

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Images)
                .HasConversion(
                    v => JsonSerializer.Serialize(v ?? new List<string>(), (JsonSerializerOptions?)null),
                    v => string.IsNullOrEmpty(v) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)! ?? new List<string>())
                .Metadata.SetValueComparer(stringListComparer);

            // Specifications is stored inline on the Products table (owned type).
            entity.OwnsOne(p => p.Specifications);

            entity.HasMany(p => p.Reviews)
                .WithOne()
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.Property(r => r.Images)
                .HasConversion(
                    v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrEmpty(v) ? null : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null))
                .Metadata.SetValueComparer(new ValueComparer<List<string>?>(
                    (a, b) => (a ?? new()).SequenceEqual(b ?? new()),
                    v => (v ?? new()).Aggregate(0, (h, s) => HashCode.Combine(h, s.GetHashCode())),
                    v => v == null ? null : v.ToList()));
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed the single settings row so the app always has one to read from.
        modelBuilder.Entity<SiteSettings>().HasData(new SiteSettings { Id = 1 });
    }
}
