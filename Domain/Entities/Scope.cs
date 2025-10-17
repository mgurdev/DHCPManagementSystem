using Domain.ValueObjects;

namespace Domain.Entities
{
    /// <summary>
    /// Scope Entity - DHCP scope'larını temsil eder
    /// Her scope, belirli bir IP aralığını ve DHCP ayarlarını içerir.
    /// Uzak DHCP sunucularından senkronize edilen verileri saklar.
    /// </summary>
    public class Scope
    {
        /// <summary>
        /// Scope benzersiz kimliği (Primary Key)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Hangi uzak DHCP sunucusuna ait (Foreign Key)
        /// </summary>
        public int ServerId { get; set; }

        /// <summary>
        /// Scope adı (örn: "192.168.1.0")
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Subnet adresi (örn: "192.168.1.0/24")
        /// </summary>
        public string Subnet { get; set; } = string.Empty;

        /// <summary>
        /// IP aralığı başlangıcı (ValueObject ile tip güvenli)
        /// </summary>
        public IPAddress RangeStart { get; set; } = null!;

        /// <summary>
        /// IP aralığı bitişi (ValueObject ile tip güvenli)
        /// </summary>
        public IPAddress RangeEnd { get; set; } = null!;

        /// <summary>
        /// Scope açıklaması
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Scope aktif mi?
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// DHCP seçenekleri (JSON format)
        /// </summary>
        public string? Options { get; set; }

        /// <summary>
        /// Oluşturulma tarihi
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Güncellenme tarihi
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Bu scope'a ait uzak DHCP sunucusu (Navigation Property)
        /// </summary>
        public virtual DhcpServer Server { get; set; } = null!;

        /// <summary>
        /// Bu scope'a ait lease'ler (Navigation Property)
        /// </summary>
        public virtual ICollection<Lease> Leases { get; set; } = new List<Lease>();

        /// <summary>
        /// Bu scope'a ait rezervasyonlar (Navigation Property)
        /// </summary>
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
