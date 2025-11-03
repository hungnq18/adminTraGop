# CSS Refactoring Guide - Universal Components

## Overview
The CSS has been refactored to include **universal reusable components** that can be used across all admin pages. This eliminates code duplication and ensures consistent UI/UX.

---

## 📦 Available Universal Components

### 1. **Page Container**
```html
<div class="universal-page-container">
    <!-- Your page content -->
</div>
```
- Replaces: `tragop-page-container`, `debt-collection-container`
- Provides consistent padding and background

---

### 2. **Filter Bar**
```html
<div class="universal-filter-bar">
    <div class="universal-filter-inputs">
        <div class="universal-filter-item">
            <label>Label</label>
            <input type="text" class="universal-filter-input" placeholder="..." />
        </div>
        <div class="universal-filter-item">
            <label>Status</label>
            <select class="universal-filter-input">
                <option>All</option>
            </select>
        </div>
    </div>
    <div class="universal-filter-actions">
        <button class="universal-btn universal-btn-search">
            <i class="fas fa-search"></i> Search
        </button>
        <button class="universal-btn universal-btn-clear">
            <i class="fas fa-times"></i> Clear
        </button>
    </div>
</div>
```
- Replaces: `tragop-filter-bar`, `debt-filter-section`, `filter-row-debt`
- Responsive and flexible layout

---

### 3. **Data Table**
```html
<div class="universal-table-wrapper">
    <table class="universal-data-table">
        <thead>
            <tr>
                <th>Column 1</th>
                <th>Column 2</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td>Data 1</td>
                <td>Data 2</td>
            </tr>
        </tbody>
    </table>
</div>
```
- Replaces: `tragop-data-table`, `debt-table`
- Includes hover effects and consistent borders

---

### 4. **Status Badges**
```html
<span class="universal-badge universal-badge-success">Approved</span>
<span class="universal-badge universal-badge-warning">Pending</span>
<span class="universal-badge universal-badge-danger">Rejected</span>
<span class="universal-badge universal-badge-info">Active</span>
```
- Replaces: `badge-approved`, `badge-pending`, `badge-rejected`, `status-*`
- Consistent colors across all pages

---

### 5. **Buttons**
```html
<button class="universal-btn universal-btn-search">Search</button>
<button class="universal-btn universal-btn-clear">Clear</button>
<button class="universal-btn universal-btn-primary">Primary</button>
<button class="universal-btn universal-btn-danger">Delete</button>
<button class="universal-btn universal-btn-warning">Warning</button>
<button class="universal-btn universal-btn-info">Info</button>
```
- Replaces: `btn-filter`, `btn-search`, `btn-clear`, `btn-action`
- Consistent sizing and hover effects

---

### 6. **Action Dropdown**
```html
<div class="universal-action-dropdown">
    <button type="button" class="universal-action-toggle">
        Actions <i class="fas fa-chevron-down"></i>
    </button>
    <div class="universal-action-menu">
        <a href="#">View Details</a>
        <button onclick="doSomething()">Lock Account</button>
    </div>
</div>
```
- Replaces: `action-dropdown`, `btn-action-toggle`, `action-menu`
- Includes show/hide functionality

---

### 7. **Modal Dialog**
```html
<div class="universal-modal-overlay">
    <div class="universal-modal-container">
        <div class="universal-modal-header">
            <h3>Modal Title</h3>
            <button class="universal-modal-close">&times;</button>
        </div>
        <div class="universal-modal-body">
            <!-- Modal content -->
        </div>
        <div class="universal-modal-footer">
            <button class="universal-btn universal-btn-clear">Cancel</button>
            <button class="universal-btn universal-btn-primary">Save</button>
        </div>
    </div>
</div>
```
- For danger/red header: add class `danger` to `universal-modal-header`
- Replaces: `modal-overlay`, `modal-container`, `modal-header`

---

### 8. **Form Layout**
```html
<div class="universal-form-row">
    <div class="universal-form-group">
        <label>First Name</label>
        <input type="text" class="universal-form-control" />
    </div>
    <div class="universal-form-group">
        <label>Last Name</label>
        <input type="text" class="universal-form-control" />
    </div>
</div>
<div class="universal-form-row">
    <div class="universal-form-group full-width">
        <label>Email</label>
        <input type="email" class="universal-form-control" />
    </div>
</div>
```
- Responsive: stacks on mobile
- Use `full-width` class for single-column fields

---

### 9. **Detail Grid** (for view-only modals)
```html
<div class="universal-detail-grid">
    <div class="universal-detail-label">Account ID:</div>
    <div class="universal-detail-value">ABC123</div>
    
    <div class="universal-detail-label">Name:</div>
    <div class="universal-detail-value">John Doe</div>
    
    <div class="universal-detail-label">Status:</div>
    <div class="universal-detail-value">
        <span class="universal-badge universal-badge-success">Active</span>
    </div>
</div>
```
- Clean 2-column layout
- Automatically stacks on mobile

---

### 10. **Pagination**
```html
<div class="universal-pagination">
    <button class="universal-page-btn">&laquo;</button>
    <button class="universal-page-btn">1</button>
    <button class="universal-page-btn active">2</button>
    <button class="universal-page-btn">3</button>
    <button class="universal-page-btn">&raquo;</button>
</div>
```
- Add `active` class to current page
- Replaces: `pagination-wrapper`, `page-btn`

---

## 🔄 Migration Strategy

