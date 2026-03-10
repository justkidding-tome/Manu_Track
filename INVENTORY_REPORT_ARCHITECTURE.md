# 📊 Inventory Report System Architecture & Data Flow

## System Overview

```
┌─────────────────────────────────────────────────────────────────────────┐
│                      INVENTORY REPORTS MODULE                           │
│                   (Views/Inventory/InventoryReports.cshtml)             │
└─────────────────────────────────────────────────────────────────────────┘
                                    │
                                    ▼
                    ┌──────────────────────────┐
                    │  DASHBOARD METRICS CARD  │
                    ├──────────────────────────┤
                    │ • Total Valuation        │
                    │ • Annual Turnover        │
                    │ • Stock Health %         │
                    └──────────────────────────┘
                                    │
                                    ▼
                    ┌──────────────────────────┐
                    │  FILTER SECTION          │
                    ├──────────────────────────┤
                    │ • Report Type ▼          │
                    │ • Category ▼             │
                    │ • Date Range             │
                    │ • [Generate] Button      │
                    └──────────────────────────┘
                                    │
                        ┌───────────┴───────────┐
                        │ On Click or Filter   │
                        │ Change Events        │
                        ▼                       ▼
                  ┌──────────────┐    ┌──────────────┐
                  │ generateReport│    │ Auto-Refresh │
                  │   (onclick)   │    │  (onchange)  │
                  └──────────────┘    └──────────────┘
                        │                     │
                        └─────────┬───────────┘
                                  ▼
                    ┌──────────────────────────┐
                    │  loadReportData()        │
                    │  • Show loading spinner  │
                    │  • Get filter values     │
                    │  • Build parameters     │
                    │  • Call API endpoint    │
                    └──────────────────────────┘
                                    │
                                    ▼
                    ╔══════════════════════════╗
                    ║   NETWORK REQUEST        ║
                    ║ GET /Inventory/          ║
                    ║ GetInventoryReportData   ║
                    ║                          ║
                    ║ Parameters:              ║
                    ║ • reportType             ║
                    ║ • category               ║
                    ║ • startDate              ║
                    ║ • endDate                ║
                    ╚══════════════════════════╝
                                    │
                    ═══════════════╪═══════════════
                        HTTP LAYER │
                    ═══════════════╪═══════════════
                                    ▼
        ┌───────────────────────────────────────────────────┐
        │     INVENTORY CONTROLLER                          │
        │     (Controllers/InventoryController.cs)          │
        ├───────────────────────────────────────────────────┤
        │                                                   │
        │  [HttpGet]                                        │
        │  GetInventoryReportData(reportType, category,    │
        │                         startDate, endDate)      │
        │  {                                                │
        │    ✅ 1. Check Authorization                      │
        │       var userRole = Session.GetString("UserRole")│
        │       if (role != "inventory" && != "admin")      │
        │         return Error                              │
        │                                                   │
        │    2. Build Query                                 │
        │       query = _context.Inventories               │
        │          .Include(i => i.ProductItem)            │
        │                                                   │
        │    3. Apply Filters                               │
        │       if (category != "All")                      │
        │         query.Where(i => i.Category == category)  │
        │                                                   │
        │    4. Execute Query                               │
        │       var items = await query.ToListAsync()      │
        │                                                   │
        │    5. Calculate Metrics                           │
        │       • totalValuation = Sum(qty * unitCost)      │
        │       • stockHealthPercent = Healthy % Items      │
        │       • turnoverRate = OUT transactions / avg qty │
        │       • lastMonthChange = IN value - OUT value    │
        │       • lowStockCount = Items below min qty       │
        │                                                   │
        │    6. Build Stock Items List                      │
        │       items.Select(i => new {                     │
        │         name, sku, category, quantity,            │
        │         unitCost, totalValue, status              │
        │       })                                          │
        │                                                   │
        │    7. Build Consumption Trends                    │
        │       From StockTransactions (last 6 months)     │
        │       Group by Product & Month                    │
        │       Calculate avg per month                     │
        │                                                   │
        │    8. Return JSON Response                        │
        │       {                                           │
        │         success: true,                            │
        │         totalValuation, lastMonthChange,          │
        │         turnoverRate, efficiencyRating,           │
        │         stockHealthPercent, lowStockCount,        │
        │         stockItems[], consumptionTrends[],        │
        │         monthLabels[]                             │
        │       }                                           │
        │  }                                                │
        │                                                   │
        └───────────────────────────────────────────────────┘
                            │                    │
        (Success)           │                    │ (Error)
                            ▼                    ▼
            ┌──────────────────────┐  ┌──────────────────────┐
            │ data.success = true  │  │ data.success = false │
            │ data.totalValuation  │  │ data.message = "..." │
            │ data.stockItems[]    │  └──────────────────────┘
            │ data.consumptionData │           │
            └──────────────────────┘           │
                            │                   │
        ═══════════════════╪═══════════════════╪═══════════════
                 HTTP LAYER │
        ═══════════════════╪═══════════════════╪═══════════════
                            │                   │
                            ▼                   ▼
                    ┌──────────────────┐ ┌──────────────────┐
                    │ Response OK      │ │ Response OK      │
                    │ data.success=true│ │ data.success=false
                    └──────────────────┘ └──────────────────┘
                            │                   │
                            ▼                   ▼
                    ┌──────────────────┐ ┌──────────────────┐
                    │ updateMetrics()  │ │ showError()      │
                    │ updateStockTable │ │ Display alert box│
                    │ updateConsumption│ │ Log to console   │
                    └──────────────────┘ └──────────────────┘
                            │                   │
                            ▼                   ▼
                    ┌──────────────────┐ ┌──────────────────┐
                    │ REPORT DISPLAYS: │ │ ERROR DISPLAYS:  │
                    │ • 3 KPI Cards    │ │ • Red alert box  │
                    │ • Stock Table    │ │ • Error message  │
                    │ • Trends Chart   │ │ • Console info   │
                    │ • Consumption TBL│ │                  │
                    └──────────────────┘ └──────────────────┘
                            │                   │
                            └─────────┬─────────┘
                                      ▼
                            ┌──────────────────┐
                            │ Re-enable Button │
                            │ Remove Spinner   │
                            │ User can click   │
                            │ again or refresh │
                            └──────────────────┘
```

