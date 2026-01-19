<template>
    <Teleport to="body">
        <div class="advanced-filter-popup" v-if="modelValue" :style="menuStyle" ref="popupRef">
            <div class="filter-header">
                <div class="filter-title">Lọc {{ columnLabel }}</div>
                <div class="filter-close-icon icon-shift icon-close" @click="close"></div>
            </div>

            <div class="filter-body">
                <template v-if="filterType === 'string' || filterType === 'number' || filterType === 'date'">
                    <div class="filter-row">
                        <div class="m-select-wrapper">
                            <select v-model="localFilterType" class="m-select">
                                <option v-if="filterType === 'string'" :value="1">Chứa</option>
                                <option v-if="filterType === 'string'" :value="2">Không chứa</option>
                                <option v-if="filterType === 'string'" :value="3">Bắt đầu với</option>
                                <option v-if="filterType === 'string'" :value="4">Kết thúc với</option>
                                <option v-if="filterType === 'number' || filterType === 'date'" :value="1">Bằng</option>
                                <option v-if="filterType === 'number' || filterType === 'date'" :value="2">Khác</option>
                                <option v-if="filterType === 'number' || filterType === 'date'" :value="3">Nhỏ hơn
                                </option>
                                <option v-if="filterType === 'number' || filterType === 'date'" :value="4">Nhỏ hơn hoặc
                                    bằng</option>
                                <option v-if="filterType === 'number' || filterType === 'date'" :value="5">Lớn hơn
                                </option>
                            </select>
                            <span class="icon-shift icon-arrow-dropdown"></span>
                        </div>
                    </div>
                    <div class="filter-row">
                        <div v-if="filterType === 'date'" class="date-input-wrapper">
                            <input type="text" v-model="displayDate" class="m-input date-input" placeholder="__/__/____"
                                @input="handleDateInput" @keyup.enter="handleApply" maxlength="10" readonly />
                            <input type="date" ref="datePickerRef" v-model="localValue" class="hidden-date-input"
                                @change="handleDateChange" />
                            <i class="icon-shift icon-calendar" @click="openDatePicker"></i>
                        </div>
                        <input v-else :type="filterType === 'number' ? 'number' : 'text'" v-model="localValue"
                            class="m-input" placeholder="Nhập giá trị lọc" @keyup.enter="handleApply" />
                    </div>
                </template>

                <template v-else-if="filterType === 'boolean'">
                    <div class="filter-row">
                        <div class="m-select-wrapper">
                            <select v-model="localValue" class="m-select">
                                <option :value="false">Đang sử dụng</option>
                                <option :value="true">Ngừng sử dụng</option>
                            </select>
                            <span class="icon-shift icon-arrow-dropdown"></span>
                        </div>
                    </div>
                </template>
            </div>

            <div class="filter-footer">
                <button class="m-btn btn-clear" @click="handleClear">Bỏ lọc</button>
                <div class="flex-grow"></div>
                <button class="m-btn btn-cancel" @click="close">Hủy</button>
                <button class="m-btn btn-apply" @click="handleApply">Áp dụng</button>
            </div>
        </div>
    </Teleport>
</template>

<style scoped>
/* --- PHẦN BỔ SUNG CHO SELECT ICON --- */
.m-select-wrapper {
    position: relative;
    width: 100%;
}

/* Tìm đến class này trong style của bạn và cập nhật */
.icon-arrow-dropdown {
    position: absolute;
    right: 12px;
    top: 50%;
    transform: translateY(-50%);
    width: 12px;
    height: 6px;
    background-color: #666;
    -webkit-mask-position: -204px -23px;
    mask-position: -204px -23px;

    pointer-events: none;
    transition: background-color 0.2s;
}

/* Khi mở menu */
.m-select:focus+.icon-arrow-dropdown {
    mask-position: -184px -23px;
    background-color: #009b71;
}

