using Domain.ValueObjects;

namespace Domain.Entities
{
    /// <summary>
    /// Lease Entity - DHCP lease'lerini (IP kiralama) temsil eder
    /// Bu entity, uzak DHCP sunucularından okunan aktif IP kiralamalarını saklar.
    /// Lease'ler geçicidir ve belirli bir süre sonra sona erer.
    /// </summary>
    public class Lease
    {
        /// <summary>
        /// Lease benzersiz kimliği (Primary Key)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Hangi scope'a ait (Foreign Key)
        /// </summary>
        public int ScopeId { get; set; }

        /// <summary>
        /// Kiralanan IP adresi (ValueObject ile tip güvenli)
        /// </summary>
        public IPAddress IPAddress { get; set; } = null!;

        /// <summary>
        /// Kiralayan cihazın MAC adresi (ValueObject ile tip güvenli)
        /// </summary>
        public MACAddress MACAddress { get; set; } = null!;

        /// <summary>
        /// Lease durumu (Active, Expired, Released)
        /// </summary>
        public string Status { get; set; } = "Active";

        /// <summary>
        /// Cihaz hostname'i
        /// </summary>
        public string? Hostname { get; set; }

        /// <summary>
        /// Bu IP rezerve edilmiş mi?
        /// </summary>
        public bool IsReserved { get; set; } = false;

        /// <summary>
        /// Lease başlangıç zamanı
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// Lease bitiş zamanı
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// Son güncellenme zamanı
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Bu lease'in ait olduğu scope (Navigation Property)
        /// </summary>
        public virtual Scope Scope { get; set; } = null!;
    }
}
