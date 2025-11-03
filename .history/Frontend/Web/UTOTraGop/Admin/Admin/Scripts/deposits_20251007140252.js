/**
 * Deposits Management - Frontend Functions
 * This file contains all frontend logic for the Deposits page
 * TODO: Connect to backend API endpoints when ready
 */

// ============================================
// Configuration & Constants
// ============================================
const API_BASE_URL = '/api/deposits';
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
    console.log('✅ Deposits.js loaded successfully!');
    initializeEventHandlers();
    loadDeposits();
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
        loadDeposits();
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
 * Load deposits list from server
 * TODO: Replace with actual API call
 */
function loadDeposits() {
    showLoading();
    
    // Mock data for demo
    setTimeout(function() {
        const mockDeposits = generateMockDeposits();
        renderDepositsTable(mockDeposits);
        renderPagination(3); // 3 pages for demo
        console.log('✅ Loaded', mockDeposits.length, 'deposits');
        hideLoading();
    }, 800);
}

/**
 * Generate mock deposit data for demo
 */
function generateMockDeposits() {
    const users = ['HUONGQUEEN', 'NGUYENHATTN1961', 'LUONGANHHANG', 'DAOTHANHVP', 'DOLINHTN', 'TRANVANA', 'NGUYENVANB', 'LEVANC'];
    const statuses = ['Chờ duyệt', 'Thành công', 'Từ chối'];
    const banks = ['Vietcombank', 'Techcombank', 'BIDV', 'VietinBank', 'MB Bank', 'ACB'];
    
    const deposits = [];
    for (let i = 0; i < 10; i++) {
        const status = i < 3 ? 'Chờ duyệt' : (i < 8 ? 'Thành công' : 'Từ chối');
        deposits.push({
            id: 'DEP' + (1000 + i),
            memberName: users[i % users.length],
            bankName: banks[i % banks.length],
            accountNumber: '1234' + (1000 + i).toString(),
            amount: (Math.floor(Math.random() * 10) + 1) * 1000000,
            status: status,
            createdDate: new Date(2025, 9, 7 - i, 10 + i, 30).toISOString()
        });
    }
    return deposits;
}

/**
 * Render deposits table with data
 * @param {Array} deposits - Array of deposit objects
 */
function renderDepositsTable(deposits) {
    const tbody = $('.deposits-data-table tbody');
    tbody.empty();
    
    deposits.forEach(function(deposit) {
        const statusBadgeClass = deposit.status === 'Thành công' ? 'badge-approved' : 
                                 deposit.status === 'Chờ duyệt' ? 'badge-pending' : 'badge-rejected';
        
        const row = `
            <tr data-deposit-id="${deposit.id}">
                <td><input type="checkbox" class="row-checkbox" /></td>
                <td>${formatDateTime(deposit.createdDate)}</td>
                <td>${escapeHtml(deposit.memberName)}</td>
                <td>${escapeHtml(deposit.bankName)}</td>
                <td>${escapeHtml(deposit.accountNumber)}</td>
                <td class="text-right">${formatCurrency(deposit.amount)}</td>
                <td><span class="badge ${statusBadgeClass}">${deposit.status}</span></td>
                <td>
                    <div class="action-dropdown">
                        <button type="button" class="btn-action-toggle">Hành động <i class="fas fa-chevron-down"></i></button>
                        <div class="action-menu">
                            <a href="javascript:void(0);" onclick="viewDepositDetail('${deposit.id}')">Xem chi tiết</a>
                            ${deposit.status === 'Chờ duyệt' ? `
                                <a href="javascript:void(0);" onclick="approveDeposit('${deposit.id}')">Duyệt</a>
                                <a href="javascript:void(0);" onclick="rejectDeposit('${deposit.id}')">Từ chối</a>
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
function searchDeposits() {
    currentFilters.keyword = $('#filterKeyword').val().trim();
    currentFilters.fromDate = $('#filterFromDate').val();
    currentFilters.toDate = $('#filterToDate').val();
    currentFilters.status = $('#filterStatus').val();
    
    currentPage = 1;
    loadDeposits();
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
    loadDeposits();
}

// ============================================
// Deposit Actions
// ============================================
/**
 * View deposit detail
 * @param {string} depositId - Deposit ID
 */
function viewDepositDetail(depositId) {
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + depositId,
        method: 'GET',
        success: function(deposit) {
            displayDepositDetail(deposit);
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể tải thông tin giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Viewing deposit:', depositId);
        hideLoading();
    }, 500);
}

/**
 * Approve deposit
 * @param {string} depositId - Deposit ID
 * @param {string} username - Username for confirmation
 */
function approveDeposit(depositId, username) {
    if (!confirm('Bạn có chắc chắn muốn duyệt giao dịch cho ' + username + '?')) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + depositId + '/approve',
        method: 'POST',
        success: function(response) {
            showSuccess('Đã duyệt giao dịch thành công');
            loadDeposits();
        },
        error: function(xhr, status, error) {
            showError('Không thể duyệt giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Approved deposit:', depositId, 'for user:', username);
        showSuccess('Đã duyệt giao dịch thành công cho ' + username);
        hideLoading();
    }, 500);
}

/**
 * Reject deposit
 * @param {string} depositId - Deposit ID
 * @param {string} username - Username for confirmation
 */
function rejectDeposit(depositId, username) {
    const reason = prompt('Nhập lý do từ chối cho ' + username + ':');
    if (!reason) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + depositId + '/reject',
        method: 'POST',
        data: JSON.stringify({ reason: reason }),
        contentType: 'application/json',
        success: function(response) {
            showSuccess('Đã từ chối giao dịch');
            loadDeposits();
        },
        error: function(xhr, status, error) {
            showError('Không thể từ chối giao dịch: ' + error);
            hideLoading();
        }
    });
    */
    
    setTimeout(function() {
        console.log('Rejected deposit:', depositId, 'for user:', username, 'Reason:', reason);
        showSuccess('Đã từ chối giao dịch');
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
