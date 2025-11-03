/**
 * Product Page - JavaScript Enhancement
 * Sử dụng API Client để tạo trải nghiệm mượt mà
 */

const ProductPage = (() => {
    // ═══════════════════════════════════════════════════════════════
    // QUICK VIEW MODAL
    // ═══════════════════════════════════════════════════════════════
    function initQuickView() {
        document.querySelectorAll('.btn-quick-view').forEach(btn => {
            btn.addEventListener('click', async function(e) {
                e.preventDefault();
                const productId = this.dataset.productId;
                await showQuickView(productId);
            });
        });
    }

    async function showQuickView(productId) {
        try {
            showLoading('Đang tải thông tin sản phẩm...');

            const response = await apiClient.product.getById(productId);

            if (response.Status && response.Result) {
                const product = response.Result;
                renderQuickViewModal(product);
            } else {
                showError(response.Message || 'Không thể tải thông tin sản phẩm');
            }
        } catch (error) {
            showError('Lỗi: ' + error.message);
        } finally {
            hideLoading();
        }
    }

    function renderQuickViewModal(product) {
        // Tạo modal HTML
        const modalHtml = `
            <div class="modal fade" id="quickViewModal" tabindex="-1">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">${escapeHtml(product.ProductName)}</h5>
                            <button type="button" class="close" data-dismiss="modal">
                                <span>&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-md-6">
                                    <img src="${product.MainImage || '/Content/images/no-image.png'}" 
                                         class="img-fluid" 
                                         alt="${escapeHtml(product.ProductName)}">
                                </div>
                                <div class="col-md-6">
                                    <div class="product-info">
                                        ${product.PromotionPrice ? `
                                            <div class="price">
                                                <span class="old-price">${formatMoney(product.Price)}</span>
                                                <span class="new-price">${formatMoney(product.PromotionPrice)}</span>
                                                <span class="discount-badge">-${product.DiscountPercent}%</span>
                                            </div>
                                        ` : `
                                            <div class="price">
                                                <span class="current-price">${formatMoney(product.Price)}</span>
                                            </div>
                                        `}
                                        
                                        <div class="product-meta">
                                            <p><strong>Mã SP:</strong> ${product.ProductCode}</p>
                                            ${product.Unit ? `<p><strong>Đơn vị:</strong> ${product.Unit}</p>` : ''}
                                            ${product.StockQty !== null ? `
                                                <p><strong>Tồn kho:</strong> 
                                                    <span class="${product.StockQty > 0 ? 'text-success' : 'text-danger'}">
                                                        ${product.StockQty > 0 ? `Còn ${product.StockQty} ${product.Unit || 'sản phẩm'}` : 'Hết hàng'}
                                                    </span>
                                                </p>
                                            ` : ''}
                                        </div>
                                        
                                        ${product.ShortDescription ? `
                                            <div class="short-description">
                                                <p>${escapeHtml(product.ShortDescription)}</p>
                                            </div>
                                        ` : ''}
                                        
                                        <div class="product-actions">
                                            ${product.AllowInstallment ? `
                                                <button class="btn btn-primary btn-add-cart" 
                                                        data-product-id="${product.ProductId}"
                                                        data-cart-type="tragop">
                                                    Mua trả góp
                                                </button>
                                            ` : ''}
                                            
                                            <a href="/Product/Details/${product.ProductId}" 
                                               class="btn btn-outline-primary">
                                                Xem chi tiết
                                            </a>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        `;

        // Remove old modal if exists
        const oldModal = document.getElementById('quickViewModal');
        if (oldModal) {
            oldModal.remove();
        }

        // Append to body
        document.body.insertAdjacentHTML('beforeend', modalHtml);

        // Show modal
        $('#quickViewModal').modal('show');

        // Init add to cart buttons in modal
        initAddToCartButtons();
    }

    // ═══════════════════════════════════════════════════════════════
    // ADD TO CART
    // ═══════════════════════════════════════════════════════════════
    function initAddToCartButtons() {
        document.querySelectorAll('.btn-add-cart').forEach(btn => {
            btn.addEventListener('click', async function(e) {
                e.preventDefault();
                
                const productId = parseInt(this.dataset.productId);
                const cartType = this.dataset.cartType || 'tragop';
                const quantity = parseInt(this.dataset.quantity || 1);

                await addToCart(productId, quantity, cartType, this);
            });
        });
    }

    async function addToCart(productId, quantity, cartType, button) {
        try {
            // Check if logged in
            const token = apiClient.getToken();
            if (!token) {
                showError('Vui lòng đăng nhập để thêm vào giỏ hàng');
                setTimeout(() => {
                    window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(window.location.pathname);
                }, 1500);
                return;
            }

            // Show loading on button
            const originalText = button.innerHTML;
            button.disabled = true;
            button.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Đang thêm...';

            const response = await apiClient.cart.addItem(productId, quantity, cartType);

            if (response.Status) {
                // Success notification
                showSuccess('Đã thêm vào giỏ hàng!');
                
                // Update cart count
                updateCartCount(cartType);

                // Restore button
                button.innerHTML = '<i class="fas fa-check"></i> Đã thêm';
                setTimeout(() => {
                    button.disabled = false;
                    button.innerHTML = originalText;
                }, 2000);
            } else {
                showError(response.Message || 'Không thể thêm vào giỏ hàng');
                button.disabled = false;
                button.innerHTML = originalText;
            }
        } catch (error) {
            showError('Lỗi: ' + error.message);
            button.disabled = false;
            button.innerHTML = originalText;
        }
    }

    async function updateCartCount(cartType) {
        try {
            const response = await apiClient.cart.getCount(cartType);
            if (response.Status) {
                const badge = document.querySelector(`.cart-badge[data-cart-type="${cartType}"]`);
                if (badge) {
                    badge.textContent = response.Result;
                    badge.style.display = response.Result > 0 ? 'inline-block' : 'none';
                }
            }
        } catch (error) {
            console.error('Error updating cart count:', error);
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // REAL-TIME SEARCH
    // ═══════════════════════════════════════════════════════════════
    function initSearch() {
        const searchInput = document.getElementById('product-search');
        const searchResults = document.getElementById('search-results');
        
        if (!searchInput) return;

        let searchTimer;

        searchInput.addEventListener('input', function() {
            clearTimeout(searchTimer);
            const keyword = this.value.trim();

            if (keyword.length < 2) {
                searchResults.innerHTML = '';
                searchResults.style.display = 'none';
                return;
            }

            searchTimer = setTimeout(async () => {
                await performSearch(keyword, searchResults);
            }, 300); // Debounce 300ms
        });

        // Close search results when clicking outside
        document.addEventListener('click', function(e) {
            if (!searchInput.contains(e.target) && !searchResults.contains(e.target)) {
                searchResults.style.display = 'none';
            }
        });
    }

    async function performSearch(keyword, resultsContainer) {
        try {
            resultsContainer.innerHTML = '<div class="p-3 text-center"><i class="fas fa-spinner fa-spin"></i> Đang tìm...</div>';
            resultsContainer.style.display = 'block';

            const response = await apiClient.product.search(keyword, 1, 10);

            if (response.Status && response.Result && response.Result.length > 0) {
                renderSearchResults(response.Result, resultsContainer);
            } else {
                resultsContainer.innerHTML = `
                    <div class="p-3 text-center text-muted">
                        Không tìm thấy sản phẩm nào
                    </div>
                `;
            }
        } catch (error) {
            resultsContainer.innerHTML = `
                <div class="p-3 text-center text-danger">
                    Lỗi tìm kiếm: ${error.message}
                </div>
            `;
        }
    }

    function renderSearchResults(products, container) {
        const html = products.map(product => `
            <a href="/Product/Details/${product.ProductId}" class="search-result-item">
                <div class="d-flex align-items-center p-2">
                    <img src="${product.MainImage || '/Content/images/no-image.png'}" 
                         alt="${escapeHtml(product.ProductName)}"
                         class="search-result-image">
                    <div class="flex-grow-1 ml-3">
                        <div class="search-result-name">${escapeHtml(product.ProductName)}</div>
                        <div class="search-result-price">
                            ${product.PromotionPrice ? `
                                <span class="text-danger">${formatMoney(product.PromotionPrice)}</span>
                                <del class="text-muted ml-2">${formatMoney(product.Price)}</del>
                            ` : formatMoney(product.Price)}
                        </div>
                    </div>
                </div>
            </a>
        `).join('');

        container.innerHTML = html;
    }

    // ═══════════════════════════════════════════════════════════════
    // FILTER & SORT
    // ═══════════════════════════════════════════════════════════════
    function initFilters() {
        // Sort change
        const sortSelect = document.getElementById('sort-by');
        if (sortSelect) {
            sortSelect.addEventListener('change', function() {
                const url = new URL(window.location.href);
                url.searchParams.set('sortBy', this.value);
                url.searchParams.set('page', '1'); // Reset to page 1
                window.location.href = url.toString();
            });
        }

        // Category filter
        document.querySelectorAll('.category-filter').forEach(link => {
            link.addEventListener('click', function(e) {
                e.preventDefault();
                const categoryId = this.dataset.categoryId;
                const url = new URL(window.location.href);
                url.searchParams.set('categoryId', categoryId);
                url.searchParams.set('page', '1');
                window.location.href = url.toString();
            });
        });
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

    function escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    function showLoading(message = 'Đang tải...') {
        // Implementation depends on your loading UI
        console.log('Loading:', message);
    }

    function hideLoading() {
        console.log('Loading complete');
    }

    function showSuccess(message) {
        // Use your notification system (toastr, sweetalert, etc.)
        alert(message);
    }

    function showError(message) {
        // Use your notification system
        alert(message);
    }

    // ═══════════════════════════════════════════════════════════════
    // INITIALIZATION
    // ═══════════════════════════════════════════════════════════════
    function init() {
        initQuickView();
        initAddToCartButtons();
        initSearch();
        initFilters();
    }

    // Auto init when DOM ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    // Public API
    return {
        init,
        addToCart,
        showQuickView,
        updateCartCount
    };
})();



