# Orders Approval & Document Management Feature

## Overview
This document describes the enhanced order detail modal with approval/rejection functionality and document management system for the Orders module.

## Features Implemented

### 1. Enhanced Order Detail Modal

The order detail modal has been completely redesigned with the following sections:

#### Header Section
- **Red-themed header** with application branding
- **Quick action buttons**:
  - "Quay lại" (Back) button to close modal
  - "Xem chi tiết" (View Details) button for customer profile
  - "Duyệt" (Approve) button in green
  - "Từ chối" (Reject) button in red

#### Information Sections

**1. Thông tin đơn hàng (Order Information)**
- Mã đơn hàng (Order Code)
- Khách hàng (Customer Name)
- Ngày duyệt (Approval Date)
- Văn phòng phụ trách (Assigned VP)
- Ngày tạo (Creation Date)

**2. Thông tin khách hàng (Customer Information)**
- SĐT (Phone Number)
- SĐT người thân (Relative Phone Number)
- Địa chỉ (Address)

**3. Hạp động & Thanh toán (Contract & Payment)**
- Tổng giá trị hợp đồng (Total Contract Value)
- Trả trước (Down Payment)
- Số kỳ đã trả (Paid Installments)
- Còn lại (Remaining Amount)
- Payment history link with "Xem" (View) action

**4. Tài liệu đính kèm (Attached Documents)**
Document management with view actions:
- Hợp đồng góc (PDF) - Contract document
- Ảnh CCCD - ID card photos
- Ảnh chân dung - Portrait photos

Each document has a "Xem" (View) button for preview/download

### 2. Approval & Rejection Workflow

#### Approval Process
1. Click "Duyệt" (Approve) button in order detail modal
2. Confirmation modal appears with:
   - Green-themed header
   - Optional note field
   - Cancel/Confirm buttons
3. On confirmation:
   - Modal shows approved status
   - Green success banner displays
   - Table row updates with "Đã duyệt" badge
   - Approval/Reject buttons hide

#### Rejection Process
1. Click "Từ chối" (Reject) button in order detail modal
2. Confirmation modal appears with:
   - Red-themed header
   - **Required** reason field
   - Cancel/Confirm buttons
3. On confirmation:
   - Modal shows rejected status with reason
   - Red rejection banner displays
   - Table row updates with "Từ chối" badge
   - Approval/Reject buttons hide

### 3. Status Display

**Approved Status:**
```html
Green banner with:
- Check circle icon
- "Hồ sơ đã được duyệt" message
- Approval note (if provided)
```

**Rejected Status:**
```html
Red banner with:
- Times circle icon
- "Hồ sơ đã bị từ chối" message
- Rejection reason (required)
```

## User Interface Elements

### Color Scheme
- **Primary Red**: #e74c3c (Headers, reject actions)
- **Success Green**: #27ae60 (Approve actions, success states)
- **Info Blue**: #3498db (Information)
- **Light Gray**: #f8f9fa (Section backgrounds)
- **Text Gray**: #7f8c8d (Labels), #2c3e50 (Values)

### Modal Styling
- Large modal (max-width: 1000px)
- Maximum height: 90vh with scroll
- Rounded corners: 8px
- Clean grid layouts
- Responsive design

### Buttons
- **Approve Button**: White background, green text, bold
- **Reject Button**: White background, red text, bold
- **View Buttons**: Outlined primary style
- **Action Buttons**: Solid colors with hover effects

## JavaScript Functions

### Core Functions

```javascript
// Approval & Rejection
approveOrder()              // Open approval confirmation
closeApproveModal()         // Close approval modal
confirmApprove()            // Process approval
rejectOrder()               // Open rejection confirmation
closeRejectModal()          // Close rejection modal
confirmReject()             // Process rejection

// Status Management
updateOrderStatusInTable()  // Update table row status badge

// Supporting Functions
viewCustomerProfile()       // View full customer details
viewPaymentHistory()        // View payment transaction history
viewDocument(docType)       // View/download documents
```

### Data Flow

