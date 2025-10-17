<!-- ARCHITECTURE NOTE: This system manages REMOTE Windows DHCP Servers via API/PowerShell -->

# Projects & Issues

## 1. Project Scaffolding & Setup
Set up a robust, layered solution including API, domain logic, infrastructure, and common/shared libraries to provide a maintainable baseline for all other features.

### 1.1 Issue: Solution Yapısının Oluşturulması
**Issue description**:  
Establish a modular solution architecture with clear separation of concerns: Presentation.API, Application, Domain, Infrastructure, and Common projects. **Critical: Implement strict dependency flow to prevent circular references.**

**Acceptance criteria**:
- Presentation.API build pipeline includes Tailwind CSS integration according to project-rules
- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- **Implement correct dependency flow**: Presentation→Application→Domain, Infrastructure→(Application+Domain)
- **No circular references** between projects - verify with `dotnet build`
- Mark this task as done when verified by the user, and suggest moving on to the next task
- The solution contains Presentation.API, Application, Domain, Infrastructure, and Common projects.
- **ValueObject base class is implemented** in Domain layer
- **IPAddress and MACAddress ValueObjects** are created with validation
- Dependencies flow only from outer to inner layers, not vice versa.
- Each layer references only the minimum required downstream layers.
- A `/health` endpoint is accessible and returns status 200.
- Each project builds successfully individually and as part of the whole solution.
- **Dependency injection container** is configured in Presentation.API
- README documents structure and dependency guidelines.

**Dev tips**:
- Use `dotnet new sln`, `dotnet new webapi`, and `dotnet new classlib` to create solution and projects.
- Use solution folders to organize and improve navigation.
- `Presentation.API` should act as startup/default entry point.
- **Follow exact dependency rules from README.md** - Infrastructure does NOT reference Presentation.API
- Validate and document the dependency graph using visual tools/extensions.
- **Create ValueObject base class first**, then IPAddress and MACAddress implementations

### 1.2 Issue: EF Core & SQL Server Bağlantısı
**Issue description**:  
Integrate Entity Framework Core with SQL Server and set up an `ApplicationDbContext` in the Infrastructure layer. **Implement ValueObject EF Core conversions.** 

**IMPORTANT - Remote DHCP Server Architecture**: 
- This application manages **remote Windows DHCP Servers**, not local ones
- The database acts as a **local replica/cache** of remote DHCP server data
- Data will be fetched from remote servers via Windows DHCP Server PowerShell/API
- Multiple remote DHCP servers can be managed through this single web application
- The database schema mirrors the structure of Windows DHCP Server API outputs (Get-DhcpServerv4Scope, Get-DhcpServerv4Reservation, etc.)
- Add ServerId/ServerName entity for tracking remote DHCP servers
- Design DhcpServer entity with connection details (hostname, credentials management)

**Database Design Guidelines**:
- **Use standard INT or BIGINT for Primary Keys** (e.g., Id, ScopeId, ReservationId)
- **Use standard Foreign Key relationships** with proper naming conventions (e.g., ScopeId references Scopes.Id)
- **NO GUIDs/UIDs for primary keys** - use auto-increment integer identity columns
- Follow conventional relational database patterns for better performance and simplicity

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- `ApplicationDbContext` is correctly defined and placed in Infrastructure.
- **All entities use INT/BIGINT identity columns as Primary Keys** (no GUIDs)
- **Foreign Key relationships use standard integer references** (e.g., ScopeId INT NOT NULL FOREIGN KEY)
- **Database schema is designed to mirror Windows DHCP Server API outputs** (not internal DHCP tables)
- **Consider entity design for multi-server management** (e.g., ServerId/ServerName fields where appropriate)
- **ValueObject EF Core conversions** are configured for IPAddress and MACAddress
- Entity properties match the structure of data returned from Windows DHCP PowerShell commands
- At least one migration is created and successfully applied to the database.
- Connection string is stored in `appsettings.json` (not hardcoded).
- Running `dotnet ef database update` provisions the schema.
- **Sample entity using ValueObjects** (e.g., Scope with IPAddress properties matching DHCP API output)
- Database is ready to store replicated data from remote Windows DHCP servers
- Sensitive info in connection string is not checked into VCS.
- Errors in database connection surface meaningful messages in logs.

