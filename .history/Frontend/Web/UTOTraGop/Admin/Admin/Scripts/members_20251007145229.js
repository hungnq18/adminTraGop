/**
 * Members Management - Frontend Functions
 * This file contains all frontend logic for the Members page
 * TODO: Connect to backend API endpoints when ready
 */

// ============================================
// Configuration & Constants
// ============================================
const API_BASE_URL = '/api/members'; // TODO: Update with actual API endpoint
const ITEMS_PER_PAGE = 10;

// Current state
let currentPage = 1;
let currentFilters = {
    keyword: '',
    role: '',
    status: ''
};

// ============================================
// Document Ready
// ============================================
$(document).ready(function() {
    console.log('✅ Members.js loaded successfully!');
    initializeEventHandlers();
    loadMembers();
});

// ============================================
// Event Handlers Initialization
// ============================================
function initializeEventHandlers() {
    // Select all checkbox
    $('#selectAll').on('change', function() {
        $('.row-checkbox').prop('checked', this.checked);
        updateBulkActionButtons();
    });

    // Individual checkbox
    $('.row-checkbox').on('change', function() {
        updateSelectAllCheckbox();
        updateBulkActionButtons();
    });

    // Pagination
    $('.page-btn').on('click', function() {
        $('.page-btn').removeClass('page-active');
        $(this).addClass('page-active');
        currentPage = parseInt($(this).text());
        loadMembers();
    });

    // Action dropdown toggle
    $('.btn-action-toggle').on('click', function(e) {
        e.stopPropagation();
        e.preventDefault();
        
        var menu = $(this).siblings('.action-menu');
        
        // Close all other dropdowns
        $('.action-menu').not(menu).removeClass('show');
        
        // Toggle current dropdown
        menu.toggleClass('show');
    });

    // Close dropdown when clicking outside
    $(document).on('click', function() {
        $('.action-menu').removeClass('show');
    });

    // Prevent closing when clicking inside the menu
    $('.action-menu').on('click', function(e) {
        e.stopPropagation();
    });

    // Close modals when clicking outside
    $('#createAccountModal').on('click', function(e) {
        if ($(e.target).hasClass('modal-overlay')) {
            closeCreateModal();
        }
    });

    $('#memberDetailModal').on('click', function(e) {
        if ($(e.target).hasClass('modal-overlay')) {
            closeMemberDetailModal();
        }
    });

    // Form validation on input
    $('#email').on('blur', validateEmail);
    $('#phoneNumber').on('blur', validatePhoneNumber);
}

// ============================================
// Data Loading Functions
// ============================================
/**
 * Load members list from server
 * TODO: Replace with actual API call
 */
function loadMembers() {
    showLoading();
    
    // TODO: Replace with actual AJAX call
    // Example:
    /*
    $.ajax({
        url: API_BASE_URL + '/list',
        method: 'GET',
        data: {
            page: currentPage,
            pageSize: ITEMS_PER_PAGE,
            keyword: currentFilters.keyword,
            role: currentFilters.role,
            status: currentFilters.status
        },
        success: function(response) {
            renderMembersTable(response.data);
            renderPagination(response.totalPages);
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể tải danh sách thành viên: ' + error);
            hideLoading();
        }
    });
    */
    
    // Simulate API call
    setTimeout(function() {
        console.log('Loading members with filters:', currentFilters, 'Page:', currentPage);
        hideLoading();
    }, 500);
}

/**
 * Render members table with data
 * @param {Array} members - Array of member objects
 */
