<template>
    <div class="base-filter-menu" v-if="modelValue" :style="menuStyle">
        <div class="menu-item" @click="handleAction('sort-none')">
            <i class="icon-shift icon-no-sort"></i> <span>Không sắp xếp</span>
        </div>
        <div class="menu-item" @click="handleAction('sort-asc')">
            <i class="icon-shift icon-sort-asc"></i> <span>Tăng dần</span>
        </div>
        <div class="menu-item" @click="handleAction('sort-desc')">
            <i class="icon-shift icon-sort-desc"></i> <span>Giảm dần</span>
        </div>

        <div class="divider"></div>

        <div class="menu-item" @click="handleAction('pin')">
            <i class="icon-shift icon-pin"></i> <span>Ghim cột</span>
        </div>
        <div class="menu-item" @click="handleAction('unpin')">
            <i class="icon-shift icon-unpin"></i> <span>Bỏ ghim cột</span>
        </div>
    </div>
</template>

<script setup>
import { computed } from 'vue';

const props = defineProps({
    modelValue: Boolean, // Trạng thái ẩn hiện
    position: Object,    // Tọa độ { top, left }
});

const emit = defineEmits(['update:modelValue', 'action']);

const menuStyle = computed(() => ({
    top: `${props.position.top || 0}px`,
    left: `${props.position.left || 0}px`,
}));

const handleAction = (type) => {
    emit('action', type);
    emit('update:modelValue', false); // Đóng menu sau khi chọn
};
</script>

<style scoped>
.base-filter-menu {
    position: fixed;
    background: #fff;
    border-radius: 4px;
    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
    min-width: 180px;
    z-index: 9999;
    padding: 4px 0;
}

.menu-item {
    padding: 10px 16px;
    display: flex;
    align-items: center;
    gap: 12px;
    cursor: pointer;
    font-size: 14px;
    color: #1f2937;
}

.menu-item:hover {
    background: #f3f4f6;
}

.divider {
    height: 1px;
    background: #e5e7eb;
    margin: 4px 0;
}
</style>