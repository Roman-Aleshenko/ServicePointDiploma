using Microsoft.EntityFrameworkCore;
using ServicePoint.Data.Entities;

public class ApplicationDbContext : DbContext
{
    public DbSet<UserAccount> UserAccounts { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<VerificationCode> VerificationCodes { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; } 
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Performer> Performers { get; set; } 
    public DbSet<WorkSchedule> WorkSchedules { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Business> Businesses { get; set; }
    public DbSet<BusinessPerformer> BusinessPerformers { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    public DbSet<BusinessInvitation> BusinessInvitations { get; set; }
    public DbSet<Favorite> Favorites { get; set; }



    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // 1–1 User ↔ Performer
        // =========================
        modelBuilder.Entity<UserAccount>()
            .HasOne(u => u.PerformerProfile)
            .WithOne(p => p.User)
            .HasForeignKey<Performer>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // Review: User → Performer
        // =========================
        modelBuilder.Entity<Review>()
            .HasOne(r => r.FromUser)
            .WithMany(u => u.ReviewsGiven)
            .HasForeignKey(r => r.FromUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.ToPerformer)
            .WithMany(p => p.ReviewsReceived)
            .HasForeignKey(r => r.ToPerformerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Service)
            .WithMany()
            .HasForeignKey(r => r.ServiceId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        // =========================
        // Service → Performer
        // =========================
        modelBuilder.Entity<Service>()
            .HasOne(s => s.Performer)
            .WithMany(p => p.Services)
            .HasForeignKey(s => s.PerformerId);

        // =========================
        // OrderItem
        // =========================
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Service)
            .WithMany()
            .HasForeignKey(oi => oi.ServiceId);

        // =========================
        // WorkSchedule
        // =========================
        modelBuilder.Entity<WorkSchedule>()
            .HasOne(ws => ws.Performer)
            .WithMany()
            .HasForeignKey(ws => ws.PerformerId);

        modelBuilder.Entity<Service>()
            .HasOne(s => s.Category)
            .WithMany(c => c.Services)
            .HasForeignKey(s => s.CategoryId);
    }

    public static async Task SeedCategoriesAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync()) return;

        var categories = new List<Category>
    {
        new Category { Name = "Красота и уход" },
        new Category { Name = "Ремонт и отделка" },
        new Category { Name = "IT и техника" },
        new Category { Name = "Обучение и репетиторы" },
        new Category { Name = "Клининг и уборка" },
        new Category { Name = "Сантехника и электрика" },
        new Category { Name = "Фото и видео съёмка" },
        new Category { Name = "Доставка и грузоперевозки" },
        new Category { Name = "Спорт и здоровье" },
        new Category { Name = "Праздники и мероприятия" }
    };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();
    }
}