**Dev tips**:
- Use `dotnet ef migrations add InitialCreate` to validate setup.
- **Configure entities with `.HasKey(e => e.Id)` and `.Property(e => e.Id).ValueGeneratedOnAdd()`**
- **Use `.HasOne().WithMany().HasForeignKey()` for relationships** with integer FKs
- **Research Windows DHCP PowerShell cmdlet outputs** (Get-DhcpServerv4Scope, Get-DhcpServerv4Reservation) to understand remote server data structure
- Design entities based on remote DHCP API response structure, not internal DHCP database tables
- **Think about multi-server scenarios**: Add server identification fields to entities where needed
- Use strong-typed configuration objects in `Presentation.API` for DB config.
- Verify proper null handling for connection string retrieval.
- **Configure ValueObject conversions** in OnModelCreating using HasConversion
- Consider data synchronization and caching strategies for remote server data
- Add sample entities that reflect actual remote DHCP server data structure
- Use SQL Server Express/localdb for local dev and allow for prod override.
- Plan for future remote DHCP server connectivity and data synchronization features
- **Example entity structure**:
```csharp
  public class Scope
  {
      public int Id { get; set; } // Primary Key - auto-increment
      public int ServerId { get; set; } // Foreign Key to Server
      public string Name { get; set; }
      public IPAddress RangeStart { get; set; } // ValueObject
      public IPAddress RangeEnd { get; set; } // ValueObject
  }
```
### 1.3 Issue: Logging & Exception Middleware
**Issue description**:  
Establish global exception handling middleware and centralized logging using Serilog or the built-in provider for robust diagnostics.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- All unhandled exceptions are caught and returned as JSON error responses.
- **ValueObject validation exceptions** are properly handled and return meaningful error messages
- API call start/stop, status code, and correlation id are logged to console and file.
- Sensitive details are omitted from logs.
- Logging behavior can be configured via `appsettings.json`.
- Logging infrastructure does not degrade application performance.
- Error and request logs can be easily correlated for troubleshooting.

**Dev tips**:
- Use Serilog for flexibility; configure sinks for file and console.
- Wrap exception handling in `app.UseExceptionHandler` or custom middleware.
- Use correlation IDs for traceability (per-request).
- Logs should be structured (JSON) for easier parsing.
- **Handle ValueObject creation exceptions** specifically (ArgumentException from invalid IP/MAC)
- Plan for future integration with AuditLog infrastructure.

---

## 2. Project: Identity & Access Management
Implement user authentication and authorization using ASP.NET Core Identity and support JWT-based login, as well as role-based access control (Admin/Viewer).

### 2.1 Issue: User Entity & Identity Entegrasyonu
**Issue description**:  
Integrate ASP.NET Core Identity and set up a custom `AppUser` entity, including roles, for secure user management.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- Custom `AppUser` entity derives from `IdentityUser`.
- Additional fields for email and role are included.
- `AspNetUsers` and related tables are generated and migrated.
- User registration and login endpoints are working.
- Default admin user is seeded on initial migration.
- Strong password rules enforced on registration.

**Dev tips**:
- Override `OnModelCreating` for Identity table configuration.
- Use role management APIs to seed roles (Admin, Viewer).
- Use Identity scaffolding to generate UI quickly if needed.
- Test password policies and lockout behavior.
- Consider implementing user email confirmation for extra security.

### 2.2 Issue: Login Endpoint (JWT)
**Issue description**:  
Create a login endpoint that verifies credentials and issues a JWT token for authenticated access.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- `POST /auth/login` accepts user credentials and issues JWT for valid users.
- Incorrect credentials return 401 Unauthorized with a proper error message.
- JWT includes user id, email, and role claims.
- Token expiry is set to 15 minutes; refresh token endpoint exists.
- JWT secret and expiry settings reside in configuration.
- Expired or tampered tokens are properly rejected on any API call.

**Dev tips**:
- Use `JwtSecurityTokenHandler` to craft custom claims.
- Store refresh tokens securely (e.g., DB or Redis).
- Use role claims for downstream authorization checks.
- Document token structure and how to obtain/refresh.
- Use middleware for JWT validation.

