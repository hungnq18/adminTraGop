/**
 * Transactions Management - Frontend Functions
 * This file contains all frontend logic for the transactions page
 * Includes: Search, Filter, Pagination, Export, Bulk Actions
 */

// ============================================
// Configuration & Constants
// ============================================
const API_BASE_URL = '/Transactions';

// Pagination settings
let currentPageNum = 1;
let rowsPerPage = 25;
let totalRows = 0;
let allTransactions = [];

// ============================================
// Document Ready
// ============================================
$(document).ready(function() {
    console.log('✅ Transactions.js loaded successfully!');
    
    // Initialize
    initializePage();
    
    // Set up event handlers
    setupEventHandlers();
    
    // Load initial data
    loadTransactions();
});

// ============================================
// Initialization Functions
// ============================================
function initializePage() {
    // Set default dates
    const today = new Date();
    const startDate = new Date(2020, 0, 1);
    
    $('#filterFromDate').val(formatDateForInput(startDate));
    $('#filterToDate').val(formatDateForInput(today));
    
    console.log('Page initialized');
}

function setupEventHandlers() {
    // Select all checkbox
    $('#selectAllCheckbox').on('change', toggleSelectAll);
    
    // Individual checkboxes
    $(document).on('change', '.row-checkbox', updateBulkActions);
    
    console.log('Event handlers set up');
}

// ============================================
// Data Loading Functions
// ============================================
function loadTransactions() {
    console.log('🔄 loadTransactions() called');
    showLoading();
    
    const fromDate = $('#filterFromDate').val();
    const toDate = $('#filterToDate').val();
    const keyword = $('#filterKeyword').val();
    const transactionType = $('#filterTransactionType').val();
    const status = $('#filterCommissionType').val();
    
    // Build request data
    const requestData = {
        page: currentPageNum,
        keyword: keyword || ''
    };
    
    // Add optional date filters
    if (fromDate) {
        requestData.fromDate = fromDate;
    }
    if (toDate) {
        requestData.toDate = toDate;
    }
    
    // Add type filter if selected (convert to integer)
    if (transactionType) {
        requestData.type = parseInt(transactionType) || null;
    }
    
    // Add status filter if selected (convert to integer)
    if (status) {
        requestData.status = parseInt(status) || null;
    }
    
    console.log('📤 Request URL:', API_BASE_URL + '/GetTransactions');
    console.log('📤 Request Data:', requestData);
    
    $.ajax({}
        url: API_BASE_URL + '/GetTransactions',
        type: 'POST',
        data: requestData,
        dataType: 'json',
        success: function(response) {
            hideLoading();
            console.log('✅ Response received:', response);
            console.log('✅ Response success:', response.success);
            console.log('✅ Response data length:', response.data ? response.data.length : 0);
            
            if (response.success && response.data) {
                allTransactions = response.data;
                totalRows = response.data.length;
                console.log('✅ Setting allTransactions:', allTransactions.length, 'items');
                renderTransactions();
                updatePagination();
                
                if (response.message) {
                    showSuccess(response.message);
                }
            } else {
                console.error('❌ Response failed:', response.message);
                showError(response.message || 'Không thể tải danh sách giao dịch');
                allTransactions = [];
                renderTransactions();
                updatePagination();
            }
        },
        error: function(xhr, status, error) {
            hideLoading();
            console.error('❌ AJAX Error!');
            console.error('❌ Status:', status);
            console.error('❌ Error:', error);
            console.error('❌ XHR Status:', xhr.status);
            console.error('❌ XHR Response:', xhr.responseText);
            
            let errorMsg = 'Lỗi kết nối đến máy chủ';
            if (xhr.status === 404) {
                errorMsg = 'Không tìm thấy endpoint (404)';
            } else if (xhr.status === 500) {
                errorMsg = 'Lỗi máy chủ (500): ' + (xhr.responseText || error);
            } else if (xhr.status === 0) {
                errorMsg = 'Không thể kết nối đến máy chủ';
            }
            
            showError(errorMsg);
            allTransactions = [];
            renderTransactions();
            updatePagination();
        }
            renderTransactions();
            updatePagination();
        }
    });
}