---

## Component Architecture

### Frontend Layer

```
InventoryReports.cshtml
│
├── HTML Structure
│   ├── Dashboard Metrics Cards (3 cards with KPIs)
│   ├── Filter Section
│   │   ├── Report Type Dropdown
│   │   ├── Category Dropdown
│   │   ├── Date Range Inputs
│   │   └── Generate Button
│   ├── Stock Levels Table
│   │   └── id="stockTableBody"
│   └── Consumption Trends Table
│       └── id="consumptionTableBody"
│
└── JavaScript Functions
    │
    ├── document.addEventListener('DOMContentLoaded', ...)
    │   ├── Initialize filter change listeners
    │   └── Call loadReportData()
    │
    ├── loadReportData() [MAIN FUNCTION]
    │   ├── Check if already loading
    │   ├── Show loading state
    │   ├── Fetch GetInventoryReportData API
    │   ├── Validate HTTP response
    │   ├── Parse JSON response
    │   ├── Update UI based on success/error
    │   └── Clean up loading state
    │
    ├── generateReport() [BUTTON HANDLER]
    │   └── Call loadReportData()
    │
    ├── updateMetrics(data) [UPDATE KPI CARDS]
    │   ├── Set totalValuation
    │   ├── Set lastMonthChange
    │   ├── Set turnoverRate
    │   ├── Set efficiencyRating
    │   ├── Set stockHealthPercent
    │   └── Set lowStockCount
    │
    ├── updateStockTable(items) [UPDATE TABLE]
    │   ├── Check if items exist
    │   ├── Build HTML rows
    │   ├── Apply status badges
    │   ├── Apply health progress bars
    │   └── Insert into tbody
    │
    ├── updateConsumptionTable(trends, labels) [UPDATE TRENDS]
    │   ├── Update table headers with month labels
    │   ├── Build data rows
    │   └── Insert into tbody
    │
    ├── showError(message) [ERROR DISPLAY]
    │   ├── Log to console
    │   ├── Display alert box
    │   └── Show error message
    │
    ├── formatCurrency(value) [UTILITY]
    │   └── Format as Philippine Peso (₱)
    │
    └── escapeHtml(text) [SECURITY]
        └── Prevent XSS attacks
```

