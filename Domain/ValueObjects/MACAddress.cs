using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    /// <summary>
    /// MAC Address ValueObject - MAC adreslerini tip güvenli şekilde yönetir
    /// Bu sınıf, MAC adreslerinin doğru formatta olmasını garanti eder ve
    /// string yerine güçlü tipli bir yapı sağlar.
    /// </summary>
    public class MACAddress : ValueObject
    {
        /// <summary>
        /// MAC adresinin string değeri (immutable, normalize edilmiş format)
        /// </summary>
        public string Value { get; private set; }

        /// <summary>
        /// Private constructor - sadece Create factory method'u kullanılabilir
        /// Bu, ValueObject'in immutable olmasını garanti eder
        /// </summary>
        private MACAddress(string value)
        {
            if (!IsValidMACAddress(value))
                throw new ArgumentException($"Geçersiz MAC adresi formatı: {value}");
            
            Value = NormalizeFormat(value);
        }

        /// <summary>
        /// MACAddress oluşturmak için factory method
        /// Geçersiz MAC adresleri için ArgumentException fırlatır
        /// </summary>
        /// <param name="value">MAC adresi string'i (örn: "00:11:22:33:44:55" veya "00-11-22-33-44-55")</param>
        /// <returns>Geçerli MACAddress ValueObject</returns>
        /// <exception cref="ArgumentException">Geçersiz MAC formatı için</exception>
        public static MACAddress Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("MAC adresi boş olamaz");
                
            return new MACAddress(value);
        }

        /// <summary>
        /// MACAddress'i string'e implicit dönüştürme
        /// Bu sayede MACAddress objesi string olarak kullanılabilir
        /// </summary>
        public static implicit operator string(MACAddress mac) => mac?.Value ?? string.Empty;

        /// <summary>
        /// MAC adresinin geçerli olup olmadığını kontrol eder
        /// Regex ile MAC adresi formatını doğrular
        /// Kabul edilen formatlar: XX:XX:XX:XX:XX:XX veya XX-XX-XX-XX-XX-XX
        /// </summary>
        /// <param name="mac">Kontrol edilecek MAC adresi</param>
        /// <returns>Geçerli ise true, değilse false</returns>
        private static bool IsValidMACAddress(string mac)
        {
            // MAC adresi regex pattern'i
            // 6 çift hexadecimal karakter, : veya - ile ayrılmış
            var regex = new Regex(@"^[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}$");
            return regex.IsMatch(mac);
        }

        /// <summary>
        /// MAC adresini standart formata normalize eder
        /// Tüm MAC adresleri XX:XX:XX:XX:XX:XX formatına dönüştürülür
        /// </summary>
        /// <param name="mac">Normalize edilecek MAC adresi</param>
        /// <returns>Standart formatta MAC adresi</returns>
        private static string NormalizeFormat(string mac)
        {
            // Önce - karakterlerini : ile değiştir, sonra büyük harfe çevir
            return mac.Replace("-", ":").ToUpperInvariant();
        }

        /// <summary>
        /// ValueObject eşitlik karşılaştırması için bileşenleri döndürür
        /// MAC adresleri için sadece Value property'si karşılaştırılır
        /// </summary>
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        /// <summary>
        /// MACAddress'i string olarak döndürür
        /// </summary>
        public override string ToString() => Value;
    }
}
