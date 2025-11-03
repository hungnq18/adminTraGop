/**
 * Demo Data Generator
 * This file provides mock data for all admin pages during demo/development
 */

// ============================================
// Mock Data Generation
// ============================================

/**
 * Generate mock members data
 */
function generateMockMembers() {
    const regions = ['Miền Bắc', 'Miền Trung', 'Miền Nam'];
    const statuses = ['Hoạt động', 'Khóa'];
    
    return [
        { id: 'MEM001', officeName: 'VP Hà Nội', region: 'Miền Bắc', phone: '0912345678', email: 'hanoi@utotragop.vn', address: '123 Láng Hạ, Ba Đình, Hà Nội', status: 'Hoạt động', memberCount: 45, createdDate: '2025-01-15T10:00:00', note: 'Văn phòng chính' },
        { id: 'MEM002', officeName: 'VP Hồ Chí Minh', region: 'Miền Nam', phone: '0923456789', email: 'hcm@utotragop.vn', address: '456 Nguyễn Huệ, Quận 1, TP.HCM', status: 'Hoạt động', memberCount: 67, createdDate: '2025-01-20T11:00:00', note: 'Văn phòng lớn nhất miền Nam' },
        { id: 'MEM003', officeName: 'VP Đà Nẵng', region: 'Miền Trung', phone: '0934567890', email: 'danang@utotragop.vn', address: '789 Trần Phú, Hải Châu, Đà Nẵng', status: 'Hoạt động', memberCount: 32, createdDate: '2025-02-01T09:00:00', note: 'Trung tâm miền Trung' },
        { id: 'MEM004', officeName: 'VP Cần Thơ', region: 'Miền Nam', phone: '0945678901', email: 'cantho@utotragop.vn', address: '321 Mậu Thân, Ninh Kiều, Cần Thơ', status: 'Khóa', memberCount: 18, createdDate: '2025-02-10T14:00:00', note: 'Tạm ngưng hoạt động' },
        { id: 'MEM005', officeName: 'VP Hải Phòng', region: 'Miền Bắc', phone: '0956789012', email: 'haiphong@utotragop.vn', address: '654 Lê Lợi, Ngô Quyền, Hải Phòng', status: 'Hoạt động', memberCount: 28, createdDate: '2025-03-05T08:00:00', note: '' },
        { id: 'MEM006', officeName: 'VP Huế', region: 'Miền Trung', phone: '0967890123', email: 'hue@utotragop.vn', address: '987 Lê Duẩn, TP Huế', status: 'Hoạt động', memberCount: 21, createdDate: '2025-03-15T10:30:00', note: '' },
        { id: 'MEM007', officeName: 'VP Nha Trang', region: 'Miền Trung', phone: '0978901234', email: 'nhatrang@utotragop.vn', address: '147 Trần Phú, Nha Trang', status: 'Hoạt động', memberCount: 15, createdDate: '2025-04-01T13:00:00', note: 'Văn phòng mới' },
        { id: 'MEM008', officeName: 'VP Vũng Tàu', region: 'Miền Nam', phone: '0989012345', email: 'vungtau@utotragop.vn', address: '258 Thùy Vân, Vũng Tàu', status: 'Khóa', memberCount: 12, createdDate: '2025-04-10T15:00:00', note: 'Đang bảo trì' }
    ];
}

/**
 * Generate mock deposits data
 */
function generateMockDeposits() {
    const users = ['HUONGQUEEN', 'NGUYENHATTN1961', 'LUONGANHHANG', 'DAOTHANHVP', 'DOLINHTN', 'TRANVANA', 'NGUYENVANB', 'LEVANC'];
    const banks = ['Vietcombank', 'Techcombank', 'BIDV', 'VietinBank', 'MB Bank', 'ACB'];
    
    const deposits = [];
    for (let i = 0; i < 10; i++) {
        const status = i < 3 ? 'Chờ duyệt' : (i < 8 ? 'Thành công' : 'Từ chối');
        deposits.push({
            id: 'DEP' + (1000 + i),
            memberName: users[i % users.length],
            bankName: banks[i % banks.length],
            accountNumber: '1234' + (1000 + i).toString(),
            amount: (Math.floor(Math.random() * 10) + 1) * 1000000,
            status: status,
            wallet: 'Ví tiêu dùng',
            createdDate: new Date(2025, 9, 7 - i, 10 + i, 30).toISOString()
        });
    }
    return deposits;
}

