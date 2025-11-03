/**/**

 * Transactions Management - Frontend Functions * Transactions Management - Frontend Functions

 * This file contains all frontend logic for the Transactions page * This file contains all frontend logic for the Transactions page

 * Includes: Search, Filter, Pagination, Export, Bulk Actions * TODO: Connect to backend API endpoints when ready

 */ */



// ============================================// ============================================

// Configuration & Constants// Configuration & Constants

// ============================================// ============================================

const API_BASE_URL = '/api/transactions';const API_BASE_URL = '/api/transactions';

const ITEMS_PER_PAGE = 10;

// Pagination settings

let currentPageNum = 1;// Current state

let rowsPerPage = 10;let currentPage = 1;

let totalRows = 0;let currentFilters = {

    keyword: '',

// ============================================    fromDate: '',

// Document Ready    toDate: '',

// ============================================    type: '',

$(document).ready(function() {    status: ''

    console.log('✅ Transactions.js loaded successfully!');};

    

    // Initialize// ============================================

    initializePage();// Document Ready

    initPagination();// ============================================

    $(document).ready(function() {

    // Set up event handlers    console.log('✅ Transactions.js loaded successfully!');

    setupEventHandlers();    initializeEventHandlers();

});    loadTransactions();

});

// ============================================

// Initialization Functions// ============================================

// ============================================// Event Handlers Initialization

