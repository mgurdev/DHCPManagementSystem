<!-- ARCHITECTURE NOTE: This system manages REMOTE Windows DHCP Servers via API/PowerShell -->

# Tech Plan

## 0. Prompting Guidelines (IMPORTANT)
- **Intent & Scope:** Deliver an MVP for a modern, real-time DHCP management web application compatible with Claude platform best practices.
- **Tech Stack & Framework:**  
  - **Backend:** .NET Core / ASP.NET Core 8, C#, Entity Framework Core (EF Core), SQL Server  
  - **Frontend:** ASP.NET Core MVC or supported modern JS framework, HTML5, CSS3, Bootstrap/Tailwind CSS  
  - **Authentication:** ASP.NET Identity + JWT  
- **Decisions:**  
  - MVP-first approach with maintainable, layered (Clean/DDD) architecture  
  - Separation of concerns via Presentation, Application, Domain, Infrastructure, and Common layers  
  - **Strict dependency flow to prevent circular references**
  - **ValueObject pattern for domain primitives (IP, MAC addresses)**
  - Use Claude to accelerate code generation for models, DbContext, CRUD, repositories, and boilerplate
  - Integrate with Windows DHCP Server (PowerShell/WMI) using .NET for future extensibility
- **Reuse:**  
  - Leverage EF Core and ASP.NET Identity wherever possible
  - Use Scaffolded CRUD/UI via Claude when appropriate to save time
- **Dependencies:**  
  - Confirm before introducing complex/third-party libraries outside chosen stack
- **Documentation:**  
  - Code, entities, and database models to be clearly annotated  
  - Claude prompt strategies documented for repeatability  
  - All critical architectural decisions summarized

---

## 1. Project Overview

**Remote Server Context:**
- This is NOT a local DHCP server management tool
- Manages **remote Windows DHCP Servers** via PowerShell/WMI/API
- Database acts as centralized cache for multiple remote DHCP servers
- Web interface provides unified view across all managed remote servers

- **Purpose:**  
  A web-based, real-time dashboard for IT/network admins to view, manage, and allocate DHCP leases, scopes, reservations, and clients securely and efficiently for modern network environments.
- **Target stack:**  
  - Backend: .NET 8, EF Core, SQL Server  
  - Frontend: ASP.NET Core MVC or supported modern JS/Bootstrap/Tailwind CSS  
- **Constraints:**  
  - MVP-first: core DHCP management (view leases, edit scopes, reservations, clients, lease status real-time if possible)  
  - Medium-scale (hundreds/thousands of leases/scopes)  
  - Modular, layered solution; maintainable codebase  
  - Auth via ASP.NET Identity + JWT (stateless, scalable)  
  - Real-time updates: Initially via polling or SignalR if possible for MVP; deep integration with Windows DHCP via PS/WMI after core flows  
  - Must fit Claude workflow and codebase (auto-generation, rapid scaffolding, clear layering)

---

## 2. Tech Stack & Framework Choices

- **Backend:**  
  - **Framework:** .NET 8 / ASP.NET Core  
  - **ORM:** Entity Framework Core (for code-first migrations, DB/context)  
  - **Database:** SQL Server (natural fit for Windows DHCP, strong EF Core tooling)  
  - **Authentication:** ASP.NET Identity + JWT (for registration, login, stateless APIs)  
  - **Integration:** Future: PowerShell, WMI for Windows DHCP automation/integration  
- **Frontend:**  
  - **UI:** ASP.NET Core MVC (Razor Views) or optionally a modern JS framework if needed  
  - **Styling:** Bootstrap or Tailwind CSS (responsive, easy to theme) 
- **Tooling:**  
  - Solution: Multi-project (.sln) per Clean Architecture  
  - Package: NuGet  
  - Lint/Format: .editorconfig, StyleCop

---

## 3. Architecture Guidelines

- **Project / Solution Structure:**  
    ```
    DHCPManagementSolution/
    ├── Presentation.API (ASP.NET Core Web API)
    ├── Application (Services, DTOs, UseCases, Interfaces)
    ├── Domain (Entities, ValueObjects, Business Rules)
    ├── Infrastructure (EF Core, Repositories, DHCP API Integration)
    └── Common (Helpers, Exceptions, Constants)
    ```