### 2.3 Issue: Role-Based Authorization
**Issue description**:  
Enforce role-based access so that Admin users can perform all operations, while Viewers have read-only access.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- Admin role has full CRUD permissions on all core entities.
- Viewer role is restricted to GET/listing endpoints.
- Attempted POST/PUT/DELETE by Viewer receives 403 Forbidden.
- Roles are assigned and checked at user management and claims.
- Role checks are enforced at controller/action level.
- Permission changes are immediately effective upon role update.

**Dev tips**:
- Apply `[Authorize(Roles="Admin")]` and `[Authorize(Roles="Admin,Viewer")]` as needed.
- Use policy-based authorization for fine-grained control.
- Review endpoints for correct role coverage.
- Consider UI hints for disabled/inaccessible operations for Viewers.

---

## 3. Project: DHCP Scope Management
Enable management of DHCP scopes, including definition, validation, and full CRUD lifecycle via API. **Uses ValueObjects for IP address validation.**

### 3.1 Issue: Scope Entity & Migration
**Issue description**:  
Design an entity to represent DHCP scopes using **IPAddress ValueObjects** and create the corresponding migration.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- `Scope` entity includes fields for Name, Subnet, **RangeStart (IPAddress ValueObject)**, **RangeEnd (IPAddress ValueObject)**, and Options.
- Migration generates the `Scopes` table with proper constraints.
- **IPAddress ValueObjects automatically validate** IP format during entity creation
- Each scope's IP range does not overlap with existing scopes (business rule in Domain).
- Unique index on `Name` column.
- **EF Core ValueObject conversions** are properly configured
- All migrations apply without errors in fresh DB.

**Dev tips**:
- **Use IPAddress ValueObjects instead of strings** for RangeStart/RangeEnd
- Implement validation logic in Domain layer using ValueObjects, not in API
- Seed sample scope data for dev/UI development.
- Document edge case handling for overlapping ranges.
- Configure EF Core conversions properly in ApplicationDbContext.

### 3.2 Issue: Scope CRUD Servisleri
**Issue description**:  
Implement application-level services to handle creation, update, deletion, and retrieval of DHCP scopes, enforcing business logic with **ValueObject validation**.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- Add, Update, Delete, and List methods are implemented.
- **ValueObject validation** automatically enforces IP format rules
- Business rules (such as name uniqueness and valid ranges) are enforced.
- Attempts to violate constraints return meaningful errors.
- **Invalid IP addresses are rejected** at service layer via ValueObject exceptions
- Each service method is asynchronous and cancellation-aware.
- Data validation errors do not crash the system.

**Dev tips**:
- Apply the command/query pattern (CQRS) for service calls.
- Use FluentValidation or similar for input checks.
- **Handle ValueObject creation exceptions** (ArgumentException for invalid IPs)
- Map DTOs for input/output separation.
- Centralize shared validation logic.
- Throw domain-specific exceptions for rule violations.

### 3.3 Issue: Scope API Endpointleri
**Issue description**:  
Expose RESTful endpoints for managing DHCP scopes, enforcing validation and authorization with **ValueObject support**.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- CRUD endpoints: `GET /scopes`, `POST /scopes`, `PUT /scopes/{id}`, `DELETE /scopes/{id}` function correctly.
- Endpoints reject requests with invalid data (400 Bad Request).
- **Invalid IP addresses in requests return clear error messages** via ValueObject validation
- Only authorized users (Admin) can modify scopes.
- GET endpoints support filtering and paging.
- Successful operations return resource representations.
- Errors and validation issues are returned as consistent problem details.

**Dev tips**:
- Use ASP.NET Core attribute routing and model binding.
- Map Domain entities to DTOs for API responses.
- **Handle ValueObject conversion in DTOs** (string to IPAddress and back)
- Integrate controller actions with application services.
- Add OpenAPI/Swagger support for endpoint documentation.
- Ensure API responses fit RESTful conventions.

---

## 4. Project: Reservation Management
Manage DHCP reservations for devices, including single and batch (CSV) operations, with strong validation and error handling using **ValueObjects**.

### 4.1 Issue: Reservation Entity & Migration
**Issue description**:  
Design reservation entity using **IPAddress and MACAddress ValueObjects** and relations to manage reserved IP/MAC per scope, and create database migration.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- `Reservations` table is added with FK to Scopes.
- Fields include **MACAddress ValueObject** (unique per scope) and **IPAddress ValueObject**.
- **ValueObject validation** automatically enforces MAC/IP format rules
- Reservation enforces uniqueness constraints (MAC, IP in scope).
- Migration applies cleanly with no errors.
- **EF Core ValueObject conversions** are configured for both IP and MAC
- Referential integrity ensures orphan reservations cannot exist.
- Sample data can be seeded for dev.

