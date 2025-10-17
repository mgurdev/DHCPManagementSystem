# DHCP Management System - UI/UX Specifications

## Technology Stack & Design System

### Frontend Architecture
- **Framework**: ASP.NET Core Razor Pages (Server-side rendering)
- **CSS Framework**: Tailwind CSS v3.4+ (utility-first approach)
- **JavaScript**: Alpine.js v3.x (minimal, reactive components)
- **Icons**: Heroicons (SVG-based, modern)
- **Charts**: Chart.js for dashboard visualizations
- **Notifications**: Toastr.js for toast messages
- **Modals**: SweetAlert2 for confirmations

### Design Principles
- **Modern & Clean**: Minimal interface with focus on functionality
- **Responsive First**: Mobile-friendly design
- **Accessibility**: WCAG 2.1 AA compliant
- **Performance**: Fast loading, optimized for network operations

## Color Palette & Branding

### Primary Colors
```css
--primary-50: #eff6ff
--primary-500: #3b82f6  /* Main brand blue */
--primary-600: #2563eb
--primary-700: #1d4ed8
```

### Status Colors
```css
--success: #10b981    /* Active, Online, Success */
--warning: #f59e0b    /* Warning, Expiring */
--danger: #ef4444     /* Error, Offline, Critical */
--info: #06b6d4       /* Information, Neutral */
```

### Semantic Colors
```css
--gray-50: #f9fafb    /* Background */
--gray-100: #f3f4f6   /* Card backgrounds */
--gray-200: #e5e7eb   /* Borders */
--gray-600: #4b5563   /* Secondary text */
--gray-900: #111827   /* Primary text */
```

## Layout Structure

### Main Layout
```
┌─────────────────────────────────────────────┐
│  Top Navigation Bar (Fixed)                 │
├─────────────┬───────────────────────────────┤
│             │                               │
│   Sidebar   │    Main Content Area          │
│  (Fixed)    │    (Scrollable)               │
│             │                               │
│  - Logo     │  ┌─ Breadcrumb                │
│  - Menu     │  ├─ Page Header               │
│  - User     │  ├─ Action Bar                │
│             │  └─ Content Cards             │
│             │                               │
└─────────────┴───────────────────────────────┘
```

### Responsive Breakpoints
- **Mobile**: 320px - 768px (Collapsed sidebar)
- **Tablet**: 768px - 1024px (Condensed sidebar)
- **Desktop**: 1024px+ (Full sidebar)

## Page Specifications

### 1. Login Page (`/login`)

#### Layout
```
┌─────────────────────────────────────────────┐
│                                             │
│    ┌─────────────────────────────────┐      │
│    │                                 │      │
│    │           DHCP Manager          │      │
│    │                                 │      │
│    │  ┌─────────────────────────┐    │      │
│    │  │     Email Address       │    │      │
│    │  └─────────────────────────┘    │      │
│    │                                 │      │
│    │  ┌─────────────────────────┐    │      │
│    │  │       Password          │    │      │
│    │  └─────────────────────────┘    │      │
│    │                                 │      │
│    │  [ ] Remember me                │      │
│    │                                 │      │
│    │  ┌─────────────────────────┐    │      │
│    │  │        LOGIN            │    │      │
│    │  └─────────────────────────┘    │      │
│    │                                 │      │
│    └─────────────────────────────────┘      │
│                                             │
└─────────────────────────────────────────────┘
```

#### Features
- Clean, centered card design
- Company logo/branding
- Validation feedback
- Loading states
- "Remember me" functionality
- Forgot password link
- Session timeout warning

### 2. Dashboard (`/dashboard`)

#### Layout Components
```
┌─ Statistics Cards (4 across on desktop, stacked on mobile)
├─ Server Status Overview (Grid view)
├─ Recent Activity Timeline (Latest 10 actions)
├─ Quick Actions Panel (Common tasks)
└─ Chart Widgets (IP allocation, Server load)
```

#### Statistics Cards
1. **Total DHCP Servers**
   - Count + status indicators
   - Online/Offline ratio
   
2. **Total Scopes**
   - Active scopes count
   - Growth trend indicator
   
3. **Active Leases**
   - Current lease count
   - Utilization percentage
   
4. **Available IPs**
   - Free IP count
   - Pool capacity indicator

#### Server Status Grid
```
┌─────────────┬─────────────┬─────────────┐
│ Server-01   │ Server-02   │ Server-03   │
│ ● Online    │ ● Online    │ ○ Offline   │
│ 15 Scopes   │ 8 Scopes    │ 12 Scopes   │
│ 89% Used    │ 67% Used    │ N/A         │
└─────────────┴─────────────┴─────────────┘
```

### 3. DHCP Servers Management (`/servers`)

#### Page Header
```
DHCP Servers                    [+ Add Server]
Manage remote DHCP server connections
```

#### Server List Table
| Status | Server Name | IP Address | Scopes | Last Sync | Actions |
|--------|-------------|------------|---------|-----------|---------|
| ● | SERVER-01 | 192.168.1.10 | 15 | 2 min ago | [Edit] [Test] [Sync] [Delete] |
| ○ | SERVER-02 | 192.168.1.11 | 8 | Failed | [Edit] [Test] [Retry] [Delete] |

#### Add/Edit Server Modal
```
┌─────────────────────────────────────────┐
│  Add DHCP Server                    [X] │
├─────────────────────────────────────────┤
│                                         │
│  Server Name: [________________]        │
│  IP Address:  [________________]        │
│  Description: [________________]        │
│                                         │
│  Connection Method:                     │
│  ○ Windows PowerShell Remoting          │
│  ○ WMI                                  │
│                                         │
│  Credentials:                           │
│  Username:    [________________]        │
│  Password:    [________________]        │
│                                         │
│              [Test Connection]          │
│                                         │
│          [Cancel]    [Save]             │
└─────────────────────────────────────────┘
```

### 4. Scopes Management (`/scopes`)

#### Page Header
```
DHCP Scopes                     [+ Add Scope] [Import]
Manage DHCP scope configurations across all servers
```

#### Filters & Search
```
┌─ Server: [All Servers ▼] 
├─ Status: [All Status ▼]
├─ Search: [Search scopes...]
└─ [Apply Filters] [Clear]
```

#### Scopes Grid View
```
┌─────────────────┬─────────────────┬─────────────────┐
│ Scope: Office   │ Scope: Guest    │ Scope: Lab      │
│ Server: SRV-01  │ Server: SRV-01  │ Server: SRV-02  │
│ 192.168.1.0/24  │ 192.168.2.0/24  │ 192.168.3.0/24  │
│ ████████░░ 80%  │ ████░░░░░░ 40%  │ ██████████ 95%  │
│ 200/250 Used    │ 100/250 Used    │ 238/250 Used    │
│                 │                 │                 │
│ [View] [Edit]   │ [View] [Edit]   │ [View] [Edit]   │
└─────────────────┴─────────────────┴─────────────────┘
```

#### Scope Details Modal
```
┌─────────────────────────────────────────┐
│  Scope Details: Office Network     [X]  │
├─────────────────────────────────────────┤
│                                         │
│  Server: SERVER-01                      │
│  Subnet: 192.168.1.0/24                 │
│  Range:  192.168.1.100 - 192.168.1.200  │
│  Status: ● Active                       │
│                                         │
│  ┌─ Utilization ────────────────────┐   │
│  │ ████████████████░░░░ 80%         │   │
│  │ 160 Used / 200 Total             │   │
│  │ 40 Available                     │   │
│  └──────────────────────────────────┘   │
│                                         │
│  ┌─ Recent Activity ────────────────┐   │
│  │ • Reservation added (10:30 AM)   │   │
│  │ • Lease expired (09:15 AM)       │   │
│  │ • Reservation deleted (08:45 AM) │   │
│  └──────────────────────────────────┘   │
│                                         │
│  [View Reservations] [Edit] [Sync]      │
└─────────────────────────────────────────┘
```

## 5. Reservation Management Page (/reservations)

### 5.1 Reservation List (Index) Page

**Amaç:** Tüm sunuculardaki veya seçilen bir kapsamdaki IP/MAC rezervasyonlarını listelemek, filtrelemek ve yönetmek.

**Temel Kontroller:**

| Kontrol | Açıklama | Tailwind Sınıfları (Örnek) |
| :--- | :--- | :--- |
| **Başlık** | `Rezervasyon Yönetimi` | `text-2xl font-semibold text-gray-900` |
| **Eylem Düğmeleri** | `[+ Yeni Rezervasyon Ekle]` (Primary), `[Toplu Ekle (Import)]` (Secondary) | `bg-primary-600`, `bg-gray-200` |
| **Filtreler** | Sunucu Seçimi (Dropdown), Kapsam Seçimi (Dropdown), Durum (Aktif/Süresi Dolmuş) | `w-full md:w-1/4` |
| **Arama Çubuğu** | IP Adresi, MAC Adresi, Açıklama, Kullanıcı adı ile arama yapabilme | `w-full md:w-1/4` |

**Tablo Kolonları (Responsive/Masaüstü):**

1.  **IP Adresi** (ValueObject, Primary Link)
2.  **MAC Adresi** (ValueObject)
3.  **Kapsam (Scope)** (Link, Kapsam detayına gider)
4.  **Sunucu (Server)** (Link, Sunucu detayına gider)
5.  **Açıklama / Kullanıcı**
6.  **Oluşturulma Tarihi**
7.  **Eylemler** (`[Düzenle]`, `[Sil/Bırak (Release)]` ikon düğmeleri)

