# Apply New Features to All Pages - Quick Guide

## ✅ Completed Pages
- ✓ **Deposits** - Fully functional with all features
- ✓ **Members** - Fully functional with all features

## 🔄 Remaining Pages to Update
- **Transfers** (Hồ sơ trả góp)
- **TraGop** (Trả góp)
- **Transactions** (Giao dịch)

---

## 📋 Steps to Apply Features to Each Page

### Step 1: Update the View (.cshtml file)

#### A. Add Date Filters and Export Button
Find the filter section and ensure it has:
```html
<div class="filter-item">
    <label>Từ ngày</label>
    <input type="date" class="filter-input" id="filterFromDate" value="2020-01-01" />
</div>
<div class="filter-item">
    <label>Đến ngày</label>
    <input type="date" class="filter-input" id="filterToDate" value="2025-10-07" />
</div>
```

Add export button to filter actions:
```html
<button class="btn-filter btn-success" onclick="exportXXX()">
    <i class="fas fa-file-excel"></i> Xuất Excel
</button>
```

#### B. Add Bulk Actions Bar
After the filter section, add:
```html
<div id="bulkActionsBar" style="display: none; background: #e3f2fd; padding: 10px 15px; margin: 10px 0; border-radius: 5px; border: 1px solid #90caf9;">
    <span style="margin-right: 15px;"><strong id="selectedCount">0</strong> mục được chọn</span>
    <button class="btn btn-success btn-sm" onclick="bulkApprove()">
        <i class="fas fa-check-double"></i> Duyệt (hàng loạt)
    </button>
    <button class="btn btn-danger btn-sm" onclick="bulkReject()">
        <i class="fas fa-times-circle"></i> Từ chối (hàng loạt)
    </button>
    <button class="btn btn-secondary btn-sm" onclick="clearSelection()">
        <i class="fas fa-times"></i> Bỏ chọn
    </button>
</div>
```

#### C. Update Table Header
Change selectAll to selectAllCheckbox:
```html
<th width="50">
    <input type="checkbox" id="selectAllCheckbox" onchange="toggleSelectAll()" />
</th>
```

Add table ID:
```html
<table class="tragop-data-table" id="xxxTable">
```

Add tbody ID:
```html
<tbody id="xxxTableBody">
```

#### D. Replace Pagination
Replace old pagination with:
```html
<div class="pagination-container" style="display: flex; justify-content: space-between; align-items: center; margin-top: 20px; padding: 15px; background: #f8f9fa; border-radius: 5px;">
    <div class="pagination-info">
        <span id="paginationInfo">Hiển thị <strong id="currentPageStart">1</strong>-<strong id="currentPageEnd">10</strong> của <strong id="totalRecords">XX</strong> mục</span>
    </div>
    <div class="pagination-controls" style="display: flex; gap: 10px;">
        <select class="form-control" id="pageSize" style="width: 120px;" onchange="changePageSize()">
            <option value="10" selected>10 / trang</option>
            <option value="20">20 / trang</option>
            <option value="50">50 / trang</option>
            <option value="100">100 / trang</option>
        </select>
        <button class="btn btn-secondary" id="btnPrevPage" onclick="goToPrevPage()">
            <i class="fas fa-chevron-left"></i> Trước
        </button>
        <span id="pageNumbers" style="display: flex; gap: 5px;"></span>
        <button class="btn btn-secondary" id="btnNextPage" onclick="goToNextPage()">
            Sau <i class="fas fa-chevron-right"></i>
        </button>
    </div>
</div>
```

---

### Step 2: Update the JavaScript (.js file)

Add these functions at the end of the .js file:

