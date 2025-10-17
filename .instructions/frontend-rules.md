<!-- ARCHITECTURE NOTE: This system manages REMOTE Windows DHCP Servers via API/PowerShell -->

# Frontend Rules - DHCP Management UI

## UI Technology Stack
- **View Engine**: ASP.NET Core Razor Pages (server-side rendering)
- **CSS Framework**: Tailwind CSS v3.4+ (utility-first, no custom CSS unless necessary)
- **JavaScript Framework**: Alpine.js v3.x (minimal, reactive components)
- **Charts**: Chart.js or ApexCharts for dashboard visualizations
- **Icons**: Heroicons or Lucide Icons (SVG-based, modern)
- **Notifications**: Toastr.js for toast notifications
- **Modals**: SweetAlert2 for confirmations and dialogs
- **Tables**: Simple HTML tables with Tailwind styling (no DataTables for MVP)
- **HTTP Client**: Fetch API or Axios for API calls

## Design System & UI Guidelines

### Color Palette (Tailwind Config)
```javascript
// tailwind.config.js
module.exports = {
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#eff6ff',
          500: '#3b82f6',  // Main brand color
          600: '#2563eb',
          700: '#1d4ed8',
        },
        success: '#10b981',
        warning: '#f59e0b',
        danger: '#ef4444',
        info: '#06b6d4',
      }
    }
  }
}
```

### Layout Structure
```
┌─────────────────────────────────────────┐
│  Navbar (Fixed Top)                     │
├──────────┬──────────────────────────────┤
│          │                              │
│ Sidebar  │  Main Content Area           │
│ (Fixed)  │  (Scrollable)                │
│          │                              │
│          │  - Breadcrumb                │
│          │  - Page Header               │
│          │  - Content Cards             │
│          │                              │
└──────────┴──────────────────────────────┘
```

## Component Patterns

### 1. Dashboard Cards
```html
<!-- Always use this pattern for dashboard stats -->
<div class="bg-white rounded-lg shadow-sm p-6 border border-gray-200">
  <div class="flex items-center justify-between">
    <div>
      <p class="text-sm font-medium text-gray-600">Total Scopes</p>
      <p class="text-3xl font-bold text-gray-900 mt-2">24</p>
    </div>
    <div class="p-3 bg-blue-50 rounded-lg">
      <!-- Heroicon here -->
      <svg class="w-8 h-8 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z"></path>
      </svg>
    </div>
  </div>
  <p class="text-sm text-gray-500 mt-4">
    <span class="text-green-600 font-medium">↑ 12%</span> from last month
  </p>
</div>
```

### 2. Data Tables
```html
<!-- Clean, responsive table pattern -->
<div class="overflow-x-auto bg-white rounded-lg shadow">
  <table class="min-w-full divide-y divide-gray-200">
    <thead class="bg-gray-50">
      <tr>
        <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
          IP Address
        </th>
        <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
          MAC Address
        </th>
        <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
          Status
        </th>
        <th class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
          Actions
        </th>
      </tr>
    </thead>
    <tbody class="bg-white divide-y divide-gray-200">
      <!-- Rows here -->
    </tbody>
  </table>
</div>
```

### 3. Form Inputs
```html
<!-- Standard form input pattern -->
<div class="space-y-1">
  <label for="ipAddress" class="block text-sm font-medium text-gray-700">
    IP Address <span class="text-red-500">*</span>
  </label>
  <input 
    type="text" 
    id="ipAddress" 
    name="ipAddress"
    class="mt-1 block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm"
    placeholder="192.168.1.100"
  >
  <p class="mt-1 text-sm text-gray-500">Enter a valid IPv4 address</p>
</div>
```

### 4. Buttons
```html
<!-- Primary Button -->
<button type="button" class="inline-flex items-center px-4 py-2 border border-transparent rounded-md shadow-sm text-sm font-medium text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 transition-colors">
  <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path>
  </svg>
  Add Reservation
</button>

<!-- Secondary Button -->
<button type="button" class="inline-flex items-center px-4 py-2 border border-gray-300 rounded-md shadow-sm text-sm font-medium text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 transition-colors">
  Cancel
</button>

<!-- Danger Button -->
<button type="button" class="inline-flex items-center px-4 py-2 border border-transparent rounded-md shadow-sm text-sm font-medium text-white bg-red-600 hover:bg-red-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-red-500 transition-colors">
  Delete
</button>
```

