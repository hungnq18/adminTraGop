/**
 * Header Cart Logic
 * Load and display cart items in header dropdown
 */

(function () {
    'use strict';

    // API Base URL
    const API_BASE_URL = '/api'; // Adjust based on your API configuration

    // DOM Elements
    let cartBadge = null;
    let cartLoading = null;
    let cartEmpty = null;
    let cartItems = null;
    let cartItemsList = null;
    let cartTotalAmount = null;
    let cartDropdown = null;

    /**
     * Initialize cart
     */
    function initCart() {
        // Get DOM elements
        cartBadge = document.getElementById('cart-count-badge');
        cartLoading = document.getElementById('cart-loading');
        cartEmpty = document.getElementById('cart-empty');
        cartItems = document.getElementById('cart-items');
        cartItemsList = document.getElementById('cart-items-list');
        cartTotalAmount = document.getElementById('cart-total-amount');
        cartDropdown = document.getElementById('cart-dropdown');

        // Load cart on page load
        loadCart();

        // Reload cart when dropdown is opened
        const cartIcon = document.getElementById('dropdownMenuButton1');
        if (cartIcon) {
            cartIcon.addEventListener('click', function () {
                loadCart();
            });
        }

        // Listen for custom cart update events
        document.addEventListener('cart:updated', function () {
            loadCart();
        });
    }

    /**
     * Load cart from API
     */
    async function loadCart() {
        try {
            showLoading();

            const response = await fetch('/Cart/GetCartData', {
                method: 'GET',
                headers: {
                    'Content-Type': 'application/json',
                },
                credentials: 'same-origin'
            });

            if (!response.ok) {
                throw new Error('Failed to load cart');
            }

            const data = await response.json();
            
            if (data && data.items && data.items.length > 0) {
                // ═══════════════════════════════════════════════════════
                // 🔥 CHỈ HIỂN THỊ SẢN PHẨM DOIDIEM (cartType = 1)
                // ═══════════════════════════════════════════════════════
                const doidiem_items = data.items.filter(item => item.cartType === 1);
                
                if (doidiem_items.length > 0) {
                    // Tính tổng điểm UP
                    let totalAmountPoints = 0;
                    let totalQuantity = 0;
                    
                    doidiem_items.forEach(item => {
                        const itemTotal = (item.price || 0) * (item.quantity || 1);
                        totalAmountPoints += itemTotal;
                        totalQuantity += (item.quantity || 1);
                    });
                    
                    displayCartItems(doidiem_items, 0, totalAmountPoints, totalQuantity);
                } else {
                    displayEmptyCart();
                }
            } else {
                displayEmptyCart();
            }
        } catch (error) {
            console.error('Error loading cart:', error);
            displayEmptyCart();
        }
    }

    /**
     * Show loading state
     */
    function showLoading() {
        if (cartLoading) cartLoading.style.display = 'block';
        if (cartEmpty) cartEmpty.style.display = 'none';
        if (cartItems) cartItems.style.display = 'none';
    }

    /**
     * Display empty cart
     */
    function displayEmptyCart() {
        if (cartLoading) cartLoading.style.display = 'none';
        if (cartEmpty) cartEmpty.style.display = 'block';
        if (cartItems) cartItems.style.display = 'none';
        if (cartBadge) cartBadge.style.display = 'none';
    }

    /**
     * Display cart items
     */
    function displayCartItems(items, totalAmountCash, totalAmountPoints, totalQuantity) {
        if (cartLoading) cartLoading.style.display = 'none';
        if (cartEmpty) cartEmpty.style.display = 'none';
        if (cartItems) cartItems.style.display = 'block';

        // Update badge
        if (cartBadge) {
            cartBadge.textContent = totalQuantity > 99 ? '99+' : totalQuantity;
            cartBadge.style.display = totalQuantity > 0 ? 'block' : 'none';
        }

        // Update total amount - CHỈ HIỂN THỊ UP (doidiem)
        if (cartTotalAmount) {
            if (totalAmountPoints > 0) {
                // Only points (UP)
                cartTotalAmount.innerHTML = `<div style="color: #a20401;">${formatPoints(totalAmountPoints)}</div>`;
            } else {
                // No items
                cartTotalAmount.innerHTML = `<div style="color: #000;">0 UP</div>`;
            }
        }

        // Render cart items
        if (cartItemsList) {
            cartItemsList.innerHTML = items.map(item => createCartItemHTML(item)).join('');
        }
    }

    /**
     * Create HTML for a cart item
     */
    function createCartItemHTML(item) {
        const productName = item.productName || 'Sản phẩm';
        const quantity = item.quantity || 1;
        const price = item.price || 0;
        const image = item.image || '/Content/images/no-image.png';
        const productId = item.productId || 0;
        const cartType = item.cartType || 0;

        // CART CHỈ HỖ TRỢ ĐỔI ĐIỂM: cartType: 1 = doidiem
        const priceDisplay = cartType === 1 ? formatPoints(price * quantity) : formatCurrency(price * quantity);

        return `
            <div class="cart-item p-3" style="border-bottom: 1px solid #eee;">
                <div class="d-flex align-items-center">
                    <img src="${image}" alt="${productName}" 
                         style="width: 60px; height: 60px; object-fit: cover; border-radius: 4px;">
                    <div class="flex-grow-1 ms-3">
                        <div class="cart-item-name" style="font-weight: 500; font-size: 14px; margin-bottom: 4px;">
                            ${productName}
                        </div>
                        <div class="cart-item-quantity" style="font-size: 12px; color: #666;">
                            Số lượng: ${quantity}
                        </div>
                        <div class="cart-item-price" style="color: ${cartType === 1 ? '#a20401' : 'var(--primary-color)'}; font-weight: 600; font-size: 14px;">
                            ${priceDisplay}
                        </div>
                    </div>
                    <button class="btn btn-sm btn-link" 
                            onclick="removeCartItem(${productId}, ${cartType})"
                            style="color: var(--primary-color);"
                            title="Xóa">
                        <i class="fa fa-trash"></i>
                    </button>
                </div>
            </div>
        `;
    }

    /**
     * Format currency
     */
    function formatCurrency(amount) {
        return new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND'
        }).format(amount).replace('₫', 'đ');
    }

    /**
     * Format points (for doidiem products)
     */
    function formatPoints(amount) {
        return new Intl.NumberFormat('vi-VN').format(amount) + ' UP';
    }

    /**
     * Convert cart type number to string
     * CART CHỈ HỖ TRỢ ĐỔI ĐIỂM: cartType: 1 = doidiem
     */
    function convertCartTypeToString(cartTypeInt) {
        // CART CHỈ HỖ TRỢ ĐỔI ĐIỂM
        return 'doidiem';
    }

    /**
     * Remove item from cart (global function)
     */
    window.removeCartItem = async function (productId, cartType) {
        if (!confirm('Bạn có chắc muốn xóa sản phẩm này khỏi giỏ hàng?')) {
            return;
        }

        try {
            // Convert cartType to string if it's a number
            const cartTypeStr = typeof cartType === 'number' ? convertCartTypeToString(cartType) : cartType;

            const response = await fetch('/Cart/RemoveItem', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                },
                body: `productId=${productId}&cartType=${encodeURIComponent(cartTypeStr)}`,
                credentials: 'same-origin'
            });

            const data = await response.json();

            if (data.success) {
                // Reload cart
                loadCart();
                // Trigger custom event for other components
                document.dispatchEvent(new CustomEvent('cart:updated'));
            } else {
                alert(data.message || 'Không thể xóa sản phẩm. Vui lòng thử lại.');
            }
        } catch (error) {
            console.error('Error removing cart item:', error);
            alert('Đã xảy ra lỗi. Vui lòng thử lại.');
        }
    };

    /**
     * Trigger cart update (global function)
     */
    window.updateHeaderCart = function () {
        loadCart();
    };

    // Initialize on DOM ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initCart);
    } else {
        initCart();
    }

})();