function renderTransactions() {
    console.log('🎨 renderTransactions() called with', allTransactions.length, 'transactions');
    const $tbody = $('#transactionsTableBody');
    
    if (!$tbody.length) {
        console.error('❌ Table body #transactionsTableBody not found!');
        return;
    }
    
    $tbody.empty();
    
    if (allTransactions.length === 0) {
        $tbody.append(`
            <tr>
                <td colspan="12" style="text-align: center; padding: 40px; color: #999;">
                    <i class="fas fa-inbox" style="font-size: 48px; margin-bottom: 10px; display: block;"></i>
                    Không tìm thấy giao dịch nào
                </td>
            </tr>
        `);
        console.log('📝 Rendered empty state');
        return;
    }
    
    // Calculate pagination
    const startIndex = (currentPageNum - 1) * rowsPerPage;
    const endIndex = Math.min(startIndex + rowsPerPage, allTransactions.length);
    const pageTransactions = allTransactions.slice(startIndex, endIndex);
    
    console.log('📝 Rendering rows', startIndex + 1, 'to', endIndex, 'of', allTransactions.length);
    
    pageTransactions.forEach(function(trans) {
        const amountClass = trans.amount >= 0 ? 'text-success' : 'text-danger';
        const amountFormatted = formatCurrency(Math.abs(trans.amount));
        const amountDisplay = trans.amount >= 0 ? '+' + amountFormatted : '-' + amountFormatted;
        
        let statusBadge = '';
        if (trans.status === 'Thành công' || trans.status === 'thanh_cong') {
            statusBadge = '<span class="badge badge-success">Thành công</span>';
        } else if (trans.status === 'Đang xử lý' || trans.status === 'dang_xu_ly') {
            statusBadge = '<span class="badge badge-warning">Đang xử lý</span>';
        } else if (trans.status === 'Thất bại' || trans.status === 'that_bai') {
            statusBadge = '<span class="badge badge-danger">Thất bại</span>';
        } else {
            statusBadge = '<span class="badge badge-secondary">' + escapeHtml(trans.status) + '</span>';
        }
        
        const row = `
            <tr>
                <td><input type="checkbox" class="row-checkbox" data-id="${trans.id}" /></td>
                <td>${escapeHtml(trans.time)}</td>
                <td>${escapeHtml(trans.receiver)}</td>
                <td>${escapeHtml(trans.sender)}</td>
                <td>${escapeHtml(trans.invoiceNumber)}</td>
                <td class="${amountClass}">${amountDisplay}</td>
                <td>${escapeHtml(trans.transactionType)}</td>
                <td>${escapeHtml(trans.walletType)}</td>
                <td>${escapeHtml(trans.category)}</td>
                <td>${statusBadge}</td>
                <td>${escapeHtml(trans.note)}</td>
                <td>
                    <button class="btn-action-sm btn-view" onclick="viewTransaction(${trans.id})">
                        <i class="fas fa-eye"></i>
                    </button>
                </td>
            </tr>
        `;
        
        $tbody.append(row);
    });
    
    console.log('✅ Rendered', pageTransactions.length, 'rows successfully');
}

// ============================================
// Search & Filter Functions
// ============================================
function searchTransactions() {
    currentPageNum = 1;
    loadTransactions();
}

function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterFromDate').val('2020-01-01');
    const today = new Date();
    $('#filterToDate').val(formatDateForInput(today));
    $('#filterTransactionType').val('');
    $('#filterWalletType').val('');
    $('#filterCommissionType').val('');
    
    currentPageNum = 1;
    loadTransactions();
}

// ============================================
// Export Functions
// ============================================
function exportTransactions() {
    console.log('Exporting transactions to CSV...');
    
    if (allTransactions.length === 0) {
        showError('Không có dữ liệu để xuất');
        return;
    }
    
    // Build CSV content with UTF-8 BOM for Vietnamese characters
    let csvContent = '\uFEFF'; // UTF-8 BOM
    
    // Headers
    csvContent += 'Thời gian,Thành viên hưởng,Thành viên phát sinh,Mã giao dịch,Số tiền,Loại giao dịch,Ví,Loại hoa hồng,Trạng thái,Ghi chú\n';
    
    // Data rows
    allTransactions.forEach(function(trans) {
        const amount = trans.amount >= 0 ? '+' + formatCurrency(trans.amount) : '-' + formatCurrency(Math.abs(trans.amount));
        
        csvContent += `${escapeCsv(trans.time)},${escapeCsv(trans.receiver)},${escapeCsv(trans.sender)},${escapeCsv(trans.invoiceNumber)},${escapeCsv(amount)},${escapeCsv(trans.transactionType)},${escapeCsv(trans.walletType)},${escapeCsv(trans.category)},${escapeCsv(trans.status)},${escapeCsv(trans.note)}\n`;
    });
    
    // Create download link
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    const url = URL.createObjectURL(blob);
    
    const today = new Date();
    const dateStr = formatDateForFilename(today);
    
    link.setAttribute('href', url);
    link.setAttribute('download', `GiaoDich_${dateStr}.csv`);
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    
    showSuccess(`Đã xuất ${allTransactions.length} giao dịch ra file CSV`);
}

