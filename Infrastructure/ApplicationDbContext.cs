using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.Entities;

namespace Infrastructure
{
    /// <summary>
    /// ApplicationDbContext - EF Core DbContext sınıfı
    /// Bu sınıf, veritabanı tablolarını ve ilişkilerini yönetir.
    /// ValueObject'ler için özel conversion'lar yapılandırılır.
    /// ASP.NET Identity entegrasyonu ile kullanıcı yönetimi sağlar.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        /// <summary>
        /// Constructor - DbContextOptions alır
        /// </summary>
        /// <param name="options">EF Core yapılandırma seçenekleri</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// DhcpServer tablosu - Uzak DHCP sunucuları
        /// </summary>
        public DbSet<DhcpServer> DhcpServers { get; set; } = null!;

        /// <summary>
        /// Scope tablosu - DHCP scope'ları
        /// </summary>
        public DbSet<Scope> Scopes { get; set; } = null!;

        /// <summary>
        /// Lease tablosu - DHCP lease'leri (IP kiralamaları)
        /// </summary>
        public DbSet<Lease> Leases { get; set; } = null!;

        /// <summary>
        /// Reservation tablosu - DHCP rezervasyonları
        /// </summary>
        public DbSet<Reservation> Reservations { get; set; } = null!;

        /// <summary>
        /// Model yapılandırması - ValueObject conversions ve ilişkiler
        /// </summary>
        /// <param name="modelBuilder">EF Core model builder</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // DhcpServer entity yapılandırması
            modelBuilder.Entity<DhcpServer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                    
                entity.Property(e => e.ServerIP)
                    .HasConversion(
                        ip => ip.Value,
                        value => IPAddress.Create(value)
                    )
                    .HasMaxLength(45);
                    
                entity.Property(e => e.Description)
                    .HasMaxLength(500);
                    
                entity.Property(e => e.ConnectionType)
                    .IsRequired()
                    .HasMaxLength(50);
                    
                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(20);
                    
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Scope entity yapılandırması
            modelBuilder.Entity<Scope>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                    
                entity.Property(e => e.Subnet)
                    .IsRequired()
                    .HasMaxLength(50);
                    
                entity.Property(e => e.RangeStart)
                    .HasConversion(
                        ip => ip.Value,
                        value => IPAddress.Create(value)
                    )
                    .HasMaxLength(45);
                    
                entity.Property(e => e.RangeEnd)
                    .HasConversion(
                        ip => ip.Value,
                        value => IPAddress.Create(value)
                    )
                    .HasMaxLength(45);
                    
                entity.Property(e => e.Description)
                    .HasMaxLength(500);
                    
                entity.Property(e => e.Options)
                    .HasMaxLength(2000);
                    
                // Foreign Key ilişkisi
                entity.HasOne(e => e.Server)
                    .WithMany(s => s.Scopes)
                    .HasForeignKey(e => e.ServerId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasIndex(e => new { e.ServerId, e.Name }).IsUnique();
            });

            // Lease entity yapılandırması
            modelBuilder.Entity<Lease>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                entity.Property(e => e.IPAddress)
                    .HasConversion(
                        ip => ip.Value,
                        value => IPAddress.Create(value)
                    )
                    .HasMaxLength(45);
                    
                entity.Property(e => e.MACAddress)
                    .HasConversion(
                        mac => mac.Value,
                        value => MACAddress.Create(value)
                    )
                    .HasMaxLength(17);
                    
                entity.Property(e => e.Hostname)
                    .HasMaxLength(100);
                    
                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(20);
                    
                // Foreign Key ilişkisi
                entity.HasOne(e => e.Scope)
                    .WithMany(s => s.Leases)
                    .HasForeignKey(e => e.ScopeId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasIndex(e => new { e.ScopeId, e.IPAddress }).IsUnique();
            });

            // Reservation entity yapılandırması
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                entity.Property(e => e.IPAddress)
                    .HasConversion(
                        ip => ip.Value,
                        value => IPAddress.Create(value)
                    )
                    .HasMaxLength(45);
                    
                entity.Property(e => e.MACAddress)
                    .HasConversion(
                        mac => mac.Value,
                        value => MACAddress.Create(value)
                    )
                    .HasMaxLength(17);
                    
                entity.Property(e => e.HostName)
                    .HasMaxLength(100);
                    
                entity.Property(e => e.Description)
                    .HasMaxLength(500);
                    
                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(100);
                    
                // Foreign Key ilişkisi
                entity.HasOne(e => e.Scope)
                    .WithMany(s => s.Reservations)
                    .HasForeignKey(e => e.ScopeId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasIndex(e => new { e.ScopeId, e.IPAddress }).IsUnique();
                entity.HasIndex(e => new { e.ScopeId, e.MACAddress }).IsUnique();
            });

            // ÖNCE base.OnModelCreating çağrılmalı (Identity tablolarını oluşturur)
            base.OnModelCreating(modelBuilder);
            
            // SONRA Identity tablolarının isimlerini özelleştir
            ConfigureIdentityTableNames(modelBuilder);
        }

        /// <summary>
        /// Identity tablolarının isimlerini özelleştirir
        /// AspNet prefix'ini kaldırır ve daha anlamlı isimler verir
        /// </summary>
        /// <param name="modelBuilder">Model builder</param>
        private static void ConfigureIdentityTableNames(ModelBuilder modelBuilder)
        {
            // AspNetUsers -> Users
            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.ToTable("Users");
                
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

            // AspNetRoles -> Roles
            modelBuilder.Entity<IdentityRole>(entity =>
            {
                entity.ToTable("Roles");
                
                // Rol adı için unique index
                entity.HasIndex(e => e.Name).IsUnique();
                
                // String alanlar için uzunluk sınırları
                entity.Property(e => e.Name)
                    .HasMaxLength(256);

                entity.Property(e => e.NormalizedName)
                    .HasMaxLength(256);
            });

            // AspNetUserRoles -> UserRoles
            modelBuilder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("UserRoles");
                
                // Composite primary key
                entity.HasKey(e => new { e.UserId, e.RoleId });
            });

            // AspNetUserClaims -> UserClaims
            modelBuilder.Entity<IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("UserClaims");
                
                // String alanlar için uzunluk sınırları
                entity.Property(e => e.ClaimType)
                    .HasMaxLength(256);

                entity.Property(e => e.ClaimValue)
                    .HasMaxLength(1000);
            });

            // AspNetUserLogins -> UserLogins
            modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("UserLogins");
                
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

            // AspNetUserTokens -> UserTokens
            modelBuilder.Entity<IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("UserTokens");
                
                // Composite primary key
                entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });
                
                // String alanlar için uzunluk sınırları
                entity.Property(e => e.LoginProvider)
                    .HasMaxLength(128);

                entity.Property(e => e.Name)
                    .HasMaxLength(128);
            });

            // AspNetRoleClaims -> RoleClaims
            modelBuilder.Entity<IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("RoleClaims");
                
                // String alanlar için uzunluk sınırları
                entity.Property(e => e.ClaimType)
                    .HasMaxLength(256);

                entity.Property(e => e.ClaimValue)
                    .HasMaxLength(1000);
            });
        }
    }
}
