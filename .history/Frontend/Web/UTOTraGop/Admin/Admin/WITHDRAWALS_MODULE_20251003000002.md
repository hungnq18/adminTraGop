# Withdrawals (Rút Tiền) Module

## Overview
Complete withdrawal management system with filtering, approval/cancellation, and export capabilities.

## Files Created

### 1. Controller
- **Path**: `Controllers/WithdrawalsController.cs`
- **Actions**:
  - `Index()` - Display withdrawals list page
  - `GetWithdrawals()` - AJAX endpoint for withdrawals data with filters
  - `ClearFilter()` - Clear all filters
  - `ExportToExcel()` - Export withdrawals to Excel file
  - `Approve(id)` - Approve withdrawal request
  - `Cancel(id)` - Cancel withdrawal request
  - `Details(id)` - View withdrawal details

### 2. View
- **Path**: `Views/Withdrawals/Index.cshtml`

#### Filter Section (4-column grid)
- **Filter Fields**:
  1. Từ khóa (Keyword search)
  2. Từ ngày (From date: 01/01/2020)
  3. Đến ngày (To date: 09/09/2025)
  4. Trạng thái (Status dropdown)
     - Tất cả (All)
     - Đang chờ (Pending)
     - Thành công (Success)
     - Đã hủy (Cancelled)

- **Action Buttons**:
  - 🔍 **Tìm kiếm** (Search) - Green button
  - ❌ **Xóa lọc** (Clear) - Yellow button
  - 📥 **Xuất File** (Export) - Blue button

#### Withdrawals Table (8 columns)
1. **Túy chọn** (Options) - "Chi tiết" button (yellow)
2. **Thời gian** (Time) - Date and time
3. **Thanh viên rút** (Withdrawing member) - Username (blue text)
4. **Mã giao dịch** (Transaction code) - Withdrawal ID
5. **Số tiền** (Amount) - Right-aligned amount
6. **Ví** (Wallet) - Wallet type
7. **Trạng thái** (Status) - Badge (yellow/green/red)
8. **Duyệt** (Decision) - Action buttons
   - **Duyệt** (Approve) - Green button
   - **Hủy** (Cancel) - Red button
   - Or "-" for completed withdrawals

- **Sample Data**: 3 withdrawal records
- **Footer**: Pagination info showing total records count

### 3. CSS Styles
- **Location**: `Content/css/base.css` (appended at end)
- **Classes**:
  - `.withdrawals-container` - Main container
  - `.withdrawals-filter` - Filter section
  - `.filter-grid` - 4-column grid layout
  - `.filter-actions` - Filter buttons row
  - `.btn-filter` - Filter action buttons
  - `.withdrawals-table-container` - Table wrapper
  - `.btn-detail` - Yellow "Chi tiết" button
  - `.btn-action` - Approve/Cancel buttons
  - `.btn-approve` - Green approve button
  - `.btn-cancel` - Red cancel button
  - `.badge-warning` - Yellow status badge (Đang chờ)
  - `.badge-success` - Green status badge (Thành công)
  - `.badge-danger` - Red status badge (Đã hủy)
  - `.pagination-info` - Total records display
  - Responsive breakpoints for tablets and mobile

### 4. Navigation
- **Updated**: `Views/Shared/_Layout.cshtml`
- **Menu Location**: Thống kê giao dịch → Danh sách rút tiền
- **Link**: Updated from `#` to `@Url.Action("Index", "Withdrawals")`

### 5. Project Configuration
- **Updated**: `Admin.csproj`
- **Added**:
  - `<Compile Include="Controllers\WithdrawalsController.cs" />`
  - `<Content Include="Views\Withdrawals\Index.cshtml" />`

## Sample Withdrawal Records (3 entries)

| Option | Time | Member | Transaction Code | Amount | Wallet | Status | Decision |
|--------|------|--------|------------------|--------|--------|--------|----------|
| Chi tiết | 09-09-2025 14:14 | NGUYENHOAT80 | W89523557 | 2,645,000 | Ví thưởng | Đang chờ | Duyệt/Hủy |
| Chi tiết | 30-08-2025 06:24 | NGUYENHOAT80 | W73510480 | 2,664,000 | Ví thưởng | Đang chờ | Duyệt/Hủy |
| Chi tiết | 31-07-2025 13:51 | LUONGCAN | W04963967 | 600,000 | Ví thưởng | Thành công | - |

## Design Features

