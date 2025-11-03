// DON HANG TRA GOP
const statusTraGop = {
  'Được duyệt': 'status-green',
  'Từ chối': 'status-red',
  'Chờ duyệt': 'status-gray'
};

function updateTraGopSelect(select) {
  select.classList.remove(...Object.values(statusTraGop));

  const value = select.value.trim();

  const statusClass = statusTraGop[value];
  if (statusClass) {
    select.classList.add(statusClass);
  }

  const row = select.closest('tr');
  const traTruocBtn = row?.querySelector('.btn-tra-truoc');
  if (!traTruocBtn) return;

  if (value === 'Được duyệt') {
    traTruocBtn.classList.add('active');
    traTruocBtn.setAttribute('data-bs-toggle', 'modal');
    traTruocBtn.setAttribute('data-bs-target', '#modalTraTruoc');
  } else {
    traTruocBtn.classList.remove('active');
    traTruocBtn.removeAttribute('data-bs-toggle');
    traTruocBtn.removeAttribute('data-bs-target');
  }
}

// DON HANG SI & DON HANG DOI DIEM
const statusHangSi = {
  'Đã thanh toán': 'status-green',
  'Đã giao hàng': 'status-green',
  'Chưa thanh toán': 'status-gray',
  'Đang chờ xác nhận': 'status-yellow',
  'Hàng đang được giao': 'status-blue'
};

const statusHangSiClasses = Array.from(new Set(Object.values(statusHangSi)));

function updateHangSiSelect(select) {
  select.classList.remove(...statusHangSiClasses);

  const value = select.value.trim();
  const statusClass = statusHangSi[value];

  if (statusClass) {
    select.classList.add(statusClass);
  }
}

// DON HANG KHU VUC
const statusHangKhuVuc = {
  'Gần đến hạn trả góp': 'status-yellow',
  'Trả góp đầy đủ': 'status-green',
  'Đã hoàn tất trả góp': 'status-gray',
  'Quá hạn trả góp': 'status-red'
};

const statusHangKhuVucClass = Array.from(new Set(Object.values(statusHangKhuVuc)));

function updateKhuVucSelect(select) {
  select.classList.remove(...statusHangKhuVucClass);

  const value = select.value.trim();
  const statusClass = statusHangKhuVuc[value];

  if (statusClass) {
    select.classList.add(statusClass);
  }
}

document.addEventListener('DOMContentLoaded', () => {
  const select1 = document.querySelectorAll('#table1 .status-select');
  const select23 = document.querySelectorAll('#table2 .status-select, #table3 .status-select');
  const select4 = document.querySelectorAll('#table4 .status-select');

  select1.forEach((select) => {
    updateTraGopSelect(select);
    select.addEventListener('change', () => updateTraGopSelect(select));
  });

  select23.forEach((select) => {
    updateHangSiSelect(select);
    select.addEventListener('change', () => updateHangSiSelect(select));
  });

  select4.forEach((select) => {
    updateKhuVucSelect(select);
    select.addEventListener('change', () => updateKhuVucSelect(select));
  });
});