- **Dependency Flow (CRITICAL - Prevents Circular References):**
  ```
  Presentation.API → Application only
  Application → Domain only
  Infrastructure → Application (interfaces) + Domain
  Domain → Common only (if needed)
  Common → No dependencies
  ```

- **Dependency Injection Pattern:**
  - Infrastructure implements interfaces defined in Application
  - Domain remains pure, no external dependencies
  - Application defines repository/service interfaces
  - Infrastructure provides concrete implementations
  - Presentation.API configures DI container

- **Layer Responsibilities:**  
  - **Presentation:** UI, Auth, session, API controllers
  - **Application:** Business orchestration, service interfaces, DTOs, use cases  
  - **Domain:** Entities, ValueObjects, business rules/validation  
  - **Infrastructure:** EF Core, DbContext, Repositories, Windows DHCP integration  
  - **Common:** Shared helpers, error types, static data

- **Best Practices & Claude Prompting:**  
  - Define entities and relationships clearly (to avoid duplicate/gen inconsistencies)  
  - Ask Claude for EF Core models, DbContext, migration scripts, repository pattern per entity  
  - Specify validations using ValueObjects (e.g., "IPAddress ValueObject validates format in Domain layer")  
  - For integrations (DHCP/PS), ask Claude to scaffold "mock" classes (manual fill-in after MVP)  

- **Naming Conventions:**  
  - C# conventions: PascalCase for classes/types, camelCase for fields/vars  
  - Folder per layer/entity; clear, consistent names to help with code generation  

- **Error Handling:**  
  - All business/validation logic in Domain or Application, not in Presentation  
  - Infrastructure handles data/connection errors, surfaces app-level exceptions  
  - UI toasts/alerts for user-visible errors  

- **State Management:**  
  - Stateless REST APIs using JWT  
  - Server-side (DbContext-per-scope) for requests  
  - SignalR can be considered for real-time updates in future

---

## 4. Code Quality Principles

- **DRY:**  
  - Use repository/services for CRUD, avoid duplicating logic in Presentation/Infrastructure  
- **Documentation:**  
  - All major classes/methods annotated with XML summary comments  
  - Claude prompt recipes captured for effective onboarding  
- **Type/Validation Safety:**  
  - **ValueObjects for domain primitives** (IP addresses, MAC addresses)
  - EF Core models validate constraints (e.g., required, max length)  
  - Domain layer applies complex rules (e.g., valid IP, unique MAC+IP in lease)  
- **Claude Guidance:**  
  - Always specify entity + property/fk/validation clearly in prompts  
  - Request test scaffolding per method/use-case

---

## 5. Data Model & Database Design

**CRITICAL - Remote DHCP Server Architecture Context:**
- This application is designed to manage **multiple remote Windows DHCP Servers**
- The database serves as a **local replica/synchronization cache** of remote DHCP data
- All entities represent **replicated data from remote servers**, not local DHCP configuration
- Data synchronization strategy: Periodic polling or event-driven updates from remote servers
- **Multi-server support**: Add ServerId/ServerName fields to track which remote server owns each scope/lease

