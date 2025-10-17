<!-- ARCHITECTURE NOTE: This system manages REMOTE Windows DHCP Servers via API/PowerShell -->

**Ideation Document**

**Problem**

Ağ yöneticileri ve BT ekipleri, Windows tabanlı DHCP sunucularında IP adresi yönetim süreçlerinde merkezi, hızlı, güvenli ve izlenebilir bir çözüm eksikliği yaşıyor. Geleneksel yönetim ve arayüzler; toplu işlem, kolay rezervasyon, kapsamlı loglama, rol tabanlı erişim ve kullanıcı dostu web tabanlı arayüz ihtiyaçlarını tam karşılayamıyor. Özellikle büyük kampüs/kurum ağlarında IP havuzu yönetimi, erişim yetkilendirmesi, işlem geçmişine erişim ve merkezi yönetim zorlukları artıyor.

**Audience**

*   Kurumsal BT ekipleri
    
*   Ağ yöneticileri ve sistem yöneticileri
    
*   Özellikle Windows tabanlı DHCP sunucuları yöneten kurum/kampüs BT departmanları
    
*   Birden çok alt ağı yöneten kurumlar
    
*   Takım bazlı IP yönetim operasyonlarını merkezi olarak yönetmek isteyenler
    

**Jobs-To-Be-Done (JTBD)**

*   Windows DHCP sunucusundaki IP havuzlarını merkezi web arayüzünden kolayca görebilmek ve yönetebilmek
    
*   Boşta olan IP’leri listeleyebilmek ve IP rezervasyonlarını kolayca gerçekleştirebilmek
    
*   Toplu IP/MAC rezervasyonu ekleyebilmek ve yönetebilmek
    
*   Rol bazlı erişim ile iş akışlarını güvenceye almak (kim hangi scope’ta ne yapabilir belirlemek)
    
*   Yetkilendirme ve kullanıcı yönetimini merkezi olarak gerçekleştirebilmek

*   Kullanıcının sadece atanmış olduğu scope’ları görmesi ve yönetmesi sağlanmalı
    
*   Tüm işlemleri kayıt altına almak ve sorgulayabilmek (audit/loglama)
    
*   Her yerden kolay erişim için güvenli ve modern bir web arayüzü ile çalışabilmek

*   Kullanıcılara scope bazlı yetki atanabilmesi: Her kullanıcı sadece yetkili olduğu scope'lar üzerinde işlem yapabilir.
    

**Metrics (success criteria)**

*   Toplu rezervasyon/işlem sürelerinde X% iyileşme (örn. 10 IP rezervasyonu max. 30 saniye)
    
*   Arayüz üzerinden yapılan işlemlerin %100 loglanması ve izlenebilirliği
    
*   Projede en az N farklı yetki seviyesi/grubu (örn. admin, power user, user) uygulanması
    
*   Sisteme yeni kullanıcı onboarding süresinin ortalama Y dakika olması
    
*   Son kullanıcı memnuniyet anket skoru: en az 8/10
    
*   Sorun/şikayet bildirimi ve çözüm sürelerinde önceki sisteme göre X% düşüş
    
*   Yılda X kez erişilemeyen dönem yaşanması (uptime hedefi %99.9 vb.)
    

**Risks**

*   Windows DHCP Server ile entegrasyon sürecinde sürüm uyumsuzluğu ya da API değişiklik riski
    
*   Kullanıcı rol/erişim hatalarından doğabilecek yetkisiz işlem ya da veri sızıntısı riski
    
*   Merkezi uygulama servisinin çökmesi veya erişilemez hale gelmesi (tek nokta arızası)
    
*   Büyük kampüslerde çoklu ve yoğun IP havuzlarına yeterli performans gösterilememesi
    
*   Toplu işlem sırasında veri bütünlüğünün bozulması/çift rezervasyonlar
    
*   Log verilerinin büyüklüğü ve saklama sürelerine bağlı performans veya uyumluluk sorunları
    
*   Kullanıcı adaptasyonunun yavaş olması, eski arayüzlerin bırakılmak istenmemesi
    

**Scope (in/out)**

**In Scope (Projenin Kapsadığı Noktalar)**

*   Windows DHCP Server entegrasyonu: Uzaktaki Windows tabanlı DHCP sunucusu ile tam entegrasyon
    
*   Kampüs ağı içinde kullanım: Belirli kurum/kampüs ağı sınırlarıyla sınırlı merkezi IP yönetimi
    
