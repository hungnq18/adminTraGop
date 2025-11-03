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
        loadTransfers();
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
