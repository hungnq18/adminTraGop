# 🔌 API Endpoints Guide - UTOTraGop Admin Panel

## 📋 Overview

Your Admin panel already has **Controllers with API endpoints** ready to use! They are in the same ASP.NET MVC project, not a separate API project. The colleague's message means you need to:

1. ✅ **Connect the actual database** to these controllers (currently returning sample data)
2. ✅ **Update JavaScript** to call these existing controller methods
3. ✅ **Use the database schema** provided to write proper Entity Framework queries

---

## 🗂️ Current Controllers & Their Endpoints

### 1. **TransactionsController** (`/Transactions`)

| Method | Route | Type | Status | Description |
|--------|-------|------|--------|-------------|
| Index | `/Transactions` | GET | ✅ Ready | View page |
| GetTransactions | `/Transactions/GetTransactions` | POST | ⚠️ Mock Data | Get filtered transactions |
| ExportExcel | `/Transactions/ExportExcel` | POST | ⚠️ TODO | Export to Excel |
| Details | `/Transactions/Details/{id}` | GET | ✅ Ready | View details page |

**Current Mock Data Structure:**
```javascript
{
    id: 1,
    time: "10-09-2025 16:32",
    sender: "LEHUONGYP",
    receiver: "LEHUONGYP",
    invoiceNumber: "KH100925163268",
    amount: -400000,
    transactionType: "Mua sẩm hàng hóa",
    category: "Ví tiêu dùng",
    walletType: "Ví trước",
    status: "Thành công",
    note: ""
}
```

**Database Tables to Use:**
- `UserTransactions` - Main transaction data
- `AspNetUsers` - User information (UserId, UserIdIncurred)

---

### 2. **MembersController** (`/Members`)

| Method | Route | Type | Status | Description |
|--------|-------|------|--------|-------------|
| Index | `/Members` | GET | ✅ Ready | View page |
| GetMembers | `/Members/GetMembers` | GET | ⚠️ Mock Data | Get filtered members with pagination |
| Detail | `/Members/Detail/{id}` | GET | ✅ Ready | View member details |
| Edit | `/Members/Edit/{id}` | GET | ✅ Ready | Edit member page |
| Create | `/Members/Create` | GET | ✅ Ready | Create member page |
| LockMember | `/Members/LockMember` | POST | ⚠️ TODO | Lock user account |
| UnlockMember | `/Members/UnlockMember` | POST | ⚠️ TODO | Unlock user account |
| CreateMember | `/Members/CreateMember` | POST | ⚠️ TODO | Create new member |
| UpdateMember | `/Members/UpdateMember` | POST | ⚠️ TODO | Update member info |
| DeleteMember | `/Members/DeleteMember` | POST | ⚠️ TODO | Delete member |
| ExportExcel | `/Members/ExportExcel` | GET | ⚠️ TODO | Export to Excel |
| ClearFilter | `/Members/ClearFilter` | POST | ✅ Ready | Clear filters |

**Parameters for GetMembers:**
- `keyword` (string) - Search keyword
- `role` (string) - Filter by role
- `status` (string) - Filter by status
- `page` (int) - Page number (default: 1)
- `pageSize` (int) - Items per page (default: 10)

**Database Tables to Use:**
- `AspNetUsers` - Main user data
- `AspNetUserRoles` - User roles
- `AspNetRoles` - Role definitions
- `UserKYC` - KYC verification data
- `UserBalances` - Wallet balances

---

### 3. **DepositsController** (`/Deposits`)

| Method | Route | Type | Status | Description |
|--------|-------|------|--------|-------------|
| Index | `/Deposits` | GET | ✅ Ready | View page |
| GetDeposits | `/Deposits/GetDeposits` | POST | ⚠️ Mock Data | Get filtered deposits |
| ClearFilter | `/Deposits/ClearFilter` | POST | ✅ Ready | Clear filters |
| Approve | `/Deposits/Approve` | POST | ⚠️ TODO | Approve deposit |
| Reject | `/Deposits/Reject` | POST | ⚠️ TODO | Reject deposit |
| Details | `/Deposits/Details/{id}` | GET | ✅ Ready | View details page |

