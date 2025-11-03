// Thu Hoi No (Debt Collection) Page - JavaScript

$(document).ready(function() {
    // Search button
    $('.btn-search-debt').on('click', function() {
        searchDebtRecords();
    });

    // Download file button
    $('.btn-download-debt').on('click', function() {
        downloadDebtFile();
    });

    // Pagination
    $('.page-btn').on('click', function() {
        if (!$(this).hasClass('page-active') && !$(this).hasClass('page-next')) {
            $('.page-btn').removeClass('page-active');
            $(this).addClass('page-active');
        }
    });

    // Close modal when clicking outside
    $('#reminderHistoryModal').on('click', function(e) {
        if (e.target.id === 'reminderHistoryModal') {
            closeReminderHistoryModal();
        }
    });
});

function searchDebtRecords() {
    var keyword = $('#filterKeywordDebt').val();
    var office = $('#filterOfficeDebt').val();
    var allOffice = $('#filterAllOfficeDebt').val();
    var paymentStatus = $('#filterPaymentStatusDebt').val();
    var dateFilter = $('#filterDateDebt').val();
    var period = $('#filterPeriodDebt').val();

    console.log('Searching with:', {
        keyword: keyword,
        office: office,
        allOffice: allOffice,
        paymentStatus: paymentStatus,
        dateFilter: dateFilter,
        period: period
    });
    
    // TODO: Implement search with API call
}

function downloadDebtFile() {
    console.log('Downloading debt collection file...');
    alert('Đang tải file...');
    // TODO: Implement file download
}

// Pagination functions (to be implemented with actual API calls)
function changePageSize() {
    var pageSize = $('#pageSize').val();
    console.log('Change page size to:', pageSize);
    // TODO: Implement pagination with API
}

function goToPrevPage() {
    console.log('Go to previous page');
    // TODO: Implement pagination with API
}

function goToNextPage() {
    console.log('Go to next page');
    // TODO: Implement pagination with API
}

// ============================================================
// REMINDER HISTORY MODAL FUNCTIONS
// ============================================================

function viewReminderHistory(contractCode, customerName) {
    // Set customer info in modal
    $('#modalContractCode').text(contractCode);
    $('#modalCustomerName').text(customerName);
    
    // TODO: Load actual history data from API
    // For now, using sample data already in HTML
    
    // Show modal
    $('#reminderHistoryModal').fadeIn(300);
}

function closeReminderHistoryModal() {
    $('#reminderHistoryModal').fadeOut(300);
}