```javascript
// ============================================
// Search & Filter Functions
// ============================================
function searchXXX() {
    console.log('🔍 Searching...');
    
    const keyword = $('#filterKeyword').val().trim().toLowerCase();
    const fromDate = $('#filterFromDate').val();
    const toDate = $('#filterToDate').val();
    const statusFilter = $('#filterStatus').val();
    
    let visibleCount = 0;
    const rows = $('#xxxTableBody tr');
    
    rows.each(function() {
        const row = $(this);
        let shouldShow = true;
        
        // Keyword filter - adjust column indices based on your table
        if (keyword) {
            const col1 = row.find('td:eq(2)').text().toLowerCase(); // Adjust column
            const col2 = row.find('td:eq(3)').text().toLowerCase(); // Adjust column
            const searchText = col1 + ' ' + col2;
            
            if (searchText.indexOf(keyword) === -1) {
                shouldShow = false;
            }
        }
        
        // Date filter - adjust to your date column (usually column 1)
        if (shouldShow && (fromDate || toDate)) {
            const dateText = row.find('td:eq(1)').text().trim();
            if (dateText) {
                try {
                    // Parse DD/MM/YYYY HH:mm format
                    const parts = dateText.split(' ')[0].split('/');
                    if (parts.length === 3) {
                        const day = parseInt(parts[0]);
                        const month = parseInt(parts[1]) - 1;
                        const year = parseInt(parts[2]);
                        const rowDate = new Date(year, month, day);
                        
                        if (fromDate) {
                            const fromDateObj = new Date(fromDate);
                            if (rowDate < fromDateObj) {
                                shouldShow = false;
                            }
                        }
                        
                        if (toDate) {
                            const toDateObj = new Date(toDate);
                            toDateObj.setHours(23, 59, 59, 999);
                            if (rowDate > toDateObj) {
                                shouldShow = false;
                            }
                        }
                    }
                } catch (e) {
                    console.error('Error parsing date:', dateText, e);
                }
            }
        }
        
        // Status filter - adjust to your status column
        if (shouldShow && statusFilter) {
            const statusText = row.find('.badge').text().trim();
            if (statusText !== statusFilter) {
                shouldShow = false;
            }
        }
        
        // Show/hide row
        if (shouldShow) {
            row.show();
            visibleCount++;
        } else {
            row.hide();
        }
    });
    
    showSuccess('Tìm thấy ' + visibleCount + ' kết quả');
    console.log('📊 Showing', visibleCount, 'of', rows.length, 'rows');
    
    currentPageNum = 1;
    updatePagination();
}

function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterFromDate').val('2020-01-01');
    $('#filterToDate').val('');
    $('#filterStatus').val('');
    // Clear other filters...
    
    $('#xxxTableBody tr').show();
    
    const totalRows = $('#xxxTableBody tr').length;
    showSuccess('Đã xóa bộ lọc và hiển thị tất cả ' + totalRows + ' kết quả');
    
    currentPageNum = 1;
    updatePagination();
}

// ============================================
// Export Function
// ============================================
function exportXXX() {
    showLoading();
    
    setTimeout(function() {
        const visibleRows = $('#xxxTableBody tr:visible');
        
        if (visibleRows.length === 0) {
            hideLoading();
            showError('Không có dữ liệu để xuất!');
            return;
        }
        
        let csvContent = '\uFEFF'; // BOM for UTF-8
        
        // Header - adjust based on your columns
        csvContent += 'Ngày tạo,Tên,Trạng thái,...\n';
        
        // Data rows - adjust column indices
        visibleRows.each(function() {
            const row = $(this);
            const col1 = row.find('td:eq(1)').text().trim();
            const col2 = row.find('td:eq(2)').text().trim();
            const status = row.find('.badge').text().trim();
            
            csvContent += `"${col1}","${col2}","${status}"\n`;
        });
        
        const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement('a');
        const url = URL.createObjectURL(blob);
        
        const fileName = `Export_${new Date().toISOString().split('T')[0]}.csv`;
        link.setAttribute('href', url);
        link.setAttribute('download', fileName);
        link.style.visibility = 'hidden';
        
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        
        hideLoading();
        showSuccess(`Đã xuất ${visibleRows.length} kết quả`);
    }, 500);
}

// ============================================
// Pagination Functions
// ============================================
let currentPageNum = 1;
let rowsPerPage = 10;

function initPagination() {
    updatePagination();
}

function updatePagination() {
    const visibleRows = $('#xxxTableBody tr:visible').toArray();
    const totalRows = visibleRows.length;
    const totalPages = Math.ceil(totalRows / rowsPerPage);
    
    const startIndex = (currentPageNum - 1) * rowsPerPage + 1;
    const endIndex = Math.min(currentPageNum * rowsPerPage, totalRows);
    
    $('#currentPageStart').text(totalRows > 0 ? startIndex : 0);
    $('#currentPageEnd').text(endIndex);
    $('#totalRecords').text(totalRows);
    
    $(visibleRows).hide();
    
    for (let i = (currentPageNum - 1) * rowsPerPage; i < Math.min(currentPageNum * rowsPerPage, totalRows); i++) {
        $(visibleRows[i]).show();
    }
    
    renderPageNumbers(totalPages);
    
    $('#btnPrevPage').prop('disabled', currentPageNum === 1);
    $('#btnNextPage').prop('disabled', currentPageNum >= totalPages || totalPages === 0);
}

function renderPageNumbers(totalPages) {
    const $container = $('#pageNumbers');
    $container.empty();
    
    if (totalPages <= 1) return;
    
    let startPage = Math.max(1, currentPageNum - 2);
    let endPage = Math.min(totalPages, startPage + 4);
    
    if (endPage - startPage < 4) {
        startPage = Math.max(1, endPage - 4);
    }
    
    for (let i = startPage; i <= endPage; i++) {
        const isActive = i === currentPageNum;
        const btn = $(`
            <button class="btn ${isActive ? 'btn-primary' : 'btn-outline-secondary'}" 
                    style="min-width: 40px;" 
                    onclick="goToPage(${i})" 
                    ${isActive ? 'disabled' : ''}>
                ${i}
            </button>
        `);
        $container.append(btn);
    }
}

function goToPage(pageNum) {
    currentPageNum = pageNum;
    updatePagination();
}

function goToPrevPage() {
    if (currentPageNum > 1) {
        currentPageNum--;
        updatePagination();
    }
}

function goToNextPage() {
    const visibleRows = $('#xxxTableBody tr:visible').length;
    const totalPages = Math.ceil(visibleRows / rowsPerPage);
    
    if (currentPageNum < totalPages) {
        currentPageNum++;
        updatePagination();
    }
}

function changePageSize() {
    rowsPerPage = parseInt($('#pageSize').val());
    currentPageNum = 1;
    updatePagination();
}

// ============================================
// Bulk Actions
// ============================================
function toggleSelectAll() {
    const isChecked = $('#selectAllCheckbox').is(':checked');
    $('.row-checkbox:visible').prop('checked', isChecked);
    updateBulkActions();
}

function updateBulkActions() {
    const selectedCount = $('.row-checkbox:checked').length;
    $('#selectedCount').text(selectedCount);
    
    if (selectedCount > 0) {
        $('#bulkActionsBar').slideDown();
    } else {
        $('#bulkActionsBar').slideUp();
    }
}

function clearSelection() {
    $('.row-checkbox').prop('checked', false);
    $('#selectAllCheckbox').prop('checked', false);
    updateBulkActions();
}

function bulkApprove() {
    const $selectedRows = $('.row-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất 1 mục!');
        return;
    }
    
    if (!confirm(`✅ Xác nhận DUYỆT ${count} mục đã chọn?`)) {
        return;
    }
    
    showLoading();
    
    setTimeout(function() {
        $selectedRows.each(function() {
            const row = $(this);
            row.find('.badge').removeClass('badge-pending badge-rejected')
                .addClass('badge-approved').text('Đã duyệt');
            row.find('.row-checkbox').prop('checked', false);
        });
        
        hideLoading();
        clearSelection();
        showSuccess(`✅ Đã duyệt ${count} mục!`);
    }, 1000);
}

function bulkReject() {
    const $selectedRows = $('.row-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất 1 mục!');
        return;
    }
    
    const reason = prompt(`❌ Từ chối ${count} mục\n\nNhập lý do từ chối:`);
    if (!reason) return;
    
    showLoading();
    
    setTimeout(function() {
        $selectedRows.each(function() {
            const row = $(this);
            row.find('.badge').removeClass('badge-pending badge-approved')
                .addClass('badge-rejected').text('Từ chối');
            row.find('.row-checkbox').prop('checked', false);
        });
        
        hideLoading();
        clearSelection();
        showSuccess(`❌ Đã từ chối ${count} mục. Lý do: ${reason}`);
    }, 1000);
}

// Initialize on page load
$(document).ready(function() {
    setTimeout(initPagination, 100);
    $(document).on('change', '.row-checkbox', updateBulkActions);
});
```