### 5. Status Badges
```html
<!-- Active status -->
<span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-800">
  <svg class="mr-1 h-2 w-2 text-green-400" fill="currentColor" viewBox="0 0 8 8">
    <circle cx="4" cy="4" r="3" />
  </svg>
  Active
</span>

<!-- Inactive status -->
<span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-gray-100 text-gray-800">
  Inactive
</span>

<!-- Warning status -->
<span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-yellow-100 text-yellow-800">
  Expiring Soon
</span>
```

## Alpine.js Patterns

### Interactive Dropdown
```html
<div x-data="{ open: false }" class="relative">
  <button @click="open = !open" class="...">
    Options
  </button>
  <div x-show="open" @click.away="open = false" class="absolute right-0 mt-2 w-48 ...">
    <!-- Dropdown content -->
  </div>
</div>
```

### Modal Dialog
```html
<div x-data="{ showModal: false }">
  <button @click="showModal = true">Open Modal</button>
  
  <div x-show="showModal" 
       x-transition:enter="transition ease-out duration-300"
       x-transition:enter-start="opacity-0"
       x-transition:enter-end="opacity-100"
       class="fixed inset-0 z-50 overflow-y-auto">
    <!-- Modal backdrop -->
    <div class="fixed inset-0 bg-black bg-opacity-50" @click="showModal = false"></div>
    
    <!-- Modal content -->
    <div class="relative min-h-screen flex items-center justify-center p-4">
      <div class="relative bg-white rounded-lg max-w-md w-full p-6">
        <!-- Content here -->
      </div>
    </div>
  </div>
</div>
```

### Form Validation
```html
<div x-data="{ 
  ipAddress: '', 
  error: '',
  validateIP() {
    const ipRegex = /^(\d{1,3}\.){3}\d{1,3}$/;
    if (!ipRegex.test(this.ipAddress)) {
      this.error = 'Invalid IP address format';
    } else {
      this.error = '';
    }
  }
}">
  <input 
    x-model="ipAddress" 
    @blur="validateIP()"
    class="..." 
  >
  <p x-show="error" class="text-red-500 text-sm mt-1" x-text="error"></p>
</div>
```

## API Integration Pattern

### Using Fetch API
```javascript
async function fetchScopes() {
  try {
    const response = await fetch('/api/scopes', {
      headers: {
        'Authorization': `Bearer ${localStorage.getItem('jwt_token')}`,
        'Content-Type': 'application/json'
      }
    });
    
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    
    const data = await response.json();
    return data;
  } catch (error) {
    console.error('Error fetching scopes:', error);
    toastr.error('Failed to load scopes');
    throw error;
  }
}
```

### Alpine.js + API Integration
```html
<div x-data="scopesList()">
  <div x-show="loading" class="text-center py-4">
    <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-500 mx-auto"></div>
  </div>
  
  <div x-show="!loading">
    <template x-for="scope in scopes" :key="scope.id">
      <div class="bg-white p-4 rounded-lg shadow mb-4">
        <h3 x-text="scope.name" class="font-semibold"></h3>
        <p x-text="scope.subnet" class="text-gray-600"></p>
      </div>
    </template>
  </div>
</div>

<script>
function scopesList() {
  return {
    scopes: [],
    loading: true,
    async init() {
      try {
        const response = await fetch('/api/scopes');
        this.scopes = await response.json();
      } catch (error) {
        toastr.error('Failed to load scopes');
      } finally {
        this.loading = false;
      }
    }
  }
}
</script>
```

## Responsive Design Rules

### Mobile-First Approach
```html
<!-- Always start with mobile layout, then add larger breakpoints -->
<div class="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
  <!-- Cards here -->
</div>

<!-- Hide on mobile, show on desktop -->
<div class="hidden md:block">
  <!-- Desktop-only content -->
</div>

<!-- Show on mobile, hide on desktop -->
<div class="block md:hidden">
  <!-- Mobile-only content -->
</div>
```

## Page Structure Template