- **Domain Value Objects (NEW - Critical for Type Safety):**
  ```csharp
  // Base ValueObject class
  public abstract class ValueObject
  {
      protected abstract IEnumerable<object> GetEqualityComponents();
      
      public override bool Equals(object obj)
      {
          if (obj == null || GetType() != obj.GetType()) return false;
          
          var other = (ValueObject)obj;
          return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
      }
      
      public override int GetHashCode()
      {
          return GetEqualityComponents()
              .Select(x => x?.GetHashCode() ?? 0)
              .Aggregate((x, y) => x ^ y);
      }
      
      public static bool operator ==(ValueObject a, ValueObject b)
      {
          if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
              return true;
          if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
              return false;
          return a.Equals(b);
      }
      
      public static bool operator !=(ValueObject a, ValueObject b) => !(a == b);
  }

  // IP Address ValueObject
  public class IPAddress : ValueObject
  {
      public string Value { get; private set; }
      
      private IPAddress(string value)
      {
          if (!IsValidIPAddress(value))
              throw new ArgumentException($"Invalid IP address format: {value}");
          Value = value;
      }
      
      public static IPAddress Create(string value) => new IPAddress(value);
      public static implicit operator string(IPAddress ip) => ip.Value;
      
      private static bool IsValidIPAddress(string ip)
      {
          return System.Net.IPAddress.TryParse(ip, out _);
      }
      
      protected override IEnumerable<object> GetEqualityComponents()
      {
          yield return Value;
      }
      
      public override string ToString() => Value;
  }

  // MAC Address ValueObject  
  public class MACAddress : ValueObject
  {
      public string Value { get; private set; }
      
      private MACAddress(string value)
      {
          if (!IsValidMACAddress(value))
              throw new ArgumentException($"Invalid MAC address format: {value}");
          Value = NormalizeFormat(value);
      }
      
      public static MACAddress Create(string value) => new MACAddress(value);
      public static implicit operator string(MACAddress mac) => mac.Value;
      
      private static bool IsValidMACAddress(string mac)
      {
          // Regex for MAC address validation
          var regex = new Regex(@"^[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}[:-]?[0-9A-Fa-f]{2}$");
          return regex.IsMatch(mac);
      }
      
      private static string NormalizeFormat(string mac)
      {
          // Normalize to XX:XX:XX:XX:XX:XX format
          return mac.Replace("-", ":").ToUpperInvariant();
      }
      
      protected override IEnumerable<object> GetEqualityComponents()
      {
          yield return Value;
      }
      
      public override string ToString() => Value;
  }
  ```

- **Core Entities (Updated with ValueObjects):**  
  - **User**: Id, Email, PasswordHash, Role (admin/helpdesk/viewer), CreatedAt, AssignedScopes  
  - **Role**: Id, Name, Permissions  
  - **Scope**: Id, Name, Subnet, RangeStart (IPAddress), RangeEnd (IPAddress), Options/Description, IsEnabled, CreatedBy (FK), CreatedAt  
  - **Lease**: Id, ScopeId (FK), IPAddress (ValueObject), MACAddress (ValueObject), Status (active/expired), Hostname, Reserved (bool), ClientId (FK, nullable), StartTime, EndTime, UpdatedAt  
  - **Reservation**: Id, ScopeId (FK), IPAddress (ValueObject), MACAddress (ValueObject), HostName, Description, CreatedBy, CreatedAt  
  - **Client**: Id, MACAddress (ValueObject), Hostname, UserAgent, FirstSeen, LastSeen, Notes  
  - **LogEntry**: Id, UserId (FK), ActionType (reservation_add, login, etc.), Timestamp, Details

- **Entity Relationships:**  
  - User 1—M Scope (scopes created by admins)  
  - User 1—M Reservation (tracking creator)  
  - Role 1—M User (expandable to permission-based model)  
  - Scope 1—M Lease, Scope 1—M Reservation  
  - Lease 0..1—> Client (optional)  
  - Reservation 1—1 Lease (matches on IP/MAC if active)  
  - LogEntry N—1 User (auditing actions)

- **Sample EF Core Entity Declarations (Updated):**
    ```csharp
    public class Scope
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Subnet { get; set; }
        public IPAddress RangeStart { get; set; } // ValueObject
        public IPAddress RangeEnd { get; set; }   // ValueObject
        public string Options { get; set; }
        public bool IsEnabled { get; set; }
        public string Description { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // Navigation properties
        public virtual ICollection<Lease> Leases { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; }
    }

    public class Lease
    {
        public int Id { get; set; }
        public int ScopeId { get; set; }
        public IPAddress IPAddress { get; set; }   // ValueObject
        public MACAddress MACAddress { get; set; } // ValueObject
        public string Status { get; set; }
        public string Hostname { get; set; }
        public bool Reserved { get; set; }
        public int? ClientId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual Scope Scope { get; set; }
        public virtual Client Client { get; set; }
    }

    public class Reservation
    {
        public int Id { get; set; }
        public int ScopeId { get; set; }
        public IPAddress IPAddress { get; set; }   // ValueObject
        public MACAddress MACAddress { get; set; } // ValueObject
        public string HostName { get; set; }
        public string Description { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // Navigation properties
        public virtual Scope Scope { get; set; }
    }
    ```