**UX Akışı:**
- Tablo üzerinde satıra tıklandığında rezervasyon detayları sağ tarafta bir flyout panel (Alpine.js) içinde gösterilir.
- `[Sil/Bırak]` eylemi öncesi `SweetAlert2` ile kullanıcıdan **onay** alınır.
- Boş IP sorgulama butonu (tercihe bağlı).

### 5.2 Reservation Creation/Edit Form (/reservations/create, /reservations/edit/{id})

**Amaç:** Yeni rezervasyon kaydı oluşturmak veya mevcut bir kaydı düzenlemek.

**Form Alanları:**

| Alan | Tip | Kısıtlamalar |
| :--- | :--- | :--- |
| **IP Adresi** | Text Input | Zorunlu, **IPAddress ValueObject** formatında (Client-side validation) |
| **MAC Adresi** | Text Input | Zorunlu, **MACAddress ValueObject** formatında (Client-side validation) |
| **DHCP Sunucusu** | Dropdown | Zorunlu, sadece Admin'in erişebildiği sunucular listelenir. |
| **Kapsam (Scope)** | Dropdown | Zorunlu, seçilen sunucuya ait tüm kapsamlar dinamik olarak yüklenir (Alpine.js/AJAX). |
| **Açıklama / Kullanıcı** | Textarea | Opsiyonel, max 255 karakter. |
| **Oluşturma Tipi** | Hidden | `Reservation` (Form üzerinden gelen kayıtlar için) |

**Eylem Düğmeleri:** `[Kaydet]` (Primary), `[İptal]` (Secondary)

### 5.3 Bulk Reservation Import Page (/reservations/import)

**Amaç:** Bir CSV/Excel dosyası aracılığıyla toplu rezervasyon kaydı yapmak.

**Akış:**

1.  **Dosya Yükleme Alanı:** Dropzone/Input (Tailwind `border-dashed` yapısı ile)
2.  **Sunucu & Kapsam Seçimi:** Import edilecek verilerin atanacağı Sunucu ve Kapsam seçimi (dropdown).
3.  **Örnek Şablon Linki:** Kullanıcının doğru formatta dosya hazırlaması için `[Örnek CSV Şablonu İndir]` butonu.
4.  **Önizleme Tablosu:** Dosya yüklendikten sonra, içeriğin ilk 10 satırı tablo formatında gösterilir. (Hata kontrolü: Geçersiz IP/MAC adresleri kırmızı renkte vurgulanır).
5.  **Onay Butonu:** `[Rezervasyonları Başlat]` (Kritik: İşlem öncesi son onay istenir.)

**UX Notu:** Toplu işlem tamamlandıktan sonra, `Toastr.js` ile başarı/hata özeti gösterilir (`20 kayıt eklendi, 3 kayıt geçersiz MAC adresi nedeniyle atlandı`).

#### Search & Filters
```
┌─ Quick Search: [Search IP, MAC, or Hostname...]
├─ Server:       [All Servers ▼]
├─ Scope:        [All Scopes ▼]
├─ Status:       [All Status ▼]
└─ [Advanced Filters ▼]
```

#### Reservations Table
| IP Address | MAC Address | Hostname | Scope | Server | Status | Actions |
|------------|-------------|----------|--------|---------|---------|---------|
| 192.168.1.10 | 00:11:22:33:44:55 | PRINTER-01 | Office | SRV-01 | Active | [Edit] [Delete] |
| 192.168.1.15 | 00:11:22:33:44:66 | LAPTOP-05 | Office | SRV-01 | Active | [Edit] [Delete] |

#### Add Reservation Form
```
┌─────────────────────────────────────────┐
│  Add New Reservation                [X] │
├─────────────────────────────────────────┤
│                                         │
│  Server:      [SERVER-01 ▼]             │
│  Scope:       [Office Network ▼]        │
│                                         │
│  IP Address:  [192.168.1.___]           │
│  MAC Address: [00:11:22:33:44:55]       │
│  Hostname:    [DEVICE-NAME]             │
│  Description: [Optional description]    │
│                                         │
│  [Check Availability]                   │
│                                         │
│          [Cancel]    [Save]             │
└─────────────────────────────────────────┘
```

#### Bulk Import Interface
```
┌─────────────────────────────────────────┐
│  Bulk Import Reservations           [X] │
├─────────────────────────────────────────┤
│                                         │
│  Server: [SERVER-01 ▼]                  │
│  Scope:  [Office Network ▼]             │
│                                         │
│  Upload Method:                         │
│  ○ CSV File Upload                      │
│  ○ Manual Entry                         │
│                                         │
│  ┌─ Drag & Drop Area ─────────────┐     │
│  │                                │     │
│  │    📁 Click or drag CSV file   │     │
│  │       here to upload           │     │
│  │                                │     │
│  └───────────────────────────────┘     │
│                                         │
│  [Download Template] [Validate] [Import]│
└─────────────────────────────────────────┘
```
### 5.4 Leases Management Page (`/leases`)

**Amaç**: DHCP sunucularından anlık kiralama (lease) verilerini izlemek.

**Gereken Bileşenler (Component)**:
- **Ana Tablo**: Kiralama verilerini listeleyen, sayfalama ve sıralama destekli tablo.
- **Filtreler**:
    - **DHCP Sunucusu Seçimi**: Çoklu sunucu desteği için zorunlu.
    - **Scope Seçimi**: Belirli bir scope'a ait kiralamaları listeleme.
    - **Durum Filtresi**: "Süresi Dolmak Üzere Olan" (Expiring) veya "Süresi Dolmuş" (Expired) kiralamaları filtreleme.
