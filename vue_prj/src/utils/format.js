export const formatTime = (timeStr) => timeStr ? timeStr.substring(0, 5) : '-';

export const formatNumber = (val) =>
    (val == null || val === '') ? '-' : Number(val).toLocaleString('vi-VN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

export const formatDate = (dateStr) =>
    (!dateStr || dateStr.includes('0001-01-01')) ? '-' : new Date(dateStr).toLocaleDateString('vi-VN');