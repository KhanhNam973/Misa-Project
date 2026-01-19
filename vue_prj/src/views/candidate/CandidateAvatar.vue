<script setup>
import { computed } from 'vue';

    const props = defineProps({
        fullName: { type: String, default: "" },
        id: { type: [String, Number], default: null }
    });

    // Logic lấy chữ cái đầu
    const initials = computed(() => {
        if (!props.fullName) return "";
        const parts = props.fullName.trim().split(/\s+/);
        if (parts.length === 1) return parts[0].charAt(0).toUpperCase();
        const first = parts[0].charAt(0).toUpperCase();
        const last = parts[parts.length - 1].charAt(0).toUpperCase();
        return `${first}${last}`;
    });

    // Logic chọn màu dựa trên ID hoặc Tên
    const colorClass = computed(() => {
        const seed = props.id 
            ? parseInt(props.id) 
            : (props.fullName.charCodeAt(0) + props.fullName.charCodeAt(props.fullName.length - 1));
        return `color-${seed % 8}`;
    });
</script>

<template>
    <div class="candidate-avatar-container">
        <span v-if="initials" class="candidate-avatar" :class="colorClass">
            {{ initials }}
        </span>
        <span class="full-name-text">{{ fullName }}</span>
    </div>
</template>

<style scoped>
    .candidate-avatar-container {
        display: flex;
        align-items: center;
    }
    .candidate-avatar {
        width: 32px;
        height: 32px;
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 13px;
        font-weight: 600;
        color: white;
        flex-shrink: 0;
    }
    .full-name-text {
        font-weight: 600;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
    }

    /* Bảng màu */
    .color-0 { background-color: #f87171; }
    .color-1 { background-color: #fb923c; }
    .color-2 { background-color: #fbbf24; }
    .color-3 { background-color: #4ade80; }
    .color-4 { background-color: #22d3ee; }
    .color-5 { background-color: #818cf8; }
    .color-6 { background-color: #a78bfa; }
    .color-7 { background-color: #f472b6; }
</style>