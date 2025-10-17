using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Entities
{
    /// <summary>
    /// AppUser Entity - ASP.NET Identity kullanıcı modeli
    /// IdentityUser'dan türeyen özel kullanıcı sınıfı.
    /// DHCP Management sistemi için gerekli ek alanları içerir.
    /// </summary>
    public class AppUser : IdentityUser
    {
        /// <summary>
        /// Kullanıcının adı
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Kullanıcının soyadı
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Kullanıcının tam adı (FirstName + LastName)
        /// </summary>
        public string FullName => $"{FirstName} {LastName}".Trim();

        /// <summary>
        /// Kullanıcının departmanı
        /// </summary>
        public string? Department { get; set; }

        /// <summary>
        /// Kullanıcının pozisyonu
        /// </summary>
        public string? Position { get; set; }

        /// <summary>
        /// Kullanıcının telefon numarası (IdentityUser'dan override)
        /// </summary>
        public override string? PhoneNumber { get; set; }

        /// <summary>
        /// Kullanıcının ofis lokasyonu
        /// </summary>
        public string? OfficeLocation { get; set; }

        /// <summary>
        /// Kullanıcının son giriş tarihi
        /// </summary>
        public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// Kullanıcının hesabının aktif olup olmadığı
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Kullanıcının hesabının kilitli olup olmadığı
        /// </summary>
        public bool IsLocked { get; set; } = false;

        /// <summary>
        /// Kullanıcının hesap kilitlenme tarihi
        /// </summary>
        public DateTime? LockoutEndDate { get; set; }

        /// <summary>
        /// Kullanıcının hesap oluşturulma tarihi
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Kullanıcının son güncellenme tarihi
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Kullanıcının oluşturan kişi ID'si
        /// </summary>
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Kullanıcının güncelleyen kişi ID'si
        /// </summary>
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// Kullanıcının profil fotoğrafı URL'si
        /// </summary>
        public string? ProfileImageUrl { get; set; }

        /// <summary>
        /// Kullanıcının tercih ettiği dil
        /// </summary>
        public string PreferredLanguage { get; set; } = "tr-TR";

        /// <summary>
        /// Kullanıcının tercih ettiği saat dilimi
        /// </summary>
        public string TimeZone { get; set; } = "Turkey Standard Time";

        /// <summary>
        /// Kullanıcının e-posta bildirimlerini alıp almadığı
        /// </summary>
        public bool EmailNotificationsEnabled { get; set; } = true;

        /// <summary>
        /// Kullanıcının SMS bildirimlerini alıp almadığı
        /// </summary>
        public bool SmsNotificationsEnabled { get; set; } = false;

        /// <summary>
        /// Kullanıcının iki faktörlü kimlik doğrulama durumu (IdentityUser'dan override)
        /// </summary>
        public override bool TwoFactorEnabled { get; set; } = false;

        /// <summary>
        /// Kullanıcının hesap onay durumu (IdentityUser'dan override)
        /// </summary>
        public override bool EmailConfirmed { get; set; } = false;

        /// <summary>
        /// Kullanıcının telefon numarası onay durumu (IdentityUser'dan override)
        /// </summary>
        public override bool PhoneNumberConfirmed { get; set; } = false;

        /// <summary>
        /// Kullanıcının hesap kilitlenme sayacı (IdentityUser'dan override)
        /// </summary>
        public override int AccessFailedCount { get; set; } = 0;

        /// <summary>
        /// Kullanıcının son şifre değiştirme tarihi
        /// </summary>
        public DateTime? LastPasswordChangeDate { get; set; }

        /// <summary>
        /// Kullanıcının son şifre sıfırlama tarihi
        /// </summary>
        public DateTime? LastPasswordResetDate { get; set; }

        /// <summary>
        /// Kullanıcının hesap silinme tarihi (soft delete için)
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        /// <summary>
        /// Kullanıcının hesabının silinip silinmediği (soft delete)
        /// </summary>
        public bool IsDeleted => DeletedAt.HasValue;

        /// <summary>
        /// Kullanıcının hesabını sil (soft delete)
        /// </summary>
        public void Delete()
        {
            DeletedAt = DateTime.UtcNow;
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Kullanıcının hesabını geri yükle (soft delete'den)
        /// </summary>
        public void Restore()
        {
            DeletedAt = null;
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Kullanıcının hesabını kilitle
        /// </summary>
        /// <param name="lockoutEnd">Kilit bitiş tarihi</param>
        public void LockAccount(DateTime? lockoutEnd = null)
        {
            IsLocked = true;
            LockoutEndDate = lockoutEnd ?? DateTime.UtcNow.AddMinutes(30);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Kullanıcının hesabının kilidini aç
        /// </summary>
        public void UnlockAccount()
        {
            IsLocked = false;
            LockoutEndDate = null;
            AccessFailedCount = 0;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Kullanıcının başarısız giriş sayısını artır
        /// </summary>
        public void IncrementFailedLoginAttempts()
        {
            AccessFailedCount++;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Kullanıcının başarısız giriş sayısını sıfırla
        /// </summary>
        public void ResetFailedLoginAttempts()
        {
            AccessFailedCount = 0;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
