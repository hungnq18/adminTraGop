# Mobile Responsive Testing Checklist

## Device Testing Matrix

### iPhone Devices
- [ ] iPhone SE (375 x 667) - Portrait
- [ ] iPhone SE (667 x 375) - Landscape
- [ ] iPhone 12/13/14 (390 x 844) - Portrait
- [ ] iPhone 12/13/14 (844 x 390) - Landscape
- [ ] iPhone 12/13/14 Pro Max (428 x 926) - Portrait
- [ ] iPhone 12/13/14 Pro Max (926 x 428) - Landscape

### Android Devices
- [ ] Samsung Galaxy S21 (360 x 800) - Portrait
- [ ] Samsung Galaxy S21 (800 x 360) - Landscape
- [ ] Google Pixel 5 (393 x 851) - Portrait
- [ ] Google Pixel 5 (851 x 393) - Landscape

### Tablet Devices
- [ ] iPad (768 x 1024) - Portrait
- [ ] iPad (1024 x 768) - Landscape
- [ ] iPad Pro 11" (834 x 1194) - Portrait
- [ ] iPad Pro 11" (1194 x 834) - Landscape

## Functional Testing

### Navigation & Menu
- [ ] Hamburger menu icon displays on mobile (< 992px)
- [ ] Menu icon is easily tappable (min 44px)
- [ ] Sidebar slides in from left smoothly
- [ ] Sidebar overlay appears with transparency
- [ ] Tapping overlay closes the sidebar
- [ ] Sidebar width is appropriate (260-280px)
- [ ] Navigation items are readable
- [ ] Submenu expands/collapses correctly
- [ ] Menu closes when selecting a link
- [ ] Menu closes on window resize to desktop

### Header
- [ ] Header height adjusts appropriately
- [ ] Page title is readable but truncated if needed
- [ ] User info displays correctly
- [ ] User name hides on very small screens
- [ ] Menu toggle button is visible and functional
- [ ] Header stays sticky on scroll

### Statistics Cards
- [ ] Cards stack vertically on mobile
- [ ] Cards have appropriate padding
- [ ] Numbers are readable
- [ ] Labels don't overflow
- [ ] Icons scale appropriately
- [ ] Cards have touch-friendly spacing

### Tables
- [ ] Tables scroll horizontally
- [ ] Table has minimum width to maintain readability
- [ ] Scroll indicator shows (if implemented)
- [ ] Header row stays visible
- [ ] Font size is readable
- [ ] Action buttons are touch-friendly
- [ ] Column alignment is maintained

### Forms
- [ ] Form fields are full width on mobile
- [ ] Labels are visible and readable
- [ ] Input fields have adequate padding
- [ ] Dropdowns work correctly
- [ ] Date pickers are mobile-friendly
- [ ] Checkboxes are large enough (min 1.25rem)
- [ ] Radio buttons are large enough
- [ ] Form buttons are full width
- [ ] Validation messages display correctly
- [ ] Submit button is easily accessible

### Filters & Search
- [ ] Filter section displays properly
- [ ] Date inputs work on mobile browsers
- [ ] Select dropdowns are functional
- [ ] Search button is full width
- [ ] Results update correctly

### Modals
- [ ] Modals are properly sized for mobile
- [ ] Modal content doesn't overflow
- [ ] Close button is accessible
- [ ] Modal forms work correctly
- [ ] Modal scrolls if content is long
- [ ] Modal doesn't cause page scroll issues

### Buttons & Actions
- [ ] All buttons meet 44px minimum touch target
- [ ] Button text is readable
- [ ] Icon buttons have adequate size
- [ ] Button groups display correctly
- [ ] Disabled state is visible
- [ ] Loading states show properly
- [ ] Hover states work (or disabled on touch)

## Visual Testing

### Typography
- [ ] All text is readable at mobile sizes
- [ ] Font sizes scale appropriately
- [ ] Line height is comfortable
- [ ] Text doesn't overflow containers
- [ ] Headings have proper hierarchy

### Spacing
- [ ] Padding is appropriate for touch
- [ ] Margins don't cause overflow
- [ ] White space is balanced
- [ ] Elements aren't cramped

### Colors & Contrast
- [ ] Text has sufficient contrast
- [ ] Links are distinguishable
- [ ] Disabled states are clear
- [ ] Error states are visible
- [ ] Success states are noticeable

### Layout
- [ ] No horizontal scrolling (except tables)
- [ ] Content fits within viewport
- [ ] Images scale correctly
- [ ] Icons maintain aspect ratio
- [ ] Grid layouts adapt properly

## Performance Testing

### Loading
- [ ] Page loads quickly on 3G
- [ ] Initial render is fast
- [ ] No content jumping during load
- [ ] Images load progressively
- [ ] Fonts load without FOUT

