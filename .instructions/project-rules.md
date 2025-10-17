<!-- ARCHITECTURE NOTE: This system manages REMOTE Windows DHCP Servers via API/PowerShell -->

# Project Rules - DHCP Management

## ⚠️ CODE GENERATION PROTOCOL (MANDATORY)
**Before generating any code, Claude verifies these checkpoints step by step.
If any checkpoint fails, it must pause generation and ask for clarification:**

### Pre-Generation Checklist
1. **Dependency Flow Verification**
   - ✅ Presentation.API → Application only
   - ✅ Application → Domain only  
   - ✅ Infrastructure → Application + Domain
   - ✅ NO circular references exist
   - ✅ Run mental `dotnet build` - would it succeed?

2. **ValueObject Implementation**
   - ✅ IPAddress ValueObject used (NOT string) for IP fields
   - ✅ MACAddress ValueObject used (NOT string) for MAC fields
   - ✅ ValueObject.Create() factory method used
   - ✅ Private constructors with validation implemented

3. **Code Completeness**
   - ✅ ALL required using statements included at top
   - ✅ System.Text.RegularExpressions for MAC validation
   - ✅ System.Net for IP validation
   - ✅ No missing namespace references

4. **EF Core Configuration**
   - ✅ ValueObject HasConversion() configured in OnModelCreating
   - ✅ Proper string ↔ ValueObject conversion implemented
   - ✅ MaxLength constraints applied

5. **Educational Requirements**
   - ✅ Explanation provided in Turkish
   - ✅ WHY explained, not just HOW
   - ✅ Beginner-friendly language used
   
## 🔧 Build & Frontend Integration Rules

**Amaç:**  
.NET 8 backend ve Tailwind CSS frontend bileşenlerinin tek komutla (`dotnet build` veya `dotnet publish`) derlenebilmesini sağlamak.  
Bu yapı, CI/CD süreci olmadan da manuel olarak tüm build işlemlerini otomatikleştirir.

**Ne zaman uygulanır:**  
➡️ Task 1.1 (Solution Setup) tamamlanırken, `Presentation.API` projesi oluşturulduktan hemen sonra.

**Nereye eklenir:**  
➡️ Sadece `Presentation.API` projesi dizinine (root klasörüne).  
➡️ `.csproj` dosyasına ek yapılır, ayrıca `package.json` ve `tailwind.config.js` dosyaları da aynı klasöre eklenir.

---

### ⚙️ Yapılacaklar

#### 1. Presentation.API.csproj dosyasına ekle
Aşağıdaki XML bloğunu `.csproj` dosyasının sonuna ekle:

```xml
<Target Name="BuildFrontend" BeforeTargets="Build">
  <Exec Command="npm install" WorkingDirectory="$(ProjectDir)" />
  <Exec Command="npm run build" WorkingDirectory="$(ProjectDir)" />
</Target>

#### 2. package.json oluştur
Aynı klasörde aşağıdaki içeriğe sahip package.json dosyasını oluştur:

{
  "name": "dhcp-frontend",
  "version": "1.0.0",
  "scripts": {
    "build": "npx tailwindcss -i ./wwwroot/css/app.css -o ./wwwroot/css/app.min.css --minify",
    "watch": "npx tailwindcss -i ./wwwroot/css/app.css -o ./wwwroot/css/app.min.css --watch"
  },
  "devDependencies": {
    "tailwindcss": "^3.4.0",
    "autoprefixer": "^10.4.16",
    "postcss": "^8.4.31"
  }
}
```
#### 3. tailwind.config.js oluştur
```
module.exports = {
  content: [
    './Pages/**/*.{cshtml,razor,html}',
    './Views/**/*.{cshtml,razor,html}',
    './wwwroot/js/**/*.js'
  ],
  theme: {
    extend: {},
  },
  plugins: [],
};

module.exports = {
  content: [
    './Pages/**/*.{cshtml,razor,html}',
    './Views/**/*.{cshtml,razor,html}',
    './wwwroot/js/**/*.js'
  ],
  theme: {
    extend: {},
  },
  plugins: [],
};
```
#### Doğrulama Kriterleri

> npm install
> npm run build

**CRITICAL**: If ANY checkbox fails, STOP and request clarification before generating code.

## Architecture & Dependencies

## MANDATORY PRE-COMMIT CHECKLIST ⚠️
Before generating ANY code, Claude MUST verify:
- ✅ **Dependency Flow**: Presentation→Application→Domain; Infrastructure→(Application+Domain)
- ✅ **No Circular References**: Run `dotnet build` mentally - does it pass?
- ✅ **ValueObject Usage**: Are IPAddress/MACAddress used instead of strings?
- ✅ **Using Statements**: Are ALL required namespaces included?
- ✅ **EF Core Conversions**: Are ValueObject HasConversion() configured in OnModelCreating?
- ✅ **Turkish Explanations**: Is the explanation in Turkish and educational?

## Remote DHCP Server Architecture
- **This application manages REMOTE Windows DHCP Servers**, not local ones
- Database is a **local replica/cache** of remote server data
- All entities must consider **multi-server context** (add ServerId where applicable)
- Data flows: Remote DHCP → PowerShell/API → Application → Database
- Changes flow back: Database → Application → PowerShell/API → Remote DHCP

# Project Rules - DHCP Management

## Architecture & Dependencies
- **STRICT DEPENDENCY FLOW**: Presentation.API → Application → Domain; Infrastructure → Application + Domain
- **NO CIRCULAR REFERENCES**: Always verify dependencies with `dotnet build` before committing
- **ValueObject Pattern**: All domain primitives (IP, MAC) must use ValueObject base class with validation
- **Layer Isolation**: Domain layer must remain pure - no external dependencies except Common

