/**
 * Transfers/Installments Management - Frontend Functions
 * This file contains all frontend logic for the installment plans (Trả góp) page
 * Includes: Search, Filter, Pagination, Export, Bulk Actions
 */

// ============================================
// Configuration & Constants
// ============================================
const API_BASE_URL = '/api/transfers';

// Pagination settings
let currentPageNum = 1;
let rowsPerPage = 10;
let totalRows = 0;

// ============================================
// Document Ready
// ============================================
$(document).ready(function() {
    console.log('✅ Transfers.js loaded successfully!');
    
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
    $('#installmentsTableBody tr').each(function() {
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
    
    // Action dropdown toggle
    $(document).on('click', '.btn-action-toggle', function(e) {
        e.stopPropagation();
        var menu = $(this).siblings('.action-menu');
        $('.action-menu').not(menu).removeClass('show');
        menu.toggleClass('show');
    });

    // Close dropdown when clicking outside
    $(document).on('click', function() {
        $('.action-menu').removeClass('show');
    });

    $('.action-menu').on('click', function(e) {
        e.stopPropagation();
    });
}

// ============================================
// Event Handlers Initialization
// ============================================
// ============================================
// Event Handlers Initialization
// ============================================
// (Moved to setupEventHandlers above)

// ============================================
// Search & Filter Functions
// ============================================
/**
 * Search and filter installments based on multiple criteria
 */
function searchInstallments() {
    const keyword = $('#filterKeyword').val().toLowerCase().trim();
    const fromDateStr = $('#filterFromDate').val();
    const toDateStr = $('#filterToDate').val();
    const vpFilter = $('#filterVP').val();
    const statusFilter = $('#filterStatus').val();
    const paymentFilter = $('#filterPayment').val();
    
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
    
    $('#installmentsTableBody tr').each(function() {
        const $row = $(this);
        let showRow = true;
        
        // Column indices (after checkbox at position 0):
        // 0: checkbox, 1: date, 2: customer, 3: status, 4: VP, 5: contract value, 
        // 6: down payment, 7: payment progress, 8: paid, 9: remaining, 10: actions
        
        // Date filter (column 1)
        if (fromDate || toDate) {
            const dateText = $row.find('td').eq(1).text().trim();
            if (dateText) {
                const dateParts = dateText.split(' ')[0].split('/');
                if (dateParts.length === 3) {
                    const rowDate = new Date(dateParts[2], dateParts[1] - 1, dateParts[0]);
                    rowDate.setHours(0, 0, 0, 0);
                    
                    if (fromDate && rowDate < fromDate) showRow = false;
                    if (toDate && rowDate > toDate) showRow = false;
                }
            }
        }
        
        // Keyword filter (customer name - column 2)
        if (keyword && showRow) {
            const customerName = $row.find('td').eq(2).text().toLowerCase();
            if (customerName.indexOf(keyword) === -1) {
                showRow = false;
            }
        }
        
        // VP filter (column 4)
        if (vpFilter && showRow) {
            const vpText = $row.find('td').eq(4).text().trim();
            if (vpText !== vpFilter) {
                showRow = false;
            }
        }
        
        // Status filter (column 3 - badge text)
        if (statusFilter && showRow) {
            const statusBadge = $row.find('td').eq(3).find('.badge').text().trim();
            if (statusBadge !== statusFilter) {
                showRow = false;
            }
        }
        
        // Payment status filter (from progress bar text - column 7)
        if (paymentFilter && showRow) {
            const progressText = $row.find('td').eq(7).find('.progress-text').text().trim();
            
            if (paymentFilter === 'Đang trả') {
                // Has progress but not 100%
                if (!progressText.includes('/') || progressText.includes('100%') || progressText.includes('0/')) {
                    showRow = false;
                }
            } else if (paymentFilter === 'Hoàn thành') {
                // 100% progress
                if (!progressText.includes('100%')) {
                    showRow = false;
                }
            } else if (paymentFilter === 'Quá hạn') {
                // This would need backend data - for now just show any overdue logic
                // You can add more complex logic here when backend is ready
            }
        }
        
        if (showRow) {
            $row.show();
            visibleCount++;
        } else {
            $row.hide();
        }
    });
    
    console.log(`Search completed - ${visibleCount} installments found`);
    updatePagination();
}

/**
 * Clear all filters and show all installments
 */
function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterFromDate').val('2020-01-01');
    $('#filterToDate').val('2025-12-31');
    $('#filterVP').val('');
    $('#filterStatus').val('');
    $('#filterPayment').val('');
    
    $('#installmentsTableBody tr').show();
    
    console.log('Filters cleared');
    updatePagination();
}

// ============================================
// Export Functions
// ============================================
/**
 * Export installments to CSV file
 */
function exportInstallments() {
    console.log('Exporting installments to CSV...');
    
    // Build CSV content with UTF-8 BOM for Vietnamese characters
    let csvContent = '\uFEFF'; // UTF-8 BOM
    
    // Headers
    csvContent += 'Ngày tạo,Tên khách hàng,Trạng thái hồ sơ,VP phụ trách,Giá trị hợp đồng,Trả trước,Tiến độ thanh toán,Số tiền đã trả,Còn lại\n';
    
    // Data rows (only visible rows)
    $('#installmentsTableBody tr:visible').each(function() {
        const $row = $(this);
        
        // Extract data from each column (skip checkbox and actions)
        const date = $row.find('td').eq(1).text().trim();
        const customer = $row.find('td').eq(2).text().trim();
        const status = $row.find('td').eq(3).text().trim();
        const vp = $row.find('td').eq(4).text().trim();
        const contractValue = $row.find('td').eq(5).text().trim();
        const downPayment = $row.find('td').eq(6).text().trim();
        const progress = $row.find('td').eq(7).find('.progress-text').text().trim();
        const paid = $row.find('td').eq(8).text().trim();
        const remaining = $row.find('td').eq(9).text().trim();
        
        // Escape commas and quotes
        const escapeCsv = (str) => {
            if (!str) return '';
            str = str.replace(/"/g, '""');
            if (str.includes(',') || str.includes('\n')) {
                return `"${str}"`;
            }
            return str;
        };
        
        csvContent += `${escapeCsv(date)},${escapeCsv(customer)},${escapeCsv(status)},${escapeCsv(vp)},${escapeCsv(contractValue)},${escapeCsv(downPayment)},${escapeCsv(progress)},${escapeCsv(paid)},${escapeCsv(remaining)}\n`;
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
    link.setAttribute('download', `DanhSachTraGop_${dateStr}.csv`);
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    
    showSuccess(`Đã xuất ${$('#installmentsTableBody tr:visible').length} hợp đồng ra file CSV`);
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
    const $visibleRows = $('#installmentsTableBody tr:visible');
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
    $('#paginationInfo').text(`Hiển thị ${displayStart} - ${displayEnd} của ${totalRows} hợp đồng`);
    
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
        const btnClass = isActive ? 'page-btn page-active' : 'page-btn';
        const btnStyle = isActive ? 
            'padding: 6px 12px; border: 1px solid #4a90e2; background: #4a90e2; color: white; border-radius: 4px; cursor: pointer; min-width: 35px;' :
            'padding: 6px 12px; border: 1px solid #ddd; background: white; border-radius: 4px; cursor: pointer; min-width: 35px;';
        
        $pageNumbers.append(`
            <button class="${btnClass}" onclick="goToPage(${i})" style="${btnStyle}">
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
    $('#installmentsTableBody tr:visible .row-checkbox').prop('checked', isChecked);
    updateBulkActions();
}

/**
 * Update bulk actions bar visibility
 */
function updateBulkActions() {
    const selectedCount = $('#installmentsTableBody tr:visible .row-checkbox:checked').length;
    $('#selectedCount').text(selectedCount);
    
    if (selectedCount > 0) {
        $('#bulkActionsBar').show();
    } else {
        $('#bulkActionsBar').hide();
    }
    
    // Update "select all" checkbox state
    const totalVisible = $('#installmentsTableBody tr:visible .row-checkbox').length;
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
 * Bulk approve installments
 */
function bulkApproveInstallments() {
    const $selectedRows = $('.row-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất một hợp đồng');
        return;
    }
    
    if (!confirm(`Bạn có chắc chắn muốn duyệt ${count} hợp đồng đã chọn?`)) {
        return;
    }
    
    showLoading();
    
    let processed = 0;
    $selectedRows.each(function(index) {
        const $row = $(this);
        
        setTimeout(() => {
            // Update status badge to approved
            $row.find('.badge')
                .removeClass('badge-pending badge-rejected')
                .addClass('badge-approved')
                .text('Đã duyệt');
            
            // Update VP if empty (assign to VP A as example)
            if (!$row.find('td').eq(4).text().trim()) {
                $row.find('td').eq(4).text('VP A');
            }
            
            processed++;
            
            if (processed === count) {
                hideLoading();
                showSuccess(`Đã duyệt ${count} hợp đồng thành công`);
                clearSelection();
            }
        }, index * 100);
    });
}

/**
 * Bulk reject installments
 */
function bulkRejectInstallments() {
    const $selectedRows = $('.row-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất một hợp đồng');
        return;
    }
    
    const reason = prompt('Nhập lý do từ chối:');
    if (!reason) {
        return;
    }
    
    if (!confirm(`Bạn có chắc chắn muốn từ chối ${count} hợp đồng đã chọn?\nLý do: ${reason}`)) {
        return;
    }
    
    showLoading();
    
    let processed = 0;
    $selectedRows.each(function(index) {
        const $row = $(this);
        
        setTimeout(() => {
            // Update status badge to rejected
            $row.find('.badge')
                .removeClass('badge-pending badge-approved')
                .addClass('badge-rejected')
                .text('Từ chối');
            
            processed++;
            
            if (processed === count) {
                hideLoading();
                showSuccess(`Đã từ chối ${count} hợp đồng`);
                clearSelection();
            }
        }, index * 100);
    });
}

// ============================================
// Individual Action Functions (Legacy)
// ============================================
function viewDetail(id) {
    console.log('Viewing detail for installment:', id);
    showSuccess('Chi tiết hợp đồng #' + id);
}

function approveInstallment(id) {
    if (!confirm('Bạn có chắc chắn muốn duyệt hợp đồng này?')) {
        return;
    }
    
    showLoading();
    setTimeout(() => {
        // Find row and update status
        $(`#installmentsTableBody tr`).each(function() {
            if ($(this).find('a[onclick*="viewDetail(' + id + ')"]').length > 0) {
                $(this).find('.badge')
                    .removeClass('badge-pending badge-rejected')
                    .addClass('badge-approved')
                    .text('Đã duyệt');
                
                // Assign to VP A if empty
                if (!$(this).find('td').eq(4).text().trim()) {
                    $(this).find('td').eq(4).text('VP A');
                }
            }
        });
        
        hideLoading();
        showSuccess('Đã duyệt hợp đồng thành công');
    }, 500);
}

function rejectInstallment(id) {
    const reason = prompt('Nhập lý do từ chối:');
    if (!reason) {
        return;
    }
    
    showLoading();
    setTimeout(() => {
        // Find row and update status
        $(`#installmentsTableBody tr`).each(function() {
            if ($(this).find('a[onclick*="viewDetail(' + id + ')"]').length > 0) {
                $(this).find('.badge')
                    .removeClass('badge-pending badge-approved')
                    .addClass('badge-rejected')
                    .text('Từ chối');
            }
        });
        
        hideLoading();
        showSuccess('Đã từ chối hợp đồng');
    }, 500);
}

function sendReminder() {
    const selectedCount = $('.row-checkbox:checked').length;
    if (selectedCount === 0) {
        showError('Vui lòng chọn ít nhất một hợp đồng');
        return;
    }
    
    showLoading();
    setTimeout(() => {
        hideLoading();
        showSuccess(`Đã gửi nhắc nhở đến ${selectedCount} khách hàng`);
    }, 1000);
}

function markAsPaid() {
    const selectedCount = $('.row-checkbox:checked').length;
    if (selectedCount === 0) {
        showError('Vui lòng chọn ít nhất một hợp đồng');
        return;
    }
    
    showLoading();
    setTimeout(() => {
        hideLoading();
        showSuccess(`Đã đánh dấu thanh toán cho ${selectedCount} hợp đồng`);
    }, 1000);
}

// ============================================
// Data Loading Functions (Legacy - for API integration)
// ============================================
/**
 * Load transfers list from server
 * TODO: Replace with actual API call
 */
function loadTransfers() {
    showLoading();
    
    // TODO: Replace with actual AJAX call
    /*
    $.ajax({
        url: API_BASE_URL + '/list',
        method: 'GET',
        data: {
            page: currentPage,
            pageSize: ITEMS_PER_PAGE,
            keyword: currentFilters.keyword,
            fromDate: currentFilters.fromDate,
            toDate: currentFilters.toDate,
            status: currentFilters.status
        },
        success: function(response) {
            renderTransfersTable(response.data);
            renderPagination(response.totalPages);
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể tải danh sách chuyển tiền: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Loading transfers with filters:', currentFilters, 'Page:', currentPage);
        hideLoading();
    }, 500);
}

/**
 * Render transfers table with data
 * @param {Array} transfers - Array of transfer objects
 */
function renderTransfersTable(transfers) {
    const tbody = $('.tragop-data-table tbody');
    tbody.empty();
    
    transfers.forEach(function(transfer) {
        const statusBadgeClass = transfer.status === 'Thành công' ? 'badge-approved' : 
                                 transfer.status === 'Chờ duyệt' ? 'badge-pending' : 'badge-rejected';
        
        const row = `
            <tr data-transfer-id="${transfer.id}">
                <td><input type="checkbox" class="row-checkbox" /></td>
                <td>${formatDateTime(transfer.createdDate)}</td>
                <td>${escapeHtml(transfer.memberName)}</td>
                <td>${escapeHtml(transfer.bankName)}</td>
                <td>${escapeHtml(transfer.accountNumber)}</td>
                <td class="text-right">${formatCurrency(transfer.amount)}</td>
                <td><span class="badge ${statusBadgeClass}">${transfer.status}</span></td>
                <td>
                    <div class="action-dropdown">
                        <button type="button" class="btn-action-toggle">Hành động <i class="fas fa-chevron-down"></i></button>
                        <div class="action-menu">
                            <a href="javascript:void(0);" onclick="viewTransferDetail('${transfer.id}')">Xem chi tiết</a>
                            ${transfer.status === 'Chờ duyệt' ? `
                                <a href="javascript:void(0);" onclick="approveTransfer('${transfer.id}')">Duyệt</a>
                                <a href="javascript:void(0);" onclick="rejectTransfer('${transfer.id}')">Từ chối</a>
                            ` : ''}
                        </div>
                    </div>
                </td>
            </tr>
        `;
        tbody.append(row);
    });
}

// ============================================
// Search & Filter Functions
// ============================================
/**
 * Apply search filters
 */
function searchTransfers() {
    currentFilters.keyword = $('#filterKeyword').val().trim();
    currentFilters.fromDate = $('#filterFromDate').val();
    currentFilters.toDate = $('#filterToDate').val();
    currentFilters.status = $('#filterStatus').val();
    
    currentPage = 1;
    loadTransfers();
}

/**
 * Clear all filters
 */
function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterFromDate').val('');
    $('#filterToDate').val('');
    $('#filterStatus').val('');
    
    currentFilters = {
        keyword: '',
        fromDate: '',
        toDate: '',
        status: ''
    };
    
    currentPage = 1;
    loadTransfers();
}

// ============================================
// Transfer Actions
// ============================================
/**
 * View transfer detail
 * @param {string} transferId - Transfer ID
 */
function viewTransferDetail(transferId) {
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + transferId,
        method: 'GET',
        success: function(transfer) {
            displayTransferDetail(transfer);
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể tải thông tin giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Viewing transfer:', transferId);
        hideLoading();
    }, 500);
}

/**
 * Approve transfer
 * @param {string} transferId - Transfer ID
 */
function approveTransfer(transferId) {
    if (!confirm('Bạn có chắc chắn muốn duyệt giao dịch này?')) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + transferId + '/approve',
        method: 'POST',
        success: function(response) {
            showSuccess('Đã duyệt giao dịch thành công');
            loadTransfers();
        },
        error: function(xhr, status, error) {
            showError('Không thể duyệt giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Approved transfer:', transferId);
        showSuccess('Đã duyệt giao dịch thành công');
        loadTransfers();
    }, 500);
}

/**
 * Reject transfer
 * @param {string} transferId - Transfer ID
 */
function rejectTransfer(transferId) {
    const reason = prompt('Nhập lý do từ chối:');
    if (!reason) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + transferId + '/reject',
        method: 'POST',
        data: JSON.stringify({ reason: reason }),
        contentType: 'application/json',
        success: function(response) {
            showSuccess('Đã từ chối giao dịch');
            loadTransfers();
        },
        error: function(xhr, status, error) {
            showError('Không thể từ chối giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Rejected transfer:', transferId, 'Reason:', reason);
        showSuccess('Đã từ chối giao dịch');
        loadTransfers();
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

// ============================================
// Formatting Functions
// ============================================
function formatDateTime(dateString) {
    if (!dateString) return 'N/A';
    const date = new Date(dateString);
    const day = String(date.getDate()).padStart(2, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const year = date.getFullYear();
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    return `${day}/${month}/${year} ${hours}:${minutes}`;
}

function formatCurrency(amount) {
    if (amount === null || amount === undefined) return '0';
    return amount.toString().replace(/\B(?=(\d{3})+(?!\d))/g, '.');
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}