```html
@page
@model DHCPManagement.Pages.Scopes.IndexModel

<!-- Breadcrumb -->
<nav class="flex mb-4" aria-label="Breadcrumb">
  <ol class="inline-flex items-center space-x-1 md:space-x-3">
    <li class="inline-flex items-center">
      <a href="/" class="text-gray-700 hover:text-blue-600">Dashboard</a>
    </li>
    <li>
      <div class="flex items-center">
        <svg class="w-6 h-6 text-gray-400" fill="currentColor" viewBox="0 0 20 20">
          <path fill-rule="evenodd" d="M7.293 14.707a1 1 0 010-1.414L10.586 10 7.293 6.707a1 1 0 011.414-1.414l4 4a1 1 0 010 1.414l-4 4a1 1 0 01-1.414 0z" clip-rule="evenodd"></path>
        </svg>
        <span class="ml-1 text-gray-500 md:ml-2">Scopes</span>
      </div>
    </li>
  </ol>
</nav>

<!-- Page Header -->
<div class="flex justify-between items-center mb-6">
  <div>
    <h1 class="text-3xl font-bold text-gray-900">DHCP Scopes</h1>
    <p class="text-gray-600 mt-1">Manage your DHCP scope configurations</p>
  </div>
  <button class="inline-flex items-center px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700">
    <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path>
    </svg>
    Add New Scope
  </button>
</div>

<!-- Main Content -->
<div class="bg-white rounded-lg shadow">
  <!-- Content here -->
</div>
```

## Notification Patterns

### Success Notification
```javascript
toastr.success('Scope created successfully!', 'Success', {
  positionClass: 'toast-top-right',
  timeOut: 3000
});
```

### Error Notification
```javascript
toastr.error('Failed to create scope. Please try again.', 'Error', {
  positionClass: 'toast-top-right',
  timeOut: 5000
});
```

### Confirmation Dialog
```javascript
Swal.fire({
  title: 'Are you sure?',
  text: "You won't be able to revert this!",
  icon: 'warning',
  showCancelButton: true,
  confirmButtonColor: '#3b82f6',
  cancelButtonColor: '#6b7280',
  confirmButtonText: 'Yes, delete it!'
}).then((result) => {
  if (result.isConfirmed) {
    // Perform delete action
  }
});
```
### Lease Management Page Pattern

#### Read-Only Table with Status Indicators
```html
<div class="overflow-x-auto bg-white rounded-lg shadow">
  <table class="min-w-full divide-y divide-gray-200">
    <thead class="bg-gray-50">
      <tr>
        <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
        <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">IP Address</th>
        <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">MAC Address</th>
        <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Client Name</th>
        <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Expires</th>
        <th class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase">Actions</th>
      </tr>
    </thead>
    <tbody class="bg-white divide-y divide-gray-200">
      <!-- Expiring Soon Row (< 24h) -->
      <tr class="bg-yellow-100 text-yellow-900">
        <td class="px-6 py-4 whitespace-nowrap">
          <span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-yellow-200 text-yellow-800">
            ⚠️ Expiring Soon
          </span>
        </td>
        <td class="px-6 py-4 whitespace-nowrap text-sm font-medium">192.168.1.101</td>
        <td class="px-6 py-4 whitespace-nowrap text-sm">00:11:22:33:44:66</td>
        <td class="px-6 py-4 whitespace-nowrap text-sm">PRINTER-02</td>
        <td class="px-6 py-4 whitespace-nowrap text-sm font-semibold">2 hours left</td>
        <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
          <button class="text-blue-600 hover:text-blue-900">Details</button>
        </td>
      </tr>
      
      <!-- Active Row -->
      <tr>
        <td class="px-6 py-4 whitespace-nowrap">
          <span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-800">
            ✅ Active
          </span>
        </td>
        <td class="px-6 py-4 whitespace-nowrap text-sm font-medium">192.168.1.100</td>
        <td class="px-6 py-4 whitespace-nowrap text-sm">00:11:22:33:44:55</td>
        <td class="px-6 py-4 whitespace-nowrap text-sm">LAPTOP-01</td>
        <td class="px-6 py-4 whitespace-nowrap text-sm">19 hours left</td>
        <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
          <button class="text-blue-600 hover:text-blue-900">Details</button>
        </td>
      </tr>
    </tbody>
  </table>
</div>
Alpine.js Auto-Refresh Pattern
html<div x-data="leasesList()" x-init="init()">
  <div x-show="loading">
    <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-500 mx-auto"></div>
  </div>
  
  <div x-show="!loading">
    <template x-for="lease in leases" :key="lease.id">
      <div :class="{ 'bg-yellow-100': lease.isExpiringSoon, 'bg-white': !lease.isExpiringSoon }">
        <!-- Lease row content -->
      </div>
    </template>
  </div>
</div>

<script>
function leasesList() {
  return {
    leases: [],
    loading: true,
    autoRefreshInterval: null,
    
    async init() {
      await this.fetchLeases();
      // Auto-refresh every 60 seconds
      this.autoRefreshInterval = setInterval(() => {
        this.fetchLeases();
      }, 60000);
    },
    
    async fetchLeases() {
      try {
        const response = await fetch('/api/leases');
        this.leases = await response.json();
      } catch (error) {
        toastr.error('Failed to load leases');
      } finally {
        this.loading = false;
      }
    },
    
    destroy() {
      if (this.autoRefreshInterval) {
        clearInterval(this.autoRefreshInterval);
      }
    }
  }
}
</script>
```
## Performance Guidelines