function renderMembersTable(members) {
    const tbody = $('.tragop-data-table tbody');
    tbody.empty();
    
    members.forEach(function(member) {
        const statusBadgeClass = member.isActive ? 'badge-approved' : 'badge-rejected';
        const statusText = member.isActive ? 'Đang hoạt động' : 'Đã khóa';
        const actionText = member.isActive ? 'Khóa tài khoản' : 'Mở khóa';
        const actionFunction = member.isActive ? 'lockMember' : 'unlockMember';
        
        const row = `
            <tr data-member-id="${member.id}">
                <td><input type="checkbox" class="row-checkbox" /></td>
                <td>${formatDateTime(member.createdDate)}</td>
                <td>${member.id}</td>
                <td>${escapeHtml(member.fullName)}</td>
                <td>${escapeHtml(member.email)}</td>
                <td>${formatPhoneNumber(member.phoneNumber)}</td>
                <td>${escapeHtml(member.role)}</td>
                <td><span class="badge ${statusBadgeClass}">${statusText}</span></td>
                <td class="text-right">${formatCurrency(member.income)}</td>
                <td>
                    <div class="action-dropdown">
                        <button type="button" class="btn-action-toggle">Hành động <i class="fas fa-chevron-down"></i></button>
                        <div class="action-menu">
                            <a href="javascript:void(0);" onclick="viewMemberDetail('${member.id}')">Xem chi tiết</a>
                            <a href="javascript:void(0);" onclick="${actionFunction}('${member.id}', this)">${actionText}</a>
                        </div>
                    </div>
                </td>
            </tr>
        `;
        tbody.append(row);
    });
    
    // Re-bind event handlers for dynamically added elements
    $('.row-checkbox').on('change', function() {
        updateSelectAllCheckbox();
        updateBulkActionButtons();
    });
}

/**
 * Render pagination buttons
 * @param {number} totalPages - Total number of pages
 */
function renderPagination(totalPages) {
    const paginationWrapper = $('.pagination-wrapper');
    paginationWrapper.empty();
    
    for (let i = 1; i <= totalPages; i++) {
        const activeClass = i === currentPage ? 'page-active' : '';
        paginationWrapper.append(`<button class="page-btn ${activeClass}">${i}</button>`);
    }
    
    // Re-bind pagination click handlers
    $('.page-btn').on('click', function() {
        $('.page-btn').removeClass('page-active');
        $(this).addClass('page-active');
        currentPage = parseInt($(this).text());
        loadMembers();
    });
}

// ============================================
// Search & Filter Functions
// ============================================
/**
 * Apply search filters
 */
function searchMembers() {
    currentFilters.keyword = $('#filterKeyword').val().trim();
    currentFilters.role = $('#filterRole').val();
    currentFilters.status = $('#filterStatus').val();
    
    currentPage = 1; // Reset to first page
    loadMembers();
}

/**
 * Clear all filters and reload
 */
function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterRole').val('');
    $('#filterStatus').val('');
    
    currentFilters = {
        keyword: '',
        role: '',
        status: ''
    };
    
    currentPage = 1;
    loadMembers();
}

// ============================================
// Create Office Account Functions
// ============================================
/**
 * Open create account modal
 */
function openCreateModal() {
    $('#createAccountModal').fadeIn(300);
    $('#officeName').focus();
}

/**
 * Close create account modal
 */
function closeCreateModal() {
    $('#createAccountModal').fadeOut(300);
    clearCreateForm();
}

/**
 * Clear create account form
 */
function clearCreateForm() {
    $('#officeName').val('');
    $('#region').val('');
    $('#phoneNumber').val('');
    $('#address').val('');
    $('#email').val('');
    $('#password').val('');
    $('#note').val('');
    
    // Clear validation errors
    $('.form-group').removeClass('has-error');
    $('.error-message').remove();
}

/**
 * Validate and create office account
 */