### Backup & Disaster Recovery Entities (Yeni Ek)
Bu modül, sistemin yedekleme ve geri yükleme işlemlerini yönetir.
Aşağıdaki domain entity’leri tanımlanmıştır:
```
public class BackupJob
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string FilePath { get; set; }
    public bool IsEncrypted { get; set; }
    public string CreatedBy { get; set; }
    public bool IsSuccess { get; set; }
}

public class BackupHistory
{
    public int Id { get; set; }
    public int BackupJobId { get; set; }
    public DateTime RestoredAt { get; set; }
    public string RestoredBy { get; set; }
    public string Notes { get; set; }
}
```
- **EF Core ValueObject Configuration:**
    ```csharp
    // In ApplicationDbContext.OnModelCreating
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Scope entity configuration
        modelBuilder.Entity<Scope>(entity =>
        {
            entity.Property(e => e.RangeStart)
                .HasConversion(
                    ip => ip.Value,
                    value => IPAddress.Create(value)
                )
                .HasMaxLength(45);
                
            entity.Property(e => e.RangeEnd)
                .HasConversion(
                    ip => ip.Value,
                    value => IPAddress.Create(value)
                )
                .HasMaxLength(45);
        });
        
        // Lease entity configuration
        modelBuilder.Entity<Lease>(entity =>
        {
            entity.Property(e => e.IPAddress)
                .HasConversion(
                    ip => ip.Value,
                    value => IPAddress.Create(value)
                )
                .HasMaxLength(45);
                
            entity.Property(e => e.MACAddress)
                .HasConversion(
                    mac => mac.Value,
                    value => MACAddress.Create(value)
                )
                .HasMaxLength(17);
        });
        
        // Reservation entity configuration
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.Property(e => e.IPAddress)
                .HasConversion(
                    ip => ip.Value,
                    value => IPAddress.Create(value)
                )
                .HasMaxLength(45);
                
            entity.Property(e => e.MACAddress)
                .HasConversion(
                    mac => mac.Value,
                    value => MACAddress.Create(value)
                )
                .HasMaxLength(17);
        });
        
        base.OnModelCreating(modelBuilder);
    }
    ```

- **Data Flow:**  
  - Auth/Login (JWT) → Dashboard (list scopes/leases)  
  - CRUD endpoints:  
    - GET `/api/scopes` → list, paginated  
    - POST `/api/leasereservations` → admin-only create/update  
    - PATCH `/api/reservations/:id` → edit  
    - LogEntry created on all sensitive mutations  
  - DHCP integration: Reservation/lease changes can be mirrored to Windows DHCP Server via PS/WMI interface (after core UI stable)  
  - UI polling or SignalR (future) for real-time updates

- **Storage Strategy:**  
  - SQL Server: All entity data (fully relational, indexed on IP, ScopeId, MAC)  
  - ASP.NET Identity: User/Auth  
  - Logs: LogEntry table for audit trail  
  - File storage: N/A in MVP  
  - DHCP Integration: To be mocked/abstracted early, developed real after core logic

---

## 6. Design Decisions Log

- ✅ Claude with .NET 8, EF Core, SQL Server selected for rapid code-gen and maintainability
- ✅ ASP.NET Identity + JWT for secure, scalable authentication
- ✅ Clean (Layered) Architecture: Presentation, Application, Domain, Infrastructure, Common
- ✅ **Strict dependency flow implemented to prevent circular references**
- ✅ **ValueObject pattern for IP/MAC addresses with built-in validation**
- ✅ SQL Server (natural fit for Windows DHCP and EF Core)
- ✅ Use of Bootstrap or Tailwind CSS for responsive UI scaffolding
- ✅ Real DHCP server integration planned post-MVP (initiate with mock/fake integrations)
- ✅ UI and entity generation: Always prompt Claude with explicit schema and data rules

---

## 7. Open Questions / To Decide Later

