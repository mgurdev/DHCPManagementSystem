using Domain.ValueObjects;

namespace Domain.Entities
{
    /// <summary>
    /// DhcpServer Entity - Uzak Windows DHCP sunucularını temsil eder
    /// Bu entity, birden fazla uzak DHCP sunucusunu yönetmek için kullanılır.
    /// Her sunucu için bağlantı bilgileri ve durum bilgisi tutar.
    /// </summary>
    public class DhcpServer
    {
        /// <summary>
        /// Sunucu benzersiz kimliği (Primary Key)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Sunucu adı (örn: "DHCP-Server-01")
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Sunucu IP adresi (ValueObject ile tip güvenli)
        /// </summary>
        public IPAddress ServerIP { get; set; } = null!;

        /// <summary>
        /// Sunucu açıklaması
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Bağlantı türü (PowerShell, WMI, API)
        /// </summary>
        public string ConnectionType { get; set; } = "PowerShell";

        /// <summary>
        /// Sunucu durumu (Online, Offline, Error)
        /// </summary>
        public string Status { get; set; } = "Offline";

        /// <summary>
        /// Son bağlantı testi zamanı
        /// </summary>
        public DateTime? LastChecked { get; set; }

        /// <summary>
        /// Oluşturulma tarihi
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Güncellenme tarihi
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Bu sunucuya ait scope'lar (Navigation Property)
        /// </summary>
        public virtual ICollection<Scope> Scopes { get; set; } = new List<Scope>();
    }
}
