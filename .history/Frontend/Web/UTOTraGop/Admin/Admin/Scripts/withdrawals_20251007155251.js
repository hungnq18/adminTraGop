/**
 * Withdrawals Management - Frontend Functions
 * This file contains all frontend logic for the Withdrawals page
 * Includes: Search, Filter, Pagination, Export, Bulk Actions
 */

// ============================================
// Configuration & Constants
// ============================================
const API_BASE_URL = '/api/withdrawals';

// Pagination settings
let currentPageNum = 1;
let rowsPerPage = 10;
let totalRows = 0;

// ============================================
// Document Ready
// ============================================
$(document).ready(function() {
    console.log('✅ Withdrawals.js loaded successfully!');
    
    // Initialize
    initializePage();
    initPagination();
    
    // Set up event handlers
    setupEventHandlers();
});

// ============================================
// Initialization Functions
// ============================================
function initializePage() {
    // Ensure checkboxes exist in all rows
    $('#withdrawalsTableBody tr').each(function() {
        if ($(this).find('.row-checkbox').length === 0) {
            $(this).prepend('<td><input type="checkbox" class="row-checkbox" /></td>');
        }
    });
    
    console.log('Page initialized - checkboxes ready');
}

function setupEventHandlers() {
    // Select all checkbox
    $('#selectAllCheckbox').on('change', toggleSelectAll);
    
    // Individual checkboxes
    $(document).on('change', '.row-checkbox', updateBulkActions);
}

// ============================================
// Search & Filter Functions
// ============================================
/**
 * Search and filter withdrawals based on multiple criteria
 */
function searchWithdrawals() {
    const keyword = $('#filterKeyword').val().toLowerCase().trim();
    const fromDateStr = $('#filterFromDate').val();
    const toDateStr = $('#filterToDate').val();
    const statusFilter = $('#filterStatus').val();
    
    // Parse date range if provided
    let fromDate = null;
    let toDate = null;
    
    if (fromDateStr) {
        const parts = fromDateStr.split('-');
        fromDate = new Date(parts[0], parts[1] - 1, parts[2]);
        fromDate.setHours(0, 0, 0, 0);
    }
    
    if (toDateStr) {
        const parts = toDateStr.split('-');
        toDate = new Date(parts[0], parts[1] - 1, parts[2]);
        toDate.setHours(23, 59, 59, 999);
    }
    
    let visibleCount = 0;
    
    $('#withdrawalsTableBody tr').each(function() {
        const $row = $(this);
        let showRow = true;
        
        // Column indices (after checkbox at position 0):
        // 0: checkbox, 1: actions, 2: time, 3: member, 4: transaction code, 
        // 5: amount, 6: wallet, 7: status, 8: approval actions
        
        // Date filter (column 2 - format: DD-MM-YYYY HH:mm)
        if (fromDate || toDate) {
            const dateText = $row.find('td').eq(2).text().trim();
            if (dateText) {
                const dateParts = dateText.split(' ')[0].split('-');
                if (dateParts.length === 3) {
                    const rowDate = new Date(dateParts[2], dateParts[1] - 1, dateParts[0]);
                    rowDate.setHours(0, 0, 0, 0);
                    
                    if (fromDate && rowDate < fromDate) showRow = false;
                    if (toDate && rowDate > toDate) showRow = false;
                }
            }
        }
        
        // Keyword filter (member name, transaction code - columns 3, 4)
        if (keyword && showRow) {
            const member = $row.find('td').eq(3).text().toLowerCase();
            const transactionCode = $row.find('td').eq(4).text().toLowerCase();
            
            if (member.indexOf(keyword) === -1 && transactionCode.indexOf(keyword) === -1) {
                showRow = false;
            }
        }
        
        // Status filter (column 7 - badge text)
        if (statusFilter && showRow) {
            const statusBadge = $row.find('td').eq(7).find('.badge').text().trim();
            
            // Map filter values to display text
            const statusMap = {
                'pending': 'Đang chờ',
                'success': 'Thành công',
                'cancelled': 'Đã hủy'
            };
            
            const expectedStatus = statusMap[statusFilter];
            if (expectedStatus && statusBadge !== expectedStatus) {
                showRow = false;
            }
        }
        
        if (showRow) {
            $row.show();
            visibleCount++;
        } else {
            $row.hide();
        }
    });
    
    console.log(`Search completed - ${visibleCount} withdrawals found`);
    updatePagination();
}

