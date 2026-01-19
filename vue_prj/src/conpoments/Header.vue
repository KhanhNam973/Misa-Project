<script setup>
import { ref } from 'vue';
import { shiftService } from '@/services/shift_service';
import { shiftFilterProcess } from '@/services/shift/shift_filter_process';// Điều chỉnh đường dẫn file process của bạn

// Trạng thái để tránh người dùng click liên tục khi đang tải
const isDownloading = ref(false);

/**
 * Hàm xử lý tải Excel
 */
const handleExportExcel = async () => {
    if (isDownloading.value) return;

    try {
        isDownloading.value = true;

        // 1. Lấy trạng thái filter mới nhất đã lưu ở LocalStorage
        const currentFilter = shiftFilterProcess.loadFromStorage();

        // 2. Gọi hàm xuất file
        await shiftService.exportExcel(currentFilter);

    } catch (error) {
        console.error("Lỗi xuất khẩu:", error);
        alert("Có lỗi xảy ra khi xuất tệp. Vui lòng thử lại!");
    } finally {
        isDownloading.value = false;
    }
};
</script>
<template>
    <header class="display-flex align-items-center justify-content-between p-12 header-main-style">

        <div class="display-flex align-items-center header-left-wrapper pl-16">
            <div class="mr-16 icon-tabs header-content-item"></div>
            <div class="icon-produce mr-8 header-content-item"></div>
            <div class="text-bold mr-24 header-content-item fz-18">Sản xuất</div>

            <div class="display-flex align-items-center cursor-pointer">
                <span class="mr-8 fz-14 color-black fw-700">Công ty cổ phần Misa 234</span>
                <i class="arrow-draw down small"></i>
            </div>
        </div>

        <div class="display-flex align-items-center header-right-wrapper pr-16">
            <div class="display-flex align-items-center header-right-wrapper pr-16">
                <div class="icon-header icon-download mr-16 cursor-pointer" :class="{ 'opacity-50': isDownloading }"
                    title="Xuất khẩu (Excel)" @click="handleExportExcel"></div>

            </div>
            <div class="icon-package mr-16"></div>
            <div class="icon-user-control mr-16"></div>
            <div class="icon-shift icon-bell mr-16 position-relative"></div>
            <div class="icon-shift icon-question mr-16"></div>
            <div class="icon-sidebar icon-dot-horizontal mr-16"></div>
            <div class="icon-knowledge mr-20"></div>

            <div class="login-avatar">
                <img src="../assets/images/silver wolf.png" alt="Ảnh đại diện người dùng">
            </div>
        </div>
    </header>
</template>

<style scoped>
/* Cập nhật màu sắc chuẩn xác từ ảnh DevTools */
.color-black {
    color: #111827;
}

/* Đảm bảo font chữ Inter hoặc tương đương để hiển thị đẹp nhất */
.fz-14 {
    font-size: 13px;
    font-family: 'Inter', sans-serif;
}

/* Khoảng cách giữa các thành phần Header đã tăng thêm */
.mr-32 {
    margin-right: 32px;
}

.mr-20 {
    margin-right: 20px;
}

.mr-28 {
    margin-right: 28px;
}

/* Giữ nguyên style mũi tên */
.arrow-draw.small {
    width: 5px;
    height: 5px;
    border-right: 1.5px solid black;
    border-bottom: 1.5px solid black;
    transform: rotate(45deg);
    margin-top: -2px;
}

.cursor-pointer {
    cursor: pointer;
}

.icon-download:hover {
    background-color: #9ca3af;
    /* Hiệu ứng hover nhẹ */
    border-radius: 4px;
}

.opacity-50 {
    opacity: 0.5;
    cursor: not-allowed;
}
</style>