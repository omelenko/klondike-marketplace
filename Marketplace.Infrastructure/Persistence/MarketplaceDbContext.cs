using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence;

public class MarketplaceDbContext : DbContext
{
    public MarketplaceDbContext(DbContextOptions<MarketplaceDbContext> options)
        : base(options) { }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Chat> Chats { get; set; }
    public DbSet<CompanyFinance> CompanyFinances { get; set; }
    public DbSet<CompanySchedule> CompanySchedules { get; set; }
    public DbSet<CompanyUser> CompanyUsers { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<Log> Logs { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderCoupon> OrderCoupons { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderNote> OrderNotes { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<SellerRequest> SellerRequests { get; set; }
    public DbSet<Setting> Settings { get; set; }
    public DbSet<ShippingMethod> ShippingMethods { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<WishlistItem> WishlistItems { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MarketplaceDbContext).Assembly);
    }
}