```javascript
// Current order tracking
var currentOrderId = null;    // Stores active order ID
var currentOrderData = null;  // Stores active order details

// Sample data structure
currentOrderData = {
    orderId: 'HD001',
    customerName: 'Nguyễn Văn A',
    phone: '0123456789',
    relativePhone: '0900123987',
    address: '247 Nguyễn Văn Lượng...',
    orderDate: '12/08/2025 14:55',
    approvalDate: '-',
    vp: 'VIP A',
    contractValue: '25,000,000đ',
    downPayment: '12 kỳ',
    paidInstallments: '0/12 kỳ',
    remaining: '-',
    status: 'pending' // pending, approved, rejected
};
```

## Integration Points

### AJAX Integration (TODO)
The current implementation uses sample data. To integrate with backend:

1. **Load Order Details**:
```javascript
// In viewDetail() function
$.ajax({
    url: '/Orders/GetOrderDetail',
    data: { orderId: orderId },
    success: function(data) {
        currentOrderData = data;
        // Populate modal fields
    }
});
```

2. **Approve Order**:
```javascript
// In confirmApprove() function
$.ajax({
    url: '/Orders/ApproveOrder',
    method: 'POST',
    data: { 
        orderId: currentOrderId, 
        note: note 
    },
    success: function(result) {
        // Show success message
    }
});
```

3. **Reject Order**:
```javascript
// In confirmReject() function
$.ajax({
    url: '/Orders/RejectOrder',
    method: 'POST',
    data: { 
        orderId: currentOrderId, 
        reason: reason 
    },
    success: function(result) {
        // Show success message
    }
});
```

4. **Load Documents**:
```javascript
// In viewDocument() function
window.open('/Documents/View?orderId=' + currentOrderId + '&type=' + docType);
```

## Usage Examples

### 1. View Order Details
```javascript
// From table action menu
onclick="viewDetail('HD001')"
```

### 2. Approve an Order
```javascript
// User clicks Approve button → Confirmation modal → Confirm
// Result: Order status updated, green success banner shown
```

### 3. Reject an Order
```javascript
// User clicks Reject button → Enters reason → Confirm
// Result: Order status updated, red rejection banner with reason shown
```

### 4. View Documents
```javascript
// User clicks "Xem" button on any document
onclick="viewDocument('contract')"  // Contract PDF
onclick="viewDocument('cccd')"      // ID card photos
onclick="viewDocument('portrait')"  // Portrait photos
```

## Files Modified

1. **Views/Orders/Index.cshtml**
   - Added comprehensive order detail modal
   - Added approval confirmation modal
   - Added rejection confirmation modal
   - Enhanced layout and styling

2. **Scripts/orders.js**
   - Added currentOrderId and currentOrderData variables
   - Enhanced viewDetail() function with data population
   - Added approveOrder() and related functions
   - Added rejectOrder() and related functions
   - Added updateOrderStatusInTable() function
   - Added viewCustomerProfile() function
   - Added viewPaymentHistory() function
   - Added viewDocument() function

## Testing Checklist

- [ ] Order detail modal opens correctly
- [ ] All information sections display properly
- [ ] Approve button shows confirmation modal
- [ ] Approval process updates status correctly
- [ ] Reject button shows confirmation modal
- [ ] Rejection requires reason input
- [ ] Rejection process updates status correctly
- [ ] Status badges appear in table after approval/rejection
- [ ] Document view buttons trigger appropriate actions
- [ ] Modal closes properly with back button
- [ ] Responsive layout works on different screen sizes

## Future Enhancements

1. **Document Viewer Integration**
   - PDF preview modal
   - Image gallery for photos
   - Document download functionality

2. **Payment History Modal**
   - Transaction timeline
   - Payment method details
   - Receipt downloads

3. **Customer Profile Integration**
   - Full customer details page
   - Purchase history
   - Credit information

4. **Real-time Updates**
   - WebSocket notifications
   - Auto-refresh on status changes
   - Activity log

5. **Bulk Operations**
   - Bulk approve/reject with filtering
   - Export approved/rejected orders
   - Batch document download

## Notes

- The feature uses FontAwesome icons (fas fa-check-circle, fas fa-times-circle)
- All text is in Vietnamese for local market
- Modal animations use jQuery fadeIn/fadeOut (300ms)
- Color scheme matches the application's red theme
- Designed for desktop and tablet usage
- Mobile responsiveness can be added with media queries

---

**Last Updated**: October 7, 2025  
**Version**: 1.0  
**Status**: Implementation Complete
