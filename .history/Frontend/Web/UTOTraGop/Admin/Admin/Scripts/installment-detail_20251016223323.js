// Installment Detail Page - JavaScript

let confirmCallbackDetail = null;

// Show confirmation modal
function showConfirmDialogDetail(message, onConfirm) {
    document.getElementById('confirmMessageDetail').textContent = message;
    document.getElementById('confirmModalDetail').classList.add('show');
    confirmCallbackDetail = onConfirm;
}

// Hide confirmation modal
function hideConfirmDialogDetail() {
    document.getElementById('confirmModalDetail').classList.remove('show');
    confirmCallbackDetail = null;
}

// OK button handler
$(document).ready(function() {
    $('#btnConfirmOkDetail').on('click', function() {
        if (confirmCallbackDetail) {
            confirmCallbackDetail();
        }
        hideConfirmDialogDetail();
    });

    // Cancel button handler
    $('#btnConfirmCancelDetail').on('click', function() {
        hideConfirmDialogDetail();
    });

    // Close modal when clicking outside
    $('#confirmModalDetail').on('click', function(e) {
        if (e.target === this) {
            hideConfirmDialogDetail();
        }
    });
});

function viewAttachment(type) {
    alert('Xem tài liệu: ' + type);
}

// Send reminder function
function sendReminder() {
    showConfirmDialogDetail('Bạn có chắc chắn muốn gửi nhắc nhở thanh toán cho khách hàng không?', function() {
        $.ajax({
            url: '/Orders/SendReminder',
            type: 'POST',
            data: {
                installmentId: 'HD001',
                __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
            },
            success: function(response) {
                if (response.success) {
                    alert('Đã gửi nhắc nhở thành công!');
                } else {
                    alert('Có lỗi xảy ra: ' + response.message);
                }
            },
            error: function() {
                alert('Có lỗi xảy ra khi gửi nhắc nhở.');
            }
        });
    });
}

// Show reject confirmation
function showRejectConfirm() {
    showConfirmDialogDetail('Bạn có chắc chắn muốn từ chối hồ sơ trả góp HD001 không? Vui lòng nhập lý do từ chối.', function() {
        var reason = prompt('Nhập lý do từ chối:');
        if (reason && reason.trim() !== '') {
            $.ajax({
                url: '/Orders/RejectInstallment',
                type: 'POST',
                data: {
                    installmentId: 'HD001',
                    reason: reason,
                    __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
                },
                success: function(response) {
                    if (response.success) {
                        alert('Đã từ chối hồ sơ thành công!');
                        window.location.href = '/Orders/TraGop';
                    } else {
                        alert('Có lỗi xảy ra: ' + response.message);
                    }
                },
                error: function() {
                    alert('Có lỗi xảy ra khi từ chối hồ sơ.');
                }
            });
        }
    });
}
