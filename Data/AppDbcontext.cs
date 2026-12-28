using Microsoft.EntityFrameworkCore;
using ValousWorld.Web.Models.Entities;

namespace ValousWorld.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<PaymentAttempt> PaymentAttempts => Set<PaymentAttempt>();
    public DbSet<OtpLog> OtpLogs => Set<OtpLog>();
    public DbSet<WebhookEvent> WebhookEvents => Set<WebhookEvent>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<HomeBanner> HomeBanners => Set<HomeBanner>();
    public DbSet<InstagramAd> InstagramAds => Set<InstagramAd>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasIndex(r => r.RoleName).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Role>()
            .HasIndex(r => r.RoleName)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId);

        modelBuilder.Entity<RefreshToken>()
            .HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId);

            modelBuilder.Entity<Role>().HasIndex(r => r.RoleName).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryId).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.ProductId).IsUnique();

            modelBuilder.Entity<Category>(e =>
            {
                e.HasKey(c => c.CategoryId);
            });

            modelBuilder.Entity<Product>(e =>
            {
                e.HasKey(p => p.ProductId);
                e.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Cart>(e =>
            {
                e.HasKey(c => c.CartId);
                e.HasIndex(c => c.UserId).IsUnique();   // 1 cart per user
                e.HasOne(c => c.User)
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CartItem>(e =>
            {
                e.HasKey(ci => ci.CartItemId);
                e.HasOne(ci => ci.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);   // don't cascade delete cart when product removed

                // Same product + size + color combo merged
                e.HasIndex(ci => new { ci.CartId, ci.ProductId, ci.Size, ci.Color });
            });
         modelBuilder.Entity<Address>(e =>
        {
            e.HasKey(a => a.AddressId);
            e.HasOne(a => a.User)
            .WithMany(u => u.Addresses)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(a => new { a.UserId, a.IsDefault });
        });   
        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(o => o.OrderId);
            e.HasIndex(o => o.OrderNumber).IsUnique();
            e.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.HasKey(oi => oi.OrderItemId);
            e.HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<PaymentAttempt>(e =>
        {
            e.HasKey(pa => pa.PaymentAttemptId);
            e.HasOne(pa => pa.Order)
            .WithMany(o => o.PaymentAttemptLog)
            .HasForeignKey(pa => pa.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(pa => pa.OrderId);
            e.HasIndex(pa => pa.RazorpayPaymentId);
        });
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email)
                .IsUnique()
                .HasFilter("`Email` IS NOT NULL"); 

            e.HasIndex(u => u.Phone)
                .IsUnique()
                .HasFilter("`Phone` IS NOT NULL");

            e.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId);
        });
        modelBuilder.Entity<OtpLog>(e =>
        {
            e.HasKey(o => o.OtpLogId);
            e.HasIndex(o => o.Phone);
            e.HasIndex(o => o.ExpiresAt);
        });
        modelBuilder.Entity<Announcement>(e =>
        {
            e.HasKey(a => a.AnnouncementId);
            e.HasIndex(a => a.DisplayOrder);
            e.HasIndex(a => a.IsActive);
        });
        modelBuilder.Entity<HomeBanner>(e =>
        {
            e.HasKey(b => b.Id);
            e.HasIndex(b => b.Position);
            e.HasIndex(b => b.IsActive);
        });
        modelBuilder.Entity<InstagramAd>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.DisplayOrder);
            e.HasIndex(x => x.IsActive);
        });
    }
}