- Windows DHCP entegrasyonu için PowerShell/WMI mi doğrudan .NET API mi tercih edilecek?
- Bulk import/export (CSV/JSON) desteklenecek mi?
- Client araması tüm scope'larda mı, scope-bazında mı yapılacak?
- Rol ve izin sistemi gelişmiş olacak mı (custom roles/claims), yoksa admin/helpdesk/viewer ile mi kalacak?
- IPv6 desteği gerekli mi?
- Tüm rezervasyon/kirala değişiklikleri için denetim (audit) kaydı tutulacak mı?
- SignalR veya gerçek zamanlı güncelleme çözümleri MVP'de uygulanacak mı?
- Uzak sunucu bağlantı bilgileri (credentials) nasıl güvenli şekilde saklanacak?
- PowerShell remoting için hangi authentication method kullanılacak? (Kerberos/NTLM)
- Senkronizasyon stratejisi: Periodic polling mi, event-driven mi?

---

### Güvenlik: Erişim Bilgileri

- Sunucu erişim bilgileri (örneğin kullanıcı adı/parola), veritabanında açık olarak saklanmaz.
- Parolalar AES ile şifrelenerek saklanır.
- API üzerinden şifreye erişim yoktur; sadece işlem sırasında çözülür.

---

## Credential Storage Strategy
- **Development**: User Secrets (dotnet user-secrets)
- **Production**: Azure Key Vault veya HashiCorp Vault
- **Database**: AES-256 ile şifrelenmiş (sadece yedek olarak)
- **In-Memory**: Encrypted credentials cache (max 1 hour TTL)

---

## Data Sync Architecture
- **Sync Modes:**
  1. Full Sync (Daily 02:00 AM)
  2. Delta Sync (Every 5 minutes)
  3. On-Demand Sync (User triggered)

- **Conflict Resolution:**
  - Remote wins (Remote server is source of truth)
  - Local changes push first, then pull
  - Optimistic concurrency with version tracking

- **Background Service:**
  - IHostedService implementation
  - Hangfire/Quartz.NET for scheduling
  
---  

## Backup & Recovery Architecture
 **Purpose:** Uygulamanın tüm kritik verilerini (Scope, Lease, Reservation, Logs, Users) belirli aralıklarla yedeklemek ve gerektiğinde geri yükleyebilmek.
 **Storage:** Yerel dosya sistemi (`AppData/Backups`) veya gelecekte Azure Blob Storage entegrasyonu.
 **Encryption:** AES-256 şifreleme (anahtar ortam değişkeni veya Azure Key Vault üzerinden alınır).
 **Scheduling:** BackgroundService veya Quartz.NET tabanlı zamanlayıcı.
 **Retention Policy:** Varsayılan olarak son 30 günlük yedekleri saklar.
 **Restoration:** Yalnızca Admin yetkili kullanıcı tarafından yapılabilir.
 **Logging:** Her yedekleme ve geri yükleme işlemi `AuditLog` tablosuna kaydedilir.
 Tüm kritik eylemler (login, delete, export, restore, sync) AuditLog tablosuna kaydedilir.
 **API Entegrasyonu:** `/api/backups` endpointleri üzerinden kontrol edilir.

---

## Conflict Detection Architecture

 **Purpose:**  
 DHCP verilerinde (lease, reservation, scope) IP veya MAC çakışmalarını tespit edip yöneticiyi bilgilendirmek.

 **Problem Space:**  
 Ağ yöneticileri sıklıkla aynı IP’nin birden fazla scope’ta veya aynı MAC’in birden fazla rezervasyonda kullanılması gibi çakışmalarla karşılaşır.  
 Bu modül, veritabanındaki DHCP verilerini tarayarak bu tür çakışmaları otomatik bulur ve `SystemAlert` / `Notification` sistemine gönderir.

 **Entities:**  
