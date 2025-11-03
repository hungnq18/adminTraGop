/**
 * Cart Page - JavaScript Enhancement
 */

const CartPage = (() => {
    let currentCartType = 'tragop';

    // ═══════════════════════════════════════════════════════════════
    // UPDATE QUANTITY
    // ═══════════════════════════════════════════════════════════════
    window.updateQuantity = async function(productId, quantity, cartType) {
        if (quantity < 1) {
            showError('Số lượng phải lớn hơn 0');
            return;
        }

        try {
            showLoading();

            const response = await fetch('/Cart/UpdateQuantity', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                },
                body: `productId=${productId}&quantity=${quantity}&cartType=${encodeURIComponent(cartType)}`
            });

            const data = await response.json();

            if (data.success) {
                showSuccess('Đã cập nhật số lượng');
                
                // Trigger header cart update
                if (window.updateHeaderCart) {
                    window.updateHeaderCart();
                }
                
                // Reload page to update totals
                setTimeout(() => {
                    window.location.reload();
                }, 300);
            } else {
                showError(data.message || 'Không thể cập nhật số lượng');
                // Reload to restore original value
                window.location.reload();
            }
        } catch (error) {
            showError('Lỗi: ' + error.message);
            window.location.reload();
        } finally {
            hideLoading();
        }
    };

    // ═══════════════════════════════════════════════════════════════
    // REMOVE ITEM
    // ═══════════════════════════════════════════════════════════════
    window.removeItem = async function(productId, cartType) {
        if (!confirm('Bạn có chắc muốn xóa sản phẩm này khỏi giỏ hàng?')) {
            return;
        }

        try {
            showLoading();

            const response = await fetch('/Cart/RemoveItem', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                },
                body: `productId=${productId}&cartType=${encodeURIComponent(cartType)}`
            });

            const data = await response.json();

            if (data.success) {
                showSuccess('Đã xóa sản phẩm');
                
                // Remove item from DOM with animation
                const cartItem = document.querySelector(`[data-product-id="${productId}"]`);
                if (cartItem) {
                    cartItem.style.opacity = '0';
                    cartItem.style.transform = 'translateX(-20px)';
                    setTimeout(() => {
                        cartItem.remove();
                        checkEmptyCart();
                    }, 300);
                }

                // Trigger header cart update
                if (window.updateHeaderCart) {
                    window.updateHeaderCart();
                }
                
                // Reload page to update totals
                setTimeout(() => {
                    window.location.reload();
                }, 500);
            } else {
                showError(data.message || 'Không thể xóa sản phẩm');
            }
        } catch (error) {
            showError('Lỗi: ' + error.message);
        } finally {
            hideLoading();
        }
    };

    // ═══════════════════════════════════════════════════════════════
    // CLEAR CART
    // ═══════════════════════════════════════════════════════════════
    window.clearCart = async function(cartType) {
        if (!confirm('Bạn có chắc muốn xóa TẤT CẢ sản phẩm trong giỏ hàng?')) {
            return;
        }

        try {
            showLoading();

            const response = await fetch('/Cart/ClearCart', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                },
                body: `type=${encodeURIComponent(cartType)}`
            });

            const data = await response.json();

            if (data.success) {
                showSuccess('Đã xóa tất cả sản phẩm');
                
                // Trigger header cart update
                if (window.updateHeaderCart) {
                    window.updateHeaderCart();
                }
                
                // Reload page
                setTimeout(() => {
                    window.location.reload();
                }, 500);
            } else {
                showError(data.message || 'Không thể xóa giỏ hàng');
            }
        } catch (error) {
            showError('Lỗi: ' + error.message);
        } finally {
            hideLoading();
        }
    };

    // ═══════════════════════════════════════════════════════════════
    // RELOAD & UPDATE CART
    // ═══════════════════════════════════════════════════════════════
    async function reloadCart() {
        window.location.reload();
    }

    async function updateCartTotals() {
        // Recalculate totals from current DOM
        let totalQuantity = 0;
        let totalAmount = 0;

        document.querySelectorAll('.cart-item').forEach(item => {
            const qty = parseInt(item.querySelector('.cart-quantity-input')?.value || 0);
            const price = parseFloat(item.dataset.itemPrice || 0);
            
            totalQuantity += qty;
            totalAmount += (qty * price);
        });

        // Update display
        const totalQtyElement = document.getElementById('total-quantity');
        if (totalQtyElement) {
            totalQtyElement.textContent = totalQuantity;
        }

        const totalAmountElement = document.getElementById('total-amount');
        if (totalAmountElement) {
            totalAmountElement.textContent = formatMoney(totalAmount);
        }
    }

    async function updateCartCount() {
        try {
            const response = await apiClient.cart.getCount(currentCartType);
            if (response.success) {
                const badge = document.querySelector(`.cart-badge[data-cart-type="${currentCartType}"]`);
                if (badge) {
                    badge.textContent = response.count;
                    badge.style.display = response.count > 0 ? 'inline-block' : 'none';
                }
            }
        } catch (error) {
            console.error('Error updating cart count:', error);
        }
    }

    function checkEmptyCart() {
        const cartItems = document.querySelectorAll('.cart-item');
        if (cartItems.length === 0) {
            const cartContainer = document.querySelector('.cart-items-container');
            if (cartContainer) {
                cartContainer.innerHTML = `
                    <div class="empty-cart text-center py-5">
                        <i class="fas fa-shopping-cart fa-3x text-muted mb-3"></i>
                        <h4>Giỏ hàng trống</h4>
                        <p class="text-muted">Hãy thêm sản phẩm vào giỏ hàng để tiếp tục mua sắm</p>
                        <a href="/Product/Index?type=${currentCartType}" class="btn btn-primary mt-3">
                            Tiếp tục mua sắm
                        </a>
                    </div>
                `;
            }

            // Hide checkout button
            const checkoutBtn = document.querySelector('.btn-checkout');
            if (checkoutBtn) {
                checkoutBtn.style.display = 'none';
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // CHECKOUT
    // ═══════════════════════════════════════════════════════════════
    function initCheckoutButton() {
        const checkoutBtn = document.querySelector('.btn-checkout');
        if (checkoutBtn) {
            checkoutBtn.addEventListener('click', function(e) {
                const cartItems = document.querySelectorAll('.cart-item');
                if (cartItems.length === 0) {
                    e.preventDefault();
                    showError('Giỏ hàng trống');
                }
            });
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // SELECT ALL CHECKBOX
    // ═══════════════════════════════════════════════════════════════
    function initSelectAll() {
        const selectAllCheckbox = document.getElementById('select-all-items');
        if (selectAllCheckbox) {
            selectAllCheckbox.addEventListener('change', function() {
                const isChecked = this.checked;
                document.querySelectorAll('.cart-item-checkbox').forEach(checkbox => {
                    checkbox.checked = isChecked;
                });
                updateSelectedItems();
            });
        }

        document.querySelectorAll('.cart-item-checkbox').forEach(checkbox => {
            checkbox.addEventListener('change', function() {
                updateSelectedItems();
            });
        });
    }

    function updateSelectedItems() {
        const allCheckboxes = document.querySelectorAll('.cart-item-checkbox');
        const checkedCheckboxes = document.querySelectorAll('.cart-item-checkbox:checked');
        
        // Update select all checkbox
        const selectAllCheckbox = document.getElementById('select-all-items');
        if (selectAllCheckbox) {
            selectAllCheckbox.checked = allCheckboxes.length === checkedCheckboxes.length;
        }

        // Update selected count display
        const selectedCount = checkedCheckboxes.length;
        const selectedCountElement = document.getElementById('selected-count');
        if (selectedCountElement) {
            selectedCountElement.textContent = selectedCount;
        }

        // Calculate selected total
        let selectedTotal = 0;
        checkedCheckboxes.forEach(checkbox => {
            const cartItem = checkbox.closest('.cart-item');
            if (cartItem) {
                const price = parseFloat(cartItem.dataset.itemPrice || 0);
                const qty = parseInt(cartItem.querySelector('.cart-quantity-input')?.value || 0);
                selectedTotal += (price * qty);
            }
        });

        const selectedTotalElement = document.getElementById('selected-total');
        if (selectedTotalElement) {
            selectedTotalElement.textContent = formatMoney(selectedTotal);
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // UTILITY FUNCTIONS
    // ═══════════════════════════════════════════════════════════════
    function formatMoney(amount) {
        return new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND'
        }).format(amount);
    }

    function showLoading() {
        // Show loading overlay
        const loadingOverlay = document.getElementById('loading-overlay');
        if (loadingOverlay) {
            loadingOverlay.style.display = 'flex';
        }
    }

    function hideLoading() {
        const loadingOverlay = document.getElementById('loading-overlay');
        if (loadingOverlay) {
            loadingOverlay.style.display = 'none';
        }
    }

    function showSuccess(message) {
        // Use your notification library (toastr, sweetalert, etc.)
        console.log('Success:', message);
        alert(message);
    }

    function showError(message) {
        console.error('Error:', message);
        alert(message);
    }

    // ═══════════════════════════════════════════════════════════════
    // INITIALIZATION
    // ═══════════════════════════════════════════════════════════════
    function init() {
        // Get cart type from page
        const cartTypeElement = document.querySelector('[data-cart-type]');
        if (cartTypeElement) {
            currentCartType = cartTypeElement.dataset.cartType || 'tragop';
        }
    }

    // Auto init when DOM ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    // Public API
    return {
        init
    };
})();


