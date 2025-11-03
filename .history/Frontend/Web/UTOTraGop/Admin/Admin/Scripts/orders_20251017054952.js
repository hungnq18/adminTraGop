// ============================================================
// Orders Management JavaScript
// ============================================================

// Pagination variables
var currentPage = 1;
var pageSize = 25;
var totalFilteredRecords = 0;

// Current order being viewed/processed
var currentOrderId = null;
var currentOrderData = null;

// ============================================================
// SEARCH AND FILTER FUNCTIONS
// ============================================================

function searchOrders() {
    var keyword = $('#filterKeyword').val().toLowerCase().trim();
    var fromDate = $('#filterFromDate').val();
    var toDate = $('#filterToDate').val();
    var vpManager = $('#filterVPManager').val();
    var orderType = $('#filterOrderType').val();
    var delivery = $('#filterDelivery').val();

    var rows = $('#ordersTable tbody tr');
    var visibleCount = 0;

    rows.each(function() {
        var row = $(this);
        var show = true;

        // Column indices (after checkbox column added at position 0):
        // 0: checkbox, 1: order code, 2: time, 3: customer, 4: order type, 
        // 5: value, 6: VP, 7: payment, 8: delivery, 9: actions

        // Keyword filter (search in order code col 1 and customer name col 3)
        if (keyword) {
            var orderCode = row.find('td').eq(1).text().toLowerCase();
            var customerName = row.find('td').eq(3).text().toLowerCase();
            if (orderCode.indexOf(keyword) === -1 && customerName.indexOf(keyword) === -1) {
                show = false;
            }
        }

        // Date range filter (col 2 - format: DD/MM/YYYY HH:mm)
        if (show && (fromDate || toDate)) {
            var dateText = row.find('td').eq(2).text().trim();
            if (dateText) {
                // Extract date part (DD/MM/YYYY) from "DD/MM/YYYY HH:mm"
                var datePart = dateText.split(' ')[0];
                var parts = datePart.split('/');
                if (parts.length === 3) {
                    var rowDate = new Date(parts[2], parts[1] - 1, parts[0]);
                    
                    if (fromDate) {
                        var from = new Date(fromDate);
                        if (rowDate < from) {
                            show = false;
                        }
                    }
                    
                    if (toDate) {
                        var to = new Date(toDate);
                        to.setHours(23, 59, 59, 999); // End of day
                        if (rowDate > to) {
                            show = false;
                        }
                    }
                }
            }
        }

        // VP Manager filter (col 6)
        if (show && vpManager) {
            var vpText = row.find('td').eq(6).text().trim();
            if (vpText !== vpManager) {
                show = false;
            }
        }

        // Order type filter (col 4)
        if (show && orderType) {
            var orderTypeText = row.find('td').eq(4).text().trim();
            if (orderTypeText !== orderType) {
                show = false;
            }
        }

        // Delivery status filter (col 8 - badge)
        if (show && delivery) {
            var deliveryBadge = row.find('td').eq(8).find('span');
            var matchFound = false;
            
            if (delivery === 'pending' && deliveryBadge.hasClass('status-pending')) {
                matchFound = true;
            } else if (delivery === 'delivering' && deliveryBadge.hasClass('status-delivering')) {
                matchFound = true;
            } else if (delivery === 'delivered' && deliveryBadge.hasClass('status-delivered')) {
                matchFound = true;
            }
            
            if (!matchFound) {
                show = false;
            }
        }

        // Use data attribute to mark filtered state instead of directly showing/hiding
        // This allows pagination to control visibility
        if (show) {
            row.attr('data-filtered', 'true');
            visibleCount++;
        } else {
            row.attr('data-filtered', 'false');
            row.hide();
        }
    });

    totalFilteredRecords = visibleCount;
    currentPage = 1;
    updatePagination();
}

function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterFromDate').val('2020-01-01');
    $('#filterToDate').val('2025-12-31');
    $('#filterVPManager').val('');
    $('#filterOrderType').val('');
    $('#filterDelivery').val('');
    
    // Mark all rows as filtered (visible)
    var allRows = $('#ordersTable tbody tr');
    allRows.attr('data-filtered', 'true');
    
    // Reset pagination
    totalFilteredRecords = allRows.length;
    currentPage = 1;
    updatePagination();
}

// ============================================================
// EXPORT FUNCTIONS
// ============================================================