- **Kiralama Detayları Tablo Kolonları**:
    1. Durum (Icon: Yeşil/Sarı/Kırmızı - Aktif, Süresi Dolmak Üzere, Süresi Dolmuş)
    2. IP Adresi (IPAddress ValueObject'ten gelir)
    3. MAC Adresi (MACAddress ValueObject'ten gelir)
    4. İstemci Adı/Host Adı (Client Name)
    5. Kiralama Bitiş Zamanı (Expires)
    6. Eylemler (Gelecekteki "Release" butonu için şimdilik boş/placeholder)

**UI/UX Kuralı**: Süresi 24 saatten az kalmış kiralamalar, Tailwind'in `bg-yellow-100` veya `text-warning` renkleriyle görsel olarak vurgulanmalıdır.

### 5.4 Lease Management - Interaction Patterns

#### Auto-Refresh Logic (Alpine.js)
```javascript
function leasesList() {
  return {
    leases: [],
    loading: false,
    autoRefresh: true,
    refreshInterval: 60000, // 60 seconds
    
    init() {
      this.fetchLeases();
      this.startAutoRefresh();
    },
    
    async fetchLeases() {
      this.loading = true;
      const response = await fetch('/api/leases?serverId=X&scopeId=Y');
      this.leases = await response.json();
      this.loading = false;
    },
    
    startAutoRefresh() {
      if (this.autoRefresh) {
        setInterval(() => this.fetchLeases(), this.refreshInterval);
      }
    }
  }
}
Expiring Soon Alert (< 24h)

Row background: bg-yellow-50
Border: border-l-4 border-yellow-400
Icon: ⚠️ warning symbol
```

DHCP Leases (Read-Only)                [🔄 Refresh] [📤 Export]
View active IP leases from all DHCP servers

#### Filters & Search
┌─ Quick Filters ──────────────────────────────────┐
│ Server:  [All Servers ▼]                         │
│ Scope:   [All Scopes ▼]                          │
│ Status:  [🟢 Active | 🟡 Expiring | ⚪ All]       │
│ Search:  [IP, MAC, or Client Name...]            │
└───────────────────────────────────────────────────┘

#### Leases Table (ValueObject Display)
| Status | IP Address | MAC Address | Client Name | Lease Start | Lease End | Scope | Actions |
|--------|------------|-------------|-------------|-------------|-----------|-------|---------|
| 🟢 Active | 192.168.1.100 | 00:11:22:33:44:55 | LAPTOP-01 | 2025-10-03 08:00 | 2025-10-04 08:00 | Office | [📋 Details] |
| 🟡 Expiring | 192.168.1.101 | 00:11:22:33:44:66 | PRINTER-02 | 2025-10-02 10:00 | 2025-10-03 10:00 | Office | [📋 Details] [⚠️ Alert] |

#### Lease Details Modal (Flyout Panel)
```
┌─────────────────────────────────────────────────┐
│ Lease Details: 192.168.1.100              [X]  │
├─────────────────────────────────────────────────┤
│                                                 │
│ ┌─ Basic Information ─────────────────────────┐ │
│ │ IP Address:    192.168.1.100 (ValueObject) │ │
│ │ MAC Address:   00:11:22:33:44:55 (VO)      │ │
│ │ Client Name:   LAPTOP-01                   │ │
│ │ Scope:         Office Network              │ │
│ │ Server:        SERVER-01                   │ │
│ └─────────────────────────────────────────────┘ │
│                                                 │
│ ┌─ Lease Timeline ────────────────────────────┐ │
│ │ Granted:       2025-10-03 08:00:00         │ │
│ │ Last Renewed:  2025-10-03 12:30:00         │ │
│ │ Expires:       2025-10-04 08:00:00         │ │
│ │ Duration:      24 hours                    │ │
│ │ Time Left:     19h 30m (⏰ 81% remaining)  │ │
│ └─────────────────────────────────────────────┘ │
│                                                 │
│ [🔄 Refresh Data] [📋 Copy Info] [❌ Close]     │
└─────────────────────────────────────────────────┘
```

#### Critical UI/UX Rules
- **Expiring Soon (< 24h):** Satır `bg-yellow-100 text-yellow-900` ile vurgulanır
- **Expired Leases:** Satır `bg-red-50 text-red-700` ile işaretlenir
- **Active Leases:** Normal `bg-white` arka plan
- **Auto-refresh:** Her 60 saniyede bir otomatik yenileme (Alpine.js polling)

### 6. Search & Lookup (`/search`)

#### Universal Search Interface
```
┌─────────────────────────────────────────┐
│  Universal IP/MAC Search                │
├─────────────────────────────────────────┤
│                                         │
│  ┌─ Search Query ──────────────────┐     │
│  │ [Enter IP address or MAC...]    │     │
│  │                          [🔍]   │     │
│  └────────────────────────────────┘     │
│                                         │
│  Search Options:                        │
│  ☑ All Servers                          │
│  ☑ Include Historical Data              │
│  ☑ Show Conflicts                       │
│                                         │
└─────────────────────────────────────────┘
```

#### Search Results
```
┌─ Search Results for "192.168.1.10"
├─ Found in 2 locations:
│
├─ ✅ Active Reservation
│  │ Server: SERVER-01
│  │ Scope: Office Network (192.168.1.0/24)
│  │ MAC: 00:11:22:33:44:55
│  │ Hostname: PRINTER-01
│  │ Status: Active
│  │ Created: 2024-01-15 by admin@domain.com
│
└─ ⚠️ Conflict Detected
   │ Server: SERVER-02
   │ Scope: Branch Office (192.168.1.0/24)
   │ Same IP in different scope!
   │ [Resolve Conflict]
```

### 7. Logs & Audit (`/logs`)

#### Log Filters
```
┌─ Date Range: [2024-01-01] to [2024-01-31]
├─ User:       [All Users ▼]
├─ Action:     [All Actions ▼]
├─ Server:     [All Servers ▼]
├─ Level:      [All Levels ▼]
└─ [Apply] [Clear] [Export CSV]
```

#### Log Timeline
```
┌─ Timeline View
│
├─ 🕒 10:30 AM - Today
│  │ admin@domain.com
│  │ ➕ Added reservation: 192.168.1.25
│  │ Server: SERVER-01, Scope: Office
│
├─ 🕒 09:15 AM - Today  
│  │ helpdesk@domain.com
│  │ 🔍 Searched for MAC: 00:11:22:33:44:55
│  │ Result: Found in Office scope
│
├─ 🕒 08:45 AM - Today
│  │ System
│  │ ⚠️ Server connection failed: SERVER-02
│  │ Error: Authentication timeout
│
└─ [Load More...]
```

### 8. User Management (`/admin/users`)

#### Users Table
| Avatar | Name | Email | Role | Last Login | Status | Actions |
|--------|------|-------|------|------------|---------|---------|
| 👤 | John Doe | john@company.com | Admin | 2 hours ago | Active | [Edit] [Disable] |
| 👤 | Jane Smith | jane@company.com | Viewer | 1 day ago | Active | [Edit] [Disable] |

#### Add User Modal
```
┌─────────────────────────────────────────┐
│  Add New User                       [X] │
├─────────────────────────────────────────┤
│                                         │
│  Personal Information:                  │
│  Full Name:  [________________]         │
│  Email:      [________________]         │
│                                         │
│  Access Control:                        │
│  Role:       [Viewer ▼]                 │
│                                         │
│  Scope Permissions:                     │
│  ☑ Office Network (SERVER-01)           │
│  ☐ Guest Network (SERVER-01)            │
│  ☑ Branch Office (SERVER-02)            │
│                                         │
│  Initial Password:                      │
│  ○ Generate temporary password          │
│  ○ User sets password on first login    │
│                                         │
│          [Cancel]    [Create User]      │
└─────────────────────────────────────────┘
```

## Component Library

### Navigation Components

#### Sidebar Menu
```
┌─ DHCP Manager
├─ 🏠 Dashboard
├─ 🖥️ DHCP Servers
│   ├─ All Servers
│   ├─ Add Server
│   └─ Server Health
├─ 📊 Scopes
│   ├─ All Scopes
│   ├─ Add Scope
│   └─ Scope Analytics
├─ 📝 Reservations
│   ├─ All Reservations
│   ├─ Add Reservation
│   └─ Bulk Import
├─ 🔍 Search & Lookup
├─ 📋 Logs & Audit
└─ ⚙️ Administration
    ├─ User Management
    ├─ Role Management
    └─ System Settings
```

#### Breadcrumb
```
🏠 Dashboard > 🖥️ DHCP Servers > 📊 Scopes > Office Network
```

### Status Indicators

#### Server Status
- 🟢 **Online**: Green circle
- 🔴 **Offline**: Red circle  
- 🟡 **Warning**: Yellow triangle
- ⚪ **Unknown**: Gray circle

#### Connection Status
- ✅ **Connected**: Green checkmark
- ❌ **Failed**: Red X
- ⏳ **Connecting**: Spinning loader
- ⚠️ **Timeout**: Yellow warning

### Data Visualization

#### IP Utilization Bar
```
████████████████░░░░ 80%
160 used / 200 total (40 available)
```

#### Usage Trend Chart
```
┌─ Last 30 Days Usage ────────────────┐
│                                     │
│ 100% ┤                             │
│  80% ┤     ╭─╮                     │
│  60% ┤   ╭─╯ ╰╮                    │
│  40% ┤ ╭─╯    ╰─╮                  │
│  20% ┤╭╯        ╰─╮                │
│   0% └┴─────────────────────────────│
│      1    7   14   21   28   30     │
└─────────────────────────────────────┘
```

### Form Elements

#### Input Field with Validation
```
┌─ Label with Required Indicator
│  IP Address *
├─ Input Field
│  [192.168.1.___________] 
├─ Validation State
│  ✅ Valid IP address format
└─ Help Text
   Enter a valid IPv4 address
```

#### Dropdown with Search
```
┌─ Server Selection
│  [SERVER-01                    ▼]
│  └─ 🔍 Search servers...
│      ├─ SERVER-01 (192.168.1.10)
│      ├─ SERVER-02 (192.168.1.11)
│      └─ Add New Server...
```

### Action Buttons

#### Primary Actions
```
[➕ Add Reservation] [📁 Import] [🔄 Sync All]
```

#### Secondary Actions
```
[✏️ Edit] [👁️ View] [🗑️ Delete]
```

#### Bulk Actions
```
☑ Select All    [🗑️ Delete Selected] [📤 Export]
```

## Mobile Responsive Design

### Mobile Navigation
```
┌─────────────────────────────────────────┐
│ ☰ DHCP Manager              👤 Profile │
├─────────────────────────────────────────┤
│                                         │
│ [Tap to expand menu]                    │
│                                         │
└─────────────────────────────────────────┘
```

### Mobile Menu Overlay
```
┌─────────────────────────────────────────┐
│ ✕ Close                                 │
├─────────────────────────────────────────┤
│ 🏠 Dashboard                            │
│ 🖥️ DHCP Servers                         │
│ 📊 Scopes                               │
│ 📝 Reservations                         │
│ 🔍 Search                               │
│ 📋 Logs                                 │
│ ⚙️ Settings                             │
│                                         │
│ ─────────────────────                   │
│ 👤 Profile                              │
│ 🚪 Logout                               │
└─────────────────────────────────────────┘
```

### Mobile Cards (Stacked Layout)
```
┌─────────────────────────────────────────┐
│ SERVER-01                          🟢   │
│ 192.168.1.10                            │
│ 15 Scopes • 89% Used                    │
│ Last sync: 2 min ago                    │
│ [View] [Edit] [Sync]                    │
├─────────────────────────────────────────┤
│ SERVER-02                          🔴   │
│ 192.168.1.11                            │
│ 8 Scopes • Connection Failed            │
│ Last sync: 1 hour ago                   │
│ [View] [Edit] [Retry]                   │
└─────────────────────────────────────────┘
```

## Performance Considerations

### Loading States
- **Skeleton screens** for table data
- **Progress indicators** for bulk operations
- **Lazy loading** for large datasets
- **Infinite scroll** for logs and long lists

### Caching Strategy
- **Client-side caching** for static data
- **Real-time updates** via SignalR (future)
- **Optimistic updates** for form submissions
- **Background sync** for server data

### Data Table Optimization
- **Virtual scrolling** for large datasets
- **Server-side pagination** with search
- **Column sorting** and filtering
- **Export functionality** with progress tracking

## Accessibility Features

### Keyboard Navigation
- **Tab order** follows logical flow
- **Skip links** for main content
- **Keyboard shortcuts** for common actions
- **Focus indicators** clearly visible

### Screen Reader Support
- **ARIA labels** on all interactive elements
- **Semantic HTML** structure
- **Live regions** for dynamic updates
- **Alternative text** for visual elements

### Color & Contrast
- **WCAG AA compliance** (4.5:1 ratio)
- **Color-blind friendly** palette
- **High contrast mode** support
- **Text scaling** up to 200%

## Error Handling & User Feedback

### Error States
```
┌─ Connection Error
│  ⚠️ Unable to connect to SERVER-01
│     • Check server status
│     • Verify network connectivity
│     • Review credentials
│  [Retry] [Check Settings]
```

### Success Notifications
```
🎉 Reservation added successfully!
   IP: 192.168.1.25 → MAC: 00:11:22:33:44:55
   [View Reservation] [Add Another]
```

### Validation Feedback
```
❌ Invalid MAC address format
   Please use format: XX:XX:XX:XX:XX:XX
   Example: 00:11:22:33:44:55
```

## Security Considerations

### Authentication UI
- **Session timeout warnings**
- **Two-factor authentication support**
- **Password strength indicators**
- **Account lockout notifications**

### Data Protection
- **Masked sensitive data** in logs
- **Audit trail visibility**
- **Permission denied messages**
- **Secure form handling**

### 9. System Settings (`/admin/settings`)

#### Settings Tabs
```
┌─ General ─┬─ Servers ─┬─ Security ─┬─ Notifications ─┐
│           │           │            │                 │
│ [Active]  │           │            │                 │
└───────────┴───────────┴────────────┴─────────────────┘
```

#### General Settings Panel
```
┌─ Application Settings ─────────────────────┐
│                                            │
│ Application Name: [DHCP Manager]           │
│ Session Timeout:  [15 minutes ▼]          │
│ Date Format:      [DD/MM/YYYY ▼]          │
│ Time Zone:        [UTC+3 ▼]               │
│                                            │
│ ┌─ Sync Settings ─────────────────────┐    │
│ │ Auto Sync Interval: [5 minutes ▼]   │    │
│ │ ☑ Enable background sync            │    │
│ │ ☑ Sync on startup                   │    │
│ │ ☑ Email sync reports                │    │
│ └─────────────────────────────────────┘    │
│                                            │
│ [Save Changes] [Reset to Defaults]         │
└────────────────────────────────────────────┘
```

#### Security Settings Panel
```
┌─ Security Policies ────────────────────────┐
│                                            │
│ Password Policy:                           │
│ Min Length:        [8 characters]          │
│ ☑ Require uppercase letters               │
│ ☑ Require numbers                         │
│ ☑ Require special characters              │
│                                            │
│ Session Security:                          │
│ JWT Expiry:        [15 minutes ▼]         │
│ ☑ Force logout on browser close           │
│ ☑ Enable audit logging                    │
│                                            │
│ IP Restrictions:                           │
│ [+ Add Allowed IP Range]                   │
│ 192.168.1.0/24    [Active]   [Remove]     │
│ 10.0.0.0/8        [Active]   [Remove]     │
│                                            │
│ [Save Security Settings]                   │
└────────────────────────────────────────────┘
```

### 10. Role Management (`/admin/roles`)

#### Roles Overview
```
┌─ System Roles ─────────────────────────────┐
│                                            │
│ ┌─ Administrator ─────────────────────┐     │
│ │ Full system access                  │     │
│ │ • All DHCP servers                  │     │
│ │ • User management                   │     │
│ │ • System settings                   │     │
│ │ 3 users assigned                    │     │
│ │ [Edit] [View Users]                 │     │
│ └────────────────────────────────────┘     │
│                                            │
│ ┌─ DHCP Manager ──────────────────────┐     │
│ │ DHCP operations only                │     │
│ │ • View/Edit scopes                  │     │
│ │ • Manage reservations               │     │
│ │ • View logs                         │     │
│ │ 8 users assigned                    │     │
│ │ [Edit] [View Users]                 │     │
│ └────────────────────────────────────┘     │
│                                            │
│ ┌─ Viewer ───────────────────────────┐     │
│ │ Read-only access                    │     │
│ │ • View scopes                       │     │
│ │ • Search reservations               │     │
│ │ • View own activity logs            │     │
│ │ 15 users assigned                   │     │
│ │ [Edit] [View Users]                 │     │
│ └────────────────────────────────────┘     │
│                                            │
│ [+ Create Custom Role]                     │
└────────────────────────────────────────────┘
```

#### Create/Edit Role Modal
```
┌─────────────────────────────────────────────┐
│ Create Custom Role                      [X] │
├─────────────────────────────────────────────┤
│                                             │
│ Role Name:        [Network Operator]        │
│ Description:      [Limited network access]  │
│                                             │
│ ┌─ Permissions ──────────────────────────┐   │
│ │                                        │   │
│ │ Server Management:                     │   │
│ │ ☐ Add/Remove servers                   │   │
│ │ ☑ View server status                   │   │
│ │ ☐ Modify server settings               │   │
│ │                                        │   │
│ │ Scope Management:                      │   │
│ │ ☑ View scopes                          │   │
│ │ ☑ Create/Edit scopes                   │   │
│ │ ☐ Delete scopes                        │   │
│ │                                        │   │
│ │ Reservation Management:                │   │
│ │ ☑ View reservations                    │   │
│ │ ☑ Add reservations                     │   │
│ │ ☑ Edit reservations                    │   │
│ │ ☐ Delete reservations                  │   │
│ │ ☑ Bulk import                          │   │
│ │                                        │   │
│ │ Administration:                        │   │
│ │ ☐ User management                      │   │
│ │ ☐ System settings                      │   │
│ │ ☑ View audit logs                      │   │
│ │                                        │   │
│ └────────────────────────────────────────┘   │
│                                             │
│ Scope Restrictions:                         │
│ ☑ Limit to specific scopes                  │
│ [Select Scopes...]                          │
│                                             │
│           [Cancel]    [Save Role]           │
└─────────────────────────────────────────────┘
```

### 11. Server Health & Monitoring (`/monitoring`)

#### System Health Dashboard
```
┌─ System Overview ──────────────────────────┐
│                                            │
│ ┌─ Service Status ─────┬─ Performance ──┐   │
│ │ 🟢 Web Application   │ CPU: 12%       │   │
│ │ 🟢 Database          │ Memory: 45%    │   │
│ │ 🟡 Sync Service      │ Disk: 67%      │   │
│ │ 🟢 Auth Service      │ Network: Good  │   │
│ └─────────────────────┴───────────────┘   │
│                                            │
│ ┌─ DHCP Servers Status ─────────────────┐   │
│ │                                        │   │
│ │ SERVER-01  🟢 Online    Last: 1 min    │   │
│ │ SERVER-02  🔴 Offline   Last: 2 hours  │   │
│ │ SERVER-03  🟡 Warning   Last: 5 min    │   │
│ │ SERVER-04  🟢 Online    Last: 30 sec   │   │
│ │                                        │   │
│ │ [Refresh All] [View Details]           │   │
│ └────────────────────────────────────────┘   │
│                                            │
│ ┌─ Recent Alerts ───────────────────────┐   │
│ │ ⚠️ SERVER-02 connection timeout        │   │
│ │ 📊 Scope utilization above 90%         │   │
│ │ 🔄 Sync completed for SERVER-01        │   │
│ │ 👤 New user login: jane@company.com    │   │
│ │                                        │   │
│ │ [View All Alerts]                      │   │
│ └────────────────────────────────────────┘   │
└────────────────────────────────────────────┘
```

#### Server Detail Modal
```
┌─────────────────────────────────────────────┐
│ SERVER-01 Health Details                [X] │
├─────────────────────────────────────────────┤
│                                             │
│ 🟢 Status: Online                           │
│ 📡 IP: 192.168.1.10                        │
│ 🔄 Last Sync: 1 minute ago                  │
│ 📊 Scopes: 15 active, 2 inactive            │
│                                             │
│ ┌─ Connection Metrics ──────────────────┐    │
│ │ Response Time: 45ms                   │    │
│ │ Success Rate: 99.8%                   │    │
│ │ Total Requests: 1,247                 │    │
│ │ Failed Requests: 3                    │    │
│ └───────────────────────────────────────┘    │
│                                             │
│ ┌─ Performance Chart ───────────────────┐    │
│ │     Response Time (Last 24h)          │    │
│ │ 100ms ┤                               │    │
│ │  75ms ┤   ╭─╮                         │    │
│ │  50ms ┤ ╭─╯ ╰─╮ ╭─╮                   │    │
│ │  25ms ┤╭╯     ╰─╯ ╰─╮                 │    │
│ │   0ms └┴─────────────────────────────  │    │
│ │       0h  6h  12h  18h  24h           │    │
│ └───────────────────────────────────────┘    │
│                                             │
│ [Test Connection] [Force Sync] [View Logs]  │
└─────────────────────────────────────────────┘
```

### 12. Bulk Operations (`/bulk-operations`)

#### Bulk Operations Dashboard
```
┌─ Bulk Operations Center ───────────────────┐
│                                            │
│ ┌─ Quick Actions ────────────────────────┐  │
│ │                                        │  │
│ │ [📥 Import Reservations]               │  │
│ │ [📤 Export Data]                       │  │
│ │ [🔄 Bulk Sync Servers]                 │  │
│ │ [🗑️ Cleanup Expired Leases]            │  │
│ │                                        │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Recent Operations ────────────────────┐  │
│ │                                        │  │
│ │ 🟢 Import completed (15 reservations)  │  │
│ │    2024-01-15 10:30 AM                 │  │
│ │                                        │  │
│ │ 🟡 Sync in progress (SERVER-02)        │  │
│ │    Started: 2024-01-15 10:25 AM        │  │
│ │    Progress: ████████░░ 80%            │  │
│ │                                        │  │
│ │ ❌ Export failed (Permission denied)    │  │
│ │    2024-01-15 09:45 AM                 │  │
│ │    [View Error Details]                │  │
│ │                                        │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Scheduled Operations ─────────────────┐  │
│ │                                        │  │
│ │ 🕒 Daily sync at 02:00 AM               │  │
│ │ 🕒 Weekly backup at Sunday 01:00 AM     │  │
│ │ 🕒 Monthly cleanup at 1st day 03:00 AM  │  │
│ │                                        │  │
│ │ [Manage Schedule]                      │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 13. Reports & Analytics (`/reports`)

#### Reports Dashboard
```
┌─ Reports & Analytics ──────────────────────┐
│                                            │
│ ┌─ Quick Reports ────────────────────────┐  │
│ │ [📊 IP Utilization Report]             │  │
│ │ [📈 Usage Trends]                      │  │
│ │ [👥 User Activity Summary]             │  │
│ │ [🚨 Security Audit]                    │  │
│ │ [📋 Server Inventory]                  │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Custom Report Builder ────────────────┐  │
│ │                                        │  │
│ │ Data Source: [All Servers ▼]           │  │
│ │ Date Range:  [Last 30 days ▼]          │  │
│ │ Group By:    [Server ▼]                │  │
│ │                                        │  │
│ │ Metrics:                               │  │
│ │ ☑ IP utilization percentage            │  │
│ │ ☑ Reservation count                    │  │
│ │ ☐ Lease duration                       │  │
│ │ ☑ Error count                          │  │
│ │                                        │  │
│ │ [Generate Report] [Save Template]      │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Saved Reports ────────────────────────┐  │
│ │                                        │  │
│ │ Monthly Server Performance             │  │
│ │ Last generated: 2024-01-01             │  │
│ │ [View] [Download] [Schedule]           │  │
│ │                                        │  │
│ │ IP Usage by Department                 │  │
│ │ Last generated: 2024-01-10             │  │
│ │ [View] [Download] [Schedule]           │  │
│ │                                        │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 14. Profile Settings (`/profile`)

#### User Profile Page
```
┌─ User Profile ─────────────────────────────┐
│                                            │
│ ┌─ Personal Information ─────────────────┐  │
│ │                                        │  │
│ │ 👤 Profile Picture                     │  │
│ │ [📁 Upload New Photo]                  │  │
│ │                                        │  │
│ │ Full Name:     [John Doe]              │  │
│ │ Email:         [john@company.com]       │  │
│ │ Role:          Administrator (readonly) │  │
│ │ Department:    [IT Operations]          │  │
│ │                                        │  │
│ │ [Update Profile]                       │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Change Password ──────────────────────┐  │
│ │                                        │  │
│ │ Current Password: [••••••••••••]       │  │
│ │ New Password:     [••••••••••••]       │  │
│ │ Confirm Password: [••••••••••••]       │  │
│ │                                        │  │
│ │ Password Strength: ████████░░ Strong   │  │
│ │                                        │  │
│ │ [Change Password]                      │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Activity Summary ─────────────────────┐  │
│ │                                        │  │
│ │ Last Login:        2024-01-15 08:30 AM │  │
│ │ Total Logins:      1,247               │  │
│ │ Reservations Made: 156                 │  │
│ │ Last Action:       Added reservation   │  │
│ │                    (10 minutes ago)    │  │
│ │                                        │  │
│ │ [View Full Activity]                   │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Preferences ──────────────────────────┐  │
│ │                                        │  │
│ │ ☑ Email notifications                  │  │
│ │ ☐ SMS alerts                           │  │
│ │ ☑ Show tooltips                        │  │
│ │ ☑ Auto-refresh dashboard               │  │
│ │                                        │  │
│ │ Theme:         [Light ▼]               │  │
│ │ Language:      [English ▼]             │  │
│ │ Timezone:      [UTC+3 ▼]               │  │
│ │                                        │  │
│ │ [Save Preferences]                     │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 15. Error Pages

#### 404 Not Found
```
┌─────────────────────────────────────────────┐
│                     🔍                      │
│                                             │
│           Page Not Found                    │
│                                             │
│    The page you're looking for doesn't     │
│    exist or has been moved.                │
│                                             │
│    [🏠 Go to Dashboard] [🔙 Go Back]        │
│                                             │
└─────────────────────────────────────────────┘
```

#### 403 Forbidden
```
┌─────────────────────────────────────────────┐
│                     🚫                      │
│                                             │
│           Access Denied                     │
│                                             │
│    You don't have permission to access     │
│    this resource. Contact your admin.      │
│                                             │
│    [🏠 Go to Dashboard] [📧 Contact Admin]  │
│                                             │
└─────────────────────────────────────────────┘
```

#### 500 Server Error
```
┌─────────────────────────────────────────────┐
│                     ⚠️                      │
│                                             │
│         Something Went Wrong                │
│                                             │
│    An unexpected error occurred. Our       │
│    team has been notified.                 │
│                                             │
│    Error ID: ERR-2024-0115-001             │
│                                             │
│    [🔄 Try Again] [🏠 Go to Dashboard]      │
│                                             │
└─────────────────────────────────────────────┘
```

### 16. Help & Documentation (`/help`)

#### Help Center
```
┌─ Help Center ──────────────────────────────┐
│                                            │
│ 🔍 [Search help articles...]               │
│                                            │
│ ┌─ Quick Start ──────────────────────────┐  │
│ │ 📘 Getting Started Guide               │  │
│ │ 🎯 Adding Your First DHCP Server       │  │
│ │ 📝 Creating Reservations               │  │
│ │ 👥 Managing Users                      │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Feature Guides ───────────────────────┐  │
│ │ 🖥️ DHCP Server Management              │  │
│ │ 📊 Scope Configuration                 │  │
│ │ 📋 Bulk Import/Export                  │  │
│ │ 🔍 Search & Lookup                     │  │
│ │ 📈 Reports & Analytics                 │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Troubleshooting ──────────────────────┐  │
│ │ 🔧 Connection Issues                   │  │
│ │ ⚠️ Common Error Messages               │  │
│ │ 🚨 Authentication Problems             │  │
│ │ 📡 Sync Failures                       │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Contact Support ──────────────────────┐  │
│ │ 📧 Email: support@company.com          │  │
│ │ 📞 Phone: +90 212 xxx xx xx            │  │
│ │ 💬 Live Chat: [Start Chat]             │  │
│ │ 🎫 Submit Ticket: [Create Ticket]      │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 17. Lease Management (`/leases`)

#### Active Leases Overview
```
┌─ Active DHCP Leases ───────────────────────┐
│                                            │
│ ┌─ Filters & Search ─────────────────────┐  │
│ │ Server: [All Servers ▼]                │  │
│ │ Scope:  [All Scopes ▼]                 │  │
│ │ Status: [Active ▼]                     │  │
│ │ Search: [IP, MAC, or Hostname...]      │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Lease Statistics ─────────────────────┐  │
│ │ Total Active: 1,247  │ Expiring: 23    │  │
│ │ Reserved: 156        │ Conflicts: 2    │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ [Refresh] [Export] [Bulk Actions ▼]        │
└────────────────────────────────────────────┘
```

#### Leases Table
```
| Status | IP Address | MAC Address | Hostname | Client Type | Lease Start | Lease End | Scope | Actions |
|--------|------------|-------------|----------|-------------|-------------|-----------|-------|---------|
| 🟢 Active | 192.168.1.100 | 00:11:22:33:44:55 | LAPTOP-01 | Windows 11 | 2024-01-15 08:00 | 2024-01-16 08:00 | Office | [Details] [Release] [Reserve] |
| 🟡 Expiring | 192.168.1.101 | 00:11:22:33:44:66 | PRINTER-02 | Network Device | 2024-01-14 10:00 | 2024-01-15 10:00 | Office | [Details] [Renew] [Reserve] |
```

#### Lease Details Modal
```
┌─────────────────────────────────────────────┐
│ Lease Details: 192.168.1.100            [X] │
├─────────────────────────────────────────────┤
│                                             │
│ ┌─ Lease Information ────────────────────┐   │
│ │ IP Address:    192.168.1.100           │   │
│ │ MAC Address:   00:11:22:33:44:55       │   │
│ │ Hostname:      LAPTOP-01               │   │
│ │ Client ID:     DOMAIN\user01           │   │
│ │ Scope:         Office Network          │   │
│ │ Server:        SERVER-01               │   │
│ └────────────────────────────────────────┘   │
│                                             │
│ ┌─ Lease Timeline ───────────────────────┐   │
│ │ Requested:     2024-01-15 08:00:15     │   │
│ │ Granted:       2024-01-15 08:00:16     │   │
│ │ Last Renewed:  2024-01-15 12:30:22     │   │
│ │ Expires:       2024-01-16 08:00:16     │   │
│ │ Duration:      24 hours                │   │
│ └────────────────────────────────────────┘   │
│                                             │
│ ┌─ Client Information ───────────────────┐   │
│ │ OS Version:    Windows 11 Pro          │   │
│ │ User Agent:    DHCP Client 10.0.22000  │   │
│ │ First Seen:    2024-01-10 09:15:30     │   │
│ │ Total Leases:  47                      │   │
│ └────────────────────────────────────────┘   │
│                                             │
│ [Convert to Reservation] [Release] [Renew]  │
└─────────────────────────────────────────────┘
```

### 18. Conflict Resolution (`/conflicts`)

#### Conflicts Dashboard
```
┌─ IP/MAC Conflicts Detection ───────────────┐
│                                            │
│ ┌─ Active Conflicts ─────────────────────┐  │
│ │ ⚠️ Critical: 2  │ 🔶 Warning: 5        │  │
│ │ 📊 Resolved: 18 │ 📈 This Week: +3     │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Conflict Types ───────────────────────┐  │
│ │ • Duplicate IP across scopes           │  │
│ │ • MAC address conflicts                │  │
│ │ • Reservation vs lease mismatch        │  │
│ │ • Scope overlap detection              │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ [Run Conflict Scan] [Auto-Resolve] [Export]│
└────────────────────────────────────────────┘
```

#### Conflict Resolution Wizard
```
┌─────────────────────────────────────────────┐
│ Resolve Conflict: Duplicate IP          [X] │
├─────────────────────────────────────────────┤
│                                             │
│ ⚠️ IP Address 192.168.1.100 found in:       │
│                                             │
│ ┌─ Location 1 ───────────────────────────┐   │
│ │ Server: SERVER-01                      │   │
│ │ Scope: Office Network                  │   │
│ │ Type: Active Lease                     │   │
│ │ MAC: 00:11:22:33:44:55                 │   │
│ │ Hostname: LAPTOP-01                    │   │
│ │ ○ Keep this allocation                 │   │
│ └────────────────────────────────────────┘   │
│                                             │
│ ┌─ Location 2 ───────────────────────────┐   │
│ │ Server: SERVER-02                      │   │
│ │ Scope: Branch Office                   │   │
│ │ Type: Static Reservation               │   │
│ │ MAC: 00:11:22:33:44:66                 │   │
│ │ Hostname: PRINTER-05                   │   │
│ │ ● Remove this allocation               │   │
│ └────────────────────────────────────────┘   │
│                                             │
│ Resolution Action:                          │
│ ○ Automatic assignment of new IP           │
│ ● Manual IP selection                      │
│ New IP: [192.168.1.___]                    │
│                                             │
│ [Preview Changes] [Apply] [Cancel]          │
└─────────────────────────────────────────────┘
```

### 19. Backup & Restore (`/backup`)

#### Backup Management
```
┌─ Backup & Restore Center ──────────────────┐
│                                            │
│ ┌─ Backup Status ────────────────────────┐  │
│ │ Last Backup: 2024-01-15 02:00 AM       │  │
│ │ Status: ✅ Successful                   │  │
│ │ Size: 45.2 MB                          │  │
│ │ Duration: 2 minutes 15 seconds         │  │
│ │                                        │  │
│ │ Next Scheduled: 2024-01-16 02:00 AM    │  │
│ │ [Run Backup Now] [Download Latest]     │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Backup History ───────────────────────┐  │
│ │ Date            Size     Status  Action │  │
│ │ 2024-01-15     45.2 MB   ✅      [📥]   │  │
│ │ 2024-01-14     44.8 MB   ✅      [📥]   │  │
│ │ 2024-01-13     44.1 MB   ✅      [📥]   │  │
│ │ 2024-01-12     Failed    ❌      [ℹ️]   │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Restore Options ──────────────────────┐  │
│ │ Select Backup: [2024-01-15 ▼]          │  │
│ │                                        │  │
│ │ Restore Components:                    │  │
│ │ ☑ DHCP Server configurations           │  │
│ │ ☑ Scope settings                       │  │
│ │ ☑ Reservations                         │  │
│ │ ☑ User accounts and permissions        │  │
│ │ ☐ System logs (large file)             │  │
│ │                                        │  │
│ │ [Preview Restore] [Start Restore]      │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 20. API Documentation (`/api-docs`)

#### API Explorer
```
┌─ DHCP Management API Documentation ────────┐
│                                            │
│ ┌─ Authentication ───────────────────────┐  │
│ │ Base URL: https://api.dhcp.company.com │  │
│ │ Auth Type: JWT Bearer Token            │  │
│ │ API Version: v1                        │  │
│ │                                        │  │
│ │ [🔑 Get API Key] [📖 Auth Guide]       │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Endpoints ────────────────────────────┐  │
│ │                                        │  │
│ │ 🖥️ DHCP Servers                        │  │
│ │ ├─ GET    /api/v1/servers              │  │
│ │ ├─ POST   /api/v1/servers              │  │
│ │ ├─ PUT    /api/v1/servers/{id}         │  │
│ │ └─ DELETE /api/v1/servers/{id}         │  │
│ │                                        │  │
│ │ 📊 Scopes                              │  │
│ │ ├─ GET    /api/v1/scopes               │  │
│ │ ├─ POST   /api/v1/scopes               │  │
│ │ ├─ PUT    /api/v1/scopes/{id}          │  │
│ │ └─ DELETE /api/v1/scopes/{id}          │  │
│ │                                        │  │
│ │ 📝 Reservations                        │  │
│ │ ├─ GET    /api/v1/reservations         │  │
│ │ ├─ POST   /api/v1/reservations         │  │
│ │ ├─ POST   /api/v1/reservations/import  │  │
│ │ └─ DELETE /api/v1/reservations/{id}    │  │
│ │                                        │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Interactive Tester ───────────────────┐  │
│ │ Try API: GET /api/v1/servers           │  │
│ │                                        │  │
│ │ Headers:                               │  │
│ │ Authorization: [Bearer token...]       │  │
│ │ Content-Type: application/json         │  │
│ │                                        │  │
│ │ [📤 Send Request]                      │  │
│ │                                        │  │
│ │ Response:                              │  │
│ │ {                                      │  │
│ │   "servers": [                         │  │
│ │     {                                  │  │
│ │       "id": 1,                         │  │
│ │       "name": "SERVER-01",             │  │
│ │       "status": "online"               │  │
│ │     }                                  │  │
│ │   ]                                    │  │
│ │ }                                      │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 21. Notification Center (`/notifications`)

#### Notifications Dashboard
```
┌─ Notification Center ──────────────────────┐
│                                            │
│ ┌─ Notification Settings ────────────────┐  │
│ │ ☑ Email notifications                  │  │
│ │ ☐ SMS alerts                           │  │
│ │ ☑ In-app notifications                 │  │
│ │ ☑ Browser push notifications           │  │
│ │                                        │  │
│ │ [Save Settings]                        │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Recent Notifications ─────────────────┐  │
│ │                                        │  │
│ │ 🔴 Critical: SERVER-02 Offline         │  │
│ │    2 hours ago                         │  │
│ │    [View Details] [Mark as Read]       │  │
│ │                                        │  │
│ │ 🟡 Warning: Scope 90% Full             │  │
│ │    5 hours ago                         │  │
│ │    Office Network (SERVER-01)          │  │
│ │    [View Scope] [Mark as Read]         │  │
│ │                                        │  │
│ │ 🟢 Info: Sync Completed                │  │
│ │    1 day ago                           │  │
│ │    All servers synchronized            │  │
│ │    [Mark as Read]                      │  │
│ │                                        │  │
│ │ [Mark All as Read] [View All]          │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Alert Rules ──────────────────────────┐  │
│ │                                        │  │
│ │ Server Offline > 5 minutes       [✏️]  │  │
│ │ Scope Utilization > 90%          [✏️]  │  │
│ │ Failed Authentication > 3 times  [✏️]  │  │
│ │ Sync Failure                     [✏️]  │  │
│ │                                        │  │
│ │ [+ Add New Rule]                       │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 22. Import/Export Wizard (`/import-export`)

#### Data Import/Export Center
```
┌─ Data Import/Export Wizard ────────────────┐
│                                            │
│ ┌─ Import Data ──────────────────────────┐  │
│ │                                        │  │
│ │ Data Type: [Reservations ▼]            │  │
│ │ Format:    [CSV ▼]                     │  │
│ │ Server:    [SERVER-01 ▼]               │  │
│ │ Scope:     [Office Network ▼]          │  │
│ │                                        │  │
│ │ ┌─ File Upload ──────────────────────┐  │  │
│ │ │  📁 Drop files here or click       │  │  │
│ │ │     [Browse Files]                 │  │  │
│ │ │                                    │  │  │
│ │ │  Supported: .csv, .xlsx, .json     │  │  │
│ │ │  Max size: 10 MB                   │  │  │
│ │ └────────────────────────────────────┘  │  │
│ │                                        │  │
│ │ Import Options:                        │  │
│ │ ☑ Skip duplicate entries              │  │
│ │ ☑ Validate IP ranges                  │  │
│ │ ☐ Create backup before import         │  │
│ │                                        │  │
│ │ [Download Template] [Preview] [Import] │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Export Data ──────────────────────────┐  │
│ │                                        │  │
│ │ Data Type: [All Reservations ▼]        │  │
│ │ Format:    [CSV ▼]                     │  │
│ │ Filter:    [Last 30 days ▼]           │  │
│ │                                        │  │
│ │ Include:                               │  │
│ │ ☑ IP addresses                        │  │
│ │ ☑ MAC addresses                       │  │
│ │ ☑ Hostnames                           │  │
│ │ ☑ Creation dates                      │  │
│ │ ☐ User information                     │  │
│ │                                        │  │
│ │ [Generate Export] [Schedule]           │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Recent Operations ────────────────────┐  │
│ │ 📥 Import: 150 reservations (Success)  │  │
│ │ 📤 Export: User report (Completed)     │  │
│ │ 📥 Import: 25 reservations (Failed)    │  │
│ │                                        │  │
│ │ [View All Operations]                  │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### Site Map Summary

Now we have a complete site architecture with **22 main sections**:

**Core Operations:**
1. Login Page
2. Dashboard  
3. DHCP Servers Management
4. Scopes Management
5. Reservations Management
6. Search & Lookup
7. Logs & Audit
8. Lease Management

**Administration:**
9. User Management
10. Role Management  
11. System Settings
12. Notification Center

**Tools & Utilities:**
13. Bulk Operations
14. Import/Export Wizard
15. Conflict Resolution
16. Backup & Restore

**Monitoring & Analysis:**
17. Server Health & Monitoring
18. Reports & Analytics

**Support & Documentation:**
19. Profile Settings
20. Help & Documentation
21. API Documentation
22. Error Pages (404, 403, 500)

### 23. Session Management Modals

#### Session Timeout Warning Modal
```
┌─────────────────────────────────────────────┐
│ Session Timeout Warning                 [X] │
├─────────────────────────────────────────────┤
│                                             │
│ ⏰ Your session will expire in 2 minutes    │
│                                             │
│ You will be automatically logged out due   │
│ to inactivity. Do you want to continue?    │
│                                             │
│ ┌─ Countdown Timer ──────────────────────┐   │
│ │ Time remaining: 01:47                  │   │
│ │ ████████████████████░░░░ 87%           │   │
│ └────────────────────────────────────────┘   │
│                                             │
│        [Logout Now]    [Stay Logged In]     │
└─────────────────────────────────────────────┘
```

#### Logout Confirmation Modal
```
┌─────────────────────────────────────────────┐
│ Confirm Logout                          [X] │
├─────────────────────────────────────────────┤
│                                             │
│ 🚪 Are you sure you want to logout?         │
│                                             │
│ Any unsaved changes will be lost.          │
│                                             │
│ You can save your work and logout safely.  │
│                                             │
│          [Cancel]    [Save & Logout]        │
└─────────────────────────────────────────────┘
```

#### Navbar User Dropdown
```
┌─ User Menu ─────────────────────────────────┐
│ 👤 John Doe                                 │
│    john@company.com                         │
├─────────────────────────────────────────────┤
│ 👤 Profile Settings                         │
│ 🔔 Notifications (3)                        │
│ ⚙️ System Settings                          │
│ 📊 My Activity                              │
│ 🎨 Theme Settings                           │
├─────────────────────────────────────────────┤
│ 📖 Help & Documentation                     │
│ 🆘 Support                                  │
├─────────────────────────────────────────────┤
│ 🚪 Logout                                   │
└─────────────────────────────────────────────┘
```

### 24. IP Pool Management (`/ip-pools`)

#### IP Pool Overview
```
┌─ IP Pool Management ───────────────────────┐
│                                            │
│ ┌─ Pool Statistics ──────────────────────┐  │
│ │ Total Pools: 12     │ Static: 8        │  │
│ │ Dynamic: 4          │ Reserved: 156    │  │
│ │ Available: 2,456    │ Allocated: 1,234 │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ [+ Create Pool] [Import] [Pool Calculator] │
└────────────────────────────────────────────┘
```

#### Pool Types Management
```
┌─ Static IP Pools ──────────────────────────┐
│ Pool Name      │ Range              │ Used │
│ VIP Pool       │ 192.168.1.10-30    │ 15/21│
│ Server Pool    │ 192.168.1.100-150  │ 45/51│
│ Printer Pool   │ 192.168.1.200-220  │ 18/21│
└────────────────────────────────────────────┘

┌─ Dynamic IP Pools ─────────────────────────┐
│ Pool Name      │ Range              │ Used │
│ Workstation    │ 192.168.2.1-200    │156/200│
│ Guest Network  │ 192.168.3.1-100    │ 45/100│
│ Mobile Devices │ 192.168.4.1-150    │ 89/150│
└────────────────────────────────────────────┘
```

### 25. DHCP Options Management (`/dhcp-options`)

#### DHCP Options Configuration
```
┌─ DHCP Options Management ──────────────────┐
│                                            │
│ ┌─ Global Options ───────────────────────┐  │
│ │ DNS Servers:                           │  │
│ │ Primary:   [8.8.8.8]                   │  │
│ │ Secondary: [8.8.4.4]                   │  │
│ │                                        │  │
│ │ Default Gateway: [192.168.1.1]         │  │
│ │ Subnet Mask:     [255.255.255.0]       │  │
│ │ Domain Name:     [company.local]        │  │
│ │ Lease Duration:  [24 hours]            │  │
│ │                                        │  │
│ │ [Save Global Options]                  │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Scope-Level Options ──────────────────┐  │
│ │ Scope: [Office Network ▼]              │  │
│ │                                        │  │
│ │ NTP Server:      [192.168.1.5]         │  │
│ │ WINS Server:     [192.168.1.6]         │  │
│ │ Boot Server:     [192.168.1.10]        │  │
│ │ Domain Search:   [office.company.com]  │  │
│ │                                        │  │
│ │ [Apply to Scope] [Copy from Global]    │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Vendor-Specific Options ──────────────┐  │
│ │ Vendor: [Microsoft ▼]                  │  │
│ │                                        │  │
│ │ Option 002: [Release on shutdown]      │  │
│ │ Option 003: [Disable NetBIOS]          │  │
│ │ Option 006: [DNS Registration]         │  │
│ │                                        │  │
│ │ [+ Add Custom Option]                  │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 26. Lease History (`/lease-history`)

#### Lease History Dashboard
```
┌─ DHCP Lease History ───────────────────────┐
│                                            │
│ ┌─ Search & Filter ──────────────────────┐  │
│ │ IP/MAC/Host: [Search...]                │  │
│ │ Date Range:  [Last 30 days ▼]          │  │
│ │ Lease Type:  [All Types ▼]             │  │
│ │ Status:      [All Status ▼]            │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Lease Timeline ───────────────────────┐  │
│ │                                        │  │
│ │ 🔵 Active Lease                        │  │
│ │ 192.168.1.100 → 00:11:22:33:44:55     │  │
│ │ LAPTOP-01 | Started: 08:00 AM          │  │
│ │                                        │  │
│ │ 🟡 Expired Lease                       │  │
│ │ 192.168.1.101 → 00:11:22:33:44:66     │  │
│ │ PRINTER-02 | Ended: 10:00 AM           │  │
│ │                                        │  │
│ │ 🟢 Renewed Lease                       │  │
│ │ 192.168.1.102 → 00:11:22:33:44:77     │  │
│ │ DESKTOP-03 | Renewed: 12:00 PM         │  │
│ │                                        │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ [Export History] [Generate Report]         │
└────────────────────────────────────────────┘
```

#### Detailed Lease History
```
┌─ Lease History: 192.168.1.100 ─────────────┐
│                                            │
│ ┌─ Lease Timeline ───────────────────────┐  │
│ │ Current Lease (Active)                 │  │
│ │ ├─ Started: 2024-01-15 08:00:00        │  │
│ │ ├─ Renewed: 2024-01-15 12:00:00        │  │
│ │ └─ Expires: 2024-01-16 08:00:00        │  │
│ │                                        │  │
│ │ Previous Lease #1                      │  │
│ │ ├─ Started: 2024-01-14 09:00:00        │  │
│ │ ├─ Ended:   2024-01-15 07:00:00        │  │
│ │ └─ Duration: 22 hours                  │  │
│ │                                        │  │
│ │ Previous Lease #2                      │  │
│ │ ├─ Started: 2024-01-13 10:00:00        │  │
│ │ ├─ Ended:   2024-01-14 08:30:00        │  │
│ │ └─ Duration: 22.5 hours                │  │
│ │                                        │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Usage Statistics ─────────────────────┐  │
│ │ Total Leases: 45                       │  │
│ │ Average Duration: 23.2 hours           │  │
│ │ Total Uptime: 98.5%                    │  │
│ │ First Seen: 2024-01-01                 │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 27. Network Tools (`/tools`)

#### Network Calculator & Tools
```
┌─ Network Tools & Calculators ──────────────┐
│                                            │
│ ┌─ Subnet Calculator ────────────────────┐  │
│ │ IP Address: [192.168.1.0]              │  │
│ │ Subnet Mask: [255.255.255.0] or [/24]  │  │
│ │                                        │  │
│ │ Results:                               │  │
│ │ Network:    192.168.1.0/24             │  │
│ │ Broadcast:  192.168.1.255              │  │
│ │ First Host: 192.168.1.1                │  │
│ │ Last Host:  192.168.1.254              │  │
│ │ Total IPs:  256 (254 usable)           │  │
│ │                                        │  │
│ │ [Calculate] [Reset]                    │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ CIDR Converter ───────────────────────┐  │
│ │ CIDR: [/24] ⟷ Subnet: [255.255.255.0] │  │
│ │ [Convert]                              │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ IP Range Calculator ──────────────────┐  │
│ │ Start IP: [192.168.1.10]               │  │
│ │ End IP:   [192.168.1.50]               │  │
│ │ Result:   41 IP addresses              │  │
│ │ [Calculate Range]                      │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ MAC Address Lookup ───────────────────┐  │
│ │ MAC: [00:11:22:33:44:55]               │  │
│ │ Vendor: Dell Inc.                      │  │
│ │ Type: Network Interface Card           │  │
│ │ [Lookup Vendor]                        │  │
│ └────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

### 28. Multi-Site Management (`/sites`)

#### Sites Overview
```
┌─ Multi-Site Management ────────────────────┐
│                                            │
│ ┌─ Site List ────────────────────────────┐  │
│ │                                        │  │
│ │ 🏢 Campus-A (Main)                     │  │
│ │ ├─ Servers: 2                          │  │
│ │ ├─ Scopes: 15                          │  │
│ │ ├─ Active Leases: 1,247                │  │
│ │ └─ Utilization: 78%                    │  │
│ │ [Manage] [View Details]                │  │
│ │                                        │  │
│ │ 🏢 Campus-B (Branch)                   │  │
│ │ ├─ Servers: 1                          │  │
│ │ ├─ Scopes: 8                           │  │
│ │ ├─ Active Leases: 456                  │  │
│ │ └─ Utilization: 65%                    │  │
│ │ [Manage] [View Details]                │  │
│ │                                        │  │
│ │ 🏢 Remote Office                       │  │
│ │ ├─ Servers: 1                          │  │
│ │ ├─ Scopes: 3                           │  │
│ │ ├─ Active Leases: 89                   │  │
│ │ └─ Utilization: 45%                    │  │
│ │ [Manage] [View Details]                │  │
│ │                                        │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ [+ Add New Site] [Site Comparison]         │
└────────────────────────────────────────────┘
```

#### Site Detail View
```
┌─ Campus-A Site Details ────────────────────┐
│                                            │
│ ┌─ Site Information ─────────────────────┐  │
│ │ Name: Campus-A (Main Office)           │  │
│ │ Location: Istanbul, Turkey             │  │
│ │ Contact: admin@campus-a.company.com    │  │
│ │ Timezone: UTC+3                        │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ DHCP Infrastructure ──────────────────┐  │
│ │ DHCP Servers:                          │  │
│ │ ├─ SERVER-01A (192.168.1.10) 🟢        │  │
│ │ └─ SERVER-02A (192.168.1.11) 🟢        │  │
│ │                                        │  │
│ │ Network Scopes:                        │  │
│ │ ├─ Admin Network (192.168.1.0/24)      │  │
│ │ ├─ User Network (192.168.2.0/24)       │  │
│ │ ├─ Guest Network (192.168.3.0/24)      │  │
│ │ └─ IoT Network (192.168.10.0/24)       │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ┌─ Usage Statistics ─────────────────────┐  │
│ │ ████████████████████░░░░ 78% Used       │  │
│ │ 1,247 Active / 1,600 Total             │  │
│ │ 353 Available IPs                      │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ [Edit Site] [View Servers] [Generate Report]│
└────────────────────────────────────────────┘
```

### 5. Reservations Management Page (/reservations)

Bu sayfa, tüm sunucular ve kapsamlar dahilindeki IP/MAC rezervasyonlarını listeleyecek ve yönetecektir.

```text
┌────────────────────────────────────────────┐
│ 🏠 Dashboard > 📝 Reservations Management  │
│                                            │
│ ┌─ Filtreler ────────────────────────────┐  │
│ │ Sunucu: [All Servers ▼]                 │  │
│ │ Scope:  [All Scopes ▼]                  │  │
│ │ Arama (IP/MAC/Ad): [Text Input...] [🔍]  │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ [ + Yeni Rezervasyon Ekle ] [ ⬆ Toplu Import ] [ ⬇ Export CSV ]
│                                            │
│ ┌─ Rezervasyon Listesi (Pagination) ──────┐  │
│ │ [Başlık: IP Adresi (ValueObject)]       │  │
│ │ [Başlık: MAC Adresi (ValueObject)]      │  │
│ │ [Başlık: Açıklama]                      │  │
│ │ [Başlık: Scope ID]                      │  │
│ │ [Başlık: Sunucu Adı]                    │  │
│ │                                         │  │
│ │ 192.168.1.10 | AA:BB:CC:.. | Printer1  | S100  | SERVER_A | [⚙️ Edit] [🗑️ Sil]
│ │ 192.168.1.11 | AA:BB:CC:.. | Camera1   | S100  | SERVER_A | [⚙️ Edit] [🗑️ Sil]
│ └─────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

Yeni Rezervasyon Modal/Form: IP (ValueObject), MAC (ValueObject), Sunucu, Scope, Açıklama, İstemci Adı alanlarını içerecek. IP/MAC validasyonu anında yapılmalı.

6. Lease Management Page (Kiralama) (/leases)
Bu sayfa, uzak sunuculardaki aktif IP kiralamalarını (Leases) sadece okuma amaçlı (Read-Only) listeleyecektir.
```
Plaintext

┌────────────────────────────────────────────┐
│ 🏠 Dashboard > 🔑 Lease Management          │
│                                            │
│ ┌─ Filtreler ────────────────────────────┐  │
│ │ Sunucu: [All Servers ▼]                 │  │
│ │ Scope:  [All Scopes ▼]                  │  │
│ │ Arama (IP/MAC/Client): [Text Input...] [🔍]  │  │
│ │ Durum: [Expiring / Active / All]         │  │
│ └────────────────────────────────────────┘  │
│                                            │
│ ⚠️ 5 adet süresi dolmak üzere olan kiralama bulundu. (Tailwind bg-yellow-100 ile vurgulanır)
│                                            │
│ ┌─ Kiralama Listesi (Read-Only) ──────────┐  │
│ │ [Başlık: Durum (Renk Kodlu)]            │  │
│ │ [Başlık: IP Adresi (ValueObject)]       │  │
│ │ [Başlık: MAC Adresi (ValueObject)]      │  │
│ │ [Başlık: İstemci Adı]                   │  │
│ │ [Başlık: Bitiş Zamanı (Time Ago)]       │  │
│ │                                         │  │
│ │ ✅ Active  | 10.0.0.50 | FF:FF:.. | Laptop_X | 2 gün kaldı
│ │ ⚠️ Expiring| 10.0.0.51 | FF:FF:.. | Laptop_Y | 2 saat kaldı (Vurgulanır)
│ └─────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

7. User & Role Management Page (/identity/users)
Yönetici kullanıcıların rol ve yetkilendirme (RBAC) işlemlerini yapacağı sayfadır.
```
Plaintext

┌────────────────────────────────────────────┐
│ 🏠 Dashboard > 👥 User & Role Management   │
│                                            │
│ [ + Yeni Kullanıcı Ekle ]
│                                            │
│ ┌─ Kullanıcı Listesi ─────────────────────┐  │
│ │ [Başlık: Kullanıcı Adı]                 │  │
│ │ [Başlık: E-posta]                       │  │
│ │ [Başlık: Rol/Roller]                    │  │
│ │ [Başlık: Durum]                         │  │
│ │ [Başlık: Son Giriş]                     │  │
│ │                                         │  │
│ │ AdminUser | admin@corp.com | Admin      | ✅ Aktif | 1 saat önce | [⚙️ Edit] [🔑 Şifre Sıfırla]
│ │ HelpDesk  | help@corp.com  | HelpDesk   | ✅ Aktif | 5 dk önce   | [⚙️ Edit] [🔑 Şifre Sıfırla]
│ │ GuestUser | guest@corp.com | Viewer     | ❌ Pasif | Hiç         | [⚙️ Edit] [🔑 Şifre Sıfırla]
│ └─────────────────────────────────────────┘  │
│                                            │
│ ┌─ Rol Tanımları (Sekme Veya Alt Bölüm) ──┐  │
│ │ Admin (Full Access), HelpDesk (Lease/Rsv Edit), Viewer (Read-Only)
│ └─────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```

8. Log & Audit Page (Denetim Kaydı) (/logs)
Tüm kullanıcı ve sistem aksiyonlarının zaman damgalı olarak tutulduğu denetim kayıtları sayfasıdır.
```
Plaintext

┌────────────────────────────────────────────┐
│ 🏠 Dashboard > 📜 Log & Audit Trails       │
│                                            │
│ ┌─ Filtreler ────────────────────────────┐  │
│ │ Kullanıcı: [All Users ▼]                │  │
│ │ Aksiyon Tipi: [Reservation, Login, Delete...] ▼  │  │
│ │ Tarih Aralığı: [From Date] - [To Date]   │  │
│ │ Başarılı/Hata: [Success / Failure / All] ▼ │
│ └────────────────────────────────────────┘  │
│                                            │
│ [ ⬇ Export Logs (JSON/CSV) ]
│                                            │
│ ┌─ Denetim Kayıtları Listesi (Pagination) ─┐  │
│ │ [Başlık: Zaman Damgası]                 │  │
│ │ [Başlık: Kullanıcı/Sistem]              │  │
│ │ [Başlık: Aksiyon Tipi]                  │  │
│ │ [Başlık: Detaylar]                      │  │
│ │ [Başlık: Sonuç]                         │  │
│ │                                         │  │
│ │ 2025-10-01 10:30 | AdminUser | CREATE_RESERVATION | IP: 10.0.1.10, Scope: S100 | ✅ Success
│ │ 2025-10-01 10:31 | System    | SYNC_SCOPE         | Server: A, Scope: S100     | ✅ Success
│ │ 2025-10-01 10:35 | HelpDesk  | DELETE_RESERVATION | IP: 10.0.1.50              | ❌ Failure (Yetki Yetersiz)
│ └─────────────────────────────────────────┘  │
└────────────────────────────────────────────┘
```