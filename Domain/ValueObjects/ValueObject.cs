using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.ValueObjects
{
    /// <summary>
    /// ValueObject base class - Domain-driven design pattern for immutable value objects
    /// Bu sınıf, IP adresi ve MAC adresi gibi değer nesnelerinin temel davranışlarını sağlar.
    /// ValueObject'ler değiştirilemez (immutable) ve eşitlik karşılaştırması değer bazlıdır.
    /// </summary>
    public abstract class ValueObject
    {
        /// <summary>
        /// Alt sınıfların eşitlik karşılaştırması için kullanacağı bileşenleri döndürür
        /// Her ValueObject, kendi eşitlik bileşenlerini tanımlamalıdır
        /// </summary>
        protected abstract IEnumerable<object> GetEqualityComponents();

        /// <summary>
        /// İki ValueObject'in eşit olup olmadığını kontrol eder
        /// Değer bazlı karşılaştırma yapar (referans değil)
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            var other = (ValueObject)obj;
            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        /// <summary>
        /// ValueObject için hash code üretir
        /// Eşitlik karşılaştırması ile tutarlı olmalıdır
        /// </summary>
        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Select(x => x?.GetHashCode() ?? 0)
                .Aggregate((x, y) => x ^ y);
        }

        /// <summary>
        /// Eşitlik operatörü - iki ValueObject aynı değere sahip mi?
        /// </summary>
        public static bool operator ==(ValueObject a, ValueObject b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return a.Equals(b);
        }

        /// <summary>
        /// Eşitsizlik operatörü - iki ValueObject farklı değere sahip mi?
        /// </summary>
        public static bool operator !=(ValueObject a, ValueObject b) => !(a == b);
    }
}
