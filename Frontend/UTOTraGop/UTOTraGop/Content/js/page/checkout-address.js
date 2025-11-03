// ═══════════════════════════════════════════════════════════════
// CHECKOUT ADDRESS - Cascade Dropdown (Tỉnh → Quận → Phường)
// Gọi trực tiếp API External: https://provinces.open-api.vn
// ═══════════════════════════════════════════════════════════════

(function() {
    'use strict';

    // API External - Gọi trực tiếp từ frontend
    const API_BASE = 'https://provinces.open-api.vn/api';
    
    // Cache elements
    let $province, $district, $ward;
    
    // Initialize
    $(document).ready(function() {
        initElements();
        loadProvinces();
        bindEvents();
    });
    
    // Initialize form elements
    function initElements() {
        $province = $('#selectProvince');
        $district = $('#selectDistrict');
        $ward = $('#selectWard');
    }
    
    // Bind change events
    function bindEvents() {
        // Khi chọn tỉnh → load quận/huyện
        $province.on('change', function() {
            const provinceCode = $(this).val();
            const provinceName = $(this).find('option:selected').text();
            
            // Reset district & ward
            resetDropdown($district, 'Chọn Quận/Huyện');
            resetDropdown($ward, 'Chọn Phường/Xã');
            
            if (provinceCode) {
                // Update hidden input
                $('#inputCity').val(provinceName);
                
                // Load districts
                loadDistricts(provinceCode);
            } else {
                $('#inputCity').val('');
            }
        });
        
        // Khi chọn quận/huyện → load phường/xã
        $district.on('change', function() {
            const districtCode = $(this).val();
            const districtName = $(this).find('option:selected').text();
            
            // Reset ward
            resetDropdown($ward, 'Chọn Phường/Xã');
            
            if (districtCode) {
                // Update hidden input
                $('#inputDistrict').val(districtName);
                
                // Load wards
                loadWards(districtCode);
            } else {
                $('#inputDistrict').val('');
            }
        });
        
        // Khi chọn phường/xã → update hidden input
        $ward.on('change', function() {
            const wardName = $(this).find('option:selected').text();
            
            if ($(this).val()) {
                $('#inputWard').val(wardName);
            } else {
                $('#inputWard').val('');
            }
        });
    }
    
    // Load provinces - API: GET /p/
    function loadProvinces() {
        showLoading($province);
        
        $.ajax({
            url: API_BASE + '/p/',
            type: 'GET',
            dataType: 'json',
            success: function(data) {
                if (Array.isArray(data)) {
                    populateDropdown($province, data, 'code', 'name', 'Chọn Tỉnh/Thành phố');
                } else {
                    showError($province, 'Không thể tải danh sách tỉnh/thành phố');
                }
            },
            error: function(xhr, status, error) {
                console.error('Error loading provinces:', error);
                showError($province, 'Lỗi khi tải danh sách tỉnh/thành phố');
            }
        });
    }
    
    // Load districts by province code - API: GET /p/{province_code}?depth=2
    function loadDistricts(provinceCode) {
        showLoading($district);
        
        $.ajax({
            url: API_BASE + '/p/' + provinceCode + '?depth=2',
            type: 'GET',
            dataType: 'json',
            success: function(data) {
                if (data && Array.isArray(data.districts)) {
                    populateDropdown($district, data.districts, 'code', 'name', 'Chọn Quận/Huyện');
                } else {
                    showError($district, 'Không thể tải danh sách quận/huyện');
                }
            },
            error: function(xhr, status, error) {
                console.error('Error loading districts:', error);
                showError($district, 'Lỗi khi tải danh sách quận/huyện');
            }
        });
    }
    
    // Load wards by district code - API: GET /d/{district_code}?depth=2
    function loadWards(districtCode) {
        showLoading($ward);
        
        $.ajax({
            url: API_BASE + '/d/' + districtCode + '?depth=2',
            type: 'GET',
            dataType: 'json',
            success: function(data) {
                if (data && Array.isArray(data.wards)) {
                    populateDropdown($ward, data.wards, 'code', 'name', 'Chọn Phường/Xã');
                } else {
                    showError($ward, 'Không thể tải danh sách phường/xã');
                }
            },
            error: function(xhr, status, error) {
                console.error('Error loading wards:', error);
                showError($ward, 'Lỗi khi tải danh sách phường/xã');
            }
        });
    }
    
    // Populate dropdown with data
    function populateDropdown($element, data, valueField, textField, placeholder) {
        $element.empty();
        $element.append('<option value="">' + placeholder + '</option>');
        
        if (Array.isArray(data)) {
            data.forEach(function(item) {
                $element.append(
                    '<option value="' + item[valueField] + '">' + item[textField] + '</option>'
                );
            });
        }
        
        $element.prop('disabled', false);
    }
    
    // Reset dropdown to initial state
    function resetDropdown($element, placeholder) {
        $element.empty();
        $element.append('<option value="">' + placeholder + '</option>');
        $element.prop('disabled', true);
    }
    
    // Show loading state
    function showLoading($element) {
        $element.empty();
        $element.append('<option value="">Đang tải...</option>');
        $element.prop('disabled', true);
    }
    
    // Show error state
    function showError($element, message) {
        $element.empty();
        $element.append('<option value="">' + message + '</option>');
        $element.prop('disabled', true);
    }
    
})();