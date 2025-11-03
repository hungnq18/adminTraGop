/**
 * API Client - JavaScript Helper for calling Backend API
 * Usage: Include this file in your views and call apiClient methods
 */

const apiClient = (() => {
    // Configuration
    const config = {
        baseUrl: 'https://localhost:5001', // Update này với API URL thực tế
        timeout: 30000
    };

    // Get JWT token from cookie
    function getToken() {
        const name = 'JWT_TOKEN=';
        const decodedCookie = decodeURIComponent(document.cookie);
        const ca = decodedCookie.split(';');
        for (let i = 0; i < ca.length; i++) {
            let c = ca[i];
            while (c.charAt(0) === ' ') {
                c = c.substring(1);
            }
            if (c.indexOf(name) === 0) {
                return c.substring(name.length, c.length);
            }
        }
        return null;
    }

    // Base fetch with authorization
    async function fetchWithAuth(endpoint, options = {}) {
        const token = getToken();
        const headers = {
            'Content-Type': 'application/json',
            ...options.headers
        };

        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        try {
            const response = await fetch(`${config.baseUrl}${endpoint}`, {
                ...options,
                headers,
                timeout: config.timeout
            });

            const data = await response.json();

            if (!response.ok) {
                throw new Error(data.Message || 'API Error');
            }

            return data;
        } catch (error) {
            console.error('API Error:', error);
            throw error;
        }
    }

    // GET request
    async function get(endpoint) {
        return fetchWithAuth(endpoint, {
            method: 'GET'
        });
    }

    // POST request with JSON
    async function post(endpoint, data) {
        return fetchWithAuth(endpoint, {
            method: 'POST',
            body: JSON.stringify(data)
        });
    }

    // POST request with FormData
    async function postForm(endpoint, formData) {
        const token = getToken();
        const headers = {};

        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        try {
            const response = await fetch(`${config.baseUrl}${endpoint}`, {
                method: 'POST',
                headers,
                body: formData,
                timeout: config.timeout
            });

            const data = await response.json();

            if (!response.ok) {
                throw new Error(data.Message || 'API Error');
            }

            return data;
        } catch (error) {
            console.error('API Error:', error);
            throw error;
        }
    }

    // PUT request
    async function put(endpoint, data) {
        return fetchWithAuth(endpoint, {
            method: 'PUT',
            body: JSON.stringify(data)
        });
    }

    // DELETE request
    async function del(endpoint) {
        return fetchWithAuth(endpoint, {
            method: 'DELETE'
        });
    }

    // Public API
    return {
        get,
        post,
        postForm,
        put,
        delete: del,
        getToken,
        
        // User endpoints
        user: {
            login: (username, password) => {
                const formData = new FormData();
                formData.append('UserName', username);
                formData.append('Password', password);
                return postForm('/User/Login', formData);
            },
            getProfile: () => get('/User/GetProfile'),
            getBalance: () => get('/User/GetBalance'),
            getDashboardStats: () => get('/User/GetDashboardStats'),
            getTransactions: (page = 1, pageSize = 20) => 
                get(`/User/GetTransactions?page=${page}&pageSize=${pageSize}`)
        },

        // Product endpoints
        product: {
            getAll: (page = 1, pageSize = 20) => 
                get(`/Product/GetAll?page=${page}&pageSize=${pageSize}`),
            getById: (id) => get(`/Product/GetById/${id}`),
            getByCategory: (categoryId, page = 1, pageSize = 20) => 
                get(`/Product/GetByCategory?categoryId=${categoryId}&page=${page}&pageSize=${pageSize}`),
            getFeatured: (limit = 10) => get(`/Product/GetFeatured?limit=${limit}`),
            getHot: (limit = 10) => get(`/Product/GetHot?limit=${limit}`),
            getNew: (limit = 10) => get(`/Product/GetNew?limit=${limit}`),
            search: (keyword, page = 1, pageSize = 20) => 
                get(`/Product/Search?keyword=${encodeURIComponent(keyword)}&page=${page}&pageSize=${pageSize}`)
        },

        // Cart endpoints
        cart: {
            getCart: (cartType) => get(`/Cart/GetCart?cartType=${cartType}`),
            addItem: (productId, quantity, cartType, selectedAttributes = null) => {
                const formData = new FormData();
                formData.append('ProductId', productId);
                formData.append('Quantity', quantity);
                formData.append('CartType', cartType);
                if (selectedAttributes) {
                    formData.append('SelectedAttributes', selectedAttributes);
                }
                return postForm('/Cart/AddItem', formData);
            },
            updateQuantity: (cartId, quantity) => {
                const formData = new FormData();
                formData.append('CartId', cartId);
                formData.append('Quantity', quantity);
                return postForm('/Cart/UpdateQuantity', formData);
            },
            removeItem: (cartId) => del(`/Cart/RemoveItem/${cartId}`),
            clearCart: (cartType) => del(`/Cart/ClearCart?cartType=${cartType}`),
            getCount: (cartType) => get(`/Cart/GetCount?cartType=${cartType}`)
        },

        // Category endpoints
        category: {
            getAll: () => get('/ProductCategory/GetAll'),
            getTree: () => get('/ProductCategory/GetTree'),
            getRoot: () => get('/ProductCategory/GetRoot'),
            getById: (id) => get(`/ProductCategory/GetById/${id}`)
        },

        // Banner endpoints
        banner: {
            getActive: () => get('/Banner/GetActive'),
            getByPosition: (position) => get(`/Banner/GetByPosition?position=${position}`)
        },

        // Invoice endpoints
        invoice: {
            getByUser: (page = 1, pageSize = 20, status = null) => {
                let url = `/Invoice/GetByUser?page=${page}&pageSize=${pageSize}`;
                if (status) url += `&status=${status}`;
                return get(url);
            },
            getById: (id) => get(`/Invoice/GetById/${id}`)
        },

        // Referral endpoints
        referral: {
            getInfo: () => get('/Referral/GetReferralInfo'),
            getLink: () => get('/Referral/GetReferralLink')
        },

        // Checkout endpoints
        checkout: {
            createOrder: (data) => {
                const formData = new FormData();
                Object.keys(data).forEach(key => {
                    if (data[key] !== null && data[key] !== undefined) {
                        formData.append(key, data[key]);
                    }
                });
                return postForm('/Checkout/CreateOrder', formData);
            },
            calculateInstallment: (totalAmount, installmentMonths, downPaymentPercent) => {
                const formData = new FormData();
                formData.append('TotalAmount', totalAmount);
                formData.append('InstallmentMonths', installmentMonths);
                formData.append('DownPaymentPercent', downPaymentPercent);
                return postForm('/Checkout/CalculateInstallment', formData);
            },
            validateCart: (cartType) => get(`/Checkout/ValidateCart?cartType=${cartType}`),
            getShippingFee: (city, totalAmount) => {
                const formData = new FormData();
                formData.append('City', city);
                formData.append('TotalAmount', totalAmount);
                return postForm('/Checkout/GetShippingFee', formData);
            }
        },

        // Installment endpoints
        installment: {
            getByInvoice: (invoiceId) => get(`/Installment/GetByInvoice/${invoiceId}`),
            getByUser: (page = 1, pageSize = 20, status = null) => {
                let url = `/Installment/GetByUser?page=${page}&pageSize=${pageSize}`;
                if (status) url += `&status=${status}`;
                return get(url);
            },
            getOverdue: (page = 1, pageSize = 20) => 
                get(`/Installment/GetOverdue?page=${page}&pageSize=${pageSize}`),
            pay: (installmentId, amount, paymentMethod) => {
                const formData = new FormData();
                formData.append('InstallmentId', installmentId);
                formData.append('Amount', amount);
                formData.append('PaymentMethod', paymentMethod);
                return postForm('/Installment/Pay', formData);
            }
        },

        // Finance endpoints
        finance: {
            deposit: (amount, paymentMethod, bankCode = null, transactionCode = null) => {
                const formData = new FormData();
                formData.append('Amount', amount);
                formData.append('PaymentMethod', paymentMethod);
                if (bankCode) formData.append('BankCode', bankCode);
                if (transactionCode) formData.append('TransactionCode', transactionCode);
                return postForm('/Finance/Deposit', formData);
            },
            withdraw: (amount, bankName, bankAccountNumber, bankAccountName) => {
                const formData = new FormData();
                formData.append('Amount', amount);
                formData.append('BankName', bankName);
                formData.append('BankAccountNumber', bankAccountNumber);
                formData.append('BankAccountName', bankAccountName);
                return postForm('/Finance/Withdraw', formData);
            },
            transferPoints: (fromWallet, toWallet, amount) => {
                const formData = new FormData();
                formData.append('FromWallet', fromWallet);
                formData.append('ToWallet', toWallet);
                formData.append('Amount', amount);
                return postForm('/Finance/TransferPoints', formData);
            }
        },

        // KYC endpoints
        kyc: {
            submit: (formData) => postForm('/KYC/Submit', formData),
            getStatus: () => get('/KYC/GetStatus')
        },

        // Notification endpoints
        notification: {
            getAll: (page = 1, pageSize = 20, isRead = null) => {
                let url = `/Notification/GetAll?page=${page}&pageSize=${pageSize}`;
                if (isRead !== null) url += `&isRead=${isRead}`;
                return get(url);
            },
            markAsRead: (notificationId) => post(`/Notification/MarkAsRead/${notificationId}`, null),
            markAllAsRead: () => post('/Notification/MarkAllAsRead', null),
            getUnreadCount: () => get('/Notification/GetUnreadCount')
        }
    };
})();

// Example usage:
/*
// Login
apiClient.user.login('username', 'password')
    .then(response => {
        if (response.Status) {
            console.log('Login successful:', response.Result);
            // Save token and redirect
        }
    })
    .catch(error => {
        console.error('Login failed:', error);
    });

// Get products
apiClient.product.getFeatured(10)
    .then(response => {
        if (response.Status) {
            console.log('Products:', response.Result);
            // Render products
        }
    });

// Add to cart
apiClient.cart.addItem(123, 2, 'tragop')
    .then(response => {
        if (response.Status) {
            console.log('Added to cart');
            // Update cart UI
        }
    });
*/