function initializePage() {// ============================================

    // Ensure checkboxes exist in all rowsfunction initializeEventHandlers() {

    $('#transactionsTableBody tr').each(function() {    // Select all checkbox

        if ($(this).find('.row-checkbox').length === 0) {    $('#selectAll').on('change', function() {

            $(this).prepend('<td><input type="checkbox" class="row-checkbox" /></td>');        $('.row-checkbox').prop('checked', this.checked);

        }    });

    });

        // Pagination

    console.log('Page initialized - checkboxes ready');    $('.page-btn').on('click', function() {

}        $('.page-btn').removeClass('page-active');

        $(this).addClass('page-active');

function setupEventHandlers() {        currentPage = parseInt($(this).text());

    // Select all checkbox        loadTransactions();

    $('#selectAllCheckbox').on('change', toggleSelectAll);    });

    

    // Individual checkboxes    // Action dropdown toggle

    $(document).on('change', '.row-checkbox', updateBulkActions);    $('.btn-action-toggle').on('click', function(e) {

            e.stopPropagation();

    // Action dropdown toggle        var menu = $(this).siblings('.action-menu');

    $(document).on('click', '.btn-action-toggle', function(e) {        $('.action-menu').not(menu).removeClass('show');

        e.stopPropagation();        menu.toggleClass('show');

        var menu = $(this).siblings('.action-menu');    });

        $('.action-menu').not(menu).removeClass('show');

        menu.toggleClass('show');    // Close dropdown when clicking outside

    });    $(document).on('click', function() {

        $('.action-menu').removeClass('show');

    // Close dropdown when clicking outside    });

    $(document).on('click', function() {

        $('.action-menu').removeClass('show');    $('.action-menu').on('click', function(e) {

    });        e.stopPropagation();

    });

    $('.action-menu').on('click', function(e) {}

        e.stopPropagation();

    });// ============================================

}// Data Loading Functions

// ============================================

// ============================================/**

// Search & Filter Functions * Load transactions list from server

// ============================================ * TODO: Replace with actual API call

/** */

 * Search and filter transactions based on multiple criteriafunction loadTransactions() {

 */    showLoading();

function searchTransactions() {    

    const keyword = $('#filterKeyword').val().toLowerCase().trim();    // TODO: Replace with actual AJAX call

    const fromDateStr = $('#filterFromDate').val();    /*

    const toDateStr = $('#filterToDate').val();    $.ajax({

    const transactionTypeFilter = $('#filterTransactionType').val();        url: API_BASE_URL + '/list',

    const walletTypeFilter = $('#filterWalletType').val();        method: 'GET',

    const commissionTypeFilter = $('#filterCommissionType').val();        data: {

                page: currentPage,

    // Parse date range if provided            pageSize: ITEMS_PER_PAGE,

    let fromDate = null;            keyword: currentFilters.keyword,

    let toDate = null;            fromDate: currentFilters.fromDate,

                toDate: currentFilters.toDate,

    if (fromDateStr) {            type: currentFilters.type,

        const parts = fromDateStr.split('-');            status: currentFilters.status

        fromDate = new Date(parts[0], parts[1] - 1, parts[2]);        },

        fromDate.setHours(0, 0, 0, 0);        success: function(response) {

    }            renderTransactionsTable(response.data);

                renderPagination(response.totalPages);

    if (toDateStr) {            hideLoading();

        const parts = toDateStr.split('-');        },

        toDate = new Date(parts[0], parts[1] - 1, parts[2]);        error: function(xhr, status, error) {

        toDate.setHours(23, 59, 59, 999);            showError('Không thể tải danh sách giao dịch: ' + error);

    }            hideLoading();

            }

    let visibleCount = 0;    });

        */

    $('#transactionsTableBody tr').each(function() {    

        const $row = $(this);    setTimeout(function() {

        let showRow = true;        console.log('Loading transactions with filters:', currentFilters, 'Page:', currentPage);

                hideLoading();

        // Column indices (after checkbox at position 0):    }, 500);

        // 0: checkbox, 1: time, 2: beneficiary, 3: originator, 4: transaction code, }

        // 5: amount, 6: transaction type, 7: wallet, 8: commission type, 9: status, 10: notes, 11: actions

        /**

        // Date filter (column 1 - format: DD-MM-YYYY HH:mm) * Render transactions table with data

        if (fromDate || toDate) { * @param {Array} transactions - Array of transaction objects

            const dateText = $row.find('td').eq(1).text().trim(); */

            if (dateText) {function renderTransactionsTable(transactions) {

                // Parse DD-MM-YYYY HH:mm format    const tbody = $('.tragop-data-table tbody');

                const dateParts = dateText.split(' ')[0].split('-');    tbody.empty();

                if (dateParts.length === 3) {    

                    const rowDate = new Date(dateParts[2], dateParts[1] - 1, dateParts[0]);    transactions.forEach(function(transaction) {

                    rowDate.setHours(0, 0, 0, 0);        const statusBadgeClass = transaction.status === 'Thành công' ? 'badge-approved' : 

                                                     transaction.status === 'Chờ xử lý' ? 'badge-pending' : 'badge-rejected';

                    if (fromDate && rowDate < fromDate) showRow = false;        

                    if (toDate && rowDate > toDate) showRow = false;        const typeBadge = transaction.type === 'Nạp tiền' ? 'badge-success' : 

                }                         transaction.type === 'Rút tiền' ? 'badge-warning' : 

            }                         transaction.type === 'Thanh toán' ? 'badge-info' : 'badge-secondary';

        }        

                const row = `

        // Keyword filter (searches in beneficiary, originator, transaction code - columns 2, 3, 4)            <tr data-transaction-id="${transaction.id}">

        if (keyword && showRow) {                <td><input type="checkbox" class="row-checkbox" /></td>

            const beneficiary = $row.find('td').eq(2).text().toLowerCase();                <td>${transaction.transactionCode}</td>

            const originator = $row.find('td').eq(3).text().toLowerCase();                <td>${formatDateTime(transaction.createdDate)}</td>

            const transactionCode = $row.find('td').eq(4).text().toLowerCase();                <td>${escapeHtml(transaction.memberName)}</td>

                            <td><span class="badge ${typeBadge}">${transaction.type}</span></td>

            if (beneficiary.indexOf(keyword) === -1 &&                 <td class="text-right">${formatCurrency(transaction.amount)}</td>

                originator.indexOf(keyword) === -1 &&                 <td class="text-right">${formatCurrency(transaction.balanceBefore)}</td>

                transactionCode.indexOf(keyword) === -1) {                <td class="text-right">${formatCurrency(transaction.balanceAfter)}</td>

                showRow = false;                <td><span class="badge ${statusBadgeClass}">${transaction.status}</span></td>

            }                <td>

        }                    <div class="action-dropdown">

                                <button type="button" class="btn-action-toggle">Hành động <i class="fas fa-chevron-down"></i></button>

        // Transaction type filter (column 6)                        <div class="action-menu">

        if (transactionTypeFilter && showRow) {                            <a href="javascript:void(0);" onclick="viewTransactionDetail('${transaction.id}')">Xem chi tiết</a>

            const transactionType = $row.find('td').eq(6).text().trim().toLowerCase();                            ${transaction.status === 'Chờ xử lý' ? `

                                            <a href="javascript:void(0);" onclick="processTransaction('${transaction.id}')">Xử lý</a>

            // Map filter values to display text                                <a href="javascript:void(0);" onclick="cancelTransaction('${transaction.id}')">Hủy giao dịch</a>

            const typeMap = {                            ` : ''}

                'mua_sam': 'mua sắm hàng hóa',                            <a href="javascript:void(0);" onclick="exportTransactionReceipt('${transaction.id}')">Xuất biên lai</a>

                'hoa_hong': 'hoa hồng',                        </div>

                'admin_chuyen': 'admin chuyển',                    </div>

                'doan_so': 'doanh số nhóm'                </td>

            };            </tr>

                    `;

            const expectedType = typeMap[transactionTypeFilter];        tbody.append(row);

            if (expectedType && transactionType.indexOf(expectedType) === -1) {    });

                showRow = false;}

            }

        }// ============================================

        // Search & Filter Functions

        // Wallet type filter (column 7)// ============================================

        if (walletTypeFilter && showRow) {/**

            const walletType = $row.find('td').eq(7).text().trim().toLowerCase(); * Apply search filters

             */

            // Map filter values to display textfunction searchTransactions() {

            const walletMap = {    currentFilters.keyword = $('#filterKeyword').val().trim();

                'vi_tieu_dung': 'ví tiêu dùng',    currentFilters.fromDate = $('#filterFromDate').val();

                'vi_thuong': 'ví thưởng',    currentFilters.toDate = $('#filterToDate').val();

                'vi_truoc': 'ví trước'    currentFilters.type = $('#filterType').val();

            };    currentFilters.status = $('#filterStatus').val();

                

            const expectedWallet = walletMap[walletTypeFilter];    currentPage = 1;

            if (expectedWallet && walletType.indexOf(expectedWallet) === -1) {    loadTransactions();

                showRow = false;}

            }

        }/**

         * Clear all filters

        // Commission type filter (column 8) - based on status badge */

        if (commissionTypeFilter && showRow) {function clearFilters() {

            const statusBadge = $row.find('td').eq(9).find('.badge').text().trim();    $('#filterKeyword').val('');

                $('#filterFromDate').val('');

            // Map filter values to status    $('#filterToDate').val('');

            const statusMap = {    $('#filterType').val('');

                'thanh_cong': 'Thành công',    $('#filterStatus').val('');

                'dang_xu_ly': 'Đang xử lý',    

                'that_bai': 'Thất bại'    currentFilters = {

            };        keyword: '',

                    fromDate: '',

            const expectedStatus = statusMap[commissionTypeFilter];        toDate: '',

            if (expectedStatus && statusBadge !== expectedStatus) {        type: '',

                showRow = false;        status: ''

            }    };

        }    

            currentPage = 1;

        if (showRow) {    loadTransactions();

            $row.show();}

            visibleCount++;

        } else {// ============================================

            $row.hide();// Transaction Actions

        }// ============================================

    });/**

     * View transaction detail

    console.log(`Search completed - ${visibleCount} transactions found`); * @param {string} transactionId - Transaction ID

    updatePagination(); */

}function viewTransactionDetail(transactionId) {

    showLoading();

/**    

 * Clear all filters and show all transactions    // TODO: Replace with actual API call

 */    /*

function clearFilters() {    $.ajax({

    $('#filterKeyword').val('');        url: API_BASE_URL + '/' + transactionId,

    $('#filterFromDate').val('2020-01-01');        method: 'GET',

    $('#filterToDate').val('2025-11-09');        success: function(transaction) {

    $('#filterTransactionType').val('');            displayTransactionDetail(transaction);

    $('#filterWalletType').val('');            hideLoading();

    $('#filterCommissionType').val('');        },

            error: function(xhr, status, error) {

    $('#transactionsTableBody tr').show();            showError('Không thể tải thông tin giao dịch: ' + error);

                hideLoading();

    console.log('Filters cleared');        }

    updatePagination();    });

}    */

    

// ============================================    setTimeout(function() {

// Export Functions        console.log('Viewing transaction:', transactionId);

// ============================================        hideLoading();

/**    }, 500);

 * Export transactions to CSV file}

 */

function exportTransactions() {/**

    console.log('Exporting transactions to CSV...'); * Process pending transaction

     * @param {string} transactionId - Transaction ID

    // Build CSV content with UTF-8 BOM for Vietnamese characters */

    let csvContent = '\uFEFF'; // UTF-8 BOMfunction processTransaction(transactionId) {

        if (!confirm('Bạn có chắc chắn muốn xử lý giao dịch này?')) {

    // Headers        return;

    csvContent += 'Thời gian,Thành viên hưởng,Thành viên phát sinh,Mã giao dịch,Số tiền,Loại giao dịch,Ví,Loại hoa hồng,Trạng thái,Ghi chú\n';    }

        

    // Data rows (only visible rows)    showLoading();

    $('#transactionsTableBody tr:visible').each(function() {    

        const $row = $(this);    // TODO: Replace with actual API call

            /*

        // Extract data from each column (skip checkbox and actions)    $.ajax({

        const time = $row.find('td').eq(1).text().trim();        url: API_BASE_URL + '/' + transactionId + '/process',

        const beneficiary = $row.find('td').eq(2).text().trim();        method: 'POST',

        const originator = $row.find('td').eq(3).text().trim();        success: function(response) {

        const code = $row.find('td').eq(4).text().trim();            showSuccess('Đã xử lý giao dịch thành công');

        const amount = $row.find('td').eq(5).text().trim();            loadTransactions();

        const type = $row.find('td').eq(6).text().trim();        },

        const wallet = $row.find('td').eq(7).text().trim();        error: function(xhr, status, error) {

        const commission = $row.find('td').eq(8).text().trim();            showError('Không thể xử lý giao dịch: ' + error);

        const status = $row.find('td').eq(9).text().trim();            hideLoading();

        const notes = $row.find('td').eq(10).text().trim();        }

            });

        // Escape commas and quotes    */

        const escapeCsv = (str) => {    

            if (!str) return '';    setTimeout(function() {

            str = str.replace(/"/g, '""');        console.log('Processed transaction:', transactionId);

            if (str.includes(',') || str.includes('\n')) {        showSuccess('Đã xử lý giao dịch thành công');

                return `"${str}"`;        loadTransactions();

            }    }, 500);

            return str;}

        };

        /**

        csvContent += `${escapeCsv(time)},${escapeCsv(beneficiary)},${escapeCsv(originator)},${escapeCsv(code)},${escapeCsv(amount)},${escapeCsv(type)},${escapeCsv(wallet)},${escapeCsv(commission)},${escapeCsv(status)},${escapeCsv(notes)}\n`; * Cancel transaction

    }); * @param {string} transactionId - Transaction ID

     */

    // Create download linkfunction cancelTransaction(transactionId) {

    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });    const reason = prompt('Nhập lý do hủy giao dịch:');

    const link = document.createElement('a');    if (!reason) {

    const url = URL.createObjectURL(blob);        return;

        }

    const today = new Date();    

    const dateStr = today.getFullYear() + '-' +     showLoading();

                    String(today.getMonth() + 1).padStart(2, '0') + '-' +     

                    String(today.getDate()).padStart(2, '0');    // TODO: Replace with actual API call

        /*

    link.setAttribute('href', url);    $.ajax({

    link.setAttribute('download', `DanhSachGiaoDich_${dateStr}.csv`);        url: API_BASE_URL + '/' + transactionId + '/cancel',

    link.style.visibility = 'hidden';        method: 'POST',

    document.body.appendChild(link);        data: JSON.stringify({ reason: reason }),

    link.click();        contentType: 'application/json',

    document.body.removeChild(link);        success: function(response) {

                showSuccess('Đã hủy giao dịch');

    showSuccess(`Đã xuất ${$('#transactionsTableBody tr:visible').length} giao dịch ra file CSV`);            loadTransactions();

}        },

        error: function(xhr, status, error) {

/**            showError('Không thể hủy giao dịch: ' + error);

 * Export selected transactions only            hideLoading();

 */        }

function bulkExportSelected() {    });

    const $selectedRows = $('.row-checkbox:checked').closest('tr');    */

    const count = $selectedRows.length;    

        setTimeout(function() {

    if (count === 0) {        console.log('Cancelled transaction:', transactionId, 'Reason:', reason);

        showError('Vui lòng chọn ít nhất một giao dịch');        showSuccess('Đã hủy giao dịch');

        return;        loadTransactions();

    }    }, 500);

    }

    console.log('Exporting selected transactions to CSV...');

    /**

    // Build CSV content with UTF-8 BOM for Vietnamese characters * Export transaction receipt

    let csvContent = '\uFEFF'; // UTF-8 BOM * @param {string} transactionId - Transaction ID

     */

    // Headersfunction exportTransactionReceipt(transactionId) {

    csvContent += 'Thời gian,Thành viên hưởng,Thành viên phát sinh,Mã giao dịch,Số tiền,Loại giao dịch,Ví,Loại hoa hồng,Trạng thái,Ghi chú\n';    showLoading();

        

    // Data rows (only selected rows)    // TODO: Replace with actual API call

    $selectedRows.each(function() {    /*

        const $row = $(this);    $.ajax({

                url: API_BASE_URL + '/' + transactionId + '/export-receipt',

        // Extract data from each column (skip checkbox and actions)        method: 'GET',

        const time = $row.find('td').eq(1).text().trim();        xhrFields: {

        const beneficiary = $row.find('td').eq(2).text().trim();            responseType: 'blob'

        const originator = $row.find('td').eq(3).text().trim();        },

        const code = $row.find('td').eq(4).text().trim();        success: function(blob) {

        const amount = $row.find('td').eq(5).text().trim();            const url = window.URL.createObjectURL(blob);

        const type = $row.find('td').eq(6).text().trim();            const a = document.createElement('a');

        const wallet = $row.find('td').eq(7).text().trim();            a.href = url;

        const commission = $row.find('td').eq(8).text().trim();            a.download = 'bien-lai-' + transactionId + '.pdf';

        const status = $row.find('td').eq(9).text().trim();            document.body.appendChild(a);

        const notes = $row.find('td').eq(10).text().trim();            a.click();

                    window.URL.revokeObjectURL(url);

        // Escape commas and quotes            document.body.removeChild(a);

        const escapeCsv = (str) => {            showSuccess('Đã xuất biên lai');

            if (!str) return '';            hideLoading();

            str = str.replace(/"/g, '""');        },

            if (str.includes(',') || str.includes('\n')) {        error: function(xhr, status, error) {

                return `"${str}"`;            showError('Không thể xuất biên lai: ' + error);

            }            hideLoading();

            return str;        }

        };    });

            */

        csvContent += `${escapeCsv(time)},${escapeCsv(beneficiary)},${escapeCsv(originator)},${escapeCsv(code)},${escapeCsv(amount)},${escapeCsv(type)},${escapeCsv(wallet)},${escapeCsv(commission)},${escapeCsv(status)},${escapeCsv(notes)}\n`;    

    });    setTimeout(function() {

            console.log('Exporting receipt for transaction:', transactionId);

    // Create download link        showSuccess('Đã xuất biên lai');

    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });        hideLoading();

    const link = document.createElement('a');    }, 500);

    const url = URL.createObjectURL(blob);}

    

    const today = new Date();// ============================================

    const dateStr = today.getFullYear() + '-' + // UI Helper Functions

                    String(today.getMonth() + 1).padStart(2, '0') + '-' + // ============================================

                    String(today.getDate()).padStart(2, '0');function showLoading() {

        if ($('#loadingOverlay').length === 0) {

    link.setAttribute('href', url);        $('body').append(`

    link.setAttribute('download', `GiaoDichDaChon_${dateStr}.csv`);            <div id="loadingOverlay" style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); display: flex; justify-content: center; align-items: center; z-index: 9999;">

    link.style.visibility = 'hidden';                <div style="background: white; padding: 20px 40px; border-radius: 8px; text-align: center;">

    document.body.appendChild(link);                    <i class="fas fa-spinner fa-spin" style="font-size: 24px; color: #28a745;"></i>

    link.click();                    <div style="margin-top: 10px; font-weight: 500;">Đang xử lý...</div>

    document.body.removeChild(link);                </div>

                </div>

    showSuccess(`Đã xuất ${count} giao dịch đã chọn ra file CSV`);        `);

}    }

}