---

## 🎯 Column Index Reference

### Deposits Page (DONE ✓)
- Col 0: Checkbox
- Col 1: Actions
- Col 2: Time
- Col 3: Member
- Col 4: Transaction Code
- Col 5: Amount
- Col 6: Wallet
- Col 7: Status

### Members Page (DONE ✓)
- Col 0: Checkbox
- Col 1: Registration Date
- Col 2: ID
- Col 3: Name
- Col 4: Email
- Col 5: Phone
- Col 6: Role
- Col 7: Status
- Col 8: Income
- Col 9: Actions

### Transfers Page (TODO)
- Col 0: Checkbox
- Col 1: Creation Date
- Col 2: Customer Name
- Col 3: Document Status
- Col 4: Office
- Col 5: Contract Value
- Col 6: Down Payment
- Col 7: Payment Progress
- Col 8: Amount Paid
- Col 9: Remaining
- Col 10: Actions

### TraGop Page (TODO)
- Check structure and adjust

### Transactions Page (TODO)
- Check structure and adjust

---

## 📝 Quick Checklist

For each page:
- [ ] Add date filter inputs (from/to)
- [ ] Add export button
- [ ] Add bulk actions bar
- [ ] Change `selectAll` to `selectAllCheckbox` with `onchange="toggleSelectAll()"`
- [ ] Add table ID and tbody ID
- [ ] Replace pagination HTML
- [ ] Add search function with date parsing
- [ ] Add clear filters function
- [ ] Add export function
- [ ] Add pagination functions (init, update, render, go, change)
- [ ] Add bulk actions (toggle, update, clear, approve, reject)
- [ ] Initialize pagination in document ready
- [ ] Test all features!

---

## 🔍 Date Format Parsing

Most tables use **DD/MM/YYYY HH:mm** format. The parsing code:

```javascript
const dateText = row.find('td:eq(1)').text().trim(); // Adjust column index
const parts = dateText.split(' ')[0].split('/');
if (parts.length === 3) {
    const day = parseInt(parts[0]);
    const month = parseInt(parts[1]) - 1; // JS months are 0-based
    const year = parseInt(parts[2]);
    const rowDate = new Date(year, month, day);
    
    // Compare with fromDate and toDate...
}
```

---

## ✅ Testing Guide

1. **Search**: Type keyword, select dates, click "Tìm kiếm"
2. **Clear**: Click "Xóa lọc" - all rows show
3. **Export**: Click "Xuất Excel" - CSV downloads
4. **Pagination**: Change page size, click page numbers, prev/next
5. **Bulk Select**: Check multiple rows, see bulk actions bar
6. **Bulk Approve**: Select rows, click approve, confirm
7. **Bulk Reject**: Select rows, click reject, enter reason

---

*This guide provides the complete pattern. Apply it to Transfers, TraGop, and Transactions pages.*