.advanced-filter-popup {
    position: fixed;
    background: #fff;
    border-radius: 4px;
    box-shadow: 0 3px 12px rgba(0, 0, 0, 0.16);
    width: 350px;
    z-index: 10000;
    padding: 20px 16px;
    border: 1px solid #babec5;
    font-family: inherit;
}

.filter-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
}

.filter-title {
    font-size: 18px;
    font-weight: 500;
    color: #111;
}

.filter-close-icon {
    cursor: pointer;
    font-size: 20px;
    color: #666;
}

.filter-close-icon:hover {
    color: #000;
}

.filter-row {
    margin-bottom: 16px;
}

.date-input-wrapper {
    position: relative;
}

.date-input-wrapper .icon-calendar {
    position: absolute;
    right: 12px;
    top: 50%;
    transform: translateY(-50%);
    width: 12px;
    height: 14px;
    background-color: #666;
    cursor: pointer;
    mask-position: -370px -1px;
}

.date-input-wrapper .icon-calendar:hover {
    background-color: #009b71;
}

.hidden-date-input {
    position: absolute;
    opacity: 0;
    pointer-events: none;
    width: 0;
    height: 0;
}

.m-select,
.m-input {
    width: 100%;
    height: 36px;
    border: 1px solid #babec5;
    border-radius: 3px;
    padding: 0 12px;
    font-size: 14px;
    outline: none;
    box-sizing: border-box;
    font-weight: 500;
}

/* Cập nhật riêng cho m-select để ẩn mũi tên mặc định */
.m-select {
    padding-right: 35px;
    appearance: none;
    background-color: #fff;
    cursor: pointer;
}

.date-input {
    padding-right: 36px;
    cursor: pointer;
}

.m-input:focus,
.m-select:focus {
    border-color: #2ca01c;
}

.m-input::placeholder {
    color: #9e9e9e;
}

.filter-footer {
    display: flex;
    align-items: center;
    margin-top: 20px;
    column-gap: 8px;
}

.m-btn {
    height: 34px;
    padding: 0 16px;
    border-radius: 3px;
    font-size: 14px;
    cursor: pointer;
    border: 1px solid transparent;
    transition: all 0.2s;
}

.btn-clear {
    background: #f2f2f2;
    color: #111;
    border: none;
}

.btn-clear:hover {
    background: #d2d2d2;
}

.btn-cancel {
    background: #fff;
    border: 1px solid #babec5;
    color: #111;
}

.btn-cancel:hover {
    background: #f2f2f2;
}

.btn-apply {
    background: #009b71;
    color: #fff;
    border: none;
}

.btn-apply:hover {
    background: #007d5a;
}

.flex-grow {
    flex: 1;
}
</style>

<script setup>
import { computed, ref, watch, nextTick, onBeforeUnmount } from 'vue';

const props = defineProps({
    modelValue: Boolean,
    position: Object,
    columnField: String,
    columnLabel: String,
    filterType: String,
    currentValue: [String, Number, Boolean],
    currentType: Number
});

const emit = defineEmits(['update:modelValue', 'apply', 'clear']);

const localValue = ref(null);
const localFilterType = ref(1);
const popupRef = ref(null);
const targetElement = ref(null);
const datePickerRef = ref(null);
const displayDate = ref('');

const handleScroll = () => {
    if (props.modelValue) {
        adjustPopupPosition();
    }
};

const removeScrollListeners = () => {
    const tableContainer = document.querySelector('.table-wrapper');
    if (tableContainer) {
        tableContainer.removeEventListener('scroll', handleScroll);
    }
    window.removeEventListener('scroll', handleScroll);
};

const menuStyle = ref({
    top: '0px',
    left: '0px',
});

// Convert yyyy-mm-dd -> dd/mm/yyyy
const convertToDisplayDate = (dateStr) => {
    if (!dateStr) return '';
    const parts = dateStr.split('-');
    if (parts.length === 3) {
        return `${parts[2]}/${parts[1]}/${parts[0]}`;
    }
    return dateStr;
};