function exportOrders() {
    var rows = $('#ordersTable tbody tr:visible');
    
    if (rows.length === 0) {
        alert('Không có dữ liệu để xuất');
        return;
    }

    // CSV header
    var csv = '\uFEFF'; // UTF-8 BOM for Vietnamese characters
    csv += 'Mã đơn hàng,Thời gian,Khách hàng,Loại đơn,Giá trị,VP phụ trách,Thanh toán,Giao hàng\n';

    // Add data rows
    rows.each(function() {
        var cols = $(this).find('td');
        // Skip checkbox (col 0) and actions (col 9)
        var orderCode = cols.eq(1).text().trim();
        var time = cols.eq(2).text().trim();
        var customer = cols.eq(3).text().trim();
        var orderType = cols.eq(4).text().trim();
        var value = cols.eq(5).text().trim();
        var vp = cols.eq(6).text().trim() || '(chưa phân bổ)';
        var payment = cols.eq(7).text().trim();
        var delivery = cols.eq(8).text().trim();

        // Escape CSV values
        function escapeCSV(val) {
            if (val.indexOf(',') > -1 || val.indexOf('"') > -1 || val.indexOf('\n') > -1) {
                return '"' + val.replace(/"/g, '""') + '"';
            }
            return val;
        }

        csv += escapeCSV(orderCode) + ',';
        csv += escapeCSV(time) + ',';
        csv += escapeCSV(customer) + ',';
        csv += escapeCSV(orderType) + ',';
        csv += escapeCSV(value) + ',';
        csv += escapeCSV(vp) + ',';
        csv += escapeCSV(payment) + ',';
        csv += escapeCSV(delivery) + '\n';
    });

    // Create download
    var blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
    var link = document.createElement('a');
    var url = URL.createObjectURL(blob);
    
    var now = new Date();
    var dateStr = now.getFullYear() + 
                  ('0' + (now.getMonth() + 1)).slice(-2) + 
                  ('0' + now.getDate()).slice(-2) + '_' +
                  ('0' + now.getHours()).slice(-2) + 
                  ('0' + now.getMinutes()).slice(-2);
    
    link.setAttribute('href', url);
    link.setAttribute('download', 'DanhSachDonHang_' + dateStr + '.csv');
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    alert('Đã xuất ' + rows.length + ' đơn hàng');
}

// ============================================================
// PAGINATION FUNCTIONS
// ============================================================

function initPagination() {
    // Initialize all rows as filtered (visible) on page load
    var allRows = $('#ordersTable tbody tr');
    allRows.attr('data-filtered', 'true');
    
    totalFilteredRecords = allRows.length;
    updatePagination();
    
    $('#pageSizeSelect').on('change', function() {
        changePageSize(parseInt($(this).val()));
    });
    
    $('#prevPageBtn').on('click', function() {
        if (currentPage > 1) {
            goToPage(currentPage - 1);
        }
    });
    
    $('#nextPageBtn').on('click', function() {
        var totalPages = Math.ceil(totalFilteredRecords / pageSize);
        if (currentPage < totalPages) {
            goToPage(currentPage + 1);
        }
    });
}

function updatePagination() {
    // Get all rows (both visible and hidden from filtering)
    var allRows = $('#ordersTable tbody tr');
    
    // Get rows that passed the filter (marked with data-filtered="true")
    var filteredRows = allRows.filter('[data-filtered="true"]');
    
    totalFilteredRecords = filteredRows.length;
    
    var totalPages = Math.ceil(totalFilteredRecords / pageSize);
    if (totalPages === 0) totalPages = 1;
    if (currentPage > totalPages) currentPage = totalPages;
    
    var startIndex = (currentPage - 1) * pageSize;
    var endIndex = Math.min(startIndex + pageSize, totalFilteredRecords);
    
    // Hide all filtered rows first
    filteredRows.each(function() {
        $(this).hide();
    });
    
    // Show only current page rows from filtered results
    filteredRows.slice(startIndex, endIndex).each(function() {
        $(this).show();
    });
    
    // Update pagination info
    if (totalFilteredRecords > 0) {
        $('#paginationInfo').text('Hiển thị ' + (startIndex + 1) + ' - ' + endIndex + ' của ' + totalFilteredRecords + ' đơn hàng');
    } else {
        $('#paginationInfo').text('Không có dữ liệu');
    }
    
    // Update page numbers
    renderPageNumbers(totalPages);
    
    // Update prev/next buttons
    $('#prevPageBtn').prop('disabled', currentPage === 1);
    $('#nextPageBtn').prop('disabled', currentPage === totalPages);
}

function renderPageNumbers(totalPages) {
    var pageNumbers = $('#pageNumbers');
    pageNumbers.empty();
    
    if (totalPages <= 1) return;
    
    var maxButtons = 5;
    var startPage, endPage;
    
    if (totalPages <= maxButtons) {
        startPage = 1;
        endPage = totalPages;
    } else {
        var halfButtons = Math.floor(maxButtons / 2);
        
        if (currentPage <= halfButtons) {
            startPage = 1;
            endPage = maxButtons;
        } else if (currentPage + halfButtons >= totalPages) {
            startPage = totalPages - maxButtons + 1;
            endPage = totalPages;
        } else {
            startPage = currentPage - halfButtons;
            endPage = currentPage + halfButtons;
        }
    }
    
    for (var i = startPage; i <= endPage; i++) {
        var btn = $('<button>')
            .addClass('page-btn')
            .text(i)
            .attr('data-page', i);
        
        if (i === currentPage) {
            btn.addClass('active');
        }
        
        btn.on('click', function() {
            goToPage(parseInt($(this).attr('data-page')));
        });
        
        pageNumbers.append(btn);
    }
}

function goToPage(page) {
    currentPage = page;
    updatePagination();
}

function changePageSize(newSize) {
    pageSize = newSize;
    currentPage = 1;
    updatePagination();
}

// ============================================================
// BULK ACTION FUNCTIONS
// ============================================================

function updateBulkActionsBar() {
    var checkedCount = $('.row-checkbox:checked').length;
    
    if (checkedCount > 0) {
        $('#selectedCount').text(checkedCount);
        $('#bulkActionsBar').fadeIn(200);
    } else {
        $('#bulkActionsBar').fadeOut(200);
    }
}

function bulkPrintOrders() {
    var selectedRows = $('.row-checkbox:checked').closest('tr:visible');
    
    if (selectedRows.length === 0) {
        alert('Vui lòng chọn ít nhất một đơn hàng');
        return;
    }
    
    var orderCodes = [];
    selectedRows.each(function() {
        var orderCode = $(this).find('td').eq(1).text().trim();
        orderCodes.push(orderCode);
    });
    
    if (confirm('Bạn có chắc chắn muốn in ' + selectedRows.length + ' đơn hàng đã chọn?')) {
        // Here you would call the backend API to generate print files
        alert('Đã gửi yêu cầu in cho ' + selectedRows.length + ' đơn hàng:\n' + orderCodes.join(', '));
        
        // Uncheck all after action
        $('.row-checkbox').prop('checked', false);
        $('#selectAllCheckbox').prop('checked', false);
        updateBulkActionsBar();
    }
}

function bulkExportSelected() {
    var selectedRows = $('.row-checkbox:checked').closest('tr:visible');
    
    if (selectedRows.length === 0) {
        alert('Vui lòng chọn ít nhất một đơn hàng');
        return;
    }
    
    // CSV header
    var csv = '\uFEFF';
    csv += 'Mã đơn hàng,Thời gian,Khách hàng,Loại đơn,Giá trị,VP phụ trách,Thanh toán,Giao hàng\n';

    // Add selected rows
    selectedRows.each(function() {
        var cols = $(this).find('td');
        var orderCode = cols.eq(1).text().trim();
        var time = cols.eq(2).text().trim();
        var customer = cols.eq(3).text().trim();
        var orderType = cols.eq(4).text().trim();
        var value = cols.eq(5).text().trim();
        var vp = cols.eq(6).text().trim() || '(chưa phân bổ)';
        var payment = cols.eq(7).text().trim();
        var delivery = cols.eq(8).text().trim();

        function escapeCSV(val) {
            if (val.indexOf(',') > -1 || val.indexOf('"') > -1 || val.indexOf('\n') > -1) {
                return '"' + val.replace(/"/g, '""') + '"';
            }
            return val;
        }

        csv += escapeCSV(orderCode) + ',';
        csv += escapeCSV(time) + ',';
        csv += escapeCSV(customer) + ',';
        csv += escapeCSV(orderType) + ',';
        csv += escapeCSV(value) + ',';
        csv += escapeCSV(vp) + ',';
        csv += escapeCSV(payment) + ',';
        csv += escapeCSV(delivery) + '\n';
    });

    // Create download
    var blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
    var link = document.createElement('a');
    var url = URL.createObjectURL(blob);
    
    var now = new Date();
    var dateStr = now.getFullYear() + 
                  ('0' + (now.getMonth() + 1)).slice(-2) + 
                  ('0' + now.getDate()).slice(-2) + '_' +
                  ('0' + now.getHours()).slice(-2) + 
                  ('0' + now.getMinutes()).slice(-2);
    
    link.setAttribute('href', url);
    link.setAttribute('download', 'DonHangDaChon_' + dateStr + '.csv');
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    alert('Đã xuất ' + selectedRows.length + ' đơn hàng đã chọn');
}

function bulkCancelOrders() {
    var selectedRows = $('.row-checkbox:checked').closest('tr:visible');
    
    if (selectedRows.length === 0) {
        alert('Vui lòng chọn ít nhất một đơn hàng');
        return;
    }
    
    var reason = prompt('Vui lòng nhập lý do hủy đơn hàng:');
    if (!reason || reason.trim() === '') {
        alert('Vui lòng nhập lý do hủy');
        return;
    }
    
    if (confirm('Bạn có chắc chắn muốn hủy ' + selectedRows.length + ' đơn hàng đã chọn?')) {
        var cancelledCount = 0;
        
        selectedRows.each(function() {
            var row = $(this);
            var orderCode = row.find('td').eq(1).text().trim();
            
            // Update delivery status badge to cancelled
            var deliveryBadge = row.find('td').eq(8).find('span');
            deliveryBadge.removeClass('status-pending status-delivering status-delivered')
                        .addClass('status-cancelled')
                        .text('Đã hủy');
            
            cancelledCount++;
        });
        
        alert('Đã hủy ' + cancelledCount + ' đơn hàng với lý do: ' + reason);
        
        // Uncheck all after action
        $('.row-checkbox').prop('checked', false);
        $('#selectAllCheckbox').prop('checked', false);
        updateBulkActionsBar();
    }
}

// ============================================================
// INDIVIDUAL ACTION FUNCTIONS
// ============================================================

function viewDetail(orderId) {
    // Store current order ID and data
    currentOrderId = orderId;
    
    // Sample data - in real application, this would come from AJAX call
    currentOrderData = {
        orderId: orderId,
        customerName: 'Nguyễn Văn A',
        phone: '0123456789',
        relativePhone: '0900123987',
        address: '247 Nguyễn Văn Lượng, Gò Vấp, TP Hồ Chí Minh',
        orderDate: '12/08/2025 14:55',
        approvalDate: '-',
        vp: 'VIP A',
        contractValue: '25,000,000đ',
        downPayment: '12 kỳ',
        paidInstallments: '0/12 kỳ',
        remaining: '-',
        status: 'pending' // pending, approved, rejected
    };
    
    // Populate modal with data
    $('#detailOrderCode').text(orderId);
    $('#detailOrderId').text(orderId);
    $('#detailCustomerName').text(currentOrderData.customerName);
    $('#detailPhone').text(currentOrderData.phone);
    $('#detailRelativePhone').text(currentOrderData.relativePhone);
    $('#detailAddress').text(currentOrderData.address);
    $('#detailOrderDate').text(currentOrderData.orderDate);
    $('#detailApprovalDate').text(currentOrderData.approvalDate);
    $('#detailVP').text(currentOrderData.vp);
    $('#detailContractValue').text(currentOrderData.contractValue);
    $('#detailDownPayment').text(currentOrderData.downPayment);
    $('#detailPaidInstallments').text(currentOrderData.paidInstallments);
    $('#detailRemainingAmount').text(currentOrderData.remaining);
    
    // Show/hide approval buttons based on status
    if (currentOrderData.status === 'pending') {
        $('#approveBtn').show();
        $('#rejectBtn').show();
        $('#approvalStatusSection').hide();
        $('#rejectionStatusSection').hide();
    } else if (currentOrderData.status === 'approved') {
        $('#approveBtn').hide();
        $('#rejectBtn').hide();
        $('#approvalStatusSection').show();
        $('#rejectionStatusSection').hide();
        $('#approvalNote').text('Hồ sơ đã được phê duyệt');
    } else if (currentOrderData.status === 'rejected') {
        $('#approveBtn').hide();
        $('#rejectBtn').hide();
        $('#approvalStatusSection').hide();
        $('#rejectionStatusSection').show();
        $('#rejectionNote').text('Lý do: Không đủ điều kiện');
    }
    
    // Show modal
    $('#orderDetailModal').fadeIn(300);
}

function viewVP(orderId) {
    // VP assignment modal will be triggered
    console.log('Assigning VP for order:', orderId);
    
    // Set order ID
    $('#assignOrderId').val(orderId);
    $('#assignOrderCode').val(orderId);
    
    // Load VP list - simplified version
    var vpSelect = $('#assignVPId');
    vpSelect.empty();
    vpSelect.append('<option value="">-- Chọn VP --</option>');
    vpSelect.append('<option value="1">VIP A</option>');
    vpSelect.append('<option value="2">VIP B</option>');
    vpSelect.append('<option value="3">VIP C</option>');
    vpSelect.append('<option value="4">VIP D</option>');
    
    $('#vpAssignModal').fadeIn(300);
}

function closeVPModal() {
    $('#vpAssignModal').fadeOut(300);
    $('#assignOrderId').val('');
    $('#assignOrderCode').val('');
    $('#assignVPId').val('');
    $('#assignNote').val('');
}

function confirmAssignVP() {
    var orderId = $('#assignOrderId').val();
    var vpId = $('#assignVPId').val();
    var vpText = $('#assignVPId option:selected').text();
    var note = $('#assignNote').val();
    
    if (!vpId) {
        alert('Vui lòng chọn VP phụ trách');
        return;
    }
    
    // Find the row and update VP column
    var rows = $('#ordersTable tbody tr');
    rows.each(function() {
        var row = $(this);
        var orderCode = row.find('td').eq(1).text().trim();
        if (orderCode === orderId) {
            row.find('td').eq(6).text(vpText);
        }
    });
    
    alert('Đã phân bổ VP "' + vpText + '" cho đơn hàng ' + orderId);
    closeVPModal();
}

function cancelOrder(orderId) {
    if (confirm('Bạn có chắc chắn muốn hủy đơn hàng ' + orderId + '?')) {
        // Find row and update status
        var rows = $('#ordersTable tbody tr');
        rows.each(function() {
            var row = $(this);
            var orderCode = row.find('td').eq(1).text().trim();
            if (orderCode === orderId) {
                var deliveryBadge = row.find('td').eq(8).find('span');
                deliveryBadge.removeClass('status-pending status-delivering status-delivered')
                            .addClass('status-cancelled')
                            .text('Đã hủy');
            }
        });
        
        alert('Đã hủy đơn hàng ' + orderId);
    }
}

function closeDetailModal() {
    $('#orderDetailModal').fadeOut(300);
}

function viewInstallmentInvoice() {
    var orderId = $('#detailOrderId').text();
    alert('Xem hóa đơn trả góp cho đơn: ' + orderId);
}

// ============================================================
// APPROVAL & REJECTION FUNCTIONS
// ============================================================

// Open approve confirmation modal
function approveOrder() {
    if (!currentOrderId) {
        alert('Không xác định được đơn hàng!');
        return;
    }
    $('#approveConfirmModal').fadeIn();
    $('#approveNote').val('');
}

// Close approve modal
function closeApproveModal() {
    $('#approveConfirmModal').fadeOut();
}

// Confirm approval
function confirmApprove() {
    var note = $('#approveNote').val().trim();
    
    // Here you would make an AJAX call to approve the order
    // For now, we'll just simulate it
    console.log('Approving order:', currentOrderId, 'Note:', note);
    
    // Close confirmation modal
    closeApproveModal();
    
    // Update the detail modal to show approved status
    $('#approveBtn').hide();
    $('#rejectBtn').hide();
    $('#approvalStatusSection').show();
    $('#rejectionStatusSection').hide();
    $('#approvalNote').text(note || 'Hồ sơ đã được phê duyệt thành công');
    
    // Update table row status
    updateOrderStatusInTable(currentOrderId, 'approved');
    
    alert('Đã duyệt hồ sơ thành công!');
}

// Open reject confirmation modal
function rejectOrder() {
    if (!currentOrderId) {
        alert('Không xác định được đơn hàng!');
        return;
    }
    $('#rejectConfirmModal').fadeIn();
    $('#rejectReason').val('');
}

// Close reject modal
function closeRejectModal() {
    $('#rejectConfirmModal').fadeOut();
}

// Confirm rejection
function confirmReject() {
    var reason = $('#rejectReason').val().trim();
    
    if (!reason) {
        alert('Vui lòng nhập lý do từ chối!');
        return;
    }
    
    // Here you would make an AJAX call to reject the order
    // For now, we'll just simulate it
    console.log('Rejecting order:', currentOrderId, 'Reason:', reason);
    
    // Close confirmation modal
    closeRejectModal();
    
    // Update the detail modal to show rejected status
    $('#approveBtn').hide();
    $('#rejectBtn').hide();
    $('#approvalStatusSection').hide();
    $('#rejectionStatusSection').show();
    $('#rejectionNote').text('Lý do: ' + reason);
    
    // Update table row status
    updateOrderStatusInTable(currentOrderId, 'rejected');
    
    alert('Đã từ chối hồ sơ!');
}

// Update order status in table
function updateOrderStatusInTable(orderId, status) {
    $('#ordersTable tbody tr').each(function() {
        var row = $(this);
        var rowOrderId = row.find('td').eq(1).text().trim();
        
        if (rowOrderId === orderId) {
            var deliveryCell = row.find('td').eq(8);
            deliveryCell.html('');
            
            if (status === 'approved') {
                deliveryCell.html('<span class="status-approved" style="background: #d4edda; color: #155724; padding: 5px 10px; border-radius: 4px; font-size: 12px;">Đã duyệt</span>');
            } else if (status === 'rejected') {
                deliveryCell.html('<span class="status-rejected" style="background: #f8d7da; color: #721c24; padding: 5px 10px; border-radius: 4px; font-size: 12px;">Từ chối</span>');
            }
        }
    });
}

// View customer profile
function viewCustomerProfile() {
    if (!currentOrderData) {
        alert('Không có thông tin khách hàng!');
        return;
    }
    
    alert('Xem chi tiết hồ sơ khách hàng: ' + (currentOrderData.customerName || 'N/A'));
    // This would open another modal or redirect to customer profile page
}

// View payment history
function viewPaymentHistory() {
    if (!currentOrderId) {
        alert('Không xác định được đơn hàng!');
        return;
    }
    
    alert('Xem lịch sử thanh toán cho đơn: ' + currentOrderId);
    // This would open a modal showing payment history
}

// View document
function viewDocument(docType) {
    if (!currentOrderId) {
        alert('Không xác định được đơn hàng!');
        return;
    }
    
    var docName = '';
    switch(docType) {
        case 'contract':
            docName = 'Hợp đồng góc (PDF)';
            break;
        case 'cccd':
            docName = 'Ảnh CCCD';
            break;
        case 'portrait':
            docName = 'Ảnh chân dung';
            break;
        default:
            docName = 'Tài liệu';
    }
    
    alert('Xem tài liệu: ' + docName + ' của đơn ' + currentOrderId);
    // This would open the document in a viewer or download it
}

// ============================================================
// DOCUMENT READY
// ============================================================

$(document).ready(function() {
    // Initialize pagination
    initPagination();
    
    // Select all checkbox handler
    $('#selectAllCheckbox').on('change', function() {
        var isChecked = $(this).prop('checked');
        $('#ordersTable tbody tr:visible').find('.row-checkbox').prop('checked', isChecked);
        updateBulkActionsBar();
    });
    
    // Individual checkbox handler
    $(document).on('change', '.row-checkbox', function() {
        updateBulkActionsBar();
        
        // Update select all checkbox
        var totalVisible = $('#ordersTable tbody tr:visible').length;
        var totalChecked = $('#ordersTable tbody tr:visible').find('.row-checkbox:checked').length;
        $('#selectAllCheckbox').prop('checked', totalVisible > 0 && totalVisible === totalChecked);
    });
    
    // Action dropdown toggle
    $(document).on('click', '.btn-action-toggle', function(e) {
        e.preventDefault();
        e.stopPropagation();
        
        $('.action-menu').not($(this).siblings('.action-menu')).removeClass('show');
        $(this).siblings('.action-menu').toggleClass('show');
    });
    
    $(document).on('click', function() {
        $('.action-menu').removeClass('show');
    });
    
    $(document).on('click', '.action-menu', function(e) {
        e.stopPropagation();
    });
});