// ============================================

// Pagination Functionsfunction hideLoading() {

// ============================================    $('#loadingOverlay').fadeOut(300, function() {

/**        $(this).remove();

 * Initialize pagination    });

 */}

function initPagination() {

    currentPageNum = 1;function showSuccess(message) {

    rowsPerPage = parseInt($('#pageSize').val()) || 10;    showToast(message, 'success');

    updatePagination();}

}

function showError(message) {

/**    showToast(message, 'error');

 * Update pagination display and page numbers}

 */

function updatePagination() {function showToast(message, type) {

    const $visibleRows = $('#transactionsTableBody tr:visible');    const bgColor = type === 'success' ? '#28a745' : '#dc3545';

    totalRows = $visibleRows.length;    const icon = type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle';

    const totalPages = Math.ceil(totalRows / rowsPerPage);    

        const $toast = $(`

    // Hide all rows first        <div class="toast-notification" style="position: fixed; top: 20px; right: 20px; background: ${bgColor}; color: white; padding: 15px 20px; border-radius: 4px; box-shadow: 0 4px 8px rgba(0,0,0,0.2); display: flex; align-items: center; gap: 10px; z-index: 10000;">

    $visibleRows.hide();            <i class="fas ${icon}"></i>

                <span>${message}</span>

    // Show only current page rows        </div>

    const startIndex = (currentPageNum - 1) * rowsPerPage;    `);

    const endIndex = Math.min(startIndex + rowsPerPage, totalRows);    

        $('body').append($toast);

    $visibleRows.slice(startIndex, endIndex).show();    

        setTimeout(function() {

    // Update info text        $toast.fadeOut(300, function() {

    const displayStart = totalRows > 0 ? startIndex + 1 : 0;            $(this).remove();

    const displayEnd = endIndex;        });

    $('#paginationInfo').text(`Hiển thị ${displayStart} - ${displayEnd} của ${totalRows} giao dịch`);    }, 3000);

    }

    // Render page numbers

    renderPageNumbers(totalPages);// ============================================

    // Formatting Functions

    // Enable/disable prev/next buttons// ============================================

    $('#prevPage').prop('disabled', currentPageNum === 1);function formatDateTime(dateString) {

    $('#nextPage').prop('disabled', currentPageNum >= totalPages || totalPages === 0);    if (!dateString) return 'N/A';

}    const date = new Date(dateString);

    const day = String(date.getDate()).padStart(2, '0');