```
   public class ConflictRecord
   {
       public int Id { get; set; }
       public string ConflictType { get; set; } // IPConflict, MACConflict, ReservationLeaseMismatch, ScopeOverlap
       public string IPAddress { get; set; }
       public string MACAddress { get; set; }
       public string ServerA { get; set; }
       public string ServerB { get; set; }
       public string ScopeA { get; set; }
       public string ScopeB { get; set; }
       public DateTime DetectedAt { get; set; }
       public bool IsResolved { get; set; } = false;
       public string ResolutionAction { get; set; } // e.g. "AutoRelease", "ManualAssignment"
   }
   ```

 **Interfaces (Application Katmanı):**  
   ```csharp
   public interface IConflictDetectionService
   {
       Task<IEnumerable<ConflictRecord>> ScanConflictsAsync();
       Task<bool> ResolveConflictAsync(int conflictId, string resolutionAction);
   }
   ```

 **Implementation (Infrastructure Katmanı):**  
   `ConflictDetectionService` EF Core üzerinden Scope, Lease ve Reservation tablolarını tarar.  
   - IP bazlı çakışmalar: Aynı IP birden fazla scope veya sunucuda görünüyorsa tespit edilir.  
   - MAC bazlı çakışmalar: Aynı MAC farklı IP adresine atanmışsa işaretlenir.  
   - Reservation-Lease uyuşmazlığı: Aynı IP hem rezervasyon hem aktif kirada bulunuyorsa belirlenir.  
   - Scope overlap: IP aralıklarının çakışması analiz edilir.

 **Alert Integration:**  
   Bulunan çakışmalar `SystemAlert` tablosuna yazılır, `NotificationService` aracılığıyla kullanıcıya bildirilir.

 **Scheduling:**  
 `ConflictDetectionScheduler` (IHostedService) her gece 03:00’te otomatik tarama yapar.  
  Ayrıca `/api/conflicts/scan` endpoint’i manuel tetikleme sağlar.

 **UI Integration:**  
   `/conflicts` sayfası UI’de zaten tanımlı; backend bu sayfayı dolduracak API’leri sağlar.

---

## Network Tools Architecture

 **Purpose:**  
 Ağ yöneticilerinin IP/Subnet/CIDR hesaplamalarını, IP aralık kontrolünü ve MAC adresi üretim/doğrulamasını sistem içinde yapabilmesi.

 **Design Principle:**  
   Stateless yardımcı servis; veritabanı kaydı gerekmez.

 **Interfaces (Application Katmanı):**
```
   public interface INetworkToolsService
   {
       SubnetInfo CalculateSubnet(string ip, string subnetMaskOrCidr);
       (string Subnet, string Cidr) ConvertCidr(string input);
       int CountIPsInRange(string startIp, string endIp);
       MacInfo LookupMacVendor(string mac);
   }

   public record SubnetInfo(string Network, string Broadcast, string FirstHost, string LastHost, int TotalIPs, int UsableIPs);
   public record MacInfo(string Vendor, string Type);
   ```

 **Implementation (Infrastructure Katmanı):**  
 `NetworkToolsService` IPAddress sınıfını ve regex tabanlı MAC lookup tablolarını kullanır.  
  - CIDR/Subnet hesaplama: `System.Net.IPAddress` ve `BitOperations` ile yapılır.  
  - MAC vendor lookup: Yerel `oui.txt` veya harici `IEEE OUI` veri kaynağından yüklenir.

 **Endpoints (API Katmanı):**
 - `POST /api/tools/subnet` → Subnet hesaplama
 - `POST /api/tools/cidr` → CIDR ↔ Mask dönüşümü
 - `POST /api/tools/range` → IP aralık uzunluğu
 - `GET /api/tools/mac/{mac}` → MAC vendor sorgusu

 **UI Integration:**  
 `/tools` sayfasındaki Subnet Calculator, CIDR Converter ve MAC Lookup panelleri bu servislerle doğrudan bağlantılıdır.

---  

## EF Core Performance Rules

### Eager Loading
```
// ✅ GOOD - Single query
var scopes = await _context.Scopes
    .Include(s => s.Reservations)
    .Include(s => s.Leases)
    .Where(s => s.ServerId == serverId)
    .ToListAsync();

// ❌ BAD - N+1 queries
var scopes = await _context.Scopes.ToListAsync();
foreach (var scope in scopes) {
    var reservations = await _context.Reservations
        .Where(r => r.ScopeId == scope.Id).ToListAsync();
}
Indexing Strategy
// In OnModelCreating
modelBuilder.Entity<Reservation>()
    .HasIndex(r => r.IPAddress);
    
modelBuilder.Entity<Reservation>()
    .HasIndex(r => r.MACAddress);

modelBuilder.Entity<Lease>()
    .HasIndex(l => new { l.ScopeId, l.IPAddress });
```
---

## Sync Implementation Details

