// ============================================================
// Products Management JavaScript
// ============================================================

// Pagination variables
var currentPage = 1;
var pageSize = 12;
var totalFilteredRecords = 0;

// ============================================================
// SEARCH AND FILTER FUNCTIONS
// ============================================================

function searchProducts() {
    var keyword = $('#searchKeyword').val().toLowerCase().trim();
    var category = $('#filterCategory').val();
    var priceRange = $('#filterPriceRange').val();

    var cards = $('.product-card');
    var visibleCount = 0;

    cards.each(function() {
        var card = $(this);
        var show = true;

        // Keyword filter (search in product name)
        if (keyword) {
            var productName = card.find('.product-name').text().toLowerCase();
            if (productName.indexOf(keyword) === -1) {
                show = false;
            }
        }

        // Category filter
        if (show && category) {
            var productCategory = card.find('.product-category').text().trim();
            if (productCategory !== category) {
                show = false;
            }
        }

        // Price range filter
        if (show && priceRange) {
            var priceElement = card.find('.product-price');
            var priceValue = parseInt(priceElement.attr('data-price'));
            
            if (priceValue) {
                var rangeParts = priceRange.split('-');
                var minPrice = parseInt(rangeParts[0]);
                var maxPrice = parseInt(rangeParts[1]);
                
                if (priceValue < minPrice || priceValue > maxPrice) {
                    show = false;
                }
            }
        }

        if (show) {
            card.show();
            visibleCount++;
        } else {
            card.hide();
        }
    });

    totalFilteredRecords = visibleCount;
    currentPage = 1;
    updatePagination();
}

function clearFilters() {
    $('#searchKeyword').val('');
    $('#filterCategory').val('');
    $('#filterPriceRange').val('');
    
    // Show all cards
    $('.product-card').show();
    
    // Reset pagination
    totalFilteredRecords = $('.product-card').length;
    currentPage = 1;
    updatePagination();
}

// ============================================================
// EXPORT FUNCTIONS
// ============================================================