/**
 * Clear all filters and show all withdrawals
 */
function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterFromDate').val('2020-01-01');
    $('#filterToDate').val('2025-09-09');
    $('#filterStatus').val('');
    
    $('#withdrawalsTableBody tr').show();
    
    console.log('Filters cleared');
    updatePagination();
}

// ============================================
// Export Functions
// ============================================
/**
 * Export withdrawals to CSV file
 */
function exportWithdrawals() {
    console.log('Exporting withdrawals to CSV...');
    
    // Build CSV content with UTF-8 BOM for Vietnamese characters
    let csvContent = '\uFEFF'; // UTF-8 BOM
    
    // Headers
    csvContent += 'Thời gian,Thành viên rút,Mã giao dịch,Số tiền,Ví,Trạng thái\n';
    
    // Data rows (only visible rows)
    $('#withdrawalsTableBody tr:visible').each(function() {
        const $row = $(this);
        
        // Extract data from each column (skip checkbox and actions)
        const time = $row.find('td').eq(2).text().trim();
        const member = $row.find('td').eq(3).text().trim();
        const code = $row.find('td').eq(4).text().trim();
        const amount = $row.find('td').eq(5).text().trim();
        const wallet = $row.find('td').eq(6).text().trim();
        const status = $row.find('td').eq(7).text().trim();
        
        // Escape commas and quotes
        const escapeCsv = (str) => {
            if (!str) return '';
            str = str.replace(/"/g, '""');
            if (str.includes(',') || str.includes('\n')) {
                return `"${str}"`;
            }
            return str;
        };
        
        csvContent += `${escapeCsv(time)},${escapeCsv(member)},${escapeCsv(code)},${escapeCsv(amount)},${escapeCsv(wallet)},${escapeCsv(status)}\n`;
    });
    
    // Create download link
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    const url = URL.createObjectURL(blob);
    
    const today = new Date();
    const dateStr = today.getFullYear() + '-' + 
                    String(today.getMonth() + 1).padStart(2, '0') + '-' + 
                    String(today.getDate()).padStart(2, '0');
    
    link.setAttribute('href', url);
    link.setAttribute('download', `DanhSachRutTien_${dateStr}.csv`);
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    
    showSuccess(`Đã xuất ${$('#withdrawalsTableBody tr:visible').length} yêu cầu ra file CSV`);
}

// ============================================
// Pagination Functions
// ============================================
/**
 * Initialize pagination
 */
function initPagination() {
    currentPageNum = 1;
    rowsPerPage = parseInt($('#pageSize').val()) || 10;
    updatePagination();
}

/**
 * Update pagination display and page numbers
 */
function updatePagination() {
    const $visibleRows = $('#withdrawalsTableBody tr:visible');
    totalRows = $visibleRows.length;
    const totalPages = Math.ceil(totalRows / rowsPerPage);
    
    // Hide all rows first
    $visibleRows.hide();
    
    // Show only current page rows
    const startIndex = (currentPageNum - 1) * rowsPerPage;
    const endIndex = Math.min(startIndex + rowsPerPage, totalRows);
    
    $visibleRows.slice(startIndex, endIndex).show();
    
    // Update info text
    const displayStart = totalRows > 0 ? startIndex + 1 : 0;
    const displayEnd = endIndex;
    $('#paginationInfo').text(`Hiển thị ${displayStart} - ${displayEnd} của ${totalRows} yêu cầu`);
    
    // Render page numbers
    renderPageNumbers(totalPages);
    
    // Enable/disable prev/next buttons
    $('#prevPage').prop('disabled', currentPageNum === 1);
    $('#nextPage').prop('disabled', currentPageNum >= totalPages || totalPages === 0);
}

/**
 * Render page number buttons
 */
function renderPageNumbers(totalPages) {
    const $pageNumbers = $('#pageNumbers');
    $pageNumbers.empty();
    
    if (totalPages <= 1) return;
    
    // Show max 5 page numbers
    let startPage = Math.max(1, currentPageNum - 2);
    let endPage = Math.min(totalPages, startPage + 4);
    
    if (endPage - startPage < 4) {
        startPage = Math.max(1, endPage - 4);
    }
    
    for (let i = startPage; i <= endPage; i++) {
        const isActive = i === currentPageNum;
        const btnStyle = isActive ? 
            'padding: 6px 12px; border: 1px solid #4a90e2; background: #4a90e2; color: white; border-radius: 4px; cursor: pointer; min-width: 35px;' :
            'padding: 6px 12px; border: 1px solid #ddd; background: white; border-radius: 4px; cursor: pointer; min-width: 35px;';
        
        $pageNumbers.append(`
            <button onclick="goToPage(${i})" style="${btnStyle}">
                ${i}
            </button>
        `);
    }
}

/**
 * Go to specific page
 */
function goToPage(pageNum) {
    const totalPages = Math.ceil(totalRows / rowsPerPage);
    if (pageNum < 1 || pageNum > totalPages) return;
    
    currentPageNum = pageNum;
    updatePagination();
}

/**
 * Go to previous page
 */
function goToPrevPage() {
    if (currentPageNum > 1) {
        currentPageNum--;
        updatePagination();
    }
}

/**
 * Go to next page
 */
function goToNextPage() {
    const totalPages = Math.ceil(totalRows / rowsPerPage);
    if (currentPageNum < totalPages) {
        currentPageNum++;
        updatePagination();
    }
}

/**
 * Change page size
 */
function changePageSize() {
    rowsPerPage = parseInt($('#pageSize').val()) || 10;
    currentPageNum = 1;
    updatePagination();
}

// ============================================
// Bulk Selection Functions
// ============================================
/**
 * Toggle select all checkboxes
 */
function toggleSelectAll() {
    const isChecked = $('#selectAllCheckbox').is(':checked');
    $('#withdrawalsTableBody tr:visible .row-checkbox').prop('checked', isChecked);
    updateBulkActions();
}

/**
 * Update bulk actions bar visibility
 */
function updateBulkActions() {
    const selectedCount = $('#withdrawalsTableBody tr:visible .row-checkbox:checked').length;
    $('#selectedCount').text(selectedCount);
    
    if (selectedCount > 0) {
        $('#bulkActionsBar').show();
    } else {
        $('#bulkActionsBar').hide();
    }
    
    // Update "select all" checkbox state
    const totalVisible = $('#withdrawalsTableBody tr:visible .row-checkbox').length;
    $('#selectAllCheckbox').prop('checked', selectedCount > 0 && selectedCount === totalVisible);
}

/**
 * Clear all selections
 */
function clearSelection() {
    $('.row-checkbox').prop('checked', false);
    $('#selectAllCheckbox').prop('checked', false);
    updateBulkActions();
}

// ============================================
// Bulk Action Functions
// ============================================
/**
 * Bulk approve withdrawals
 */
function bulkApproveWithdrawals() {
    const $selectedRows = $('.row-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất một yêu cầu');
        return;
    }
    
    if (!confirm(`Bạn có chắc chắn muốn duyệt ${count} yêu cầu rút tiền đã chọn?`)) {
        return;
    }
    
    showLoading();
    
    let processed = 0;
    $selectedRows.each(function(index) {
        const $row = $(this);
        
        setTimeout(() => {
            // Update status badge to success
            $row.find('.badge')
                .removeClass('badge-warning badge-danger')
                .addClass('badge-success')
                .text('Thành công');
            
            // Remove approval buttons
            $row.find('td').eq(8).html('<span class="text-muted">-</span>');
            
            processed++;
            
            if (processed === count) {
                hideLoading();
                showSuccess(`Đã duyệt ${count} yêu cầu rút tiền thành công`);
                clearSelection();
            }
        }, index * 100);
    });
}