### Pull Strategy (Recommended for MVP):
```
// Get-DhcpServerv4Scope -ComputerName $RemoteServer
// Get-DhcpServerv4Lease -ComputerName $RemoteServer -ScopeId $ScopeId
// Get-DhcpServerv4Reservation -ComputerName $RemoteServer -ScopeId $ScopeId
Push Strategy (For Reservations):
// Add-DhcpServerv4Reservation -ComputerName $RemoteServer -ScopeId $ScopeId -IPAddress $IP -ClientId $MAC
// Remove-DhcpServerv4Reservation -ComputerName $RemoteServer -IPAddress $IP
```
---

## API Versioning & Swagger

- **Swagger/OpenAPI** dokümantasyonu Swashbuckle.AspNetCore paketi ile sağlanacaktır.  
- API endpoint’leri versiyonlu olacak: `/api/v1/`, `/api/v2/` gibi.  
- Her controller `[ApiVersion("1.0")]` attribute’u ile işaretlenecek.  
- `Microsoft.AspNetCore.Mvc.Versioning` ve `Microsoft.AspNetCore.Mvc.Versioning.ApiExplorer` paketleri kullanılacak.  
- `/swagger` endpoint’i test ve dokümantasyon arayüzü olarak aktif edilecek.  
- `Startup` / `Program.cs` içine eklenecek yapı:
  ```csharp
  services.AddApiVersioning(options => {
      options.DefaultApiVersion = new ApiVersion(1, 0);
      options.AssumeDefaultVersionWhenUnspecified = true;
      options.ReportApiVersions = true;
  });

  services.AddSwaggerGen(c => {
      c.SwaggerDoc("v1", new OpenApiInfo { Title = "DHCP Management API", Version = "v1" });
  });
 ``` 
---

## Security for Windows DHCP Integration

- **Credential Management**: All PowerShell/WMI credentials are stored using AES encryption.
- **Authentication Protocols**: WinRM connections support NTLM or Kerberos based on environment policy.
- **Connection Policy**: `WindowsDhcpService` will use `CredentialManager` service from Infrastructure layer to retrieve and cache credentials securely.
- **Retry/Timeout**: 3 attempts with exponential backoff, 30s per call.

---

## Log Archiving & Cleanup Strategy

### Amaç
Sistemde biriken logların performansı etkilemeden güvenli şekilde arşivlenmesini sağlamak.

Tüm kritik eylemler (login, delete, export, restore, sync) AuditLog tablosuna kaydedilir.

### Servisler
- **ILogArchiverService** (Application): Arşivleme mantığını tanımlar.
- **LogCleanupScheduler** (Infrastructure, IHostedService): Her gece 03:00’te çalışır.
- **AuditLog** kayıtları 90 gün sonra arşive taşınır.

### Arşivleme Süreci
1. Güncel loglar `.csv` olarak `AppData/Logs/Archive/{yyyy-MM-dd}.zip` içine alınır.  
2. Eski kayıtlar `Logs` tablosundan silinir.  
3. `AuditLog` tablosuna `LogArchiveCompleted` eylemi işlenir.

### Yapılandırma
- `SystemSetting.LogRetentionDays` parametresiyle gün sayısı ayarlanır (default: 90).
- `ILogArchiverService` servisinde hata oluşursa sistem e-posta veya UI bildirimi oluşturur.

## Future Expansion: Mobile / External Access

- **Refresh Tokens:** Implement `IRefreshTokenService` for JWT renewal.
- **Rate Limiting:** Add `RateLimiterMiddleware` in Presentation.API for API throttling.
- **API Key Support:** For third-party integrations, plan API key-based access.
- **Mobile Clients:** Provide simplified `/api/v1/mobile/...` endpoints with read-only operations.
- **Security:** Use `AspNetCore.RateLimiting` for per-user request limits.

## JWT Refresh Token & Rate Limiting

### Refresh Token Architecture
- Refresh tokenlar `IRefreshTokenService` arayüzü üzerinden yönetilir.
- Her kullanıcı oturumu için benzersiz bir refresh token verilir.
- Token yenileme endpoint’i: `/api/auth/refresh`
- Refresh token veritabanında AES ile şifrelenmiş olarak saklanır.
- Token süresi: 7 gün (yenilenebilir).
- Refresh token çalınması durumunda sistem otomatik olarak tüm tokenları iptal eder.