function bulkExportSelected() {
    const selectedIds = [];
    $('.row-checkbox:checked').each(function() {
        selectedIds.push($(this).data('id'));
    });
    
    if (selectedIds.length === 0) {
        showError('Vui lòng chọn ít nhất một giao dịch');
        return;
    }
    
    const selectedTransactions = allTransactions.filter(t => selectedIds.includes(t.id));
    
    // Build CSV content
    let csvContent = '\uFEFF';
    csvContent += 'Thời gian,Thành viên hưởng,Thành viên phát sinh,Mã giao dịch,Số tiền,Loại giao dịch,Ví,Loại hoa hồng,Trạng thái,Ghi chú\n';
    
    selectedTransactions.forEach(function(trans) {
        const amount = trans.amount >= 0 ? '+' + formatCurrency(trans.amount) : '-' + formatCurrency(Math.abs(trans.amount));
        csvContent += `${escapeCsv(trans.time)},${escapeCsv(trans.receiver)},${escapeCsv(trans.sender)},${escapeCsv(trans.invoiceNumber)},${escapeCsv(amount)},${escapeCsv(trans.transactionType)},${escapeCsv(trans.walletType)},${escapeCsv(trans.category)},${escapeCsv(trans.status)},${escapeCsv(trans.note)}\n`;
    });
    
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    const url = URL.createObjectURL(blob);
    const today = new Date();
    const dateStr = formatDateForFilename(today);
    
    link.setAttribute('href', url);
    link.setAttribute('download', `GiaoDich_DaChon_${dateStr}.csv`);
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    
    showSuccess(`Đã xuất ${selectedTransactions.length} giao dịch đã chọn`);
}

// ============================================
// Pagination Functions
// ============================================
function updatePagination() {
    console.log('📊 updatePagination() called - totalRows:', totalRows, 'rowsPerPage:', rowsPerPage);
    const totalPages = Math.ceil(totalRows / rowsPerPage);
    
    // Update info text
    const displayStart = totalRows > 0 ? (currentPageNum - 1) * rowsPerPage + 1 : 0;
    const displayEnd = Math.min(currentPageNum * rowsPerPage, totalRows);
    const infoText = `Hiển thị ${displayStart} - ${displayEnd} của ${totalRows} giao dịch`;
    console.log('📊 Pagination info:', infoText);
    $('#paginationInfo').text(infoText);
    
    // Render page numbers
    renderPageNumbers(totalPages);
    
    // Enable/disable prev/next buttons
    $('#prevPage').prop('disabled', currentPageNum === 1);
    $('#nextPage').prop('disabled', currentPageNum >= totalPages || totalPages === 0);
    console.log('✅ Pagination updated successfully');
}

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
        
        $pageNumbers.append(`
            <button class="${btnClass}" onclick="goToPage(${i})">
                ${i}
            </button>
        `);
    }
}

function goToPage(pageNum) {
    const totalPages = Math.ceil(totalRows / rowsPerPage);
    if (pageNum < 1 || pageNum > totalPages) return;
    
    currentPageNum = pageNum;
    renderTransactions();
    updatePagination();
}

function goToPrevPage() {
    if (currentPageNum > 1) {
        currentPageNum--;
        renderTransactions();
        updatePagination();
    }
}

function goToNextPage() {
    const totalPages = Math.ceil(totalRows / rowsPerPage);
    if (currentPageNum < totalPages) {
        currentPageNum++;
        renderTransactions();
        updatePagination();
    }
}

function changePageSize() {
    rowsPerPage = parseInt($('#pageSize').val()) || 25;
    currentPageNum = 1;
    renderTransactions();
    updatePagination();
}

// ============================================
// Bulk Selection Functions
// ============================================
function toggleSelectAll() {
    const isChecked = $('#selectAllCheckbox').is(':checked');
    $('.row-checkbox').prop('checked', isChecked);
    updateBulkActions();
}

function updateBulkActions() {
    const selectedCount = $('.row-checkbox:checked').length;
    $('#selectedCount').text(selectedCount);
    
    if (selectedCount > 0) {
        $('#bulkActionsBar').show();
    } else {
        $('#bulkActionsBar').hide();
    }
    
    // Update "select all" checkbox state
    const totalVisible = $('.row-checkbox').length;
    $('#selectAllCheckbox').prop('checked', selectedCount > 0 && selectedCount === totalVisible);
}

// ============================================
// Individual Action Functions
// ============================================
function viewTransaction(id) {
    console.log('Viewing transaction:', id);
    const transaction = allTransactions.find(t => t.id === id);
    if (transaction) {
        // Show transaction details modal or navigate to details page
        alert('Chi tiết giao dịch #' + id + '\n' + JSON.stringify(transaction, null, 2));
    }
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
                    <div style="margin-top: 10px; font-weight: 500;">Đang tải...</div>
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
function formatCurrency(amount) {
    if (amount === null || amount === undefined) return '0';
    return amount.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ',');
}

function formatDateForInput(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}

function formatDateForFilename(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}${month}${day}`;
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function escapeCsv(str) {
    if (!str) return '';
    str = String(str).replace(/"/g, '""');
    if (str.includes(',') || str.includes('\n') || str.includes('"')) {
        return `"${str}"`;
    }
    return str;
}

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
// ============================================
// Data Loading Functions (Legacy - for API integration)
// ============================================
/**
 * Load transfers list from server
 * TODO: Replace with actual API call when backend is ready
 */
function loadTransfers() {
    showLoading();
    
    // TODO: Replace with actual AJAX call
    // This function is kept for future API integration
    
    setTimeout(function() {
        console.log('Loading transfers from API...');
        hideLoading();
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