/**    const month = String(date.getMonth() + 1).padStart(2, '0');

 * Render page number buttons    const year = date.getFullYear();

 */    const hours = String(date.getHours()).padStart(2, '0');

function renderPageNumbers(totalPages) {    const minutes = String(date.getMinutes()).padStart(2, '0');

    const $pageNumbers = $('#pageNumbers');    return `${day}/${month}/${year} ${hours}:${minutes}`;

    $pageNumbers.empty();}

    

    if (totalPages <= 1) return;function formatCurrency(amount) {

        if (amount === null || amount === undefined) return '0';

    // Show max 5 page numbers    return amount.toString().replace(/\B(?=(\d{3})+(?!\d))/g, '.');

    let startPage = Math.max(1, currentPageNum - 2);}

    let endPage = Math.min(totalPages, startPage + 4);

    function escapeHtml(text) {

    if (endPage - startPage < 4) {    if (!text) return '';

        startPage = Math.max(1, endPage - 4);    const div = document.createElement('div');

    }    div.textContent = text;

        return div.innerHTML;

    for (let i = startPage; i <= endPage; i++) {}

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
    $('#transactionsTableBody tr:visible .row-checkbox').prop('checked', isChecked);
    updateBulkActions();
}

/**
 * Update bulk actions bar visibility
 */
function updateBulkActions() {
    const selectedCount = $('#transactionsTableBody tr:visible .row-checkbox:checked').length;
    $('#selectedCount').text(selectedCount);
    
    if (selectedCount > 0) {
        $('#bulkActionsBar').show();
    } else {
        $('#bulkActionsBar').hide();
    }
    
    // Update "select all" checkbox state
    const totalVisible = $('#transactionsTableBody tr:visible .row-checkbox').length;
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
// Individual Action Functions
// ============================================
function viewTransaction(id) {
    console.log('Viewing transaction:', id);
    showSuccess('Chi tiết giao dịch #' + id);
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