### Current State
Pages are using mixed class names:
- ✅ **TraGop.cshtml**: Uses `tragop-*` classes (kept for backward compatibility)
- ✅ **ThuHoiNo.cshtml**: Uses `debt-*` classes (kept for backward compatibility)
- ✅ **Members/Index.cshtml**: Uses `tragop-*` classes (kept for backward compatibility)

### Backward Compatibility
All old class names still work! The CSS includes aliases:
```css
/* These still work */
.tragop-page-container { }
.tragop-filter-bar { }
.tragop-data-table { }
.debt-collection-container { }
.debt-table { }
.action-dropdown { }
.btn-action-toggle { }
```

### Recommendation
- ✅ **Keep existing pages working** with current classes
- ✅ **Use universal-* classes for new pages**
- 🔧 **Gradually migrate** old pages during updates

---

## 📊 Benefits

### Before Refactoring
- ❌ Multiple filter bar styles: `tragop-filter-bar`, `debt-filter-section`, `orders-filter`, `withdrawals-filter`
- ❌ Multiple table styles: `tragop-data-table`, `debt-table`, `depositsTable`, `withdrawalsTable`
- ❌ Multiple badge styles: `badge-*`, `status-*`, table-specific badges
- ❌ ~10,000+ lines of CSS with lots of duplication

### After Refactoring
- ✅ **One unified filter bar** component
- ✅ **One unified table** component
- ✅ **Consistent badge** system
- ✅ **Responsive by default**
- ✅ **Easy to maintain**
- ✅ **Backward compatible**

---

## 🎨 Color Scheme

### Status Colors (Consistent across all components)
- 🟢 **Success/Approved**: `#d1e7dd` background, `#0f5132` text
- 🟡 **Warning/Pending**: `#fff3cd` background, `#856404` text
- 🔴 **Danger/Rejected**: `#f8d7da` background, `#842029` text
- 🔵 **Info/Active**: `#cfe2ff` background, `#084298` text

### Button Colors
- 🟢 **Search**: `#28a745` (green)
- 🟡 **Clear**: `#ffc107` (yellow)
- 🔵 **Primary**: `#007bff` (blue)
- 🔴 **Danger**: `#dc3545` (red)
- 🟠 **Warning**: `#fd7e14` (orange)
- 🔵 **Info**: `#17a2b8` (cyan)

---

## 📱 Responsive Design

All universal components are **mobile-friendly**:
- Filter bars stack vertically on mobile
- Tables scroll horizontally if needed
- Modals resize to 95% width on mobile
- Form rows stack on small screens
- Detail grids become single-column
- Action dropdowns adjust position

---

## 💡 Example: Creating a New Page

```html
@{
    ViewBag.Title = "My New Page";
}

<div class="universal-page-container">
    <!-- Filter Section -->
    <div class="universal-filter-bar">
        <div class="universal-filter-inputs">
            <div class="universal-filter-item">
                <label>Keyword</label>
                <input type="text" class="universal-filter-input" placeholder="Search..." />
            </div>
            <div class="universal-filter-item">
                <label>Status</label>
                <select class="universal-filter-input">
                    <option>All</option>
                    <option>Active</option>
                    <option>Inactive</option>
                </select>
            </div>
        </div>
        <div class="universal-filter-actions">
            <button class="universal-btn universal-btn-search">
                <i class="fas fa-search"></i> Search
            </button>
            <button class="universal-btn universal-btn-primary">
                <i class="fas fa-plus"></i> Add New
            </button>
        </div>
    </div>

    <!-- Data Table -->
    <div class="universal-table-wrapper">
        <table class="universal-data-table">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Name</th>
                    <th>Status</th>
                    <th>Actions</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>001</td>
                    <td>Example Item</td>
                    <td>
                        <span class="universal-badge universal-badge-success">Active</span>
                    </td>
                    <td>
                        <div class="universal-action-dropdown">
                            <button type="button" class="universal-action-toggle">
                                Actions <i class="fas fa-chevron-down"></i>
                            </button>
                            <div class="universal-action-menu">
                                <a href="#">Edit</a>
                                <button onclick="deleteItem('001')">Delete</button>
                            </div>
                        </div>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>

    <!-- Pagination -->
    <div class="universal-pagination">
        <button class="universal-page-btn">&laquo;</button>
        <button class="universal-page-btn active">1</button>
        <button class="universal-page-btn">2</button>
        <button class="universal-page-btn">3</button>
        <button class="universal-page-btn">&raquo;</button>
    </div>
</div>
```

---

## ✅ Checklist for New Pages

- [ ] Use `universal-page-container` as wrapper
- [ ] Use `universal-filter-bar` for filters
- [ ] Use `universal-data-table` for tables
- [ ] Use `universal-badge-*` for status indicators
- [ ] Use `universal-btn-*` for buttons
- [ ] Use `universal-modal-*` for popups
- [ ] Use `universal-action-dropdown` for action menus
- [ ] Use `universal-pagination` for page navigation
- [ ] Test on mobile/tablet (should be responsive automatically)

---

## 📝 Notes

1. **All existing pages continue to work** - no breaking changes!
2. **Gradual migration recommended** - update pages when making changes
3. **Consistent UI** - users get familiar interface across all pages
4. **Easier development** - copy/paste component patterns
5. **Better maintenance** - update one place, affects all pages using universal classes

---

## 🚀 Future Improvements

- [ ] Add universal card component
- [ ] Add universal breadcrumb component
- [ ] Add universal alert/notification component
- [ ] Add universal tab component
- [ ] Create component library documentation
