using System;
using System.Collections.Generic;
using System.Net;

namespace Domain.ValueObjects
{
    /// <summary>
    /// IP Address ValueObject - IPv4 adreslerini tip güvenli şekilde yönetir
    /// Bu sınıf, IP adreslerinin doğru formatta olmasını garanti eder ve
    /// string yerine güçlü tipli bir yapı sağlar.
    /// </summary>
    public class IPAddress : ValueObject
    {
        /// <summary>
        /// IP adresinin string değeri (immutable)
        /// </summary>
        public string Value { get; private set; }

        /// <summary>
        /// Private constructor - sadece Create factory method'u kullanılabilir
        /// Bu, ValueObject'in immutable olmasını garanti eder
        /// </summary>
        private IPAddress(string value)
        {
            if (!IsValidIPAddress(value))
                throw new ArgumentException($"Geçersiz IP adresi formatı: {value}");
            
            Value = value;
        }

        /// <summary>
        /// IPAddress oluşturmak için factory method
        /// Geçersiz IP adresleri için ArgumentException fırlatır
        /// </summary>
        /// <param name="value">IP adresi string'i (örn: "192.168.1.1")</param>
        /// <returns>Geçerli IPAddress ValueObject</returns>
        /// <exception cref="ArgumentException">Geçersiz IP formatı için</exception>
        public static IPAddress Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("IP adresi boş olamaz");
                
            return new IPAddress(value);
        }

        /// <summary>
        /// IPAddress'i string'e implicit dönüştürme
        /// Bu sayede IPAddress objesi string olarak kullanılabilir
        /// </summary>
        public static implicit operator string(IPAddress ip) => ip?.Value ?? string.Empty;

        /// <summary>
        /// IP adresinin geçerli olup olmadığını kontrol eder
        /// .NET'in System.Net.IPAddress.TryParse metodunu kullanır
        /// </summary>
        /// <param name="ip">Kontrol edilecek IP adresi</param>
        /// <returns>Geçerli ise true, değilse false</returns>
        private static bool IsValidIPAddress(string ip)
        {
            return System.Net.IPAddress.TryParse(ip, out _);
        }

        /// <summary>
        /// ValueObject eşitlik karşılaştırması için bileşenleri döndürür
        /// IP adresleri için sadece Value property'si karşılaştırılır
        /// </summary>
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        /// <summary>
        /// IPAddress'i string olarak döndürür
        /// </summary>
        public override string ToString() => Value;
    }
}
