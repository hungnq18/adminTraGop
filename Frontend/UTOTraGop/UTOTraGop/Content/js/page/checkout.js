/**
 * Checkout Page - JavaScript Enhancement
 */

const CheckoutPage = (() => {
    let currentCartType = 'tragop';
    let totalAmount = 0;

    // ═══════════════════════════════════════════════════════════════
    // CALCULATE SHIPPING FEE
    // ═══════════════════════════════════════════════════════════════
    function initShippingCalculator() {
        const citySelect = document.getElementById('city');
        if (citySelect) {
            citySelect.addEventListener('change', async function() {
                await calculateShippingFee();
            });
        }
    }

    async function calculateShippingFee() {
        const city = document.getElementById('city')?.value;
        if (!city) return;

        try {
            const response = await fetch('/Checkout/GetShippingFee', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({ city, totalAmount })
            });

            const data = await response.json();

            if (data.success) {
                updateShippingFee(data.fee, data.estimatedDelivery, data.shippingProvider);
            } else {
                showError(data.message || 'Không thể tính phí ship');
            }
        } catch (error) {
            console.error('Error calculating shipping:', error);
        }
    }

    function updateShippingFee(fee, estimatedDelivery, provider) {
        // Update shipping fee display
        const shippingFeeElement = document.getElementById('shipping-fee');
        if (shippingFeeElement) {
            shippingFeeElement.textContent = formatMoney(fee);
        }

        // Update estimated delivery
        const deliveryElement = document.getElementById('estimated-delivery');
        if (deliveryElement) {
            deliveryElement.textContent = estimatedDelivery || '2-3 ngày';
        }

        // Update provider
        const providerElement = document.getElementById('shipping-provider');
        if (providerElement) {
            providerElement.textContent = provider || 'Giao hàng nhanh';
        }

        // Recalculate total
        const subtotalElement = document.getElementById('subtotal');
        const subtotal = parseFloat(subtotalElement?.dataset.value || 0);
        const total = subtotal + fee;

        const totalElement = document.getElementById('final-total');
        if (totalElement) {
            totalElement.textContent = formatMoney(total);
            totalElement.dataset.value = total;
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // CALCULATE INSTALLMENT
    // ═══════════════════════════════════════════════════════════════
    function initInstallmentCalculator() {
        const monthsSelect = document.getElementById('installment-months');
        const downPaymentSelect = document.getElementById('down-payment-percent');

        if (monthsSelect && downPaymentSelect) {
            monthsSelect.addEventListener('change', calculateInstallment);
            downPaymentSelect.addEventListener('change', calculateInstallment);

            // Calculate on page load if values exist
            if (monthsSelect.value && downPaymentSelect.value) {
                calculateInstallment();
            }
        }
    }

    async function calculateInstallment() {
        const months = parseInt(document.getElementById('installment-months')?.value);
        const downPaymentPercent = parseFloat(document.getElementById('down-payment-percent')?.value);
        const totalElement = document.getElementById('final-total');
        const total = parseFloat(totalElement?.dataset.value || totalAmount);

        if (!months || !downPaymentPercent || !total) return;

        try {
            const response = await fetch(
                `/Checkout/CalculateInstallment?totalAmount=${total}&installmentMonths=${months}&downPaymentPercent=${downPaymentPercent}`,
                { method: 'GET' }
            );

            const result = await response.json();

            if (result.success && result.data) {
                displayInstallmentPlan(result.data);
            } else {
                showError(result.message || 'Không thể tính toán trả góp');
            }
        } catch (error) {
            console.error('Error calculating installment:', error);
            showError('Lỗi: ' + error.message);
        }
    }

    function displayInstallmentPlan(data) {
        const container = document.getElementById('installment-plan');
        if (!container) return;

        let html = `
            <div class="installment-summary">
                <h5>Thông tin trả góp</h5>
                <table class="table table-sm">
                    <tbody>
                        <tr>
                            <td>Tổng giá trị đơn hàng:</td>
                            <td class="text-right font-weight-bold">${formatMoney(data.TotalAmount)}</td>
                        </tr>
                        <tr>
                            <td>Trả trước ${data.DownPaymentPercent}%:</td>
                            <td class="text-right font-weight-bold text-danger">${formatMoney(data.DownPayment)}</td>
                        </tr>
                        <tr>
                            <td>Còn lại:</td>
                            <td class="text-right">${formatMoney(data.RemainingAmount)}</td>
                        </tr>
                        <tr>
                            <td>Trả mỗi tháng:</td>
                            <td class="text-right font-weight-bold text-primary">${formatMoney(data.MonthlyPayment)}</td>
                        </tr>
                    </tbody>
                </table>
            </div>

            <div class="installment-schedule mt-3">
                <h6>Lịch trả góp (${data.InstallmentMonths} tháng)</h6>
                <div class="table-responsive">
                    <table class="table table-sm table-bordered">
                        <thead>
                            <tr>
                                <th>Kỳ</th>
                                <th>Số tiền</th>
                                <th>Ngày đến hạn</th>
                            </tr>
                        </thead>
                        <tbody>
                            ${data.Periods.map(period => `
                                <tr>
                                    <td>Kỳ ${period.PeriodNumber}</td>
                                    <td>${formatMoney(period.Amount)}</td>
                                    <td>${period.DueDateText}</td>
                                </tr>
                            `).join('')}
                        </tbody>
                    </table>
                </div>
            </div>
        `;

        container.innerHTML = html;
        container.style.display = 'block';
    }

    // ═══════════════════════════════════════════════════════════════
    // FORM VALIDATION
    // ═══════════════════════════════════════════════════════════════
    function initFormValidation() {
        const checkoutForm = document.getElementById('checkout-form');
        if (checkoutForm) {
            checkoutForm.addEventListener('submit', function(e) {
                if (!validateCheckoutForm()) {
                    e.preventDefault();
                    return false;
                }
            });
        }
    }

    function validateCheckoutForm() {
        let isValid = true;
        const errors = [];

        // Validate customer name
        const name = document.getElementById('customer-name')?.value.trim();
        if (!name) {
            errors.push('Vui lòng nhập họ tên');
            isValid = false;
        }

        // Validate phone
        const phone = document.getElementById('customer-phone')?.value.trim();
        if (!phone) {
            errors.push('Vui lòng nhập số điện thoại');
            isValid = false;
        } else if (!/^[0-9]{10}$/.test(phone)) {
            errors.push('Số điện thoại không hợp lệ');
            isValid = false;
        }

        // Validate email (optional but if provided must be valid)
        const email = document.getElementById('customer-email')?.value.trim();
        if (email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
            errors.push('Email không hợp lệ');
            isValid = false;
        }

        // Validate address
        const address = document.getElementById('shipping-address')?.value.trim();
        if (!address) {
            errors.push('Vui lòng nhập địa chỉ giao hàng');
            isValid = false;
        }

        // Validate city
        const city = document.getElementById('city')?.value;
        if (!city) {
            errors.push('Vui lòng chọn tỉnh/thành phố');
            isValid = false;
        }

        // Validate installment info if tragop
        if (currentCartType === 'tragop') {
            const months = document.getElementById('installment-months')?.value;
            const downPayment = document.getElementById('down-payment-percent')?.value;
            
            if (!months) {
                errors.push('Vui lòng chọn số tháng trả góp');
                isValid = false;
            }
            if (!downPayment) {
                errors.push('Vui lòng chọn phần trăm trả trước');
                isValid = false;
            }
        }

        // Validate payment method
        const paymentMethod = document.querySelector('input[name="payment-method"]:checked')?.value;
        if (!paymentMethod) {
            errors.push('Vui lòng chọn phương thức thanh toán');
            isValid = false;
        }

        // Validate terms agreement
        const agreeTerms = document.getElementById('agree-terms')?.checked;
        if (!agreeTerms) {
            errors.push('Vui lòng đồng ý với điều khoản và điều kiện');
            isValid = false;
        }

        if (!isValid) {
            showValidationErrors(errors);
        }

        return isValid;
    }

    function showValidationErrors(errors) {
        const errorContainer = document.getElementById('validation-errors');
        if (errorContainer) {
            errorContainer.innerHTML = `
                <div class="alert alert-danger">
                    <strong>Vui lòng kiểm tra lại:</strong>
                    <ul class="mb-0 mt-2">
                        ${errors.map(err => `<li>${err}</li>`).join('')}
                    </ul>
                </div>
            `;
            errorContainer.scrollIntoView({ behavior: 'smooth', block: 'center' });
        } else {
            alert(errors.join('\n'));
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // AUTO-FILL ADDRESS
    // ═══════════════════════════════════════════════════════════════
    function initAddressAutofill() {
        const useProfileAddressBtn = document.getElementById('use-profile-address');
        if (useProfileAddressBtn) {
            useProfileAddressBtn.addEventListener('click', function() {
                const userProfile = window.userProfileData; // Set from View
                if (userProfile) {
                    document.getElementById('customer-name').value = userProfile.FullName || '';
                    document.getElementById('customer-phone').value = userProfile.PhoneNumber || '';
                    document.getElementById('customer-email').value = userProfile.Email || '';
                }
            });
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // PAYMENT METHOD SELECTION
    // ═══════════════════════════════════════════════════════════════
    function initPaymentMethodSelection() {
        document.querySelectorAll('input[name="payment-method"]').forEach(radio => {
            radio.addEventListener('change', function() {
                // Hide all payment details
                document.querySelectorAll('.payment-details').forEach(el => {
                    el.style.display = 'none';
                });

                // Show selected payment details
                const detailsId = this.value + '-details';
                const detailsElement = document.getElementById(detailsId);
                if (detailsElement) {
                    detailsElement.style.display = 'block';
                }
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

    function showError(message) {
        alert(message);
    }

    function showSuccess(message) {
        alert(message);
    }

    // ═══════════════════════════════════════════════════════════════
    // INITIALIZATION
    // ═══════════════════════════════════════════════════════════════
    function init() {
        // Get cart type and total from page
        const cartTypeElement = document.querySelector('[data-cart-type]');
        if (cartTypeElement) {
            currentCartType = cartTypeElement.dataset.cartType || 'tragop';
        }

        const totalElement = document.getElementById('final-total');
        if (totalElement) {
            totalAmount = parseFloat(totalElement.dataset.value || 0);
        }

        initShippingCalculator();
        initInstallmentCalculator();
        initFormValidation();
        initAddressAutofill();
        initPaymentMethodSelection();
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
        calculateShippingFee,
        calculateInstallment,
        validateCheckoutForm
    };
})();