---

## Database Query Flow

```
HTTP Request
    │
    ▼
Get Inventories with ProductItem Include
    │
    ├─► Filter by Category (if provided)
    │
    ▼
Execute Query → List<Inventory>
    │
    ├─► Calculate totalValuation
    │   └─ Sum(Inventory.CurrentQuantity * ProductItem.UnitCost)
    │
    ├─► Count lowStockCount
    │   └─ Where(Inventory.CurrentQuantity <= MinimumQuantity)
    │
    ├─► Calculate stockHealthPercent
    │   └─ (totalItems - lowStockCount) / totalItems * 100
    │
    ├─► Get lastMonthTransactions
    │   ├─ Include(StockTransaction.Inventory.ProductItem)
    │   └─ Where(TransactionDate >= DateTime.UtcNow.AddMonths(-1))
    │
    ├─► Calculate lastMonthChange
    │   └─ IN Value - OUT Value (from last month transactions)
    │
    ├─► Get yearTransactions
    │   ├─ Count total OUT quantities (last 12 months)
    │   └─ Calculate turnoverRate = OUT qty / average inventory qty
    │
    ├─► Calculate efficiencyRating
    │   ├─ If turnoverRate >= 4: "Optimal"
    │   ├─ If turnoverRate >= 2: "Good"
    │   └─ Else: "Needs Improvement"
    │
    ├─► Build stockItems list
    │   └─ Select(Inventory => new {
    │       name, sku, category, quantity, unitCost,
    │       totalValue, healthPercent, status
    │     })
    │
    ├─► Get consumptionTrends (last 6 months)
    │   ├─ Get StockTransactions where Type = "OUT"
    │   ├─ Group by ProductName and Month
    │   ├─ Calculate sum per month per product
    │   ├─ Pivot data (products as rows, months as columns)
    │   └─ Take top 10 by average per month
    │
    ├─► Build monthLabels
    │   └─ Get last 6 month abbreviations (Jan, Feb, Mar...)
    │
    ▼
Return JSON Response
```

---

## State Management

### Frontend State Variables

```javascript
let reportData = null;        // Cached report data
let isLoading = false;        // Loading flag to prevent duplicates

// Global UI State
// Button state: normal / loading / disabled / enabled
// Table state: loading / data / empty / error
// Alert state: hidden / visible with message
```

### Backend State

```csharp
// Session State (per user)
HttpContext.Session.GetString("UserRole")    // "inventory" or "admin"

// Database State
_context.Inventories                         // Current inventory levels
_context.StockTransactions                   // Historical data
_context.ProductItems                        // Product master data
```

---

## Error Handling Flow

```
Try Block
    │
    ├─► fetch() → Promise
    │   │
    │   ├─► Network Error?
    │   │   └─ Catch: "Network request failed"
    │   │
    │   └─► Response OK?
    │       │
    │       ├─► Yes (200-299)
    │       │   └─ Continue to JSON parsing
    │       │
    │       └─► No (400-599)
    │           └─ Throw: "HTTP {status}: {statusText}"
    │
    ├─► response.json() → Promise
    │   │
    │   └─► Parse Error?
    │       └─ Catch: "Invalid JSON response"
    │
    ├─► Check data.success
    │   │
    │   ├─► true
    │   │   └─ Update UI with data
    │   │
    │   └─► false
    │       └─ showError(data.message)
    │
    └─ Catch Any Error
       └─ showError: `Error: ${error.message}...`

Finally Block
    └─ Re-enable button
    └─ Remove loading spinner
    └─ Set isLoading = false
```

