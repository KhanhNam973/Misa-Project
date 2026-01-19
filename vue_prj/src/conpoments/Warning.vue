<script setup>
defineProps({
    message: { type: String, default: '' },
    isError: { type: Boolean, default: false },
    type: { type: String, default: 'warning' }
});
defineEmits(['close', 'confirm']);
</script>

<template>
    <div class="m-dialog-overlay">
        <div class="m-dialog-container">
            <div class="icon-shift icon-close" @click="$emit('close')"></div>

            <div class="m-dialog-content-container">
                <div class="m-dialog-header">
                    <div :class="isError ? 'icon-error' : 'icon-warning'"></div>
                    <div class="m-dialog-title">
                        {{ type === 'confirm' ? 'Xóa ca làm việc' : 'Cảnh báo!' }}
                    </div>
                </div>
                <div>
                    <div class="m-dialog-message" v-html="message"></div>
                </div>
            </div>

            <div class="m-dialog-footer">
                <button v-if="type === 'confirm'" class="m-btn-white mr-8" @click="$emit('close')">
                    Hủy
                </button>

                <button :class="type === 'confirm' ? 'm-btn-red' : 'm-btn-green'"
                    @click="type === 'confirm' ? $emit('confirm') : $emit('close')">
                    {{ type === 'confirm' ? 'Xóa' : 'Đóng' }}
                </button>

            </div>
        </div>
    </div>
</template>

<style scoped>
/* Giữ nguyên toàn bộ CSS cũ của bạn */
.m-dialog-overlay {
    position: fixed;
    inset: 0;
    background: rgba(0, 0, 0, 0.5);
    display: flex;
    align-items: center;
    justify-content: center;
    z-index: 9999;
}

.m-dialog-container {
    position: relative;
    width: 432px;
    /* Bỏ height cố định 136px để nó co giãn theo nội dung nếu tin nhắn dài */
    min-height: 136px;
    background: #fff;
    border-radius: 3px;
    padding: 16px;
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
    box-sizing: border-box;
    display: flex;
    flex-direction: column;
}

.m-dialog-header {
    display: flex;
    align-items: center;
    margin-bottom: 8px;
    gap: 12px;
}

.m-dialog-title {
    font-size: 18px;
    font-weight: 700;
    color: #111;
}

.m-dialog-message {
    font-size: 14px;
    color: #111;
    line-height: 20px;
}

.m-dialog-footer {
    display: flex;
    justify-content: flex-end;
    margin-top: auto;
}

.icon-close {
    position: absolute;
    top: 12px;
    right: 12px;
    cursor: pointer;
}

.m-btn-green {
    height: 34px;
    padding: 0 20px;
    background-color: #009b71;
    color: #fff;
    border: none;
    border-radius: 3px;
    font-weight: 500;
    cursor: pointer;
}

.m-btn-red {
    height: 34px;
    padding: 0 20px;
    background-color: #dc2626;
    color: #fff;
    border: none;
    border-radius: 3px;
    font-weight: 500;
    cursor: pointer;
}

/* Bổ sung thêm CSS cho nút Hủy và khoảng cách */
.m-btn-white {
    height: 34px;
    padding: 0 20px;
    background-color: #fff;
    color: #111;
    border: 1px solid #bababa;
    border-radius: 3px;
    font-weight: 500;
    cursor: pointer;
}

.m-btn-white:hover {
    background-color: #f6f6f6;
}

.mr-8 {
    margin-right: 8px;
}
</style>