function createOfficeAccount() {
    // Get form values
    const formData = {
        officeName: $('#officeName').val().trim(),
        region: $('#region').val(),
        phoneNumber: $('#phoneNumber').val().trim(),
        address: $('#address').val().trim(),
        email: $('#email').val().trim(),
        password: $('#password').val(),
        note: $('#note').val().trim()
    };
    
    // Validate required fields
    if (!validateCreateForm(formData)) {
        return;
    }
    
    // Show loading state
    const submitBtn = $('.modal-footer .btn-primary');
    const originalText = submitBtn.text();
    submitBtn.prop('disabled', true).text('Đang tạo...');
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/create',
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(formData),
        success: function(response) {
            showSuccess('Đã tạo tài khoản văn phòng thành công!');
            closeCreateModal();
            loadMembers(); // Reload the list
            submitBtn.prop('disabled', false).text(originalText);
        },
        error: function(xhr, status, error) {
            showError('Không thể tạo tài khoản: ' + (xhr.responseJSON?.message || error));
            submitBtn.prop('disabled', false).text(originalText);
        }
    });
    */
    
    // Simulate API call
    setTimeout(function() {
        console.log('Creating office account:', formData);
        showSuccess('Đã tạo tài khoản văn phòng thành công!');
        closeCreateModal();
        loadMembers();
        submitBtn.prop('disabled', false).text(originalText);
    }, 1000);
}

/**
 * Validate create form
 * @param {Object} formData - Form data object
 * @returns {boolean} - True if valid
 */
function validateCreateForm(formData) {
    let isValid = true;
    
    // Clear previous errors
    $('.form-group').removeClass('has-error');
    $('.error-message').remove();
    
    // Validate office name
    if (!formData.officeName) {
        showFieldError('#officeName', 'Vui lòng nhập tên văn phòng');
        isValid = false;
    }
    
    // Validate region
    if (!formData.region) {
        showFieldError('#region', 'Vui lòng chọn khu vực');
        isValid = false;
    }
    
    // Validate phone number
    if (!formData.phoneNumber) {
        showFieldError('#phoneNumber', 'Vui lòng nhập số điện thoại');
        isValid = false;
    } else if (!isValidPhoneNumber(formData.phoneNumber)) {
        showFieldError('#phoneNumber', 'Số điện thoại không hợp lệ');
        isValid = false;
    }
    
    // Validate email
    if (!formData.email) {
        showFieldError('#email', 'Vui lòng nhập email');
        isValid = false;
    } else if (!isValidEmail(formData.email)) {
        showFieldError('#email', 'Email không hợp lệ');
        isValid = false;
    }
    
    // Validate password
    if (!formData.password) {
        showFieldError('#password', 'Vui lòng nhập mật khẩu');
        isValid = false;
    } else if (formData.password.length < 6) {
        showFieldError('#password', 'Mật khẩu phải có ít nhất 6 ký tự');
        isValid = false;
    }
    
    return isValid;
}

// ============================================
// Member Detail Functions
// ============================================
/**
 * View member detail
 * @param {string} memberId - Member ID
 */
function viewMemberDetail(memberId) {
    showLoading();
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + memberId,
        method: 'GET',
        success: function(member) {
            displayMemberDetail(member);
            $('#memberDetailModal').fadeIn(300);
            hideLoading();
        },
        error: function(xhr, status, error) {
            showError('Không thể tải thông tin thành viên: ' + error);
            hideLoading();
        }
    });
    */
    
    // Simulate API call with dummy data
    setTimeout(function() {
        const dummyMember = {
            id: memberId,
            fullName: 'Nguyễn Văn A',
            email: 'nguyenvana@example.com',
            phoneNumber: '0123456789',
            lastLogin: null,
            status: 'Hoạt động',
            createdDate: new Date().toISOString()
        };
        
        displayMemberDetail(dummyMember);
        $('#memberDetailModal').fadeIn(300);
        hideLoading();
    }, 500);
}

/**
 * Display member detail in modal
 * @param {Object} member - Member object
 */
function displayMemberDetail(member) {
    $('#detailName').text(member.fullName || 'N/A');
    $('#detailEmail').text(member.email || 'N/A');
    $('#detailPhone').text(formatPhoneNumber(member.phoneNumber) || 'N/A');
    $('#detailLastLogin').text(member.lastLogin ? formatDateTime(member.lastLogin) : 'Không có');
    $('#detailStatus').text(member.status || 'N/A');
    $('#detailCreatedDate').text(member.createdDate ? formatDate(member.createdDate) : 'N/A');
}

/**
 * Close member detail modal
 */