1. **Lazy Load Images**: Use `loading="lazy"` attribute
2. **Minimize JavaScript**: Keep Alpine.js logic simple, move complex logic to backend
3. **CSS Purging**: Configure Tailwind to purge unused styles in production
4. **Asset Bundling**: Use ASP.NET Core bundling and minification
5. **Caching**: Leverage browser caching for static assets

## Accessibility (A11y) Rules

1. **Always use semantic HTML**: `<button>`, `<nav>`, `<main>`, `<article>`
2. **Add ARIA labels**: `aria-label`, `aria-labelledby`, `aria-describedby`
3. **Keyboard navigation**: Ensure all interactive elements are keyboard accessible
4. **Focus states**: Always style `:focus` states visibly
5. **Color contrast**: Maintain WCAG AA standard (4.5:1 for normal text)

## Code Generation Prompts for Claude

### Example Prompt 1: Dashboard Page

Create a Razor Page for the DHCP Management dashboard following frontend-rules.md.
Include:
- 4 stat cards showing: Total Scopes, Active Leases, Total Reservations, Available IPs
- A recent activity table with 5 latest log entries
- A doughnut chart showing IP allocation by scope
Use Tailwind CSS, Alpine.js for interactive elements, and Chart.js for the chart.
Follow the exact component patterns from the rules file.

### Example Prompt 2: Scope List Page

Create a Razor Page for listing DHCP scopes following frontend-rules.md.
Include:
- Breadcrumb navigation
- Page header with "Add Scope" button
- Responsive table showing scope name, subnet, range, status
- Status badges (Active/Inactive) following the badge pattern
- Action buttons (Edit, Delete) with confirmation dialogs
- Search and filter functionality using Alpine.js
Use the exact table and button patterns from the rules file.


### Example Prompt 3: Form Page

Create a Razor Page form for adding/editing a DHCP reservation following frontend-rules.md.
Include:
- Form with fields: IP Address, MAC Address, Hostname, Description
- Client-side validation using Alpine.js
- Required field indicators
- Help text under each input
- Submit and Cancel buttons
- Success/error toast notifications using Toastr
Follow the exact form input and button patterns from the rules file.

## File Organization

```
wwwroot/
├── css/
│   ├── app.css (Tailwind output)
│   └── custom.css (minimal custom styles)
├── js/
│   ├── app.js (main application logic)
│   ├── api-client.js (API wrapper functions)
│   └── components/ (Alpine.js reusable components)
├── img/
│   └── [images]
└── lib/ (CDN alternatives for offline dev)

Pages/
├── Shared/
│   ├── _Layout.cshtml (main layout with sidebar)
│   ├── _NavBar.cshtml
│   └── _Sidebar.cshtml
├── Dashboard/
│   └── Index.cshtml
├── Scopes/
│   ├── Index.cshtml
│   ├── Create.cshtml
│   └── Edit.cshtml
├── Reservations/
│   ├── Index.cshtml
│   ├── Create.cshtml
│   └── Import.cshtml
└── Logs/
    └── Index.cshtml
```

## Critical Rules

1. **NEVER use jQuery** - Use Alpine.js or vanilla JavaScript
2. **NEVER write custom CSS** unless Tailwind utility is truly missing
3. **ALWAYS use Tailwind's responsive prefixes** (sm:, md:, lg:, xl:)
4. **ALWAYS validate user input** both client-side and server-side
5. **ALWAYS show loading states** for async operations
6. **ALWAYS use JWT token** from localStorage for API calls
7. **ALWAYS handle API errors** gracefully with user-friendly messages
8. **ALWAYS follow the component patterns** - consistency is key
9. **NEVER expose sensitive data** in client-side JavaScript
10. **ALWAYS test responsive design** on mobile, tablet, and desktop

## Next Steps After This File

1. Install Tailwind CSS via npm
2. Configure tailwind.config.js with custom colors
3. Create _Layout.cshtml with sidebar and navbar
4. Create first page (Dashboard) following these rules
5. Test on multiple devices and browsers

