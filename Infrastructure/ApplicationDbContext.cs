using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Domain.ValueObjects;

namespace Infrastructure
{
    /// <summary>
    /// ApplicationDbContext - EF Core DbContext sınıfı
    /// Bu sınıf, veritabanı tablolarını ve ilişkilerini yönetir.
    /// ValueObject'ler için özel conversion'lar yapılandırılır.
    /// </summary>
    public class ApplicationDbContext : DbContext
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

            base.OnModelCreating(modelBuilder);
        }
    }
}