**Parameters for GetDeposits:**
- `keyword` (string) - Search keyword
- `fromDate` (DateTime?) - Start date
- `toDate` (DateTime?) - End date

**Database Tables to Use:**
- `UserTransactions` - Deposit transactions (TransactionType = deposit)
- `UserBalances` - Update balances when approving
- `AspNetUsers` - User information

---

### 4. **ProductsController** (`/Products`)

Based on your database schema, you'll need these endpoints:

| Method | Route | Type | Status | Description |
|--------|-------|------|--------|-------------|
| Index | `/Products` | GET | ✅ Ready | View page |
| GetProducts | `/Products/GetProducts` | GET | ⚠️ Need | Get filtered products |
| Create | `/Products/Create` | GET | ✅ Ready | Create page |
| Create | `/Products/Create` | POST | ⚠️ TODO | Save product |
| Edit | `/Products/Edit/{id}` | GET | ⚠️ TODO | Edit page |
| Update | `/Products/Update` | POST | ⚠️ TODO | Update product |
| Delete | `/Products/Delete/{id}` | POST | ⚠️ TODO | Delete product |

**Database Tables to Use:**
- `Products` - Main product data
- `ProductCategories` - Category hierarchy (Node pattern)

---

### 5. **OrdersController** (`/Orders`)

For installment contracts (trả góp):

| Method | Route | Type | Status | Description |
|--------|-------|------|--------|-------------|
| Index | `/Orders` | GET | ✅ Ready | View page |
| GetOrders | `/Orders/GetOrders` | GET | ⚠️ Need | Get filtered orders |
| Details | `/Orders/Details/{id}` | GET | ⚠️ Need | View order details |
| Approve | `/Orders/Approve` | POST | ⚠️ TODO | Approve contract |
| Reject | `/Orders/Reject` | POST | ⚠️ TODO | Reject contract |

**Database Tables to Use:**
- `Invoices` - Orders (InvoiceType = 'tragop')
- `InvoiceProducts` - Order items
- `Installments` - Payment schedule
- `AspNetUsers` - Customer info
- `Products` - Product details

---

### 6. **WithdrawalsController** (`/Withdrawals`)

| Method | Route | Type | Status | Description |
|--------|-------|------|--------|-------------|
| Index | `/Withdrawals` | GET | ✅ Ready | View page |
| GetWithdrawals | `/Withdrawals/GetWithdrawals` | POST | ⚠️ Need | Get filtered withdrawals |
| Approve | `/Withdrawals/Approve` | POST | ⚠️ TODO | Approve withdrawal |
| Reject | `/Withdrawals/Reject` | POST | ⚠️ TODO | Reject withdrawal |

**Database Tables to Use:**
- `UserTransactions` - Withdrawal requests (TransactionType = withdrawal)
- `UserBalances` - Update balances when approving

---

### 7. **TransfersController** (`/Transfers`)

| Method | Route | Type | Status | Description |
|--------|-------|------|--------|-------------|
| Index | `/Transfers` | GET | ✅ Ready | View page |
| GetTransfers | `/Transfers/GetTransfers` | POST | ⚠️ Need | Get filtered transfers |

**Database Tables to Use:**
- `Invoices` - Transfer contracts (InvoiceType = 'tragop')
- `Installments` - Payment schedules

---

## 🔧 What You Need to Do

### Step 1: Set Up Database Connection