## Code Generation Guidelines
- **Entity Definition**: Always specify full entity structure including ValueObject properties
- **EF Core Integration**: Configure ValueObject conversions in OnModelCreating
- **Validation**: Place all business rules in Domain layer using ValueObjects

## Project Structure Rules
```
DHCPManagementSolution/
├── Presentation.API/           # ASP.NET Core Web API (entry point)
├── Application/                # Use cases, DTOs, service interfaces  
├── Domain/                     # Entities, value objects, business rules
├── Infrastructure/             # EF Core, repositories, DHCP integration
├── Common/                     # Helpers, exceptions, constants

```

## Package Management Rules
- **EF Core packages**: ALL go to Infrastructure project only
- **Identity packages**: Go to Infrastructure project only  
- **JWT packages**: Go to Presentation.API project only

## Naming & Conventions
- **C# Standards**: PascalCase for classes/methods, camelCase for fields/variables
- **Project References**: Follow dependency rules strictly - Infrastructure does NOT reference Presentation.API
- **ValueObjects**: Always use Create() factory method, never public constructors
- **DTOs**: Separate input/output DTOs, never expose Domain entities directly

## Code Quality Requirements
- **XML Documentation**: All public classes and methods must have XML comments
- **Exception Handling**: Global exception middleware for unhandled exceptions
- **Logging**: Structured logging with correlation IDs for all operations
- **Validation**: ValueObject validation at domain level, never in controllers

## Security & Authentication
- **JWT**: Stateless tokens with proper claims (user id, email, role)
- **Authorization**: Role-based access control (Admin, Viewer)
- **Sensitive Data**: Never log IP/MAC addresses in clear text
- **User Secrets**: Use for development, environment variables for production

## DHCP Integration
- **Mock First**: Start with MockDhcpService in Infrastructure
- **Interface Driven**: Define IDhcpService interface in Application layer
- **Error Handling**: Robust error handling for Windows DHCP API failures
- **Future Ready**: Design for PowerShell/WMI integration

## Performance Considerations
- **EF Core**: Use proper indexing on IP, MAC, ScopeId fields
- **Pagination**: Required for all list endpoints
- **Async/Await**: All data access operations must be asynchronous
- **Connection Management**: Use proper DbContext scoping

## Development Workflow
1. **Read Requirements**: Always review task acceptance criteria
2. **Design First**: Plan entities and ValueObjects before coding
3. **Verify Dependencies**: Check dependency graph after changes

## Remote DHCP Error Handling

### Connection Errors:
- **Timeout (30s)**: Retry 3 times with exponential backoff
- **Authentication Fail**: Log + Admin notification
- **Network Unreachable**: Mark server as offline

### PowerShell Errors:
- **Cmdlet Not Found**: Version compatibility check
- **Access Denied**: Credential re-verification
- **WinRM Disabled**: User guidance with setup steps

### User Feedback:
- Never show raw PowerShell errors
- Translate to user-friendly Turkish messages
- Provide actionable next steps

## API Documentation Rules
- All APIs must include Swagger/OpenAPI documentation.
- Use `/swagger` for endpoint testing during development.
- Version all API routes (e.g., `/api/v1/scopes`).
- Keep backward compatibility when adding new endpoints.

## API Security Enhancements
- All JWT tokens must support refresh via /auth/refresh endpoint.
- RateLimiterMiddleware required for production.
- External clients must use API keys (future module).

## Remote DHCP Error Handling Rules

### Connection Errors
- Timeout (30s): 3 retry, exponential backoff
- Authentication Fail: Log + Admin notification
- Network Unreachable: Server otomatik olarak “Offline” işaretlenir

### PowerShell Errors
- Cmdlet Not Found → Windows versiyonu uyumsuzluğu uyarısı
- Access Denied → Kullanıcıya “Yetki eksikliği” bildirimi
- WinRM Disabled → Kullanıcıya “Uzaktan PowerShell erişimi devre dışı” mesajı

### User Feedback
- Ham PowerShell hataları son kullanıcıya gösterilmez.
- Her hata için Türkçe, açıklayıcı mesaj gösterilir.
- UI tarafında önerilen aksiyonlar: “Ayarları Kontrol Et”, “Yeniden Dene”

## Manual Testing & QA Policy

### Test Planı
- Unit test zorunlu değildir, ancak manuel test senaryoları dokümante edilmelidir.
- Test dökümanı: `/docs/testing-scenarios.md`
- Her modül için minimum testler:
  - Authentication: Login, JWT expiry, refresh
  - DHCP Integration: Mock server testleri
  - Reservation CRUD: Ekleme, silme, çakışma tespiti
  - Backup/Restore: Arşiv kontrolü, AES doğrulama
  - Log Export: Admin-only kontrolü

### QA Checklist
- EF Core Migration hatasız çalışıyor mu?
- API endpoint’leri Swagger’da doğru görünüyor mu?
- PowerShell bağlantısı offline modda graceful şekilde kapanıyor mu?
- UI form validasyonları IP/MAC ValueObject formatına uygun mu?

## Security Expansion Rules

- **Token Rotation:** Refresh token yenilemesi sırasında eski tokenlar otomatik olarak iptal edilmelidir.
- **AuditLog Enforcement:** Tüm kritik olaylar (login fail, role change, credential rotation) `AuditLog`’da tutulmalıdır.
- **IP Whitelisting:** Yalnızca izin verilen IP aralıklarından login yapılabilir.
- **Credential Storage:** AES-256 ile şifrelenmiş olarak saklanır, plaintext erişim kesinlikle yasaktır.
- **Rate Limiting:** Auth endpoint’leri için dakika başına 10 istek sınırı uygulanır.
- **Session Expiry:** Oturum süresi 15 dakikadan fazla olamaz, inaktif oturumlar otomatik olarak kapatılır.