**Dev tips**:
- Use composite unique index on (ScopeId, MacAddr).
- **MACAddress ValueObject handles format validation** automatically
- Consider future extensibility (expiry dates, device info).
- **Configure both IPAddress and MACAddress conversions** in EF Core.

### 4.2 Issue: Tekil Rezervasyon Ekleme
**Issue description**:  
Allow a client to add a single reservation in a scope, enforcing all validation and overlap rules using **ValueObjects**.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- `POST /reservations` accepts reservation requests for a given scope.
- **Invalid IP/MAC formats are rejected** automatically via ValueObject validation
- Requests with duplicate IP/MAC in the same scope are rejected (409 Conflict).
- Success returns created reservation details.
- Error case includes clear error message (which field is duplicated or invalid).
- **ValueObject validation errors** return specific format error messages
- Operation is idempotent—retrying same request does not cause duplicates.
- Only Admin role can create reservations.

**Dev tips**:
- Run uniqueness checks at both application and database levels.
- Use model validation for required/format fields.
- **Catch ValueObject creation exceptions** and return appropriate HTTP status codes
- Implement clear API problem responses for user feedback.
- Ensure all business rules are covered in controller/service layer.
- Document endpoint usage in Swagger/OpenAPI.

### 4.3 Issue: Toplu Rezervasyon (CSV Import)
**Issue description**:  
Enable batch-creation of reservations from uploaded CSV files with robust error reporting for invalid or duplicate records using **ValueObject validation**.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- `POST /reservations/import` accepts CSV upload and creates multiple reservations atomically (all-or-nothing).
- **Invalid IP/MAC formats in CSV are detected** via ValueObject validation
- Invalid records are reported in response with error details.
- If any line fails, no reservations are created (transactional).
- Response returns per-row success/failure information.
- **ValueObject format errors** are clearly reported with row numbers
- File upload supports reasonable size limits and protects against injection.
- Endpoint access is restricted to Admins.

**Dev tips**:
- Validate CSV rigorously (header, row count, data type).
- Parse and validate each row before writing to the DB.
- **Use ValueObject.Create() to validate each IP/MAC** during CSV processing
- Use transactions to ensure atomic import.
- Provide specific line numbers and errors for failed records.
- Allow for future extension to handle large/bulk async processing.

---

## 5. Project: Log & Audit
Provide auditing and traceability by capturing key data modifications and API requests for compliance and diagnostic purposes.

### 5.1 Issue: AuditLog Entity & Migration
**Issue description**:  
Create a dedicated table/entity for audit logs to track user actions, timestamp, resource, and operation details.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- `AuditLogs` table is added with fields: Id, UserId, Action, Resource, Timestamp, Details.
- All CREATE/UPDATE/DELETE operations are logged.
- **ValueObject validation failures** are logged with details
- UserId can be null for system actions.
- Migration applies successfully on any environment.
- Data is only writable via server process (API/Service).
- Table is indexed for efficient querying.

**Dev tips**:
- Add support for extensible custom fields as needed.
- Store serialized details (e.g., JSON) for before/after state.
- Use UTC timestamps and robust date handling.
- **Log ValueObject validation attempts** for security analysis
- Plan for log retention/archival strategies.

### 5.2 Issue: Request Logging Middleware
**Issue description**:  
Implement middleware to log incoming API requests, including user, endpoint, request/response codes, and error details as needed.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- Middleware logs method, path, status code, request ID, and user info.
- Each request is logged once, regardless of normal or failed completion.
- **ValueObject validation failures** are logged with sanitized details
- Sensitive data is masked or omitted from all logs.
- Logging does not significantly increase response time.
- Logs are written both to file and console.
- Middleware can be enabled/disabled via configuration.

**Dev tips**:
- Use ActionFilters or full middleware for easy plug/unplug.
- Structure log fields (not free-form text).
- Use correlation ID from incoming headers, or generate when missing.
- **Don't log sensitive IP/MAC data** in clear text
- Integrate with other logging infrastructure (Serilog, etc).
- Ensure "fire-and-forget" non-blocking log writes.

