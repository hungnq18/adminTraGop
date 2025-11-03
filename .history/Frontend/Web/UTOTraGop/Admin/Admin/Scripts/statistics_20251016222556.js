// Statistics Page - JavaScript

function updateStatistics() {
    var fromDate = $('#fromDate').val();
    var toDate = $('#toDate').val();
    
    if (!fromDate || !toDate) {
        toastr.warning('Vui lòng chọn khoảng thời gian');
        return;
    }
    
    if (new Date(fromDate) > new Date(toDate)) {
        toastr.error('Ngày bắt đầu phải nhỏ hơn ngày kết thúc');
        return;
    }
    
    // Show loading
    $('.statistics-container-v2').addClass('loading');
    
    // Get Financial Data
    $.ajax({
        url: '/Statistics/GetFinancialData',
        type: 'POST',
        data: { 
            fromDate: fromDate, 
            toDate: toDate,
            __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
        },
        success: function(response) {
            if (response.success) {
                updateFinancialDisplay(response.data);
            } else {
                toastr.error(response.message);
            }
        },
        error: function() {
            toastr.error('Có lỗi xảy ra khi tải dữ liệu tài chính');
        }
    });
    
    // Get Order Data
    $.ajax({
        url: '/Statistics/GetOrderData',
        type: 'POST',
        data: { 
            fromDate: fromDate, 
            toDate: toDate,
            __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
        },
        success: function(response) {
            if (response.success) {
                updateOrderDisplay(response.data);
            } else {
                toastr.error(response.message);
            }
            $('.statistics-container-v2').removeClass('loading');
        },
        error: function() {
            toastr.error('Có lỗi xảy ra khi tải dữ liệu đơn hàng');
            $('.statistics-container-v2').removeClass('loading');
        }
    });
}

function updateFinancialDisplay(data) {
    $('#totalDeposit').text(formatNumber(data.totalDeposit));
    $('#totalWithdraw').text(formatNumber(data.totalWithdraw));
    $('#pendingWithdraw').text(formatNumber(data.pendingWithdraw));
    $('#consumerWallet').text(formatNumber(data.consumerWallet));
    $('#rewardWallet').text(formatNumber(data.rewardWallet));
    $('#tax').text(formatNumber(data.tax));
}

function updateOrderDisplay(data) {
    $('#totalSales').text(formatNumber(data.totalSales));
    $('#totalOrders').text(data.totalOrders);
    $('#pendingOrders').text(data.pendingOrders);
    $('#deliveredOrders').text(data.deliveredOrders);
}

function formatNumber(num) {
    return new Intl.NumberFormat('vi-VN').format(num);
}

function exportReport() {
    var fromDate = $('#fromDate').val();
    var toDate = $('#toDate').val();
    
    if (!fromDate || !toDate) {
        toastr.warning('Vui lòng chọn khoảng thời gian');
        return;
    }
    
    $.ajax({
        url: '/Statistics/ExportReport',
        type: 'POST',
        data: { 
            fromDate: fromDate, 
            toDate: toDate,
            reportType: 'comprehensive',
            __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
        },
        success: function(response) {
            if (response.success) {
                toastr.success(response.message);
                if (response.downloadUrl) {
                    window.open(response.downloadUrl, '_blank');
                }
            } else {
                toastr.error(response.message);
            }
        },
        error: function() {
            toastr.error('Có lỗi xảy ra khi xuất báo cáo');
        }
    });
}

$(document).ready(function() {
    // Set default dates (current month)
    var today = new Date();
    var firstDay = new Date(today.getFullYear(), today.getMonth(), 1);
    var lastDay = new Date(today.getFullYear(), today.getMonth() + 1, 0);
    
    $('#fromDate').val(firstDay.toISOString().split('T')[0]);
    $('#toDate').val(lastDay.toISOString().split('T')[0]);
    
    // Auto-load statistics on page load
    updateStatistics();
});