function closeMemberDetailModal() {
    $('#memberDetailModal').fadeOut(300);
}

// ============================================
// Member Actions (Lock/Unlock)
// ============================================
/**
 * Lock member account
 * @param {string} memberId - Member ID
 * @param {HTMLElement} element - Button element that was clicked
 */
function lockMember(memberId, element) {
    if (!confirm('Bạn có chắc chắn muốn khóa tài khoản này?')) {
        return;
    }
    
    const $button = $(element);
    const $row = $button.closest('tr');
    const originalText = $button.text();
    
    // Show loading state
    $button.text('Đang xử lý...');
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + memberId + '/lock',
        method: 'POST',
        success: function(response) {
            updateMemberStatus($row, false);
            showSuccess('Đã khóa tài khoản thành công');
        },
        error: function(xhr, status, error) {
            showError('Không thể khóa tài khoản: ' + error);
            $button.text(originalText);
        }
    });
    */
    
    // Simulate API call
    setTimeout(function() {
        updateMemberStatus($row, false);
        showSuccess('Đã khóa tài khoản thành công');
        console.log('Locked member:', memberId);
    }, 500);
}

/**
 * Unlock member account
 * @param {string} memberId - Member ID
 * @param {HTMLElement} element - Button element that was clicked
 */
function unlockMember(memberId, element) {
    if (!confirm('Bạn có chắc chắn muốn mở khóa tài khoản này?')) {
        return;
    }
    
    const $button = $(element);
    const $row = $button.closest('tr');
    const originalText = $button.text();
    
    // Show loading state
    $button.text('Đang xử lý...');
    
    // TODO: Replace with actual API call
    /*
    $.ajax({
        url: API_BASE_URL + '/' + memberId + '/unlock',
        method: 'POST',
        success: function(response) {
            updateMemberStatus($row, true);
            showSuccess('Đã mở khóa tài khoản thành công');
        },
        error: function(xhr, status, error) {
            showError('Không thể mở khóa tài khoản: ' + error);
            $button.text(originalText);
        }
    });
    */
    
    // Simulate API call
    setTimeout(function() {
        updateMemberStatus($row, true);
        showSuccess('Đã mở khóa tài khoản thành công');
        console.log('Unlocked member:', memberId);
    }, 500);
}

/**
 * Update member status in the UI
 * @param {jQuery} $row - Table row element
 * @param {boolean} isActive - Whether the member is active
 */
function updateMemberStatus($row, isActive) {
    const $statusBadge = $row.find('.badge');
    const $actionLink = $row.find('.action-menu a:last');
    
    if (isActive) {
        // Update to active status
        $statusBadge.removeClass('badge-rejected').addClass('badge-approved');
        $statusBadge.text('Đang hoạt động');
        
        // Update action button
        const memberId = $row.data('member-id');
        $actionLink.attr('onclick', `lockMember('${memberId}', this)`);
        $actionLink.text('Khóa tài khoản');
    } else {
        // Update to locked status
        $statusBadge.removeClass('badge-approved').addClass('badge-rejected');
        $statusBadge.text('Đã khóa');
        
        // Update action button
        const memberId = $row.data('member-id');
        $actionLink.attr('onclick', `unlockMember('${memberId}', this)`);
        $actionLink.text('Mở khóa');
    }
}

// ============================================
// Bulk Actions
// ============================================
/**
 * Update bulk action buttons state
 */
function updateBulkActionButtons() {
    const selectedCount = $('.row-checkbox:checked').length;
    // TODO: Show/hide bulk action buttons based on selection
    console.log('Selected members:', selectedCount);
}

/**
 * Update select all checkbox state
 */
function updateSelectAllCheckbox() {
    const totalCheckboxes = $('.row-checkbox').length;
    const checkedCheckboxes = $('.row-checkbox:checked').length;
    
    $('#selectAll').prop('checked', totalCheckboxes > 0 && totalCheckboxes === checkedCheckboxes);
}

// ============================================
// Validation Functions
// ============================================
/**
 * Validate email format
 */