/**
 * Generate mock transfers data
 */
function generateMockTransfers() {
    const users = ['HUONGQUEEN', 'NGUYENHATTN1961', 'LUONGANHHANG', 'DAOTHANHVP', 'DOLINHTN'];
    const statuses = ['Chờ duyệt', 'Thành công', 'Từ chối'];
    
    const transfers = [];
    for (let i = 0; i < 8; i++) {
        const status = i < 2 ? 'Chờ duyệt' : (i < 6 ? 'Thành công' : 'Từ chối');
        transfers.push({
            id: 'TRF' + (2000 + i),
            memberName: users[i % users.length],
            bankName: 'Vietcombank',
            accountNumber: '5678' + (2000 + i).toString(),
            amount: (Math.floor(Math.random() * 5) + 1) * 500000,
            status: status,
            createdDate: new Date(2025, 9, 6 - i, 14 + i, 15).toISOString()
        });
    }
    return transfers;
}

/**
 * Generate mock installments data
 */
function generateMockInstallments() {
    const users = ['HUONGQUEEN', 'NGUYENHATTN1961', 'LUONGANHHANG', 'DAOTHANHVP'];
    const products = ['iPhone 15 Pro', 'Samsung S24', 'MacBook Air M3', 'iPad Pro'];
    const statuses = ['Đã thanh toán', 'Chờ thanh toán', 'Quá hạn'];
    
    const installments = [];
    for (let i = 0; i < 10; i++) {
        const status = i < 4 ? 'Đã thanh toán' : (i < 7 ? 'Chờ thanh toán' : 'Quá hạn');
        const paidDate = status === 'Đã thanh toán' ? new Date(2025, 9, 5 - i).toISOString() : null;
        
        installments.push({
            id: 'INS' + (3000 + i),
            memberName: users[i % users.length],
            productName: products[i % products.length],
            periodNumber: (i % 6) + 1,
            totalPeriods: 6,
            amount: 1500000,
            dueDate: new Date(2025, 9, 10 + i).toISOString(),
            paidDate: paidDate,
            status: status
        });
    }
    return installments;
}

/**
 * Generate mock transactions data
 */
function generateMockTransactions() {
    const users = ['HUONGQUEEN', 'NGUYENHATTN1961', 'LUONGANHHANG', 'DAOTHANHVP', 'DOLINHTN'];
    const types = ['Nạp tiền', 'Rút tiền', 'Thanh toán', 'Hoàn tiền'];
    const statuses = ['Thành công', 'Chờ xử lý', 'Thất bại'];
    
    const transactions = [];
    for (let i = 0; i < 12; i++) {
        const type = types[i % types.length];
        const status = i < 2 ? 'Chờ xử lý' : (i < 10 ? 'Thành công' : 'Thất bại');
        const amount = (Math.floor(Math.random() * 10) + 1) * 500000;
        const balanceBefore = 10000000 + (i * 500000);
        const balanceAfter = type === 'Nạp tiền' || type === 'Hoàn tiền' ? 
            balanceBefore + amount : balanceBefore - amount;
        
        transactions.push({
            id: 'TXN' + (4000 + i),
            transactionCode: 'TX' + Date.now() + i,
            memberName: users[i % users.length],
            type: type,
            amount: amount,
            balanceBefore: balanceBefore,
            balanceAfter: balanceAfter,
            status: status,
            createdDate: new Date(2025, 9, 7 - (i % 7), 9 + i, 0).toISOString()
        });
    }
    return transactions;
}

// ============================================
// Demo Action Simulators
// ============================================

/**
 * Simulate successful operation with delay
 */
function simulateSuccess(callback, delay = 800) {
    setTimeout(callback, delay);
}

/**
 * Simulate error with delay
 */
function simulateError(callback, delay = 800) {
    setTimeout(callback, delay);
}

console.log('📦 Demo data generator loaded');
