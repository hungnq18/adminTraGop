/**
 * Header Balance Loader
 * Load user wallet balances and display in header
 */

(function() {
    'use strict';

    // Load balance when page loads (if user is authenticated)
    if (document.querySelector('.header-user')) {
        loadHeaderBalance();
    }

    /**
     * Load balance from API and update header
     */
    function loadHeaderBalance() {
        fetch('/Account/GetHeaderBalance', {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            }
        })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                updateHeaderBalance(data.vnd, data.point, data.commission);
            } else {
                // Show "0 UP" on error
                const pointElement = document.getElementById('header-point-balance');
                if (pointElement) {
                    pointElement.textContent = '0 UP';
                }
            }
        })
        .catch(error => {
            // Show "0 UP" on error
            const pointElement = document.getElementById('header-point-balance');
            if (pointElement) {
                pointElement.textContent = '0 UP';
            }
        });
    }

    /**
     * Update header balance display
     */
    function updateHeaderBalance(vnd, point, commission) {
        // Update VND balance in header (if exists)
        const vndElement = document.getElementById('header-vnd-balance');
        if (vndElement) {
            vndElement.textContent = formatCurrency(vnd) + 'đ';
        }

        // Update Point balance in dropdown (NEW ID: header-point-balance)
        const pointElement = document.getElementById('header-point-balance');
        if (pointElement) {
            pointElement.textContent = formatNumber(point) + ' UP';
        }

        // Update Commission balance (if exists)
        const commissionElement = document.getElementById('header-commission-balance');
        if (commissionElement) {
            commissionElement.textContent = formatCurrency(commission) + 'đ';
        }
    }

    /**
     * Format number with thousands separator
     */
    function formatNumber(num) {
        return Math.round(num).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    }

    /**
     * Format currency (VND)
     */
    function formatCurrency(amount) {
        return formatNumber(amount);
    }

    // Expose function globally for other scripts to call
    window.reloadHeaderBalance = loadHeaderBalance;

})();

