using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Entities;

namespace Infrastructure.Identity
{
    /// <summary>
    /// IdentityConfig - ASP.NET Identity yapılandırma sınıfı
    /// Identity servislerini ve güvenlik ayarlarını yapılandırır.
    /// Kullanıcı yönetimi, rol yönetimi ve kimlik doğrulama ayarları içerir.
    /// </summary>
    public static class IdentityConfig
    {
        /// <summary>
        /// Identity servislerini DI container'a ekler
        /// Bu metod Presentation.API'de çağrılacak
        /// </summary>
        /// <param name="services">Service collection</param>
        /// <returns>Service collection</returns>
        public static IServiceCollection AddIdentityServices(this IServiceCollection services)
        {
            // Bu metod Presentation.API'de implement edilecek
            // Infrastructure katmanında sadece model yapılandırması yapılır
            return services;
        }

        /// <summary>
        /// Identity rollerini oluşturur
        /// </summary>
        /// <param name="serviceProvider">Service provider</param>
        /// <returns>Task</returns>
        public static async Task CreateIdentityRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();

            // Rolleri tanımla
            var roles = new[]
            {
                "SuperAdmin",    // Sistem yöneticisi - tüm yetkiler
                "Admin",         // Yönetici - DHCP sunucuları yönetimi
                "Manager",       // Müdür - scope ve rezervasyon yönetimi
                "Operator",      // Operatör - lease görüntüleme ve temel işlemler
                "Viewer"         // Görüntüleyici - sadece okuma yetkisi
            };

            // Rolleri oluştur
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Varsayılan admin kullanıcısını oluştur
            await CreateDefaultAdminUserAsync(userManager);
        }

        /// <summary>
        /// Varsayılan admin kullanıcısını oluşturur
        /// </summary>
        /// <param name="userManager">User manager</param>
        /// <returns>Task</returns>
        private static async Task CreateDefaultAdminUserAsync(UserManager<AppUser> userManager)
        {
            const string adminEmail = "admin@dhcpmanagement.local";
            const string adminPassword = "Admin123!";

            // Admin kullanıcısı var mı kontrol et
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                // Yeni admin kullanıcısı oluştur
                adminUser = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "System",
                    LastName = "Administrator",
                    Department = "IT",
                    Position = "System Administrator",
                    IsActive = true,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedBy = "System"
                };

                // Kullanıcıyı oluştur
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    // SuperAdmin rolünü ata
                    await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                }
            }
        }

        /// <summary>
        /// Identity tablolarını yapılandırır
        /// </summary>
        /// <param name="modelBuilder">Model builder</param>
        public static void ConfigureIdentityTables(ModelBuilder modelBuilder)
        {
            // AspNetUsers tablosu yapılandırması
            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.ToTable("AspNetUsers");
                
                // Ek alanlar için index'ler
                entity.HasIndex(e => e.FirstName);
                entity.HasIndex(e => e.LastName);
                entity.HasIndex(e => e.Department);
                entity.HasIndex(e => e.IsActive);
                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => e.DeletedAt);

                // String alanlar için uzunluk sınırları
                entity.Property(e => e.FirstName)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.LastName)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Department)
                    .HasMaxLength(100);

                entity.Property(e => e.Position)
                    .HasMaxLength(100);

                entity.Property(e => e.OfficeLocation)
                    .HasMaxLength(200);

                entity.Property(e => e.ProfileImageUrl)
                    .HasMaxLength(500);

                entity.Property(e => e.PreferredLanguage)
                    .HasMaxLength(10)
                    .HasDefaultValue("tr-TR");

                entity.Property(e => e.TimeZone)
                    .HasMaxLength(50)
                    .HasDefaultValue("Turkey Standard Time");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(450);

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(450);
            });

            // AspNetRoles tablosu yapılandırması
            modelBuilder.Entity<IdentityRole>(entity =>
            {
                entity.ToTable("AspNetRoles");
                
                // Rol adı için unique index
                entity.HasIndex(e => e.Name).IsUnique();
                
                // String alanlar için uzunluk sınırları
                entity.Property(e => e.Name)
                    .HasMaxLength(256);

                entity.Property(e => e.NormalizedName)
                    .HasMaxLength(256);
            });

            // AspNetUserRoles tablosu yapılandırması
            modelBuilder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("AspNetUserRoles");
                
                // Composite primary key
                entity.HasKey(e => new { e.UserId, e.RoleId });
            });

            // AspNetUserClaims tablosu yapılandırması
            modelBuilder.Entity<IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("AspNetUserClaims");
                
                // String alanlar için uzunluk sınırları
                entity.Property(e => e.ClaimType)
                    .HasMaxLength(256);

                entity.Property(e => e.ClaimValue)
                    .HasMaxLength(1000);
            });

            // AspNetUserLogins tablosu yapılandırması
            modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("AspNetUserLogins");
                
                // Composite primary key
                entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });
                
                // String alanlar için uzunluk sınırları
                entity.Property(e => e.LoginProvider)
                    .HasMaxLength(128);

                entity.Property(e => e.ProviderKey)
                    .HasMaxLength(128);

                entity.Property(e => e.ProviderDisplayName)
                    .HasMaxLength(256);
            });

            // AspNetUserTokens tablosu yapılandırması
            modelBuilder.Entity<IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("AspNetUserTokens");
                
                // Composite primary key
                entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });
                
                // String alanlar için uzunluk sınırları
                entity.Property(e => e.LoginProvider)
                    .HasMaxLength(128);

                entity.Property(e => e.Name)
                    .HasMaxLength(128);
            });

            // AspNetRoleClaims tablosu yapılandırması
            modelBuilder.Entity<IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("AspNetRoleClaims");
                
                // String alanlar için uzunluk sınırları
                entity.Property(e => e.ClaimType)
                    .HasMaxLength(256);

                entity.Property(e => e.ClaimValue)
                    .HasMaxLength(1000);
            });
        }
    }
}