### Rate Limiting
- `RateLimiterMiddleware` Presentation katmanında uygulanır.
- Saldırı veya brute-force denemelerini engellemek için kullanıcı başına limit tanımlanır:
  - 100 istek / dakika (default)
  - 10 istek / dakika (auth endpoint’leri için)
- Limit aşımı durumunda HTTP 429 (Too Many Requests) döner.
- Üretim ortamında dağıtık rate limiter olarak Redis kullanılabilir.

### API Key Access (Future Scope)
- Harici istemciler için `ApiKey` tabanlı erişim planlanmıştır.
- `ApiKey` bilgileri yalnızca admin kullanıcılar tarafından oluşturulabilir.

---

## Audit Log Export Restrictions

### Access Policy
- Audit loglar yalnızca `Admin` rolündeki kullanıcılar tarafından dışa aktarılabilir.
- `Viewer` veya `HelpDesk` rolleri export yetkisine sahip değildir.

### Export Endpoint
- `/api/logs/export` endpoint’i `Authorize(Roles = "Admin")` attribute’u ile korunur.
- Export formatları: `.csv`, `.json`
- Maksimum export boyutu: 10.000 kayıt
- Export işlemi sırasında loglar `ExportedAt` ve `ExportedBy` alanlarıyla işaretlenir.

### Security & Privacy
- Export edilen dosyalarda kullanıcı e-posta adresleri maskelenir (ör. `a***@domain.com`)
- Hassas alanlar (`Command`, `Credential`, `ServerPassword`) asla dışa aktarılmaz.
- Her export işlemi `AuditLog` tablosuna “LogExported” olarak kaydedilir.

---

## Security Policy & IP Whitelisting

### IP Restrictions
- Sistem ayarlarında (`/admin/settings/security`) IP aralıkları tanımlanabilir.
- Sadece belirtilen IP aralıklarından erişim yapılabilir (ör. `192.168.1.0/24`, `10.0.0.0/8`).
- IP denetimi middleware katmanında yapılır:
  ```csharp
  if (!AllowedIPs.Contains(userIp))
      return Forbid("Access denied from this IP range");
```
---

## Monitoring & Exception Handling

### Global Exception Middleware
- Tüm beklenmeyen hatalar `GlobalExceptionMiddleware` tarafından yakalanır.
- Uygulama genelinde tek tip bir hata formatı döner:
  ```json
  { "error": "InternalServerError", "message": "Beklenmeyen bir hata oluştu." }
 ``` 
---

## Advanced Security & Authorization Policy

### Credential Lifecycle Management
- Tüm uzak DHCP bağlantı bilgileri AES-256 ile şifrelenir.
- Şifrelerin yaşam döngüsü:
  - **Rotation:** 90 günde bir yenilenir.
  - **Revocation:** Kullanıcı erişimi iptal edilirse credential da devre dışı bırakılır.
  - **Audit:** Tüm credential güncellemeleri `AuditLog` tablosuna kaydedilir.

### Role Change Auditing
- Her rol değişikliği (`Admin` → `Viewer` gibi) sistem loguna `RoleChanged` olayı olarak eklenir.
- `AuditLog` formatı:
  - `ActionType`: RoleChanged
  - `Details`: “User X role changed from Viewer to Admin by Y”
- Bu kayıtlar silinemez.

### Refresh Token Rotation
- Refresh token her yenilemede eski token geçersiz hale gelir.
- Refresh token çalınması durumunda tüm aktif tokenlar iptal edilir.
- Token’lar AES ile şifrelenerek DB’de tutulur.

### IP Whitelisting
- `SystemSettings` tablosunda `AllowedIPRanges` alanı tanımlanır.
- Kullanıcı girişi sırasında IP kontrolü yapılır.
- Erişim yalnızca izinli ağlardan mümkündür.

### Security Reports
- `/api/reports/security` endpoint’i, son 30 günde gerçekleşen güvenlik olaylarını (login fail, role change, 2FA failure) raporlar.
- Yalnızca Admin rolü erişebilir.
  
