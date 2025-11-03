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
    console.log('📊 Found', $('#depositsTableBody tr').length, 'deposits in table');
    
    // Add checkboxes to all rows that don't have them
    $('#depositsTableBody tr').each(function() {
        const row = $(this);
        if (row.find('td:first input[type="checkbox"]').length === 0) {
            // Row doesn't have checkbox, add one
            row.prepend('<td><input type="checkbox" class="deposit-checkbox" onchange="updateBulkActions()" /></td>');
        }
    });
    
    initializeEventHandlers();
    // Don't load data - use existing HTML table for demo
    // Uncomment below to replace with mock data:
    // loadDeposits();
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
    const tbody = $('#depositsTableBody');
    tbody.empty();
    
    if (deposits.length === 0) {
        tbody.append('<tr><td colspan="7" class="text-center">Không có dữ liệu</td></tr>');
        return;
    }
    
    deposits.forEach(function(deposit) {
        const statusBadgeClass = deposit.status === 'Thành công' ? 'badge-success' : 
                                 deposit.status === 'Chờ duyệt' ? 'badge-warning' : 'badge-danger';
        
        const actions = deposit.status === 'Chờ duyệt' ? 
            `<button class="btn-approve" onclick="approveDeposit('${deposit.id}', '${deposit.memberName}')">Duyệt</button>
             <button class="btn-reject" onclick="rejectDeposit('${deposit.id}', '${deposit.memberName}')">Từ chối</button>` :
            `<button class="btn btn-sm btn-info" onclick="viewDepositDetail('${deposit.id}')">Chi tiết</button>`;
        
        const row = `
            <tr data-deposit-id="${deposit.id}">
                <td>${actions}</td>
                <td>${formatDateTime(deposit.createdDate)}</td>
                <td class="text-primary">${escapeHtml(deposit.memberName)}</td>
                <td>${escapeHtml(deposit.id)}</td>
                <td class="text-success">${formatCurrency(deposit.amount)}</td>
                <td>Ví tiêu dùng</td>
                <td><span class="badge ${statusBadgeClass}">${deposit.status}</span></td>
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
    currentFilters.keyword = $('#filterKeyword').val().trim().toLowerCase();
    currentFilters.fromDate = $('#filterFromDate').val();
    currentFilters.toDate = $('#filterToDate').val();
    currentFilters.status = $('#filterStatus').val();
    
    console.log('🔍 Searching with filters:', currentFilters);
    
    // Filter the table rows
    const tbody = $('#depositsTableBody');
    const rows = tbody.find('tr');
    let visibleCount = 0;
    
    rows.each(function() {
        const row = $(this);
        let shouldShow = true;
        
        // Keyword filter - search in member name and transaction code
        if (currentFilters.keyword) {
            const memberName = row.find('td:eq(2)').text().toLowerCase();
            const transactionCode = row.find('td:eq(3)').text().toLowerCase();
            const searchText = memberName + ' ' + transactionCode;
            
            if (searchText.indexOf(currentFilters.keyword) === -1) {
                shouldShow = false;
            }
        }
        
        // Date filter - check transaction date
        if (currentFilters.fromDate || currentFilters.toDate) {
            const dateText = row.find('td:eq(1)').text().trim(); // "06-08-2025 15:02"
            if (dateText) {
                const dateParts = dateText.split(' ')[0].split('-'); // ["06", "08", "2025"]
                if (dateParts.length === 3) {
                    const rowDate = new Date(dateParts[2], dateParts[1] - 1, dateParts[0]);
                    
                    if (currentFilters.fromDate) {
                        const fromDate = new Date(currentFilters.fromDate);
                        if (rowDate < fromDate) {
                            shouldShow = false;
                        }
                    }
                    
                    if (currentFilters.toDate) {
                        const toDate = new Date(currentFilters.toDate);
                        toDate.setHours(23, 59, 59, 999); // End of day
                        if (rowDate > toDate) {
                            shouldShow = false;
                        }
                    }
                }
            }
        }
        
        // Status filter - check badge text
        if (currentFilters.status) {
            const statusText = row.find('.badge').text().trim();
            if (statusText !== currentFilters.status) {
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
    
    showSuccess('Tìm thấy ' + visibleCount + ' giao dịch');
    console.log('📊 Showing', visibleCount, 'of', rows.length, 'rows');
    
    // Update pagination after filtering
    currentPageNum = 1; // Reset to first page
    updatePagination();
}

/**
 * Clear all filters
 */
function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterFromDate').val('2020-01-01');
    $('#filterToDate').val(new Date().toISOString().split('T')[0]);
    if ($('#filterStatus').length) {
        $('#filterStatus').val('');
    }
    
    currentFilters = {
        keyword: '',
        fromDate: '',
        toDate: '',
        status: ''
    };
    
    // Show all rows
    $('#depositsTableBody tr').show();
    
    console.log('🗑️ Filters cleared - showing all rows');
    showSuccess('Đã xóa bộ lọc và hiển thị tất cả ' + $('#depositsTableBody tr').length + ' giao dịch');
    
    // Update pagination after clearing filters
    currentPageNum = 1;
    updatePagination();
}

/**
 * Render pagination
 * @param {number} totalPages - Total number of pages
 */
function renderPagination(totalPages) {
    // For demo, pagination is static in HTML
    console.log('📄 Total pages:', totalPages);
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
    
    setTimeout(function() {
        // Find the row to get real data
        let row = $('tr[data-deposit-id="' + depositId + '"]');
        if (row.length === 0) {
            // Try to find by transaction code in column 4
            row = $('#depositsTableBody tr').filter(function() {
                return $(this).find('td:eq(3)').text().trim() === depositId;
            });
        }
        
        let memberName = 'N/A';
        let amount = 'N/A';
        let dateTime = 'N/A';
        let status = 'N/A';
        
        if (row.length > 0) {
            dateTime = row.find('td:eq(1)').text().trim();
            memberName = row.find('td:eq(2)').text().trim();
            amount = row.find('td:eq(4)').text().trim();
            status = row.find('.badge').text().trim();
        }
        
        const detailHtml = `
            <div style="padding: 20px; background: white; max-width: 600px; margin: 0 auto; border-radius: 8px; box-shadow: 0 4px 12px rgba(0,0,0,0.15);">
                <h3 style="margin-top: 0; border-bottom: 2px solid #28a745; padding-bottom: 10px; color: #333;">
                    <i class="fas fa-receipt" style="margin-right: 8px;"></i>Chi tiết giao dịch
                </h3>
                <table style="width: 100%; border-collapse: collapse; margin-top: 20px;">
                    <tr style="border-bottom: 1px solid #eee;">
                        <td style="padding: 12px 8px; font-weight: bold; color: #666; width: 40%;">Mã giao dịch:</td>
                        <td style="padding: 12px 8px; color: #333;">${escapeHtml(depositId)}</td>
                    </tr>
                    <tr style="border-bottom: 1px solid #eee;">
                        <td style="padding: 12px 8px; font-weight: bold; color: #666;">Thành viên:</td>
                        <td style="padding: 12px 8px; color: #007bff; font-weight: 500;">${escapeHtml(memberName)}</td>
                    </tr>
                    <tr style="border-bottom: 1px solid #eee;">
                        <td style="padding: 12px 8px; font-weight: bold; color: #666;">Số tiền:</td>
                        <td style="padding: 12px 8px; color: #28a745; font-weight: bold; font-size: 18px;">${amount} VNĐ</td>
                    </tr>
                    <tr style="border-bottom: 1px solid #eee;">
                        <td style="padding: 12px 8px; font-weight: bold; color: #666;">Loại ví:</td>
                        <td style="padding: 12px 8px; color: #333;">Ví tiêu dùng</td>
                    </tr>
                    <tr style="border-bottom: 1px solid #eee;">
                        <td style="padding: 12px 8px; font-weight: bold; color: #666;">Thời gian:</td>
                        <td style="padding: 12px 8px; color: #333;">${escapeHtml(dateTime)}</td>
                    </tr>
                    <tr>
                        <td style="padding: 12px 8px; font-weight: bold; color: #666;">Trạng thái:</td>
                        <td style="padding: 12px 8px;">
                            <span class="badge ${status === 'Thành công' ? 'badge-success' : status === 'Từ chối' ? 'badge-danger' : 'badge-warning'}" 
                                  style="padding: 6px 12px; font-size: 14px;">${escapeHtml(status)}</span>
                        </td>
                    </tr>
                </table>
                <div style="margin-top: 24px; text-align: right; border-top: 1px solid #eee; padding-top: 16px;">
                    <button class="btn btn-secondary" onclick="closeDepositDetailModal()" 
                            style="padding: 8px 24px; min-width: 100px;">
                        <i class="fas fa-times"></i> Đóng
                    </button>
                </div>
            </div>
        `;
        
        // Create modal
        $('body').append(`
            <div id="depositDetailModal" style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.7); display: flex; justify-content: center; align-items: center; z-index: 10000;" onclick="if(event.target.id === 'depositDetailModal') closeDepositDetailModal();">
                ${detailHtml}
            </div>
        `);
        
        hideLoading();
        console.log('👁️ Viewing deposit detail:', depositId);
    }, 500);
}

/**
 * Close deposit detail modal
 */
function closeDepositDetailModal() {
    $('#depositDetailModal').fadeOut(300, function() {
        $(this).remove();
    });
}

/**
 * Approve deposit (Collect full amount)
 * @param {string} depositId - Deposit ID
 * @param {string} username - Username for confirmation
 */
function approveDeposit(depositId, username) {
    collectFullAmount(depositId, username);
}

/**
 * Reject deposit (Collect partial amount)
 * @param {string} depositId - Deposit ID
 * @param {string} username - Username for confirmation
 */
function rejectDeposit(depositId, username) {
    collectPartialAmount(depositId, username);
}

/**
 * Collect full amount for deposit
 * @param {string} depositId - Deposit ID
 * @param {string} username - Username who made the deposit
 */
function collectFullAmount(depositId, username) {
    // Find the row to get amount
    let row = $('button:contains("' + username + '")').closest('tr');
    let amount = 'N/A';
    
    if (row.length > 0) {
        amount = row.find('td:eq(4)').text().trim();
    }
    
    if (!confirm(`✅ Xác nhận THU TIỀN TẤT CẢ cho ${username}?\n\nMã GD: ${depositId}\nSố tiền: ${amount} VNĐ`)) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual AJAX call
    // $.ajax({
    //     url: API_BASE_URL + '/deposits/collect-full',
    //     method: 'POST',
    //     data: { depositId: depositId, username: username },
    //     success: function(response) { ... },
    //     error: function(xhr) { ... }
    // });
    
    setTimeout(function() {
        if (row.length > 0) {
            // Update status badge to success
            row.find('.badge').removeClass('badge-warning badge-danger').addClass('badge-success').text('Thành công');
            
            // Replace action buttons with detail link
            row.find('td:first').html(`
                <a href="javascript:void(0)" onclick="viewDepositDetail('${depositId}')" class="btn btn-info btn-sm">
                    <i class="fas fa-eye"></i> Chi tiết
                </a>
            `);
        }
        
        hideLoading();
        showSuccess(`✅ Đã thu tiền tất cả: ${amount} VNĐ`);
        console.log('✅ Collected full amount:', depositId, amount);
    }, 800);
}

/**
 * Collect partial amount for deposit
 * @param {string} depositId - Deposit ID
 * @param {string} username - Username who made the deposit
 */
function collectPartialAmount(depositId, username) {
    // Find the row to get full amount
    let row = $('button:contains("' + username + '")').closest('tr');
    let fullAmount = 'N/A';
    let fullAmountNum = 0;
    
    if (row.length > 0) {
        fullAmount = row.find('td:eq(4)').text().trim();
        // Parse the number (remove commas)
        fullAmountNum = parseInt(fullAmount.replace(/,/g, ''));
    }
    
    // Prompt for partial amount
    const partialAmountStr = prompt(`💰 THU TIỀN MỘT PHẦN cho ${username}\n\nSố tiền gốc: ${fullAmount} VNĐ\n\nNhập số tiền thực thu:`);
    
    if (!partialAmountStr || partialAmountStr.trim() === '') {
        return; // User cancelled
    }
    
    const partialAmount = parseInt(partialAmountStr.replace(/,/g, ''));
    
    if (isNaN(partialAmount) || partialAmount <= 0) {
        showError('❌ Số tiền không hợp lệ!');
        return;
    }
    
    if (partialAmount > fullAmountNum) {
        showError('❌ Số tiền thu không được lớn hơn số tiền gốc!');
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual AJAX call
    // $.ajax({
    //     url: API_BASE_URL + '/deposits/collect-partial',
    //     method: 'POST',
    //     data: { depositId: depositId, username: username, amount: partialAmount },
    //     success: function(response) { ... },
    //     error: function(xhr) { ... }
    // });
    
    setTimeout(function() {
        if (row.length > 0) {
            // Update amount to show partial collection
            const formattedPartial = partialAmount.toLocaleString('vi-VN');
            row.find('td:eq(4)').html(`<span style="color: #ff9800; font-weight: bold;">${formattedPartial}</span>`);
            
            // Update status badge to warning (partial)
            row.find('.badge').removeClass('badge-success badge-danger').addClass('badge-warning').text('Thu một phần');
            
            // Replace action buttons with detail link
            row.find('td:first').html(`
                <a href="javascript:void(0)" onclick="viewDepositDetail('${depositId}')" class="btn btn-info btn-sm">
                    <i class="fas fa-eye"></i> Chi tiết
                </a>
            `);
        }
        
        hideLoading();
        showSuccess(`💰 Đã thu ${formattedPartial} VNĐ / ${fullAmount} VNĐ`);
        console.log('💰 Collected partial amount:', depositId, partialAmount, '/', fullAmountNum);
    }, 800);
}

/**
 * Export deposits to Excel/CSV
 */
function exportDeposits() {
    showLoading();
    
    setTimeout(function() {
        // Get visible rows only
        const visibleRows = $('#depositsTableBody tr:visible');
        
        if (visibleRows.length === 0) {
            hideLoading();
            showError('Không có dữ liệu để xuất!');
            return;
        }
        
        // Build CSV content
        let csvContent = '\uFEFF'; // BOM for UTF-8
        
        // Header row
        csvContent += 'Thời gian,Thành viên,Mã giao dịch,Số tiền (VNĐ),Loại ví,Trạng thái\n';
        
        // Data rows
        visibleRows.each(function() {
            const row = $(this);
            const dateTime = row.find('td:eq(1)').text().trim();
            const member = row.find('td:eq(2)').text().trim();
            const transCode = row.find('td:eq(3)').text().trim();
            const amount = row.find('td:eq(4)').text().trim();
            const wallet = row.find('td:eq(5)').text().trim();
            const status = row.find('.badge').text().trim();
            
            csvContent += `"${dateTime}","${member}","${transCode}","${amount}","${wallet}","${status}"\n`;
        });
        
        // Create download link
        const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement('a');
        const url = URL.createObjectURL(blob);
        
        const fileName = `DanhSachNapTien_${new Date().toISOString().split('T')[0]}.csv`;
        link.setAttribute('href', url);
        link.setAttribute('download', fileName);
        link.style.visibility = 'hidden';
        
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        
        hideLoading();
        showSuccess(`Đã xuất ${visibleRows.length} giao dịch ra file ${fileName}`);
        console.log('📊 Exported', visibleRows.length, 'deposits to CSV');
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

// ============================================
// Pagination Functions
// ============================================
let currentPageNum = 1;
let rowsPerPage = 10;
let allRows = [];

/**
 * Initialize pagination
 */
function initPagination() {
    // Store all rows reference
    allRows = $('#depositsTableBody tr').toArray();
    updatePagination();
}

/**
 * Update pagination display and controls
 */
function updatePagination() {
    // Get all visible rows (after filtering)
    const visibleRows = $('#depositsTableBody tr:visible').toArray();
    const totalRows = visibleRows.length;
    const totalPages = Math.ceil(totalRows / rowsPerPage);
    
    // Update pagination info
    const startIndex = (currentPageNum - 1) * rowsPerPage + 1;
    const endIndex = Math.min(currentPageNum * rowsPerPage, totalRows);
    
    $('#currentPageStart').text(totalRows > 0 ? startIndex : 0);
    $('#currentPageEnd').text(endIndex);
    $('#totalRecords').text(totalRows);
    
    // Hide all rows first
    $(visibleRows).hide();
    
    // Show only rows for current page
    for (let i = (currentPageNum - 1) * rowsPerPage; i < Math.min(currentPageNum * rowsPerPage, totalRows); i++) {
        $(visibleRows[i]).show();
    }
    
    // Update page number buttons
    renderPageNumbers(totalPages);
    
    // Update prev/next buttons state
    $('#btnPrevPage').prop('disabled', currentPageNum === 1);
    $('#btnNextPage').prop('disabled', currentPageNum >= totalPages || totalPages === 0);
    
    console.log('📄 Pagination updated: Page', currentPageNum, 'of', totalPages, '- Showing', startIndex, '-', endIndex, 'of', totalRows);
}

/**
 * Render page number buttons
 */
function renderPageNumbers(totalPages) {
    const $container = $('#pageNumbers');
    $container.empty();
    
    if (totalPages <= 1) return;
    
    // Show max 5 page numbers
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

/**
 * Go to specific page
 */
function goToPage(pageNum) {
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
    const visibleRows = $('#depositsTableBody tr:visible').length;
    const totalPages = Math.ceil(visibleRows / rowsPerPage);
    
    if (currentPageNum < totalPages) {
        currentPageNum++;
        updatePagination();
    }
}

/**
 * Change page size
 */
function changePageSize() {
    rowsPerPage = parseInt($('#pageSize').val());
    currentPageNum = 1; // Reset to first page
    updatePagination();
    console.log('📊 Changed page size to', rowsPerPage);
}

// Initialize pagination on load
$(document).ready(function() {
    // Initialize after a short delay to ensure table is loaded
    setTimeout(initPagination, 100);
});

// ============================================
// Bulk Actions Functions
// ============================================
/**
 * Toggle select all checkboxes
 */
function toggleSelectAll() {
    const isChecked = $('#selectAllCheckbox').is(':checked');
    $('.deposit-checkbox:visible').prop('checked', isChecked);
    updateBulkActions();
}

/**
 * Update bulk actions bar visibility
 */
function updateBulkActions() {
    const selectedCount = $('.deposit-checkbox:checked').length;
    $('#selectedCount').text(selectedCount);
    
    if (selectedCount > 0) {
        $('#bulkActionsBar').slideDown();
    } else {
        $('#bulkActionsBar').slideUp();
    }
}

/**
 * Clear all selections
 */
function clearSelection() {
    $('.deposit-checkbox').prop('checked', false);
    $('#selectAllCheckbox').prop('checked', false);
    updateBulkActions();
}

/**
 * Bulk collect full amount
 */
function bulkCollectFull() {
    const $selectedRows = $('.deposit-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất 1 giao dịch!');
        return;
    }
    
    if (!confirm(`✅ Xác nhận THU TIỀN TẤT CẢ cho ${count} giao dịch đã chọn?`)) {
        return;
    }
    
    showLoading();
    
    // TODO: Replace with actual AJAX call
    // $.ajax({
    //     url: API_BASE_URL + '/deposits/bulk-collect-full',
    //     method: 'POST',
    //     data: { ids: selectedIds },
    //     success: function(response) { ... }
    // });
    
    setTimeout(function() {
        let processedCount = 0;
        
        $selectedRows.each(function() {
            const row = $(this);
            const depositId = row.find('td:eq(5)').text().trim(); // Transaction code (now column 5 after checkbox)
            
            // Update status badge to success
            row.find('.badge').removeClass('badge-warning badge-danger').addClass('badge-success').text('Thành công');
            
            // Replace action buttons with detail link
            row.find('td:eq(1)').html(`
                <a href="javascript:void(0)" onclick="viewDepositDetail('${depositId}')" class="btn btn-info btn-sm">
                    <i class="fas fa-eye"></i> Chi tiết
                </a>
            `);
            
            // Uncheck checkbox
            row.find('.deposit-checkbox').prop('checked', false);
            
            processedCount++;
        });
        
        hideLoading();
        clearSelection();
        showSuccess(`✅ Đã thu tiền tất cả cho ${processedCount} giao dịch!`);
        console.log('✅ Bulk collected full amount for', processedCount, 'deposits');
    }, 1000);
}

/**
 * Bulk collect partial amount
 */
function bulkCollectPartial() {
    const $selectedRows = $('.deposit-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất 1 giao dịch!');
        return;
    }
    
    const percentage = prompt(`💰 THU TIỀN MỘT PHẦN cho ${count} giao dịch\n\nNhập % số tiền thu (1-100):`);
    
    if (!percentage || percentage.trim() === '') {
        return; // User cancelled
    }
    
    const percentNum = parseInt(percentage);
    
    if (isNaN(percentNum) || percentNum <= 0 || percentNum > 100) {
        showError('❌ Phần trăm không hợp lệ! Vui lòng nhập số từ 1-100.');
        return;
    }
    
    showLoading();
    
    setTimeout(function() {
        let processedCount = 0;
        
        $selectedRows.each(function() {
            const row = $(this);
            const depositId = row.find('td:eq(5)').text().trim(); // Transaction code (now column 5 after checkbox)
            const fullAmount = row.find('td:eq(6)').text().trim(); // Amount (now column 6 after checkbox)
            const fullAmountNum = parseInt(fullAmount.replace(/,/g, ''));
            
            if (!isNaN(fullAmountNum)) {
                const partialAmount = Math.floor(fullAmountNum * percentNum / 100);
                const formattedPartial = partialAmount.toLocaleString('vi-VN');
                
                // Update amount display
                row.find('td:eq(6)').html(`<span style="color: #ff9800; font-weight: bold;">${formattedPartial}</span>`);
                
                // Update status badge to warning
                row.find('.badge').removeClass('badge-success badge-danger').addClass('badge-warning').text('Thu một phần');
                
                // Replace action buttons with detail link
                row.find('td:eq(1)').html(`
                    <a href="javascript:void(0)" onclick="viewDepositDetail('${depositId}')" class="btn btn-info btn-sm">
                        <i class="fas fa-eye"></i> Chi tiết
                    </a>
                `);
                
                // Uncheck checkbox
                row.find('.deposit-checkbox').prop('checked', false);
                
                processedCount++;
            }
        });
        
        hideLoading();
        clearSelection();
        showSuccess(`💰 Đã thu ${percentNum}% tiền cho ${processedCount} giao dịch!`);
        console.log('💰 Bulk collected', percentNum, '% for', processedCount, 'deposits');
    }, 1000);
}


