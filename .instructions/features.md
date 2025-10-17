<!-- ARCHITECTURE NOTE: This system manages REMOTE Windows DHCP Servers via API/PowerShell -->

# Features Document

## Core modules

### 1. Identity & Access Management Module
- Kimlik doğrulama (login/logout)
- Rol tabanlı erişim kontrolü (admin, help desk, stajyer vb.)
- Policy-based authorization
- JWT veya cookie tabanlı token yönetimi
- Entegre ASP.NET Identity altyapısı

### 2. DHCP Scope & Access Module
- **Remote Windows DHCP Server integration** via PowerShell/WMI
- **Multi-server support**: Connect to and manage multiple remote DHCP servers
- Automatic synchronization of scope data from remote servers to local database replica
- Scope listeleme, detay ve statü görüntüleme (from remote server cache)
- Kullanıcıya scope bazlı yetki atama (scope-level permissions)
- Scope ekleme/güncelleme/silme (remote server'a yansıtılır)

### 3. Reservation Management Module
- Tekil IP/MAC rezervasyonu ekleme, güncelleme ve silme (release)
- Toplu IP/MAC kaydı (import/export, liste yükleme)
- Boş IP sorgulama ve otomatik atama
- Rezervasyon detaylarının görüntülenmesi

### 4. Search & Lookup Module
- IP veya MAC adresine göre sorgulama
- Scope bazında veya global arama
- Duplicate/çakışma kontrolü (aynı IP/MAC başka scope’ta var mı?)
- Kayıtlı scope ve rezervasyon bilgisinin detaylı listelenmesi

### 5. Log & Audit Module
- Tüm işlemlerin (login, rezervasyon, silme vb.) kaydedilmesi
- Log sorgulama ve filtreleme ekranı
- Log export (CSV, JSON vb.)
- İlgili olaylarda (ör. başarısız login) bildirim ve uyarılar (opsiyonel)

### 6. Admin & User Management Module
- Yeni kullanıcı ekleme, silme ve güncelleme
- Kullanıcıya rol ve scope ataması
- Parola sıfırlama ve değiştirme işlemleri
- Kullanıcı aktivite geçmişini görüntüleme
- Role & permission management

### 7. System Health & Monitoring Module (Opsiyonel)
- DHCP sunucusu ve bağlantı durumu kontrolü
- Veri senkronizasyonu ve hata takibi
- Dashboard/istatistik: toplam scope, IP kullanımı, en aktif kullanıcı, vs.
- Gerçek zamanlı uyarı ve bildirimler

---

## User Flows (Kullanıcı Akışları)

### 1. Login & Yetkilendirme Akışı

**Amaç:** Kullanıcı sisteme güvenli şekilde giriş yapar, yetkisine göre arayüz kişiselleştirilir.

- Kullanıcı → Giriş ekranı (kullanıcı adı + şifre).
- Sistem → Kimlik doğrulama (DB / AD).
- Sistem → Rol & Scope kontrolü (ör: Help Desk sadece atanmış scope’ları görür).
- Kullanıcı → Yetkisine uygun dashboard’a yönlendirilir.

### 2. Yeni Rezervasyon (IP/MAC Kaydı) Akışı

**Amaç:** Kullanıcı yeni cihazı ağa eklemek ister.

- Kullanıcı → Scope listesinden bir scope seçer.
- Kullanıcı → “Yeni Rezervasyon” ekranında IP, MAC, açıklama girer.
- Sistem → Domain validation (IP boş mu? MAC formatı doğru mu?).
- Sistem → DHCP Server API çağrısı → kayıt oluşturulur.
- Sistem → DB’ye yansıtılır + log kaydı tutulur.
- Kullanıcı → “Kayıt başarılı” mesajı görür.

### 3. Toplu Rezervasyon Akışı

**Amaç:** Kullanıcı elindeki MAC/IP listesini tek seferde yükler.

- Kullanıcı → “Toplu Yükleme” ekranında CSV/Excel dosyası seçer.
- Sistem → Dosya parse edilir, her satır doğrulanır.
- Sistem → Hatalı satırlar kullanıcıya rapor edilir.
- Sistem → Geçerli satırlar için DHCP’ye rezervasyon gönderilir.
- Sistem → DB & log kaydı yapılır.
- Kullanıcı → Özet rapor görür (X başarılı, Y hatalı).

### 4. Arama & Sorgulama Akışı

**Amaç:** Kullanıcı bir IP veya MAC’in sistemde olup olmadığını öğrenir.

- Kullanıcı → Arama ekranında IP veya MAC girer.
- Sistem → DB & DHCP sorgusu yapılır.
- Sistem → Sonuç döner: “Kayıtlı / değil”, varsa hangi scope’ta ve detayları.
- Kullanıcı → Kayıt bilgilerini görüntüler.

### 5. Log & Audit Akışı

**Amaç:** Admin yapılan işlemleri kontrol etmek ister.

- Admin → Log ekranını açar.
- Admin → Tarih, kullanıcı veya işlem tipine göre filtre uygular.
- Sistem → Filtreye uygun kayıtları getirir.
- Admin → Kayıtları görüntüler, gerekirse dışa aktarır (CSV/Excel).

### 6. Kullanıcı Yönetimi Akışı (Admin)

**Amaç:** Admin yeni kullanıcı eklemek veya rol atamak ister.

- Admin → “Kullanıcı Yönetimi” ekranına girer.
- Admin → “Yeni Kullanıcı Ekle” der, kullanıcı bilgilerini girer.
- Admin → Rol (Admin/Help Desk/Stajyer) ve scope ataması yapar.
- Sistem → Kullanıcı kaydı DB’ye eklenir.
- Sistem → Log’a “yeni kullanıcı eklendi” kaydı düşer.
- Kullanıcı → İlk girişte şifre belirler.

### 7. System Health & Monitoring Akışı (Opsiyonel)

**Amaç:** Sistem yöneticisi DHCP bağlantı ve sistem sağlığını kontrol eder.

- Admin → Monitoring dashboard’una girer.
- Sistem → DHCP bağlantı durumu, scope istatistikleri (boş IP sayısı, rezervasyonlar) ve sistem loglarını gösterir.
- Kritik durumda → Uyarı bildirimi (ör. DHCP erişilemiyor).

- **Connection Test**: Test-Connection PowerShell cmdlet
- **Service Status**: Get-Service DHCP (remote)
- **Dashboard Indicators**: Real-time WebSocket/SignalR
- **Alert Thresholds**: 
  - Offline > 5 min → Critical Alert
  - Response time > 2s → Warning

### 8. DHCP Server Management Module

- Uzak DHCP sunucularının yönetimi
- Her sunucu için hostname, IP, açıklama, erişim yöntemi gibi alanlar
- Sunucu durum kontrolü (canlı/ulaşılamıyor)
- Sunucuya bağlı scope’ları listeleme
- Sunucu silme sırasında ilişkili scope/rezervasyon kontrolü
- DHCP sunucusu ekleme, güncelleme, silme
- PowerShell/WMI bağlantı testi
- Otomatik veya elle veri senkronizasyonu
- Bağlantı hatası tespiti ve geri bildirim

### 9. System Settings Module (Planlandı)
- Genel Ayarlar: Oturum zaman aşımı (session timeout), tarih/saat formatı ayarları.
- Senkronizasyon Ayarları: Arka planda senkronizasyon aralığı (polling frequency), etkinleştirme/devre dışı bırakma.
- Raporlama: Periyodik E-posta raporlama ayarları (kimlere, ne zaman).
- Audit Log Saklama: Logların veritabanında saklanma süresi (örn: 90 gün).

## 10. Lease Management Module (Kiralama Yönetimi)
- Uzak DHCP sunucularından anlık olarak aktif/geçerli IP kiralamalarını (leases) okuma.
- **ValueObject (IPAddress ve MACAddress)** kullanarak kiralama detaylarını kaydetme.
- Kiralamaların Scope bazında ve Sunucu bazında filtrelenmesi ve listelenmesi.
- Kiralamanın Durumu, Bitiş Süresi, İstemci Adı ve Bağlantılı MAC Adresi gibi bilgileri görüntüleme.
- Kritik Durum Tespiti: Süresi dolmak üzere olan (Expiring Leases) kiralamaların vurgulanması.
- **Future Scope**: Seçili kiralamayı sunucu üzerinden serbest bırakma (Release) yeteneği.
- **Future Scope**: Kiralamaları MAC adresine göre arama ve anlık çakışma kontrolü.

---

**Sonuç**

Bu user flow’lar sayesinde:

- Help Desk / Stajyer → Hızlı rezervasyon, sorgulama, toplu kayıt yapabilir.
- Admin → Kullanıcı, scope ve log yönetimini yapabilir.
- Sistem yöneticisi → Sağlık durumunu takip edip sorunlara hızlı müdahale edebilir.