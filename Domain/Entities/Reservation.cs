using Domain.ValueObjects;

namespace Domain.Entities
{
    /// <summary>
    /// Reservation Entity - DHCP rezervasyonlarını temsil eder
    /// Bu entity, belirli IP adreslerinin belirli MAC adresleri için rezerve edilmesini sağlar.
    /// Rezervasyonlar kalıcıdır ve scope silinene kadar devam eder.
    /// </summary>
    public class Reservation
    {
        /// <summary>
        /// Rezervasyon benzersiz kimliği (Primary Key)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Hangi scope'a ait (Foreign Key)
        /// </summary>
        public int ScopeId { get; set; }

        /// <summary>
        /// Rezerve edilen IP adresi (ValueObject ile tip güvenli)
        /// </summary>
        public IPAddress IPAddress { get; set; } = null!;

        /// <summary>
        /// Rezerve edilen MAC adresi (ValueObject ile tip güvenli)
        /// </summary>
        public MACAddress MACAddress { get; set; } = null!;

        /// <summary>
        /// Cihaz hostname'i
        /// </summary>
        public string? HostName { get; set; }

        /// <summary>
        /// Rezervasyon açıklaması
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Rezervasyonu oluşturan kullanıcı ID'si
        /// </summary>
        public string CreatedBy { get; set; } = string.Empty;

        /// <summary>
        /// Oluşturulma tarihi
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Güncellenme tarihi
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Bu rezervasyonun ait olduğu scope (Navigation Property)
        /// </summary>
        public virtual Scope Scope { get; set; } = null!;
    }
}