### Interactions
- [ ] Menu opens/closes smoothly
- [ ] Scrolling is smooth
- [ ] Tap responses are immediate
- [ ] Animations don't lag
- [ ] No jank during interactions

### Memory
- [ ] Page doesn't cause browser slowdown
- [ ] Menu toggle doesn't leak memory
- [ ] Event listeners are cleaned up
- [ ] No excessive repaints

## Accessibility Testing

### Touch Targets
- [ ] All interactive elements min 44px
- [ ] Adequate spacing between targets
- [ ] Buttons don't overlap
- [ ] Links are easy to tap

### Screen Readers
- [ ] Navigation is logical
- [ ] Form labels are associated
- [ ] Buttons have descriptive text
- [ ] Images have alt text

### Keyboard Navigation
- [ ] Tab order is logical
- [ ] Focus indicators are visible
- [ ] All functions accessible via keyboard
- [ ] No keyboard traps

## Browser Testing

### iOS Safari
- [ ] All features work
- [ ] Scrolling is smooth
- [ ] Form inputs work correctly
- [ ] Viewport height issues handled

### Chrome Mobile
- [ ] All features work
- [ ] Menu animations smooth
- [ ] Forms work correctly
- [ ] Tables scroll properly

### Firefox Mobile
- [ ] All features work
- [ ] Styles render correctly
- [ ] JavaScript functions properly

### Samsung Internet
- [ ] All features work
- [ ] Layout is correct
- [ ] Touch events work

## Specific Page Testing

### Dashboard / Statistics
- [ ] Stats cards display properly
- [ ] Charts are responsive (if present)
- [ ] Filters work correctly
- [ ] Data tables scroll

### Products
- [ ] Product list displays correctly
- [ ] Product images scale properly
- [ ] Add product form works
- [ ] Edit product form works
- [ ] Delete confirmation works

### Orders
- [ ] Order list displays correctly
- [ ] Order details show properly
- [ ] Filter/search works
- [ ] Status updates work
- [ ] Order actions are accessible

### Members
- [ ] Member list displays correctly
- [ ] Member cards stack properly
- [ ] Add member form works
- [ ] Edit member form works

### Transactions
- [ ] Transaction list scrolls
- [ ] Date filters work
- [ ] Amount displays correctly
- [ ] Transaction details show properly

## Edge Cases

### Long Content
- [ ] Long product names truncate or wrap
- [ ] Long addresses display properly
- [ ] Long descriptions are readable
- [ ] Long numbers don't break layout

### Empty States
- [ ] Empty tables display message
- [ ] Empty lists show placeholder
- [ ] No data states are clear

### Error States
- [ ] Network errors display properly
- [ ] Form errors are visible
- [ ] 404 pages work on mobile
- [ ] Error messages are readable

### Special Characters
- [ ] Unicode characters display
- [ ] Emojis render correctly
- [ ] Currency symbols show properly
- [ ] Special chars don't break layout

## Orientation Changes

### Portrait to Landscape
- [ ] Layout adapts smoothly
- [ ] No content hidden
- [ ] Menu behaves correctly
- [ ] Forms remain usable

### Landscape to Portrait
- [ ] Layout adapts smoothly
- [ ] Content reflows correctly
- [ ] Navigation works
- [ ] No layout breaks

## Common Issues Checklist

### If menu doesn't work:
- [ ] Check jQuery is loaded
- [ ] Verify script order in _Layout.cshtml
- [ ] Check browser console for errors
- [ ] Verify class names match CSS

### If layout breaks:
- [ ] Check viewport meta tag
- [ ] Verify media queries
- [ ] Check for fixed widths
- [ ] Inspect element padding/margins

### If text is too small:
- [ ] Check font-size in media queries
- [ ] Verify rem/em calculations
- [ ] Check zoom is enabled in viewport

### If buttons hard to tap:
- [ ] Verify min-height: 44px
- [ ] Check padding on buttons
- [ ] Verify touch-action CSS

## Sign-off

### Developer Testing
- [ ] All features tested locally
- [ ] Multiple browsers tested
- [ ] Multiple devices tested
- [ ] Console errors resolved

### QA Testing
- [ ] Functional testing complete
- [ ] Visual testing complete
- [ ] Performance testing complete
- [ ] Accessibility testing complete

### Client Review
- [ ] Client has tested on their devices
- [ ] Feedback incorporated
- [ ] Final approval received

## Notes Section
```
Date: _______________
Tester: _______________
Device Used: _______________
Browser: _______________
OS Version: _______________

Issues Found:
1. 
2. 
3. 

Resolved:
1. 
2. 
3. 

Outstanding:
1. 
2. 
3. 
```

---

**Testing Version**: 1.0  
**Last Updated**: October 15, 2025  
**Next Review**: [Date]
