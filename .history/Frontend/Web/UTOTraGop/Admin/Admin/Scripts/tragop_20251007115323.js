/**
 * TraGop Management - Frontend Functions
 * This file contains all frontend logic for the TraGop (Installment Payments) page
 * TODO: Connect to backend API endpoints when ready
 */

// ============================================
// Configuration & Constants
// ============================================
const API_BASE_URL = '/api/tragop';
const ITEMS_PER_PAGE = 10;

// Current state
let currentPage = 1;
let currentFilters = {
    keyword: '',
    fromDate: '',
    toDate: '',
    status: ''
};

// ============================================
// Document Ready
// ============================================
$(document).ready(function() {
    console.log('✅ TraGop.js loaded successfully!');
    initializeEventHandlers();
    loadInstallments();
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
        loadInstallments();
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
 * Load installments list from server
 * TODO: Replace with actual API call
 */
function loadInstallments() {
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
            renderInstallmentsTable(response.data);
            renderPagination(response.totalPages);
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể tải danh sách trả góp: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Loading installments with filters:', currentFilters, 'Page:', currentPage);
        hideLoading();
    }, 500);
}

/**
 * Render installments table with data
 * @param {Array} installments - Array of installment objects
 */
function renderInstallmentsTable(installments) {
    const tbody = $('.tragop-data-table tbody');
    tbody.empty();
    
    installments.forEach(function(installment) {
        const statusBadgeClass = installment.status === 'Đã thanh toán' ? 'badge-approved' : 
                                 installment.status === 'Chờ thanh toán' ? 'badge-pending' : 
                                 installment.status === 'Quá hạn' ? 'badge-rejected' : 'badge-pending';
        
        const row = `
            <tr data-installment-id="${installment.id}">
                <td><input type="checkbox" class="row-checkbox" /></td>
                <td>${escapeHtml(installment.memberName)}</td>
                <td>${escapeHtml(installment.productName)}</td>
                <td>${installment.periodNumber}/${installment.totalPeriods}</td>
                <td class="text-right">${formatCurrency(installment.amount)}</td>
                <td>${formatDate(installment.dueDate)}</td>
                <td>${installment.paidDate ? formatDate(installment.paidDate) : '-'}</td>
                <td><span class="badge ${statusBadgeClass}">${installment.status}</span></td>
                <td>
                    <div class="action-dropdown">
                        <button type="button" class="btn-action-toggle">Hành động <i class="fas fa-chevron-down"></i></button>
                        <div class="action-menu">
                            <a href="javascript:void(0);" onclick="viewInstallmentDetail('${installment.id}')">Xem chi tiết</a>
                            ${installment.status !== 'Đã thanh toán' ? `
                                <a href="javascript:void(0);" onclick="markAsPaid('${installment.id}')">Đánh dấu đã thanh toán</a>
                                <a href="javascript:void(0);" onclick="sendReminder('${installment.id}')">Gửi nhắc nhở</a>
                            ` : ''}
                            ${installment.status === 'Quá hạn' ? `
                                <a href="javascript:void(0);" onclick="applyLateFee('${installment.id}')">Áp dụng phí trễ hạn</a>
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
function searchInstallments() {
    currentFilters.keyword = $('#filterKeyword').val().trim();
    currentFilters.fromDate = $('#filterFromDate').val();
    currentFilters.toDate = $('#filterToDate').val();
    currentFilters.status = $('#filterStatus').val();
    
    currentPage = 1;
    loadInstallments();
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
    loadInstallments();
}

// ============================================
// Installment Actions
// ============================================
/**
 * View installment detail
 * @param {string} installmentId - Installment ID
 */
function viewInstallmentDetail(installmentId) {
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + installmentId,
        method: 'GET',
        success: function(installment) {
            displayInstallmentDetail(installment);
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể tải thông tin kỳ trả góp: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Viewing installment:', installmentId);
        hideLoading();
    }, 500);
}

/**
 * Mark installment as paid
 * @param {string} installmentId - Installment ID
 */
function markAsPaid(installmentId) {
    if (!confirm('Bạn có chắc chắn muốn đánh dấu kỳ trả góp này đã thanh toán?')) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + installmentId + '/mark-paid',
        method: 'POST',
        success: function(response) {
            showSuccess('Đã đánh dấu kỳ trả góp đã thanh toán');
            loadInstallments();
        },
        error: function(xhr, status, error) {
            showError('Không thể cập nhật trạng thái: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Marked as paid:', installmentId);
        showSuccess('Đã đánh dấu kỳ trả góp đã thanh toán');
        loadInstallments();
    }, 500);
}

/**
 * Send payment reminder
 * @param {string} installmentId - Installment ID
 */
function sendReminder(installmentId) {
    if (!confirm('Bạn có chắc chắn muốn gửi nhắc nhở thanh toán?')) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + installmentId + '/send-reminder',
        method: 'POST',
        success: function(response) {
            showSuccess('Đã gửi nhắc nhở thanh toán');
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể gửi nhắc nhở: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Sent reminder for:', installmentId);
        showSuccess('Đã gửi nhắc nhở thanh toán');
        hideLoading();
    }, 500);
}

/**
 * Apply late fee to overdue installment
 * @param {string} installmentId - Installment ID
 */
function applyLateFee(installmentId) {
    const fee = prompt('Nhập số tiền phí trễ hạn:');
    if (!fee || isNaN(fee) || parseFloat(fee) <= 0) {
        showError('Số tiền không hợp lệ');
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + installmentId + '/apply-late-fee',
        method: 'POST',
        data: JSON.stringify({ fee: parseFloat(fee) }),
        contentType: 'application/json',
        success: function(response) {
            showSuccess('Đã áp dụng phí trễ hạn');
            loadInstallments();
        },
        error: function(xhr, status, error) {
            showError('Không thể áp dụng phí trễ hạn: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Applied late fee:', fee, 'to installment:', installmentId);
        showSuccess('Đã áp dụng phí trễ hạn');
        loadInstallments();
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
function formatDate(dateString) {
    if (!dateString) return 'N/A';
    const date = new Date(dateString);
    const day = String(date.getDate()).padStart(2, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const year = date.getFullYear();
    return `${day}/${month}/${year}`;
}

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
