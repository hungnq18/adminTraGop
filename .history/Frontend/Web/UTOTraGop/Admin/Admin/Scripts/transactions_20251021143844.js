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
$(document).ready(function () {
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

    const requestData = {
        page: currentPageNum,
        keyword: keyword || '',
        fromDate: fromDate ? new Date(fromDate).toISOString() : null,
        toDate: toDate ? new Date(toDate).toISOString() : null,
        type: transactionType ? parseInt(transactionType) : null,
        status: status ? parseInt(status) : null
    };

    console.log('📤 Request URL:', API_BASE_URL + '/GetTransactions');
    console.log('📤 Request Data:', requestData);

    $.ajax({
        url: API_BASE_URL + '/GetTransactions',
        type: 'POST',
        data: requestData,
        dataType: 'json',
        success: function (response) {
            hideLoading();
            console.log('✅ Response received:', response);

            if (response.success && response.data) {
                allTransactions = response.data;
                totalRows = response.totalCount || response.data.length; // Use totalCount if provided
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
        error: function (xhr, status, error) {
            hideLoading();
            console.error('❌ AJAX Error!', status, error);

            let errorMsg = 'Lỗi kết nối đến máy chủ';
            if (xhr.status === 404) errorMsg = 'Không tìm thấy endpoint (404)';
            else if (xhr.status === 500) errorMsg = 'Lỗi máy chủ (500): ' + (xhr.responseText || error);
            else if (xhr.status === 0) errorMsg = 'Không thể kết nối đến máy chủ';

            showError(errorMsg);
            // Since API is not connected, sample data should be returned by the controller
            allTransactions = [];
            renderTransactions();
            updatePagination();
        }
    });
}

// ============================================
// Rendering Functions
// ============================================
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

    pageTransactions.forEach(function (trans) {
        const amountClass = trans.amount >= 0 ? 'text-success' : 'text-danger';
        const amountFormatted = formatCurrency(Math.abs(trans.amount));
        const amountDisplay = trans.amount >= 0 ? '+' + amountFormatted : '-' + amountFormatted;

        let statusBadge = '';
        if (trans.status === 'Thành công') {
            statusBadge = '<span class="badge badge-success">Thành công</span>';
        } else if (trans.status === 'Đang xử lý') {
            statusBadge = '<span class="badge badge-warning">Đang xử lý</span>';
        } else if (trans.status === 'Thất bại') {
            statusBadge = '<span class="badge badge-danger">Thất bại</span>';
        } else if (trans.status === 'Đã hủy') {
            statusBadge = '<span class="badge badge-secondary">Đã hủy</span>';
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
                    <button class="btn-action-sm btn-option" onclick="viewTransaction(${trans.id})">
                        Tùy chọn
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
    $('#filterCommission').val('');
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
    allTransactions.forEach(function (trans) {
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

function exportCurrentPage() {
    console.log('Exporting current page to CSV...');

    // Calculate indexes for the slice
    const start = (currentPageNum - 1) * rowsPerPage;
    const end = start + rowsPerPage;
    const pageData = allTransactions.slice(start, end);

    if (pageData.length === 0) {
        showError('Không có dữ liệu trên trang hiện tại để xuất');
        return;
    }

    // CSV with BOM
    let csvContent = '\uFEFF';
    csvContent += 'Thời gian,Thành viên hưởng,Thành viên phát sinh,Mã giao dịch,Số tiền,Loại giao dịch,Ví,Loại hoa hồng,Trạng thái,Ghi chú\n';

    pageData.forEach(function (trans) {
        const amount = trans.amount >= 0
            ? '+' + formatCurrency(trans.amount)
            : '-' + formatCurrency(Math.abs(trans.amount));

        csvContent += `${escapeCsv(trans.time)},${escapeCsv(trans.receiver)},${escapeCsv(trans.sender)},${escapeCsv(trans.invoiceNumber)},${escapeCsv(amount)},${escapeCsv(trans.transactionType)},${escapeCsv(trans.walletType)},${escapeCsv(trans.category)},${escapeCsv(trans.status)},${escapeCsv(trans.note)}\n`;
    });

    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    const url = URL.createObjectURL(blob);

    const today = new Date();
    const dateStr = formatDateForFilename(today);

    link.setAttribute('href', url);
    link.setAttribute('download', `GiaoDich_Trang${currentPageNum}_${dateStr}.csv`);
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    showSuccess(`Đã xuất ${pageData.length} giao dịch trên trang ${currentPageNum}`);
}

function bulkExportSelected() {
    const selectedIds = [];
    $('.row-checkbox:checked').each(function () {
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

    selectedTransactions.forEach(function (trans) {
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
        const btnClass = isActive ? 'page-btn active' : 'page-btn';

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
        // Create and show the popup
        const $popup = $(`
            <div id="transactionPopup" style="position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%); background: white; padding: 20px; border-radius: 5px; box-shadow: 0 0 10px rgba(0,0,0,0.2); z-index: 1000;">
                <p>Bạn muốn thực hiện hành động nào?</p>
                <button style="background-color: #007BFF; color: white; padding: 5px 10px; margin: 5px; border: none; border-radius: 3px;" onclick="editTransaction(${id})">Chỉnh sửa [số tiền]</button>
                <button style="background-color: #DC3545; color: white; padding: 5px 10px; margin: 5px; border: none; border-radius: 3px;" onclick="deleteTransaction(${id})">Xóa</button>
                <p style="color: red;">[Form xác nhận]</p>
                <button style="background-color: #6C757D; color: white; padding: 5px 10px; margin: 5px; border: none; border-radius: 3px;" onclick="closePopup()">Hủy bỏ</button>
            </div>
            <div id="overlay" style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 999;"></div>
        `);

        $('body').append($popup);
    }
}

function editTransaction(id) {
    console.log('Editing transaction:', id);
    const transaction = allTransactions.find(t => t.id === id);
    if (transaction) {
        // Placeholder for edit logic - replace with actual edit form or API call
        showToast('Chức năng chỉnh sửa số tiền sẽ được triển khai', 'success');
    }
    closePopup();
}

function deleteTransaction(id) {
    console.log('Deleting transaction:', id);
    const transaction = allTransactions.find(t => t.id === id);
    if (transaction) {
        // Placeholder for delete logic - replace with actual delete API call
        if (confirm('Bạn có chắc chắn muốn xóa giao dịch này?')) {
            showToast('Giao dịch đã được xóa', 'success');
            // Remove from allTransactions (simulated)
            allTransactions = allTransactions.filter(t => t.id !== id);
            renderTransactions();
            updatePagination();
        }
    }
    closePopup();
}

function closePopup() {
    $('#transactionPopup').remove();
    $('#overlay').remove();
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
    $('#loadingOverlay').fadeOut(300, function () {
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

    setTimeout(function () {
        $toast.fadeOut(300, function () {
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