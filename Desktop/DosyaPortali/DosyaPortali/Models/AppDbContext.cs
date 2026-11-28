using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<AppUser> AppUsers => Set<AppUser>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<FileItem> FileItems => Set<FileItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<FileItem>()
                .HasOne(f => f.Category)
                .WithMany()
                .HasForeignKey(f => f.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FileItem>()
                .HasOne(f => f.AppUser)
                .WithMany()
                .HasForeignKey(f => f.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AppUser>().HasData(new AppUser
            {
                Id = 1,
                FullName = "Sistem Yöneticisi",
                Email = "admin@portal.com",
                PasswordHash = AppUser.HashPassword("Admin123!"),
                Role = "Admin"
            });

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Belgeler", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new Category { Id = 2, Name = "Resimler", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new Category { Id = 3, Name = "Videolar", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) }
            );
        }
    }
}