*   IPv4 scope yönetimi: IP havuzlarının listelenmesi, boş IP’lerin görüntülenmesi, rezervasyonların eklenmesi/güncellenmesi/silinmesi
    
*   Toplu işlem desteği: Birden fazla MAC/IP kaydının aynı anda yapılabilmesi
    
*   Rol bazlı yetkilendirme: Kullanıcıların hangi scope’ları göreceği ve hangi işlemleri yapabileceğinin ayarlanabilmesi
    
*   Kullanıcı yönetimi: Admin tarafından kullanıcı ekleme, silme ve yetki atama işlemleri
    
*   Loglama ve izlenebilirlik: Tüm kullanıcı işlemlerinin tarih/saat bazlı kayıt altına alınması ve sorgulanabilmesi
    
*   Web tabanlı arayüz: Tarayıcı üzerinden merkezi ve kolay erişimli IP yönetimi
    

**Out of Scope (Projenin Kapsamadığı Noktalar)**

*   Linux veya farklı platformlardaki DHCP sunucuları
    
*   Bulut veya hybrid DHCP çözümleri (Azure DHCP, AWS VPC DHCP gibi)
    
*   IPv6 desteği ve yönetimi
    
*   Kablosuz ağ (Wi-Fi) yönetimi, access point ve SSID yönetimi
    
*   Ağ cihazlarının donanım yönetimi (switch, router, firewall konfigürasyonu)
    
*   DHCP failover/cluster ve yedekleme senaryoları
    

**Eklenebilecek Senaryolar (Zenginleştirici ve Gelecek Odaklı)**

**Disaster Recovery (Acil Durum Senaryosu)**

*   Merkezi uygulamanın çökmesi/erişilemez hale gelmesi durumunda servis sürekliliğini sağlamak için ya doğrudan DHCP konsoluna acil dönüş mekanizması ya da minimum hizmeti sağlayacak bir yedek modül tanımlanması.

*   Merkezi uygulamanın çökmesi/erişilemez hale gelmesi durumunda servis sürekliliğini sağlamak için ya doğrudan DHCP konsoluna acil dönüş mekanizması ya da minimum hizmeti sağlayacak bir yedek modül tanımlanması.
**Disaster Recovery & Backup (Yedekleme ve Süreklilik)**

*   Sistem artık yedekleme ve geri yükleme modülünü destekleyecektir. 
*   Bu modül, veritabanı yapılandırmalarını, kullanıcı rollerini, DHCP verilerini (Scope, Lease, Reservation) ve sistem ayarlarını belirli aralıklarla yedekler. 
* Geri yükleme işlemleri yalnızca Admin kullanıcı tarafından yapılır ve audit log’a kaydedilir.
* Veriler şifrelenmiş biçimde (AES-256) saklanır ve dışa aktarım için güvenli anahtar gerekir.
* Gelecekte bulut depolama (Azure Blob, S3) veya uzak sunucuya otomatik yedekleme senaryoları desteklenebilir.


**Kullanıcı Eğitim & Adaptasyon Senaryosu**

*   Yeni kullanıcıların sistem arayüzünü hızlıca benimsemesi için kolay onboarding kılavuzları, yardım menüleri veya kısa eğitim modülleri eklemek. Böylece yeni bir kullanıcı sisteme geldiğinde hızlı adaptasyon sağlanır.
    

**Performans ve Ölçekleme Senaryosu**

*   Aynı anda yüzlerce IP sorgusu veya toplu IP/MAC rezervasyonunda sistemin yüksek performansta çalışmasını garanti eden altyapısal optimizasyonların ve testlerin yapılması.
    

**Log Yönetimi & Denetim Senaryosu**

*   Toplanan logların dışa aktarılması (ör. güvenlik denetimi, yasal gereklilik), belirli periyotlarla arşivlenmesi veya otomatik olarak silinmesi ile veri bütünlüğü ve uyumun korunması.
    

**API/Entegrasyon Senaryosu (Future Scope)**

*   İleride başka kurumsal yazılımlar (envanter yönetimi, CMDB, otomasyon araçları vb.) için uygulamanın bir REST API veya benzer servisle veri paylaşmasına olanak sağlayacak entegrasyon vizyonu tanımlarının eklenmesi.
    

·         Bu doküman, projenin mevcut kapsamını netleştirir; kritik hedeflere, risklere ve teknik sınırlara odaklanırken, ileriye dönük değer yaratacak potansiyel senaryoları da içerir.