function validateEmail() {
    const email = $('#email').val().trim();
    if (email && !isValidEmail(email)) {
        showFieldError('#email', 'Email không hợp lệ');
    } else {
        clearFieldError('#email');
    }
}

/**
 * Validate phone number format
 */
function validatePhoneNumber() {
    const phone = $('#phoneNumber').val().trim();
    if (phone && !isValidPhoneNumber(phone)) {
        showFieldError('#phoneNumber', 'Số điện thoại không hợp lệ');
    } else {
        clearFieldError('#phoneNumber');
    }
}

/**
 * Check if email is valid
 * @param {string} email - Email address
 * @returns {boolean}
 */
function isValidEmail(email) {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
}

/**
 * Check if phone number is valid (Vietnamese format)
 * @param {string} phone - Phone number
 * @returns {boolean}
 */
function isValidPhoneNumber(phone) {
    const phoneRegex = /^(0|\+84)[0-9]{9,10}$/;
    return phoneRegex.test(phone.replace(/\s/g, ''));
}

/**
 * Show field validation error
 * @param {string} fieldSelector - CSS selector for the field
 * @param {string} message - Error message
 */
function showFieldError(fieldSelector, message) {
    const $field = $(fieldSelector);
    const $formGroup = $field.closest('.form-group');
    
    $formGroup.addClass('has-error');
    
    // Remove existing error message
    $formGroup.find('.error-message').remove();
    
    // Add new error message
    $field.after(`<span class="error-message" style="color: #dc3545; font-size: 12px; margin-top: 4px; display: block;">${message}</span>`);
}

/**
 * Clear field validation error
 * @param {string} fieldSelector - CSS selector for the field
 */
function clearFieldError(fieldSelector) {
    const $field = $(fieldSelector);
    const $formGroup = $field.closest('.form-group');
    
    $formGroup.removeClass('has-error');
    $formGroup.find('.error-message').remove();
}

// ============================================
// UI Helper Functions
// ============================================
/**
 * Show loading overlay
 */
function showLoading() {
    if ($('#loadingOverlay').length === 0) {
        $('body').append(`
            <div id="loadingOverlay" style="
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: rgba(0,0,0,0.5);
                display: flex;
                justify-content: center;
                align-items: center;
                z-index: 9999;
            ">
                <div style="
                    background: white;
                    padding: 20px 40px;
                    border-radius: 8px;
                    text-align: center;
                ">
                    <i class="fas fa-spinner fa-spin" style="font-size: 24px; color: #28a745;"></i>
                    <div style="margin-top: 10px; font-weight: 500;">Đang xử lý...</div>
                </div>
            </div>
        `);
    }
}

/**
 * Hide loading overlay
 */
function hideLoading() {
    $('#loadingOverlay').fadeOut(300, function() {
        $(this).remove();
    });
}

/**
 * Show success message
 * @param {string} message - Success message
 */
function showSuccess(message) {
    showToast(message, 'success');
}

/**
 * Show error message
 * @param {string} message - Error message
 */
function showError(message) {
    showToast(message, 'error');
}

/**
 * Show toast notification
 * @param {string} message - Message to display
 * @param {string} type - 'success' or 'error'
 */