### 5.3 Issue: Log Listeleme & Filtreleme API
**Issue description**:  
Expose API endpoints to retrieve log and audit entries, supporting flexible filtering, sorting, and paging.

**Acceptance criteria**:

- Read through the tech-plan.md file and follow the technical guidelines
- Follow the Claude-specific best practices outlined in README.md
- Mark this task as done when verified by the user, and suggest moving on to the next task
- `GET /logs` supports filtering by date, user, action, resource.
- Pagination parameters (page, size) work and are required.
- Endpoint only accessible to Admin users.
- Fetching logs has no observable impact on application performance.
- Results are sorted by timestamp desc by default.
- API response schema is documented.

**Dev tips**:
- Use efficient DB pagination (e.g., `Skip`/`Take`).
- Add sorting and filtering indexes on table as needed.
- Use DTOs for response; avoid exposing sensitive internal IDs.
- Integrate filtering via query string or request body as appropriate.
- Document log schema for consumers.

### 5.4 Issue: Log Archiving & Cleanup
**Amaç:** Eski log kayıtlarını otomatik arşivleyip sistem performansını korumak.
**Acceptance Criteria:**
- `ILogArchiverService` Application katmanında tanımlanır.
- `LogCleanupScheduler` IHostedService olarak 24 saatte bir çalışır.
- 90 günü geçen loglar `.zip` dosyalarına taşınır.
- İşlem detayları `AuditLog` tablosuna kaydedilir.

### 6.1 Issue: DHCP Server Entity & Management
- DhcpServer entity: Id, Name, IPAddress, ConnectionType, Status
- Server bağlantı testleri ve durumu izleme
- Sunucu ekleme/düzenleme/silme işlemleri

### 6.2 Issue: Remote Connection Services (Interface Planlaması Güncellendi)
Issue description:
Uygulama katmanında (Application Layer) kullanılacak olan IDhcpService arayüzünün metot imzalarının tanımlanması ve bu metotların, Infrastructure katmanındaki gerçek PowerShell/WMI bağlantı servislerini çağıracak şekilde planlanması. (Mock servis ile başlayacak.)