// Convert dd/mm/yyyy -> yyyy-mm-dd
const convertToApiDate = (dateStr) => {
    if (!dateStr) return '';
    const parts = dateStr.split('/');
    if (parts.length === 3) {
        return `${parts[2]}-${parts[1]}-${parts[0]}`;
    }
    return dateStr;
};

// Auto format date input khi gõ tay
const handleDateInput = (e) => {
    let value = e.target.value.replace(/[^\d]/g, '');

    if (value.length >= 2) {
        value = value.substring(0, 2) + '/' + value.substring(2);
    }
    if (value.length >= 5) {
        value = value.substring(0, 5) + '/' + value.substring(5, 9);
    }

    displayDate.value = value;

    // Nếu đã nhập đủ dd/mm/yyyy thì convert sang yyyy-mm-dd
    if (value.length === 10) {
        localValue.value = convertToApiDate(value);
    }
};

// Xử lý khi chọn ngày từ date picker
const handleDateChange = () => {
    displayDate.value = convertToDisplayDate(localValue.value);
};

// Mở date picker khi click icon calendar
const openDatePicker = () => {
    if (datePickerRef.value) {
        datePickerRef.value.showPicker();
    }
};

const findTargetElement = () => {
    if (!props.columnField) return;

    const headers = document.querySelectorAll('.main-table thead th');
    for (const header of headers) {
        if (header.getAttribute('data-col') === props.columnField) {
            targetElement.value = header;
            break;
        }
    }
};

const adjustPopupPosition = () => {
    if (!popupRef.value || !targetElement.value) return;

    const popup = popupRef.value;
    const targetRect = targetElement.value.getBoundingClientRect();
    const popupRect = popup.getBoundingClientRect();
    const viewportWidth = window.innerWidth;
    const viewportHeight = window.innerHeight;

    let top = targetRect.bottom + 5;
    let left = targetRect.left;

    if (left + popupRect.width > viewportWidth) {
        left = viewportWidth - popupRect.width - 10;
    }

    if (left < 10) {
        left = 10;
    }

    if (top + popupRect.height > viewportHeight) {
        const topPosition = targetRect.top - popupRect.height - 5;
        if (topPosition > 10) {
            top = topPosition;
        } else {
            top = viewportHeight - popupRect.height - 10;
        }
    }

    if (top < 10) {
        top = 10;
    }

    menuStyle.value = {
        top: `${top}px`,
        left: `${left}px`,
    };
};



const addScrollListeners = () => {
    const tableContainer = document.querySelector('.table-wrapper');
    if (tableContainer) {
        tableContainer.addEventListener('scroll', handleScroll);
    }
    window.addEventListener('scroll', handleScroll);
};

onBeforeUnmount(() => {
    removeScrollListeners();
});

const close = () => emit('update:modelValue', false);

const handleApply = () => {
    let submitValue = localValue.value;

    // ÉP KIỂU THEO FILTER TYPE
    if (props.filterType === 'number' && submitValue !== null && submitValue !== '') {
        submitValue = Number(submitValue);
    }

    emit('apply', {
        field: props.columnField,
        value: submitValue,
        type: localFilterType.value
    });

    close();
};

const handleClear = () => {
    emit('clear', props.columnField);
    close();
};
watch(
    [() => props.modelValue, () => props.columnField],
    ([isShown, field]) => {
        if (isShown) {
            if (props.filterType === 'date' && props.currentValue) {
                localValue.value = props.currentValue; // yyyy-mm-dd
                displayDate.value = convertToDisplayDate(props.currentValue); // dd/mm/yyyy
            } else {
                localValue.value = props.currentValue;
                displayDate.value = '';
            }
            localFilterType.value = props.currentType || 1;

            nextTick(() => {
                findTargetElement();
                adjustPopupPosition();
                addScrollListeners();
            });
        } else {
            removeScrollListeners();
        }
    },
    { immediate: true }
);
</script>