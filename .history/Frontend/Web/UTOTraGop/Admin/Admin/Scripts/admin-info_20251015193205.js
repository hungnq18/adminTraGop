// Admin Info Page Scripts
$(document).ready(function () {
    initializeAdminInfo();
});

function initializeAdminInfo() {
    // Initialize action dropdowns
    initActionDropdowns();
    
    // Initialize checkboxes
    initCheckboxes();
    
    // Update stats periodically
    setInterval(updateStats, 30000); // Every 30 seconds
}

function initActionDropdowns() {
    $('.btn-action-toggle').on('click', function (e) {
        e.stopPropagation();
        const $menu = $(this).siblings('.action-menu');
        
        // Close other open menus
        $('.action-menu').not($menu).removeClass('show');
        
        // Toggle current menu
        $menu.toggleClass('show');
    });

    // Close dropdown when clicking outside
    $(document).on('click', function () {
        $('.action-menu').removeClass('show');
    });
}

function initCheckboxes() {
    $('#selectAll').on('change', function () {
        $('.row-checkbox').prop('checked', this.checked);
    });

    $('.row-checkbox').on('change', function () {
        const allChecked = $('.row-checkbox').length === $('.row-checkbox:checked').length;
        $('#selectAll').prop('checked', allChecked);
    });
}

function updateStats() {
    // Simulate real-time stats update
    // In production, fetch from API
    console.log('Stats updated');
}

// Modal Functions
function openAddAdminModal() {
    $('#addAdminModal').fadeIn(300);
}

function closeAddAdminModal() {
    $('#addAdminModal').fadeOut(300);
    clearAddAdminForm();
}

function clearAddAdminForm() {
    $('#adminName').val('');
    $('#adminEmail').val('');
    $('#adminPhone').val('');
    $('#adminRole').val('');
    $('#adminPassword').val('');
    $('#adminPasswordConfirm').val('');
}

function saveAdmin() {
    const name = $('#adminName').val();
    const email = $('#adminEmail').val();
    const phone = $('#adminPhone').val();
    const role = $('#adminRole').val();
    const password = $('#adminPassword').val();
    const passwordConfirm = $('#adminPasswordConfirm').val();

    // Validation
    if (!name || !email || !role || !password) {
        toastr.warning('Vui lòng điền đầy đủ thông tin bắt buộc');
        return;
    }

    if (password !== passwordConfirm) {
        toastr.error('Mật khẩu xác nhận không khớp');
        return;
    }

    if (password.length < 8) {
        toastr.error('Mật khẩu phải có ít nhất 8 ký tự');
        return;
    }

    // Email validation
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(email)) {
        toastr.error('Email không hợp lệ');
        return;
    }

    // Simulate API call
    $.ajax({
        url: '/AdminInfo/AddAdmin',
        method: 'POST',
        data: {
            name: name,
            email: email,
            phone: phone,
            role: role,
            password: password
        },
        success: function (response) {
            toastr.success('Thêm quản trị viên thành công!');
            closeAddAdminModal();
            location.reload(); // Reload to show new admin
        },
        error: function () {
            toastr.error('Có lỗi xảy ra. Vui lòng thử lại!');
        }
    });
}

function viewAdminDetail(adminId) {
    // Simulate loading admin details
    $('#viewAdminDetailModal').fadeIn(300);
    
    // In production, fetch from API
    console.log('Viewing admin:', adminId);
}

function closeViewDetailModal() {
    $('#viewAdminDetailModal').fadeOut(300);
}

function editAdmin(adminId) {
    // Redirect to edit page or open edit modal
    toastr.info('Chức năng đang phát triển');
    console.log('Editing admin:', adminId);
}

function viewActivityLog(adminId) {
    // Redirect to activity log page
    toastr.info('Chức năng đang phát triển');
    console.log('Viewing activity log for:', adminId);
}

function lockAdmin(adminId) {
    if (confirm('Bạn có chắc chắn muốn khóa tài khoản này?')) {
        $.ajax({
            url: '/AdminInfo/LockAdmin',
            method: 'POST',
            data: { adminId: adminId },
            success: function () {
                toastr.success('Đã khóa tài khoản');
                location.reload();
            },
            error: function () {
                toastr.error('Có lỗi xảy ra');
            }
        });
    }
}

function unlockAdmin(adminId) {
    if (confirm('Bạn có chắc chắn muốn mở khóa tài khoản này?')) {
        $.ajax({
            url: '/AdminInfo/UnlockAdmin',
            method: 'POST',
            data: { adminId: adminId },
            success: function () {
                toastr.success('Đã mở khóa tài khoản');
                location.reload();
            },
            error: function () {
                toastr.error('Có lỗi xảy ra');
            }
        });
    }
}

// System Functions
function exportSystemInfo() {
    toastr.info('Đang xuất báo cáo...');
    // Simulate export
    setTimeout(function () {
        toastr.success('Xuất báo cáo thành công!');
    }, 1500);
}

function backupSystem() {
    if (confirm('Bắt đầu sao lưu hệ thống?')) {
        toastr.info('Đang sao lưu hệ thống...');
        // Simulate backup
        setTimeout(function () {
            toastr.success('Sao lưu hoàn tất!');
        }, 3000);
    }
}

function clearCache() {
    if (confirm('Xóa tất cả cache?')) {
        toastr.info('Đang xóa cache...');
        setTimeout(function () {
            toastr.success('Đã xóa cache!');
        }, 1000);
    }
}

function viewLogs() {
    toastr.info('Chức năng đang phát triển');
}

function systemSettings() {
    window.location.href = '/AdminInfo/Settings';
}

function viewAllActivity() {
    window.location.href = '/AdminInfo/ActivityLog';
}