/**
 * Bulk cancel withdrawals
 */
function bulkCancelWithdrawals() {
    const $selectedRows = $('.row-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất một yêu cầu');
        return;
    }
    
    const reason = prompt('Nhập lý do hủy:');
    if (!reason) {
        return;
    }
    
    if (!confirm(`Bạn có chắc chắn muốn hủy ${count} yêu cầu rút tiền đã chọn?\nLý do: ${reason}`)) {
        return;
    }
    
    showLoading();
    
    let processed = 0;
    $selectedRows.each(function(index) {
        const $row = $(this);
        
        setTimeout(() => {
            // Update status badge to cancelled
            $row.find('.badge')
                .removeClass('badge-warning badge-success')
                .addClass('badge-danger')
                .text('Đã hủy');
            
            // Remove approval buttons
            $row.find('td').eq(8).html('<span class="text-muted">-</span>');
            
            processed++;
            
            if (processed === count) {
                hideLoading();
                showSuccess(`Đã hủy ${count} yêu cầu rút tiền`);
                clearSelection();
            }
        }, index * 100);
    });
}

// ============================================
// Individual Action Functions
// ============================================
function viewDetails(id) {
    console.log('Viewing withdrawal details:', id);
    showSuccess('Chi tiết yêu cầu rút tiền #' + id);
}