1. Check if `Web.config` has connection string:
```xml
<connectionStrings>
    <add name="DefaultConnection" 
         connectionString="Data Source=YOUR_SERVER;Initial Catalog=UTOTraGop;Integrated Security=True" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

2. Check if Entity Framework models exist in `/Models` folder

### Step 2: Update Controllers with Real Database Queries

**Example - TransactionsController.GetTransactions:**

Change from:
```csharp
var transactions = new[]
{
    new {
        id = 1,
        time = "10-09-2025 16:32",
        // ... mock data
    }
};
```

To:
```csharp
using (var db = new ApplicationDbContext())
{
    var query = db.UserTransactions
        .Include(t => t.User)
        .Include(t => t.UserIncurred)
        .AsQueryable();

    // Apply filters
    if (fromDate.HasValue)
        query = query.Where(t => t.DateCreate >= fromDate.Value);
    
    if (toDate.HasValue)
        query = query.Where(t => t.DateCreate <= toDate.Value);
    
    if (!string.IsNullOrEmpty(keyword))
        query = query.Where(t => t.UserId.Contains(keyword) 
                              || t.Code.Contains(keyword));
    
    if (!string.IsNullOrEmpty(transactionType))
        query = query.Where(t => t.TransactionType == transactionType);

    var transactions = query
        .OrderByDescending(t => t.DateCreate)
        .Select(t => new {
            id = t.Id,
            time = t.DateCreate,
            sender = t.User.UserName,
            receiver = t.UserIncurred.UserName,
            invoiceNumber = t.Code,
            amount = t.Amount,
            transactionType = GetTransactionTypeName(t.TransactionType),
            category = GetWalletTypeName(t.WalletType),
            status = t.Status ? "Thành công" : "Thất bại",
            note = ""
        })
        .ToList();

    return Json(new { success = true, data = transactions });
}
```

### Step 3: Update JavaScript to Use Real Endpoints

Your JavaScript files already make AJAX calls, so they're mostly ready! Just verify they're calling the right endpoints.

**Example - transactions.js:**
```javascript
function searchTransactions() {
    $.ajax({
        url: '/Transactions/GetTransactions',  // ✅ Already correct!
        method: 'POST',
        data: {
            keyword: $('#filterKeyword').val(),
            fromDate: $('#filterFromDate').val(),
            toDate: $('#filterToDate').val(),
            transactionType: $('#filterTransactionType').val(),
            status: $('#filterStatus').val()
        },
        success: function(response) {
            if (response.success) {
                displayTransactions(response.data);
            }
        }
    });
}
```

---

## 📊 Database Tables Reference

Based on your schema, here are the main tables:

### User & Authentication
- `AspNetUsers` - User accounts
- `AspNetRoles` - Roles
- `AspNetUserRoles` - User-Role mapping
- `UserKYC` - Identity verification
- `UserBalances` - Wallet balances
- `UserTransactions` - All transactions

### Products
- `ProductCategories` - Category tree (Node pattern)
- `Products` - Product catalog

### E-Commerce
- `Cart` - Shopping cart (CartType: 'tragop', 'doidiem', 'giasi')
- `Invoices` - Orders (InvoiceType: 'tragop', 'doidiem', 'giasi')
- `InvoiceProducts` - Order items
- `Installments` - Payment schedules for trả góp

### System
- `Configs` - System configuration
- `Banners` - Banner management

---

## ✅ Priority Action Items

1. **HIGH PRIORITY** - Add database context and models:
   - Create/verify `ApplicationDbContext.cs`
   - Create/verify Entity models matching database tables
   
2. **HIGH PRIORITY** - Update these controllers first (most used):
   - ✅ MembersController.GetMembers
   - ✅ TransactionsController.GetTransactions
   - ✅ DepositsController.GetDeposits
   - ✅ DepositsController.Approve/Reject
   
3. **MEDIUM PRIORITY** - Complete CRUD operations:
   - ProductsController - Add missing methods
   - OrdersController - Add missing methods
   
4. **LOW PRIORITY** - Additional features:
   - Excel export functionality
   - Detailed logging
   - Email notifications

---

## 🎯 Next Steps

Would you like me to:
1. **Create the ApplicationDbContext and Entity models** for Entity Framework?
2. **Update specific controllers** with real database queries?
3. **Create a sample implementation** for one complete feature (e.g., Members page)?

Let me know which approach you'd like to take! 🚀
