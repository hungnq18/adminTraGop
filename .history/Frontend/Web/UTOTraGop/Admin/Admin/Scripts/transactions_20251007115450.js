/**
 * Transactions Management - Frontend Functions
 * This file contains all frontend logic for the Transactions page
 * TODO: Connect to backend API endpoints when ready
 */

// ============================================
// Configuration & Constants
// ============================================
const API_BASE_URL = '/api/transactions';
const ITEMS_PER_PAGE = 10;

// Current state
let currentPage = 1;
let currentFilters = {
    keyword: '',
    fromDate: '',
    toDate: '',
    type: '',
    status: ''
};

// ============================================
// Document Ready
// ============================================
$(document).ready(function() {
    console.log('✅ Transactions.js loaded successfully!');
    initializeEventHandlers();
    loadTransactions();
});

// ============================================
// Event Handlers Initialization
// ============================================
function initializeEventHandlers() {
    // Select all checkbox
    $('#selectAll').on('change', function() {
        $('.row-checkbox').prop('checked', this.checked);
    });

    // Pagination
    $('.page-btn').on('click', function() {
        $('.page-btn').removeClass('page-active');
        $(this).addClass('page-active');
        currentPage = parseInt($(this).text());
        loadTransactions();
    });

    // Action dropdown toggle
    $('.btn-action-toggle').on('click', function(e) {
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
// Data Loading Functions
// ============================================
/**
 * Load transactions list from server
 * TODO: Replace with actual API call
 */
function loadTransactions() {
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
            type: currentFilters.type,
            status: currentFilters.status
        },
        success: function(response) {
            renderTransactionsTable(response.data);
            renderPagination(response.totalPages);
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể tải danh sách giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Loading transactions with filters:', currentFilters, 'Page:', currentPage);
        hideLoading();
    }, 500);
}

/**
 * Render transactions table with data
 * @param {Array} transactions - Array of transaction objects
 */
function renderTransactionsTable(transactions) {
    const tbody = $('.tragop-data-table tbody');
    tbody.empty();
    
    transactions.forEach(function(transaction) {
        const statusBadgeClass = transaction.status === 'Thành công' ? 'badge-approved' : 
                                 transaction.status === 'Chờ xử lý' ? 'badge-pending' : 'badge-rejected';
        
        const typeBadge = transaction.type === 'Nạp tiền' ? 'badge-success' : 
                         transaction.type === 'Rút tiền' ? 'badge-warning' : 
                         transaction.type === 'Thanh toán' ? 'badge-info' : 'badge-secondary';
        
        const row = `
            <tr data-transaction-id="${transaction.id}">
                <td><input type="checkbox" class="row-checkbox" /></td>
                <td>${transaction.transactionCode}</td>
                <td>${formatDateTime(transaction.createdDate)}</td>
                <td>${escapeHtml(transaction.memberName)}</td>
                <td><span class="badge ${typeBadge}">${transaction.type}</span></td>
                <td class="text-right">${formatCurrency(transaction.amount)}</td>
                <td class="text-right">${formatCurrency(transaction.balanceBefore)}</td>
                <td class="text-right">${formatCurrency(transaction.balanceAfter)}</td>
                <td><span class="badge ${statusBadgeClass}">${transaction.status}</span></td>
                <td>
                    <div class="action-dropdown">
                        <button type="button" class="btn-action-toggle">Hành động <i class="fas fa-chevron-down"></i></button>
                        <div class="action-menu">
                            <a href="javascript:void(0);" onclick="viewTransactionDetail('${transaction.id}')">Xem chi tiết</a>
                            ${transaction.status === 'Chờ xử lý' ? `
                                <a href="javascript:void(0);" onclick="processTransaction('${transaction.id}')">Xử lý</a>
                                <a href="javascript:void(0);" onclick="cancelTransaction('${transaction.id}')">Hủy giao dịch</a>
                            ` : ''}
                            <a href="javascript:void(0);" onclick="exportTransactionReceipt('${transaction.id}')">Xuất biên lai</a>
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
function searchTransactions() {
    currentFilters.keyword = $('#filterKeyword').val().trim();
    currentFilters.fromDate = $('#filterFromDate').val();
    currentFilters.toDate = $('#filterToDate').val();
    currentFilters.type = $('#filterType').val();
    currentFilters.status = $('#filterStatus').val();
    
    currentPage = 1;
    loadTransactions();
}

/**
 * Clear all filters
 */
function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterFromDate').val('');
    $('#filterToDate').val('');
    $('#filterType').val('');
    $('#filterStatus').val('');
    
    currentFilters = {
        keyword: '',
        fromDate: '',
        toDate: '',
        type: '',
        status: ''
    };
    
    currentPage = 1;
    loadTransactions();
}

// ============================================
// Transaction Actions
// ============================================
/**
 * View transaction detail
 * @param {string} transactionId - Transaction ID
 */
function viewTransactionDetail(transactionId) {
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + transactionId,
        method: 'GET',
        success: function(transaction) {
            displayTransactionDetail(transaction);
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể tải thông tin giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Viewing transaction:', transactionId);
        hideLoading();
    }, 500);
}

/**
 * Process pending transaction
 * @param {string} transactionId - Transaction ID
 */
function processTransaction(transactionId) {
    if (!confirm('Bạn có chắc chắn muốn xử lý giao dịch này?')) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + transactionId + '/process',
        method: 'POST',
        success: function(response) {
            showSuccess('Đã xử lý giao dịch thành công');
            loadTransactions();
        },
        error: function(xhr, status, error) {
            showError('Không thể xử lý giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Processed transaction:', transactionId);
        showSuccess('Đã xử lý giao dịch thành công');
        loadTransactions();
    }, 500);
}

/**
 * Cancel transaction
 * @param {string} transactionId - Transaction ID
 */
function cancelTransaction(transactionId) {
    const reason = prompt('Nhập lý do hủy giao dịch:');
    if (!reason) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + transactionId + '/cancel',
        method: 'POST',
        data: JSON.stringify({ reason: reason }),
        contentType: 'application/json',
        success: function(response) {
            showSuccess('Đã hủy giao dịch');
            loadTransactions();
        },
        error: function(xhr, status, error) {
            showError('Không thể hủy giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Cancelled transaction:', transactionId, 'Reason:', reason);
        showSuccess('Đã hủy giao dịch');
        loadTransactions();
    }, 500);
}

/**
 * Export transaction receipt
 * @param {string} transactionId - Transaction ID
 */
function exportTransactionReceipt(transactionId) {
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + transactionId + '/export-receipt',
        method: 'GET',
        xhrFields: {
            responseType: 'blob'
        },
        success: function(blob) {
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = 'bien-lai-' + transactionId + '.pdf';
            document.body.appendChild(a);
            a.click();
            window.URL.revokeObjectURL(url);
            document.body.removeChild(a);
            showSuccess('Đã xuất biên lai');
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể xuất biên lai: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Exporting receipt for transaction:', transactionId);
        showSuccess('Đã xuất biên lai');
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