---

## API Response Schema

### Success Response

```json
{
  "success": true,
  "totalValuation": 150000.50,
  "lastMonthChange": 5000.25,
  "turnoverRate": 3.5,
  "efficiencyRating": "Good",
  "stockHealthPercent": 85.5,
  "lowStockCount": 2,
  "stockItems": [
    {
      "name": "Product Name",
      "sku": "#RM-001",
      "category": "Raw Materials",
      "quantity": 100,
      "maxQuantity": 1000,
      "healthPercent": 10.0,
      "unitCost": 500.00,
      "totalValue": 50000.00,
      "status": "LOW STOCK"
    },
    ...
  ],
  "consumptionTrends": [
    {
      "productName": "Product A",
      "monthlyData": [10, 15, 12, 18, 20, 25],
      "avgPerMonth": 16.7
    },
    ...
  ],
  "monthLabels": ["Jan", "Feb", "Mar", "Apr", "May", "Jun"]
}
```

### Error Response

```json
{
  "success": false,
  "message": "You are not authorized to access this report."
}
```

---

## Key Classes & Models

### Inventory Model
```csharp
public class Inventory
{
    public int Inventory_Id { get; set; }
    public int ProductItem_Id { get; set; }
    public ProductItem ProductItem { get; set; }
    public int CurrentQuantity { get; set; }
    public int MinimumQuantity { get; set; }
    public string Category { get; set; }
    public string Location { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}
```

### StockTransaction Model
```csharp
public class StockTransaction
{
    public int StockTrans_Id { get; set; }
    public int Inventory_Id { get; set; }
    public Inventory Inventory { get; set; }
    public int User_Id { get; set; }
    public User User { get; set; }
    public string TransactionType { get; set; }  // "IN", "OUT"
    public int Quantity { get; set; }
    public string Reason { get; set; }
    public DateTime TransactionDate { get; set; }
}
```

### ProductItem Model
```csharp
public class ProductItem
{
    public int ProductItem_Id { get; set; }
    public string ProdName { get; set; }
    public string Category { get; set; }
    public string Unit { get; set; }
    public decimal UnitCost { get; set; }
    public string Description { get; set; }
    public string Brand { get; set; }
    public string Supplier { get; set; }
}
```

---

## Performance Metrics

### Database Queries
- **Primary Query:** 1 query (Inventories with ProductItem include)
- **Secondary Query:** 1 query (StockTransactions for last month)
- **Tertiary Query:** 1 query (StockTransactions for consumption trends)
- **Total:** ~3 queries per report generation

### Response Time
- **Database Time:** ~100-500ms (depends on data volume)
- **Processing Time:** ~50-100ms
- **Network Time:** ~50-200ms
- **Total:** ~200-800ms typical

### Data Size
- **Avg Response Size:** ~50-200KB (depends on item count)
- **Stockitems per page:** ~50-100
- **Trend items:** ~10 (top movers)

---

## Security Considerations

✅ **Authorization Check:** User role verification  
✅ **SQL Injection Prevention:** Entity Framework parameterized queries  
✅ **XSS Prevention:** escapeHtml() on all user-visible data  
✅ **Session Validation:** UserRole check from session  
✅ **Input Validation:** String null checks and parsing  

---

This comprehensive architecture ensures:
- **Reliability:** Proper error handling at each layer
- **Maintainability:** Clear separation of concerns
- **Scalability:** Efficient database queries
- **Security:** Multiple validation layers
- **User Experience:** Loading indicators and clear feedback