function approveWithdrawal(id) {
    if (!confirm('Bạn có chắc chắn muốn duyệt yêu cầu rút tiền này?')) {
        return;
    }
    
    showLoading();
    setTimeout(() => {
        // Find row and update status
        $(`#withdrawalsTableBody tr`).each(function() {
            if ($(this).find('button[onclick*="viewDetails(' + id + ')"]').length > 0) {
                $(this).find('.badge')
                    .removeClass('badge-warning badge-danger')
                    .addClass('badge-success')
                    .text('Thành công');
                
                // Remove approval buttons
                $(this).find('td').eq(8).html('<span class="text-muted">-</span>');
            }
        });
        
        hideLoading();
        showSuccess('Đã duyệt yêu cầu rút tiền thành công');
    }, 500);
}

function cancelWithdrawal(id) {
    const reason = prompt('Nhập lý do hủy:');
    if (!reason) {
        return;
    }
    
    showLoading();
    setTimeout(() => {
        // Find row and update status
        $(`#withdrawalsTableBody tr`).each(function() {
            if ($(this).find('button[onclick*="viewDetails(' + id + ')"]').length > 0) {
                $(this).find('.badge')
                    .removeClass('badge-warning badge-success')
                    .addClass('badge-danger')
                    .text('Đã hủy');
                
                // Remove approval buttons
                $(this).find('td').eq(8).html('<span class="text-muted">-</span>');
            }
        });
        
        hideLoading();
        showSuccess('Đã hủy yêu cầu rút tiền');
    }, 500);
}

// ============================================
// UI Helper Functions
// ============================================
function showLoading() {
    if ($('#loadingOverlay').length === 0) {
        $('body').append(`
            <div id="loadingOverlay" style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); display: flex; justify-content: center; align-items: center; z-index: 9999;">
                <div style="background: white; padding: 20px 40px; border-radius: 8px; text-align: center;">
                    <i class="fas fa-spinner fa-spin" style="font-size: 24px; color: #28a745;"></i>
                    <div style="margin-top: 10px; font-weight: 500;">Đang xử lý...</div>
                </div>
            </div>
        `);
    }
}

function hideLoading() {
    $('#loadingOverlay').fadeOut(300, function() {
        $(this).remove();
    });
}

function showSuccess(message) {
    showToast(message, 'success');
}

function showError(message) {
    showToast(message, 'error');
}

function showToast(message, type) {
    const bgColor = type === 'success' ? '#28a745' : '#dc3545';
    const icon = type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle';
    
    const $toast = $(`
        <div class="toast-notification" style="position: fixed; top: 20px; right: 20px; background: ${bgColor}; color: white; padding: 15px 20px; border-radius: 4px; box-shadow: 0 4px 8px rgba(0,0,0,0.2); display: flex; align-items: center; gap: 10px; z-index: 10000;">
            <i class="fas ${icon}"></i>
            <span>${message}</span>
        </div>
    `);
    
    $('body').append($toast);
    
    setTimeout(function() {
        $toast.fadeOut(300, function() {
            $(this).remove();
        });
    }, 3000);
}
