using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Models
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<FileItem> FileItems => Set<FileItem>();

        public DbSet<UserFile> UserFiles => Set<UserFile>();
        public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
        public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            modelBuilder.Entity<UserFile>()
                .HasIndex(u => new { u.FileItemId, u.AppUserId })
                .IsUnique();

            modelBuilder.Entity<SiteSetting>().HasData(
                new SiteSetting { Id = 1, StorageLimitMb = 200, MaxFileSizeMb = 20, BlockedExtensions = ".exe,.bat,.cmd,.msi,.ps1,.vbs" }
            );

            modelBuilder.Entity<AppRole>().HasData(
                new AppRole { Id = 1, Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "rol-admin" },
                new AppRole { Id = 2, Name = "User", NormalizedName = "USER", ConcurrencyStamp = "rol-user" }
            );

            modelBuilder.Entity<AppUser>().HasData(new AppUser
            {
                Id = 1,
                FullName = "Sistem Yöneticisi",
                UserName = "admin@portal.com",
                NormalizedUserName = "ADMIN@PORTAL.COM",
                Email = "admin@portal.com",
                NormalizedEmail = "ADMIN@PORTAL.COM",
                PasswordHash = "AQAAAAIAAYagAAAAEFXIZNXY+8ruio4SyGoyBtnWFbtvm95FPj4OQbxiRjTrOr9W5b/SiPD+5Tc8gdUQTg==",
                SecurityStamp = "admin-guvenlik",
                ConcurrencyStamp = "admin-surum"
            });

            modelBuilder.Entity<IdentityUserRole<int>>().HasData(
                new IdentityUserRole<int> { UserId = 1, RoleId = 1 }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Belgeler", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new Category { Id = 2, Name = "Resimler", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new Category { Id = 3, Name = "Videolar", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) }
            );
        }
    }
}