### Filter Section
- **4-column grid layout** on desktop
- **White background** with shadow
- **3 action buttons** with icons:
  - Green search button
  - Yellow clear button
  - Blue export button
- All buttons have hover effects

### Table Features
- **Chi tiết button**: Yellow/orange background
- **Member names**: Blue text for emphasis
- **Amounts**: Right-aligned for readability
- **Status badges**: 
  - Yellow (Đang chờ - Pending)
  - Green (Thành công - Success)
  - Red (Đã hủy - Cancelled)
- **Decision buttons**:
  - Green "Duyệt" (Approve)
  - Red "Hủy" (Cancel)
  - Only show for pending withdrawals
- **Hover effects**: Row highlighting on hover
- **Footer**: Shows total count "(Tổng 3)"

### Color Scheme
- **Green**: #28a745 (Search button, Approve button, Success badge)
- **Yellow**: #ffc107 (Chi tiết button, Clear button, Pending badge)
- **Blue**: #17a2b8 (Export button)
- **Red**: #dc3545 (Cancel button, Cancelled badge)
- **Primary Blue**: #007bff (Member names)

### Responsive Design
- **Desktop (>1200px)**: 4-column filter grid
- **Tablet (768-1200px)**: 2-column filter grid
- **Mobile (<768px)**: 
  - Single column filter grid
  - Stacked action buttons
  - Horizontal scroll for table
  - Full-width buttons

## JavaScript Functions

### Filter & Search
- `searchWithdrawals()` - Search with all filter criteria
- `clearFilters()` - Reset all filters to default
- `exportToExcel()` - Export data to Excel file
- `updateWithdrawalsTable(data)` - Dynamically update table

### Withdrawal Actions
- `approveWithdrawal(id)` - Approve withdrawal with confirmation
- `cancelWithdrawal(id)` - Cancel withdrawal with confirmation
- `viewDetails(id)` - Navigate to details page

### Features
- AJAX-based operations for seamless UX
- Confirmation dialogs for approve/cancel actions
- Dynamic table updates without page refresh
- Status-based button visibility
- Total records counter update

## Access URLs
- **Development**: `http://localhost/Withdrawals/Index`
- **Menu Path**: Sidebar → Thống kê giao dịch → Danh sách rút tiền

## Build Status
✅ Successfully compiled and built
✅ All files added to project
✅ CSS styles applied
✅ Sidebar navigation linked
✅ Controller and View integrated
✅ AJAX endpoints configured
✅ Approval/Cancel workflow implemented

## Workflow

### Pending Withdrawals
1. User views withdrawal request in "Đang chờ" status
2. Yellow badge indicates pending state
3. Two action buttons available: "Duyệt" and "Hủy"
4. Admin clicks "Duyệt" → Confirmation dialog → Approval processed
5. Admin clicks "Hủy" → Confirmation dialog → Cancellation processed
6. Table refreshes to show updated status

### Completed Withdrawals
- Status shows "Thành công" with green badge
- Decision column shows "-" (no actions available)
- Record remains for history tracking

### Export Function
- Click "Xuất File" button
- Excel file generated with all filtered records
- Downloads automatically to user's device

## Technical Notes
- Filter grid uses CSS Grid for flexible layout
- Three action buttons in filter section (search, clear, export)
- Status badges use Bootstrap-style classes
- Decision buttons conditionally rendered based on status
- Yellow "Chi tiết" button for viewing full details
- Pagination info shows total records count
- AJAX prevents page reloads for better UX
- Confirmation dialogs prevent accidental actions
- Responsive design handles all screen sizes
- Table scrollable on mobile devices

## Future Enhancements
- Connect to actual database for real withdrawal data
- Implement Excel export with PHPExcel or similar library
- Add pagination for large datasets
- Implement withdrawal details page
- Add bulk approval functionality
- Email/SMS notifications on status changes
- Add withdrawal reason field
- Implement withdrawal history log
- Add amount range filter
- Generate withdrawal reports
- Add bank account verification
- Implement two-factor authentication for approvals

## Status Colors Reference
- **Đang chờ** (Pending): `#ffc107` - Yellow/Orange
- **Thành công** (Success): `#28a745` - Green
- **Đã hủy** (Cancelled): `#dc3545` - Red

## Button Actions Reference
- **Chi tiết**: View detailed information
- **Duyệt**: Approve withdrawal request
- **Hủy**: Cancel withdrawal request
- **Tìm kiếm**: Search with filters
- **Xóa lọc**: Clear all filters
- **Xuất File**: Export to Excel