Kritik Metot İmzaları Örnekleri (Application/IDhcpService'te tanımlanacak):
- `Task<DhcpServerStatusDto> GetServerStatusAsync(Guid serverId);`
- `Task<IReadOnlyList<ScopeDto>> GetScopesAsync(Guid serverId);`
- `Task<IPReservationResult> CreateReservationAsync(Guid serverId, ReservationData data);`
- `Task<bool> PingServerAsync(Guid serverId);`
- `Task<IPAddress?> GetNextAvailableIpAsync(Guid scopeId);`
- `Task<bool> ReleaseReservationAsync(Guid reservationId);`

**Acceptance criteria**:
- Application katmanında IDhcpService arayüzü ve yukarıdaki gibi kritik metot imzaları tanımlanmış olmalı.
- Infrastructure katmanında, geliştirme için kullanılacak olan MockDhcpService implementasyonu mevcut olmalı.
- Sunucu bağlantı kimlik bilgileri güvenli bir şekilde yönetilmeli.

### 6.3 Issue: Data Synchronization Engine
- Uzak sunuculardan veri çekme
- Delta senkronizasyonu
- Çakışma çözümü algoritmaları

### 6.4 Issue: Lease Management Core Implementation

**Issue description**:
DHCP sunucularından anlık kiralama (lease) verilerini okumak ve bu veriyi ValueObject'ler ile listelemek için gerekli altyapıyı kur. Bu, IDhcpService arayüzünün genişletilmesini ve Domain katmanına yeni bir Entity/DTO eklenmesini gerektirir.

**Acceptance criteria**:
- Domain/DTOs altında **DhcpLeaseDto** (veya benzeri bir isim) oluşturulmalı. Bu DTO, IPAddress ve MACAddress ValueObject'lerini içermelidir.
- Application/Services/IDhcpService arayüzüne aşağıdaki metot imzası eklenmeli:
  - `Task<IReadOnlyList<DhcpLeaseDto>> GetActiveLeasesAsync(Guid serverId, string? scopeId = null);`
- Infrastructure/Services/MockDhcpService implementasyonunda, sahte (mock) kiralama verilerini döndüren metot yazılmalı.
- Application katmanında, kiralama verisini döndürmek için bir sorgu (Query) (`GetServerLeasesQuery`) tanımlanmalı.

### 6.5 Issue: Lease Management Frontend Implementation

**Issue description:**
Kullanıcıların uzak DHCP sunucularından anlık kiralama (lease) verilerini görüntüleyebileceği `/leases` sayfasının implementasyonu.

**Acceptance criteria:**
- `/leases` Razor Page oluşturulmalı
- Sunucu ve Scope bazında filtreleme yapılabilmeli
- Lease durumu (Active, Expiring, Expired) renk kodlu gösterilmeli
- Süresi 24 saatten az kalan kiralamalar sarı arka planla vurgulanmalı (bg-yellow-100)
- IPAddress ve MACAddress ValueObject'lerinden gelen veriler düzgün görüntülenmeli
- Sayfalama (pagination) desteği olmalı
- Export to CSV özelliği eklenebilir (opsiyonel)

**Dev tips:**
- `GetActiveLeasesQuery` handler'ını Application katmanında kullan
- Lease DTO'ları UI'da düzgün maplenmelidir
- Alpine.js ile filtreleme interaktif olmalı
- Tailwind CSS ile responsive tasarım uygulanmalı

## 7. System Settings Module

### 7.1 Issue: System Settings Entity & Configuration
Issue description:
Uygulamanın genel ayarlarını (senkronizasyon aralığı, oturum zaman aşımı vb.) tutacak `SystemSetting` Entity'sinin Domain katmanında, ayar DTO'larının Application katmanında tanımlanması ve Infrastructure katmanında Repository ile DB erişiminin sağlanması.

**Acceptance criteria**:
- Domain/Entities altında SystemSetting Entity'si oluşturulmalı.
- Application/Features altında Settings/Get, Update komut/sorguları tanımlanmalı.
- SystemSetting ValueObject/Entity alanları: `SyncFrequencyInMinutes`, `SessionTimeoutInMinutes`, `AuditLogRetentionDays` gibi kritik ayarları içermeli.
- Ayarlar sadece **Admin** rolüne sahip kullanıcılar tarafından güncellenebilir olmalı.

## 8. Windows DHCP Service (PowerShell/WMI) Entegrasyonu

### 8.1 Issue: Mock Servisten Gerçek Servise Geçiş (WindowsDhcpService)

**Issue description**:
IDhcpService arayüzünün, Infrastructure katmanında `MockDhcpService` yerine, gerçek Windows DHCP sunucularıyla PowerShell ve/veya WMI kullanarak iletişim kuracak olan `WindowsDhcpService` sınıfı ile implemente edilmesi. Bu, projenin en kritik adımıdır. Sınıfın, Domain ValueObject'lerini kullanarak (IPAddress, MACAddress) sunucu ile iletişim kurması gerekir.

- Add `CredentialManager` to Infrastructure for secure credential storage.
- Integrate with Azure Key Vault or environment secrets for production.
- Ensure all PowerShell/WMI calls are audited in `AuditLog` with masked details.
- Use `Kerberos` authentication for domain-joined environments; fallback to NTLM otherwise.


**Acceptance criteria**:
- Infrastructure/Services altında **WindowsDhcpService.cs** sınıfı oluşturulmalı.
- Sınıf, **IDhcpService** arayüzünü implemente etmelidir.
- Metotlar (örneğin `GetScopesAsync`, `CreateReservationAsync`), gerçek PowerShell komutlarını uzaktan çağırmak için bir altyapı (`System.Management.Automation` veya benzeri) kullanmalıdır.
- Sunucu bağlantı bilgileri (credentials, adres) güvenli bir şekilde alınmalı (tercihen `System Settings` modülünden).
- Hata yönetimi (örneğin uzaktaki sunucuya erişilememesi) `IDhcpService` tarafından tanımlanan özel Domain/Application Exception'ları ile yapılmalıdır.

### 8.2 Issue: PowerShell Remoting Infrastructure
- System.Management.Automation NuGet paketi
- PSCredential güvenli storage (encrypted)
- Connection pool yönetimi
- Retry policy (Polly kullanılabilir)
- Timeout handling

### 8.3 Issue: WMI Alternative Implementation  
- System.Management namespace
- Win32_DHCPServerConfiguration class
- CIM cmdlet'leri entegrasyonu
---
## 9. Project: Backup & Disaster Recovery

### 9.1 Issue: Backup Entity & Configuration
**Amaç:** Sistem yapılandırmalarının ve DHCP verilerinin yedeklenmesi.

**Acceptance Criteria:**
- Domain/Entities altında `BackupJob` ve `BackupHistory` Entity’leri oluşturulmalı.
- Infrastructure’da `BackupService` sınıfı tanımlanmalı.
- `IBackupService` arayüzü Application katmanında yer almalı.
- Servis; yedekleme, geri yükleme ve zamanlama işlemlerini desteklemeli.
- Veriler `.bak` veya `.zip` olarak `AppData/Backups` dizinine kaydedilmeli.
- Dosyalar AES ile şifrelenmeli, anahtar ortam değişkeninden alınmalı.
- İşlem sonrası `AuditLog` tablosuna “BackupCreated” veya “RestorePerformed” girişi yapılmalı.

### 9.2 Issue: Backup API Endpoints
**Amaç:** Yedekleme/Geri yükleme işlemlerini yönetecek API uç noktalarının oluşturulması.

- `POST /api/backups/create` → yeni yedekleme başlatır  
- `GET /api/backups` → geçmiş yedekleri listeler  
- `POST /api/backups/restore/{id}` → seçilen yedeği geri yükler  
- İşlemler yalnızca Admin rolü için erişilebilir olmalı.  
- Hatalar kullanıcı dostu Türkçe mesajlarla dönmeli.

### 9.3 Issue: Backup Scheduler
**Amaç:** Belirli aralıklarla (ör. günlük 02:00) otomatik yedekleme yapan zamanlayıcı eklemek.

- Infrastructure katmanında `IHostedService` kullanılarak `BackupScheduler` eklenmeli.  
- Varsayılan aralık SystemSettings tablosundan okunmalı (`BackupFrequencyInMinutes`).  
- Başarısız yedekler yeniden deneme (retry) politikasıyla çalışmalı.
---

## 10. Project: Monitoring & Notification

### 10.1 Issue: Alert & Notification Entities
**Amaç:** DHCP sunucu sağlığını izleyip uyarı üretmek.

**Acceptance Criteria:**
- Domain/Entities altına `AlertRule`, `SystemAlert`, `Notification` sınıfları eklenmeli.
- `IMonitoringService` ve `INotificationService` arayüzleri Application katmanına eklenmeli.
- Infrastructure’da `MonitoringService` ve `NotificationService` implementasyonları oluşturulmalı.
- Uyarılar AuditLog’a ve Notification tablosuna kaydedilmeli.

### 10.2 Issue: Monitoring Scheduler
**Amaç:** Sistem metriklerini belirli aralıklarla kontrol etmek.

**Acceptance Criteria:**
- `IHostedService` (BackgroundWorker) ile `MonitoringScheduler` eklenmeli.
- Her 5 dakikada bir `IMonitoringService.CheckSystemHealth()` çağrılmalı.
- Yeni alert oluştuğunda `INotificationService.SendAsync()` tetiklenmeli.

---

## 11. Project: Reports & Analytics

### 11.1 Issue: ReportJob & ReportResult Entities
**Amaç:** Raporlama süreçlerinin temel veri modelini oluşturmak.

**Acceptance Criteria:**
- Domain’e `ReportJob` (rapor planı) ve `ReportResult` (çıktı) entity’leri eklenmeli.
- Infrastructure’da EF Core konfigürasyonları hazırlanmalı.

### 11.2 Issue: ReportService
**Amaç:** DHCP verilerinden rapor üretimi.

**Acceptance Criteria:**
- Application’da `IReportService` arayüzü oluşturulmalı.
- Infrastructure’da `ReportService` implementasyonu yapılmalı.
- CSV/JSON çıktı desteği eklenmeli.
- `AuditLog`’a “ReportGenerated” kaydı yazılmalı.

---

## 12. Project: Multi-Site Management

### 12.1 Issue: Site Entity & Repository
**Amaç:** Farklı fiziksel lokasyonlardaki DHCP sunucularını yönetmek.

**Acceptance Criteria:**
- Domain/Entities altına `Site` sınıfı eklenmeli.
- Infrastructure’da `SiteRepository` oluşturulmalı.
- Application’da `ISiteService` tanımlanmalı.
- UI tarafındaki `/sites` sayfası bu yapıya bağlanacak.

**Dev tips:**
- Quartz.NET veya Hangfire kullanılabilir.
- CSV/JSON üretiminden sonra zipleyip e-posta eki olarak gönder.

---

## 13. Project: Conflict Detection

### 13.1 Issue: ConflictRecord Entity & Service
**Amaç:** IP veya MAC çakışmalarını tespit edip yöneticiyi bilgilendirmek.

**Acceptance Criteria:**
- Domain/Entities altında `ConflictRecord` oluşturulmalı.
- Application katmanında `IConflictDetectionService` arayüzü eklenmeli.
- Infrastructure’da `ConflictDetectionService` EF Core tabanlı implemente edilmeli.
- Çakışma türleri: IPConflict, MACConflict, ReservationLeaseMismatch, ScopeOverlap.
- Sonuçlar `SystemAlert` tablosuna da kaydedilmeli.

**Dev Tips:**
- LINQ sorgularında `group by` ile duplicate IP/MAC tespiti yapılabilir.
- Schedule işlemi için `ConflictDetectionScheduler` (IHostedService) ekle.
- Manuel tetikleme için `/api/conflicts/scan` endpoint’i oluştur.
- UI `/conflicts` sayfası bu endpoint’ten veri çeker.

---

### 13.2 Issue: Conflict Resolution API
**Amaç:** Tespit edilen çakışmaların çözümünü sağlamak.

**Acceptance Criteria:**
- `POST /api/conflicts/{id}/resolve` endpoint’i oluşturulmalı.
- Kullanıcı `resolutionAction` parametresi ile çözüm tipi seçebilmeli (ör. "AutoRelease" veya "ManualReassign").
- Başarılı çözümler `ConflictRecord.IsResolved = true` olarak işaretlenmeli.
- AuditLog’a “ConflictResolved” kaydı eklenmeli.

**Dev Tips:**
- Reservation ve Lease tablolarında değişiklik yapılacaksa işlem atomic olmalı (transaction).
- Critical işlemlerde audit trail mutlaka tutulmalı.

---

## 14. Project: Network Tools

### 14.1 Issue: NetworkToolsService Implementation
**Amaç:** Subnet, CIDR, IP range ve MAC vendor hesaplamalarını sağlayan stateless yardımcı servis.

**Acceptance Criteria:**
- Application katmanında `INetworkToolsService` arayüzü oluşturulmalı.
- Infrastructure katmanında `NetworkToolsService` implementasyonu yapılmalı.
- CIDR/Subnet dönüşümleri doğru hesaplanmalı (ör. /24 ↔ 255.255.255.0).
- IP aralık sayacı (`CountIPsInRange`) doğru değer döndürmeli.
- MAC vendor lookup basit JSON veya txt tablosu üzerinden çalışmalı.

**Dev Tips:**
- IPv4 ile başla, IPv6 desteğini sonraki sürüme bırak.
- Regex tabanlı MAC doğrulama zaten ValueObject’te var — yeniden yazma.
- Test için örnekler:
  - Subnet(192.168.1.0/24) → 256 IP
  - Range(192.168.1.10–192.168.1.50) → 41 IP
  - MAC(00:11:22:33:44:55) → Dell Inc.
  - MAC(001cc0745513) DHCP Server'a bu şekilde kaydediliyor.

---

### 14.2 Issue: API Endpoints for Tools
**Amaç:** Ağ araçları fonksiyonlarını REST API üzerinden kullanılabilir hale getirmek.

**Acceptance Criteria:**
- `POST /api/tools/subnet` → subnet hesaplama
- `POST /api/tools/cidr` → CIDR ↔ mask dönüşümü
- `POST /api/tools/range` → IP aralık uzunluğu
- `GET /api/tools/mac/{mac}` → MAC vendor sorgusu
- Girdi doğrulaması yapılmalı (ValueObject IP/MAC).

**Dev Tips:**
- Basit controller: `ToolsController`.
- Tüm metotlar async olmalı.
- BadRequest senaryolarında Türkçe hata mesajları dönülmeli.