function exportProducts() {
    var cards = $('.product-card:visible');
    
    if (cards.length === 0) {
        alert('Không có dữ liệu để xuất');
        return;
    }

    // CSV header
    var csv = '\uFEFF'; // UTF-8 BOM for Vietnamese characters
    csv += 'Tên sản phẩm,Giá,Danh mục\n';

    // Add data rows
    cards.each(function() {
        var productName = $(this).find('.product-name').text().trim();
        var price = $(this).find('.product-price').text().trim();
        var category = $(this).find('.product-category').text().trim() || 'Chưa phân loại';

        // Escape CSV values
        function escapeCSV(val) {
            if (val.indexOf(',') > -1 || val.indexOf('"') > -1 || val.indexOf('\n') > -1) {
                return '"' + val.replace(/"/g, '""') + '"';
            }
            return val;
        }

        csv += escapeCSV(productName) + ',';
        csv += escapeCSV(price) + ',';
        csv += escapeCSV(category) + '\n';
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
    link.setAttribute('download', 'DanhSachSanPham_' + dateStr + '.csv');
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    alert('Đã xuất ' + cards.length + ' sản phẩm');
}

// ============================================================
// PAGINATION FUNCTIONS
// ============================================================

function initPagination() {
    totalFilteredRecords = $('.product-card:visible').length;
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
    var visibleCards = $('.product-card:visible');
    totalFilteredRecords = visibleCards.length;
    
    var totalPages = Math.ceil(totalFilteredRecords / pageSize);
    if (totalPages === 0) totalPages = 1;
    if (currentPage > totalPages) currentPage = totalPages;
    
    var startIndex = (currentPage - 1) * pageSize;
    var endIndex = Math.min(startIndex + pageSize, totalFilteredRecords);
    
    // Hide all cards first
    visibleCards.hide();
    
    // Show only current page cards
    visibleCards.slice(startIndex, endIndex).show();
    
    // Update pagination info
    if (totalFilteredRecords > 0) {
        $('#paginationInfo').text('Hiển thị ' + (startIndex + 1) + ' - ' + endIndex + ' của ' + totalFilteredRecords + ' sản phẩm');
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
    var checkedCount = $('.product-checkbox:checked').length;
    
    if (checkedCount > 0) {
        $('#selectedCount').text(checkedCount);
        $('#bulkActionsBar').fadeIn(200);
    } else {
        $('#bulkActionsBar').fadeOut(200);
    }
}

function bulkDeleteProducts() {
    var selectedCards = $('.product-checkbox:checked').closest('.product-card:visible');
    
    if (selectedCards.length === 0) {
        alert('Vui lòng chọn ít nhất một sản phẩm');
        return;
    }
    
    var productNames = [];
    selectedCards.each(function() {
        var productName = $(this).find('.product-name').text().trim();
        productNames.push(productName);
    });
    
    if (confirm('Bạn có chắc chắn muốn xóa ' + selectedCards.length + ' sản phẩm đã chọn?\n\n' + productNames.slice(0, 5).join('\n') + (productNames.length > 5 ? '\n...' : ''))) {
        // Remove selected cards from DOM
        selectedCards.fadeOut(300, function() {
            $(this).remove();
            
            // Update pagination after deletion
            totalFilteredRecords = $('.product-card:visible').length;
            updatePagination();
        });
        
        alert('Đã xóa ' + selectedCards.length + ' sản phẩm');
        
        // Uncheck all after action
        $('.product-checkbox').prop('checked', false);
        $('#selectAllCheckbox').prop('checked', false);
        updateBulkActionsBar();
    }
}

function bulkExportSelected() {
    var selectedCards = $('.product-checkbox:checked').closest('.product-card:visible');
    
    if (selectedCards.length === 0) {
        alert('Vui lòng chọn ít nhất một sản phẩm');
        return;
    }
    
    // CSV header
    var csv = '\uFEFF';
    csv += 'Tên sản phẩm,Giá,Danh mục\n';

    // Add selected products
    selectedCards.each(function() {
        var productName = $(this).find('.product-name').text().trim();
        var price = $(this).find('.product-price').text().trim();
        var category = $(this).find('.product-category').text().trim() || 'Chưa phân loại';

        function escapeCSV(val) {
            if (val.indexOf(',') > -1 || val.indexOf('"') > -1 || val.indexOf('\n') > -1) {
                return '"' + val.replace(/"/g, '""') + '"';
            }
            return val;
        }

        csv += escapeCSV(productName) + ',';
        csv += escapeCSV(price) + ',';
        csv += escapeCSV(category) + '\n';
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
    link.setAttribute('download', 'SanPhamDaChon_' + dateStr + '.csv');
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    alert('Đã xuất ' + selectedCards.length + ' sản phẩm đã chọn');
}

// ============================================================
// INDIVIDUAL ACTION FUNCTIONS
// ============================================================

function editProduct(id) {
    // Find the product card
    var card = $('.product-card[data-id="' + id + '"]');
    
    if (card.length === 0) {
        alert('Không tìm thấy sản phẩm');
        return;
    }

    // Get product data from the card
    var productName = card.find('.product-name').text().trim();
    var priceText = card.find('.product-price').attr('data-price');
    var price = priceText ? parseInt(priceText) : 0;
    var category = card.find('.product-category').text().trim();
    var hasBadge = card.find('.product-badge:contains("NEW")').length > 0;

    // Populate the edit form
    $('#editProductId').val(id);
    $('#editProductName').val(productName);
    $('#editProductPrice').val(price);
    $('#editProductCategory').val(category);
    $('#editProductBadge').prop('checked', hasBadge);

    // Show the modal
    $('#editProductModal').fadeIn(300);
}

function closeEditModal() {
    $('#editProductModal').fadeOut(300);
    $('#editProductForm')[0].reset();
}

function saveProductChanges() {
    var id = $('#editProductId').val();
    var newName = $('#editProductName').val().trim();
    var newPrice = parseInt($('#editProductPrice').val());
    var newCategory = $('#editProductCategory').val();
    var hasBadge = $('#editProductBadge').is(':checked');

    if (!newName) {
        alert('Vui lòng nhập tên sản phẩm');
        return;
    }

    if (!newPrice || newPrice <= 0) {
        alert('Vui lòng nhập giá hợp lệ');
        return;
    }

    // Find the product card
    var card = $('.product-card[data-id="' + id + '"]');
    
    if (card.length === 0) {
        alert('Không tìm thấy sản phẩm');
        return;
    }

    // Update the card with new data
    card.find('.product-name').text(newName);
    
    // Format price with thousands separator
    var formattedPrice = newPrice.toLocaleString('vi-VN') + ' đ';
    card.find('.product-price').attr('data-price', newPrice).text(formattedPrice);
    
    if (newCategory) {
        card.find('.product-category').text(newCategory);
    } else {
        card.find('.product-category').text('Chưa phân loại');
    }

    // Handle badge
    var badgeContainer = card.find('.product-card-header');
    badgeContainer.find('.product-badge:contains("NEW")').remove();
    
    if (hasBadge) {
        var existingBadge = badgeContainer.find('.product-badge');
        if (existingBadge.length === 0) {
            badgeContainer.append('<span class="product-badge" data-category="' + newCategory + '">NEW</span>');
        }
    }

    // In production, make AJAX call here
    // $.ajax({
    //     url: '/Products/Update',
    //     method: 'POST',
    //     data: { id: id, name: newName, price: newPrice, category: newCategory },
    //     success: function(response) {
    //         alert('Đã cập nhật sản phẩm thành công');
    //         closeEditModal();
    //     },
    //     error: function() {
    //         alert('Có lỗi xảy ra khi cập nhật sản phẩm');
    //     }
    // });

    alert('Đã cập nhật sản phẩm thành công');
    closeEditModal();
    
    // Refresh search to reflect changes
    searchProducts();
}

function deleteProduct(id) {
    // Find the product card by ID
    var card = $('.product-card[data-id="' + id + '"]');
    
    if (card.length === 0) {
        alert('Không tìm thấy sản phẩm');
        return;
    }

    var productName = card.find('.product-name').text().trim();
    
    if (confirm('Bạn có chắc chắn muốn xóa sản phẩm "' + productName + '"?')) {
        // Fade out and remove the card
        card.fadeOut(300, function() {
            $(this).remove();
            
            // Update pagination after deletion
            totalFilteredRecords = $('.product-card:visible').length;
            updatePagination();
            
            // Update bulk actions bar if checkbox was checked
            updateBulkActionsBar();
        });
        
        // In production, make AJAX call here
        // $.ajax({
        //     url: '/Products/Delete/' + id,
        //     method: 'POST',
        //     success: function(response) {
        //         alert('Đã xóa sản phẩm thành công');
        //     },
        //     error: function() {
        //         alert('Có lỗi xảy ra khi xóa sản phẩm');
        //     }
        // });

        setTimeout(function() {
            alert('Đã xóa sản phẩm "' + productName + '" thành công');
        }, 350);
    }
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
        $('.product-card:visible').find('.product-checkbox').prop('checked', isChecked);
        updateBulkActionsBar();
    });
    
    // Individual checkbox handler
    $(document).on('change', '.product-checkbox', function() {
        updateBulkActionsBar();
        
        // Update select all checkbox
        var totalVisible = $('.product-card:visible').length;
        var totalChecked = $('.product-card:visible').find('.product-checkbox:checked').length;
        $('#selectAllCheckbox').prop('checked', totalVisible > 0 && totalVisible === totalChecked);
    });

    // Edit product form submit handler
    $('#editProductForm').on('submit', function(e) {
        e.preventDefault();
        saveProductChanges();
    });

    // Close modal on overlay click
    $('#editProductModal').on('click', function(e) {
        if (e.target === this) {
            closeEditModal();
        }
    });

    // Close modal on Escape key
    $(document).on('keydown', function(e) {
        if (e.key === 'Escape' && $('#editProductModal').is(':visible')) {
            closeEditModal();
        }
    });
});