function showToast(message, type) {
    const bgColor = type === 'success' ? '#28a745' : '#dc3545';
    const icon = type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle';
    
    const $toast = $(`
        <div class="toast-notification" style="
            position: fixed;
            top: 20px;
            right: 20px;
            background: ${bgColor};
            color: white;
            padding: 15px 20px;
            border-radius: 4px;
            box-shadow: 0 4px 8px rgba(0,0,0,0.2);
            display: flex;
            align-items: center;
            gap: 10px;
            z-index: 10000;
            animation: slideInRight 0.3s ease;
        ">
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
/**
 * Format datetime string
 * @param {string} dateString - ISO date string
 * @returns {string} Formatted datetime
 */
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

/**
 * Format date string
 * @param {string} dateString - ISO date string
 * @returns {string} Formatted date
 */
function formatDate(dateString) {
    if (!dateString) return 'N/A';
    const date = new Date(dateString);
    const day = String(date.getDate()).padStart(2, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const year = date.getFullYear();
    return `${day}/${month}/${year}`;
}

/**
 * Format phone number
 * @param {string} phone - Phone number
 * @returns {string} Formatted phone number
 */
function formatPhoneNumber(phone) {
    if (!phone) return 'N/A';
    // Format as: 0123 456 789
    return phone.replace(/(\d{4})(\d{3})(\d{3})/, '$1 $2 $3');
}

/**
 * Format currency
 * @param {number} amount - Amount to format
 * @returns {string} Formatted currency
 */
function formatCurrency(amount) {
    if (amount === null || amount === undefined) return '0.00';
    return amount.toFixed(2).replace(/\d(?=(\d{3})+\.)/g, '$&,');
}

/**
 * Escape HTML to prevent XSS
 * @param {string} text - Text to escape
 * @returns {string} Escaped text
 */
function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// ============================================
// New Features - Search, Filter, Pagination, Export, Bulk Actions
// ============================================

/**
 * Search and filter members
 */
function searchMembers() {
    console.log('🔍 Searching members...');
    
    const keyword = $('#filterKeyword').val().trim().toLowerCase();
    const fromDate = $('#filterFromDate').val();
    const toDate = $('#filterToDate').val();
    const roleFilter = $('#filterRole').val();
    const statusFilter = $('#filterStatus').val();
    
    let visibleCount = 0;
    const rows = $('#membersTableBody tr');
    
    rows.each(function() {
        const row = $(this);
        let shouldShow = true;
        
        // Keyword filter (search in ID, name, email, phone)
        if (keyword) {
            const id = row.find('td:eq(2)').text().toLowerCase();
            const name = row.find('td:eq(3)').text().toLowerCase();
            const email = row.find('td:eq(4)').text().toLowerCase();
            const phone = row.find('td:eq(5)').text().toLowerCase();
            const searchText = id + ' ' + name + ' ' + email + ' ' + phone;
            
            if (searchText.indexOf(keyword) === -1) {
                shouldShow = false;
            }
        }
        
        // Date filter - registration date (format: "DD/MM/YYYY HH:mm")
        if (shouldShow && (fromDate || toDate)) {
            const dateText = row.find('td:eq(1)').text().trim();
            if (dateText) {
                try {
                    const parts = dateText.split(' ')[0].split('/');
                    if (parts.length === 3) {
                        const day = parseInt(parts[0]);
                        const month = parseInt(parts[1]) - 1;
                        const year = parseInt(parts[2]);
                        const rowDate = new Date(year, month, day);
                        
                        if (fromDate) {
                            const fromDateObj = new Date(fromDate);
                            if (rowDate < fromDateObj) {
                                shouldShow = false;
                            }
                        }
                        
                        if (toDate) {
                            const toDateObj = new Date(toDate);
                            toDateObj.setHours(23, 59, 59, 999);
                            if (rowDate > toDateObj) {
                                shouldShow = false;
                            }
                        }
                    }
                } catch (e) {
                    console.error('Error parsing date:', dateText, e);
                }
            }
        }
        
        // Role filter
        if (shouldShow && roleFilter) {
            const roleText = row.find('td:eq(6)').text().trim();
            if (roleText !== roleFilter) {
                shouldShow = false;
            }
        }
        
        // Status filter
        if (shouldShow && statusFilter) {
            const statusText = row.find('.badge').text().trim();
            if (statusText !== statusFilter) {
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
    
    showSuccess('Tìm thấy ' + visibleCount + ' thành viên');
    console.log('📊 Showing', visibleCount, 'of', rows.length, 'rows');
    
    // Update pagination
    currentPageNum = 1;
    updatePagination();
}

/**
 * Clear all filters
 */
function clearFilters() {
    $('#filterKeyword').val('');
    $('#filterFromDate').val('2020-01-01');
    $('#filterToDate').val('');
    $('#filterRole').val('');
    $('#filterStatus').val('');
    
    // Show all rows
    $('#membersTableBody tr').show();
    
    const totalRows = $('#membersTableBody tr').length;
    console.log('🗑️ Filters cleared - showing all', totalRows, 'rows');
    showSuccess('Đã xóa bộ lọc và hiển thị tất cả ' + totalRows + ' thành viên');
    
    // Update pagination
    currentPageNum = 1;
    updatePagination();
}

/**
 * Export members to CSV
 */
function exportMembers() {
    showLoading();
    
    setTimeout(function() {
        const visibleRows = $('#membersTableBody tr:visible');
        
        if (visibleRows.length === 0) {
            hideLoading();
            showError('Không có dữ liệu để xuất!');
            return;
        }
        
        // Build CSV content
        let csvContent = '\uFEFF'; // BOM for UTF-8
        
        // Header row
        csvContent += 'Ngày đăng ký,ID,Họ và tên,Email,Số điện thoại,Vai trò,Trạng thái,Thu nhập\n';
        
        // Data rows
        visibleRows.each(function() {
            const row = $(this);
            const date = row.find('td:eq(1)').text().trim();
            const id = row.find('td:eq(2)').text().trim();
            const name = row.find('td:eq(3)').text().trim();
            const email = row.find('td:eq(4)').text().trim();
            const phone = row.find('td:eq(5)').text().trim();
            const role = row.find('td:eq(6)').text().trim();
            const status = row.find('.badge').text().trim();
            const income = row.find('td:eq(8)').text().trim();
            
            csvContent += `"${date}","${id}","${name}","${email}","${phone}","${role}","${status}","${income}"\n`;
        });
        
        // Create download link
        const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement('a');
        const url = URL.createObjectURL(blob);
        
        const fileName = `DanhSachThanhVien_${new Date().toISOString().split('T')[0]}.csv`;
        link.setAttribute('href', url);
        link.setAttribute('download', fileName);
        link.style.visibility = 'hidden';
        
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        
        hideLoading();
        showSuccess(`Đã xuất ${visibleRows.length} thành viên ra file ${fileName}`);
        console.log('📊 Exported', visibleRows.length, 'members to CSV');
    }, 500);
}

// ============================================
// Pagination Functions
// ============================================
let currentPageNum = 1;
let rowsPerPage = 10;

function initPagination() {
    updatePagination();
}

function updatePagination() {
    const visibleRows = $('#membersTableBody tr:visible').toArray();
    const totalRows = visibleRows.length;
    const totalPages = Math.ceil(totalRows / rowsPerPage);
    
    const startIndex = (currentPageNum - 1) * rowsPerPage + 1;
    const endIndex = Math.min(currentPageNum * rowsPerPage, totalRows);
    
    $('#currentPageStart').text(totalRows > 0 ? startIndex : 0);
    $('#currentPageEnd').text(endIndex);
    $('#totalRecords').text(totalRows);
    
    $(visibleRows).hide();
    
    for (let i = (currentPageNum - 1) * rowsPerPage; i < Math.min(currentPageNum * rowsPerPage, totalRows); i++) {
        $(visibleRows[i]).show();
    }
    
    renderPageNumbers(totalPages);
    
    $('#btnPrevPage').prop('disabled', currentPageNum === 1);
    $('#btnNextPage').prop('disabled', currentPageNum >= totalPages || totalPages === 0);
    
    console.log('📄 Pagination: Page', currentPageNum, 'of', totalPages);
}

function renderPageNumbers(totalPages) {
    const $container = $('#pageNumbers');
    $container.empty();
    
    if (totalPages <= 1) return;
    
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

function goToPage(pageNum) {
    currentPageNum = pageNum;
    updatePagination();
}

function goToPrevPage() {
    if (currentPageNum > 1) {
        currentPageNum--;
        updatePagination();
    }
}

function goToNextPage() {
    const visibleRows = $('#membersTableBody tr:visible').length;
    const totalPages = Math.ceil(visibleRows / rowsPerPage);
    
    if (currentPageNum < totalPages) {
        currentPageNum++;
        updatePagination();
    }
}

function changePageSize() {
    rowsPerPage = parseInt($('#pageSize').val());
    currentPageNum = 1;
    updatePagination();
    console.log('📊 Changed page size to', rowsPerPage);
}

// ============================================
// Bulk Actions Functions
// ============================================
function toggleSelectAll() {
    const isChecked = $('#selectAllCheckbox').is(':checked');
    $('.row-checkbox:visible').prop('checked', isChecked);
    updateBulkActions();
}

function updateBulkActions() {
    const selectedCount = $('.row-checkbox:checked').length;
    $('#selectedCount').text(selectedCount);
    
    if (selectedCount > 0) {
        $('#bulkActionsBar').slideDown();
    } else {
        $('#bulkActionsBar').slideUp();
    }
}

function clearSelection() {
    $('.row-checkbox').prop('checked', false);
    $('#selectAllCheckbox').prop('checked', false);
    updateBulkActions();
}

function bulkLockMembers() {
    const $selectedRows = $('.row-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất 1 thành viên!');
        return;
    }
    
    if (!confirm(`🔒 Xác nhận KHÓA ${count} tài khoản đã chọn?`)) {
        return;
    }
    
    showLoading();
    
    setTimeout(function() {
        let processedCount = 0;
        
        $selectedRows.each(function() {
            const row = $(this);
            const badge = row.find('.badge');
            
            // Update status badge
            badge.removeClass('badge-approved').addClass('badge-rejected').text('Đã khóa');
            
            // Update action menu
            const actionMenu = row.find('.action-menu');
            actionMenu.html(`
                <a href="javascript:void(0);" onclick="viewMemberDetail('${row.find('td:eq(2)').text()}')">Xem chi tiết</a>
                <a href="javascript:void(0);" onclick="unlockMember('${row.find('td:eq(2)').text()}', this)">Mở khóa</a>
            `);
            
            row.find('.row-checkbox').prop('checked', false);
            processedCount++;
        });
        
        hideLoading();
        clearSelection();
        showSuccess(`🔒 Đã khóa ${processedCount} tài khoản!`);
        console.log('🔒 Bulk locked', processedCount, 'members');
    }, 1000);
}

function bulkUnlockMembers() {
    const $selectedRows = $('.row-checkbox:checked').closest('tr');
    const count = $selectedRows.length;
    
    if (count === 0) {
        showError('Vui lòng chọn ít nhất 1 thành viên!');
        return;
    }
    
    if (!confirm(`🔓 Xác nhận MỞ KHÓA ${count} tài khoản đã chọn?`)) {
        return;
    }
    
    showLoading();
    
    setTimeout(function() {
        let processedCount = 0;
        
        $selectedRows.each(function() {
            const row = $(this);
            const badge = row.find('.badge');
            
            // Update status badge
            badge.removeClass('badge-rejected').addClass('badge-approved').text('Đang hoạt động');
            
            // Update action menu
            const actionMenu = row.find('.action-menu');
            actionMenu.html(`
                <a href="javascript:void(0);" onclick="viewMemberDetail('${row.find('td:eq(2)').text()}')">Xem chi tiết</a>
                <a href="javascript:void(0);" onclick="lockMember('${row.find('td:eq(2)').text()}', this)">Khóa tài khoản</a>
            `);
            
            row.find('.row-checkbox').prop('checked', false);
            processedCount++;
        });
        
        hideLoading();
        clearSelection();
        showSuccess(`🔓 Đã mở khóa ${processedCount} tài khoản!`);
        console.log('🔓 Bulk unlocked', processedCount, 'members');
    }, 1000);
}

// Initialize pagination on load
$(document).ready(function() {
    setTimeout(initPagination, 100);
    
    // Add event listener for checkboxes
    $(document).on('change', '.row-checkbox', updateBulkActions);
});

