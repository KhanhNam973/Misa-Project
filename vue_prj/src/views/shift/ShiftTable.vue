<script setup>
import { ref, onMounted, computed, watch } from 'vue';
import { shiftService } from '@/services/shift_service';
import { shiftFilterProcess } from '@/services/shift/shift_filter_process';
import ShiftPopUp from './ShiftPopUp.vue';
import BaseFilterMenu from '@/conpoments/BaseFilterMenu.vue';
import Warning from '@/conpoments/Warning.vue';

// Thêm các biến này vào phần khai báo state
const showWarning = ref(false);
const warningMessage = ref('');
const isBackendError = ref(false);
const dialogType = ref('warning');
const deleteId = ref(null);
const savedState = shiftFilterProcess.loadFromStorage();
const tableState = ref({
    ...savedState,
    KeyWord: "" // KeyWord về rỗng khi load trang
});
const isBulkDelete = ref(false);

// --- State cho Base Filter Menu ---
const isShowFilter = ref(false);
const filterPosition = ref({ top: 0, left: 0 });
const currentFilterCol = ref(null);
// 1. Khai báo state lưu danh sách ID được tick
const selectedIds = ref([]);

// 2. Computed kiểm tra xem đã tick tất cả bản ghi ở trang hiện tại chưa
const isAllSelected = computed(() => {
    if (shifts.value.length === 0) return false;
    return shifts.value.every(item => selectedIds.value.includes(item.shiftId));
});

const selectedRows = computed(() => {
    return shifts.value.filter(item => selectedIds.value.includes(item.shiftId));
});

const handleBulkDelete = () => {
    if (selectedIds.value.length === 0) return;
    isBulkDelete.value = true;
    dialogType.value = 'confirm';
    isBackendError.value = false;
    // Tạo câu thông báo có chứa số lượng
    warningMessage.value = `Bạn có chắc chắn muốn xóa <b>${selectedIds.value.length}</b> ca làm việc đã chọn không?`;
    showWarning.value = true;
};

// Kiểm tra xem trong đống được tick có thằng nào đang "Đang sử dụng" (inactive = false) không
const hasActive = computed(() => {
    return selectedRows.value.some(row => !row.inactive);
});

// Kiểm tra xem trong đống được tick có thằng nào đang "Ngừng sử dụng" (inactive = true) không
const hasStopped = computed(() => {
    return selectedRows.value.some(row => row.inactive);
});

// Nút "Sử dụng" hiện khi có ít nhất 1 thằng đang ở trạng thái NGỪNG (để kích hoạt lại)
const showUseBtn = computed(() => hasStopped.value);

// Nút "Ngừng sử dụng" hiện khi có ít nhất 1 thằng đang ở trạng thái SỬ DỤNG (để tắt đi)
const showStopBtn = computed(() => hasActive.value);

const handleBulkUpdateStatus = async (isInactive) => {
    try {
        // 1. Gọi service xử lý hàng loạt
        const resultMsg = await shiftService.updateStatusMultiple(isInactive, selectedIds.value);

        // 2. Hiển thị thông báo thành công từ Backend
        warningMessage.value = resultMsg;
        dialogType.value = 'warning'; // Chỉ hiện nút "Đóng"
        isBackendError.value = false; // Icon màu xanh
        showWarning.value = true;

        // 3. Reset trạng thái UI
        selectedIds.value = [];
        await handleFetchShifts(); // Load lại dữ liệu bảng

    } catch (error) {
        console.error("Lỗi cập nhật hàng loạt:", error);
        warningMessage.value = error.response.data.userMsg || "Có lỗi xảy ra khi cập nhật trạng thái hàng loạt.";
        dialogType.value = 'warning';
        isBackendError.value = true;
        showWarning.value = true;
    }
};

// 3. Hàm xử lý khi tick vào header (Tick tất cả trang hiện tại)
const toggleSelectAll = () => {
    if (isAllSelected.value) {
        // Nếu đang chọn tất cả thì bỏ chọn những thằng thuộc trang hiện tại
        const currentIds = shifts.value.map(s => s.shiftId);
        selectedIds.value = selectedIds.value.filter(id => !currentIds.includes(id));
    } else {
        // Thêm các ID ở trang hiện tại vào danh sách (tránh trùng)
        shifts.value.forEach(item => {
            if (!selectedIds.value.includes(item.shiftId)) {
                selectedIds.value.push(item.shiftId);
            }
        });
    }
};

// 4. Hàm xử lý tick từng dòng
const toggleSelectItem = (id) => {
    const index = selectedIds.value.indexOf(id);
    if (index > -1) {
        selectedIds.value.splice(index, 1);
    } else {
        selectedIds.value.push(id);
    }
};
const handleHeaderClick = (event, colId) => {
    console.log("Current Table State:", JSON.parse(JSON.stringify(tableState.value)));
    if (event.target.classList.contains('resizer')) return;

    const rect = event.currentTarget.getBoundingClientRect();
    filterPosition.value = {
        top: rect.bottom + window.scrollY + 5,
        left: rect.left + window.scrollX
    };
    currentFilterCol.value = colId;
    isShowFilter.value = true;
};

// Hàm lấy class icon cho cột dựa trên tableState
const getSortIcon = (colId) => {
    if (!tableState.value || !tableState.value.sorts) return null;

    // Tìm cột trong mảng sorts (không phân biệt hoa thường)
    const sortItem = tableState.value.sorts.find(
        s => s.field.toLowerCase() === colId.toLowerCase()
    );

    if (!sortItem || sortItem.order === 0) return null;

    // Trả về class tương ứng
    return sortItem.order === 1 ? 'icon-sort-asc' : 'icon-sort-desc';
};

const handleFilterAction = async (actionData) => {
    let newState = { ...tableState.value };

    if (typeof actionData === 'string' && actionData.startsWith('sort-')) {
        let newOrder = 0;
        if (actionData === 'sort-asc') newOrder = 1;
        else if (actionData === 'sort-desc') newOrder = 2;

        const fieldName = currentFilterCol.value;
        if (!newState.sorts) newState.sorts = [];

        const existingIdx = newState.sorts.findIndex(
            s => s.field.toLowerCase() === fieldName.toLowerCase()
        );

        if (existingIdx > -1) {
            if (newOrder === 0) newState.sorts.splice(existingIdx, 1);
            else newState.sorts[existingIdx].order = newOrder;
        } else if (newOrder !== 0) {
            newState.sorts.push({ field: fieldName, order: newOrder });
        }
        // Danh sách này phải khớp với thứ tự các <th> trong template
        const columnOrder = [
            "ShiftCode",
            "ShiftName",
            "BeginShiftTime",
            "EndShiftTime",
            "BeginBreakTime",
            "EndBreakTime",
            "WorkingTime",
            "BreakingTime",
            "Inactive",
            "CreatedBy",
            "CreatedDate",
            "ModifiedBy",
            "ModifiedDate"
        ];

        newState.sorts.sort((a, b) => {
            return columnOrder.indexOf(a.field) - columnOrder.indexOf(b.field);
        });
    }

    tableState.value = newState;
    pageIndex.value = 1;
    shiftFilterProcess.saveToStorage(tableState.value);
    isShowFilter.value = false;
    await handleFetchShifts();
};
// --- 2. State Quản lý dữ liệu & Phân trang ---
const shifts = ref([]);
const totalRecords = ref(0);
const totalPages = ref(0);
const pageIndex = ref(1);

const PAGE_SIZE_KEY = 'shift_table_page_size';
const savedPageSize = localStorage.getItem(PAGE_SIZE_KEY);
const pageSize = ref(savedPageSize ? parseInt(savedPageSize) : 10);
const STORAGE_KEY = 'shift_table_column_widths';

const selectedId = ref(null);
const activeMenuId = ref(null);
const isShowPopup = ref(false);
const popupMode = ref('add');
const editData = ref(null);

// Hàm Fetch dữ liệu (Tích hợp tableState)
const handleFetchShifts = async () => {
    try {
        // Build payload từ tableState + phân trang
        const payload = {
            ...tableState.value,
            pageIndex: pageIndex.value,
            pageSize: pageSize.value
        };
        const data = await shiftService.getByFilter(payload);

        shifts.value = data.items || [];
        totalRecords.value = data.totalItems || 0;
        totalPages.value = data.totalPages || 0;
    } catch (error) {
        console.error("Lỗi khi fetch dữ liệu:", error);
    }
};

// --- Logic CRUD ---
const toggleStatus = async (item) => {
    try {
        const updatedItem = { ...item, inactive: !item.inactive };
        const response = await shiftService.update(updatedItem, item.workingTime, item.breakingTime);
        if (response && (response.status === 200 || response.status === 201)) {
            activeMenuId.value = null;
            await handleFetchShifts();
        }
    } catch (error) {
        console.error("Lỗi thay đổi trạng thái:", error);
    }
};

const handleDuplicate = (item) => {
    selectedId.value = item.shiftId;
    popupMode.value = 'add';
    const duplicateData = { ...item, isCopy: true };
    delete duplicateData.shiftId;
    duplicateData.shiftCode = '';
    editData.value = duplicateData;
    isShowPopup.value = true;
    activeMenuId.value = null;
};

const openAddPopup = () => {
    popupMode.value = 'add';
    editData.value = null;
    isShowPopup.value = true;
};

const handleEdit = (item) => {
    selectedId.value = item.shiftId;
    popupMode.value = 'edit';
    editData.value = { ...item };
    isShowPopup.value = true;
};

const handleSaveShift = async (formData) => {
    isShowPopup.value = false;
    editData.value = null;
    await handleFetchShifts();
};

const reloadList = () => { handleFetchShifts(); }

const handleDelete = (item) => {
    deleteId.value = item.shiftId;
    warningMessage.value = `Ca làm việc <b>${item.shiftCode}</b> sau khi bị xóa sẽ không thể khôi phục. Bạn có muốn tiếp tục xóa không?`;
    //console.log(item)
    dialogType.value = 'confirm';
    isBackendError.value = false;
    showWarning.value = true;
};

const confirmDelete = async () => {
    try {
        let response;
        if (isBulkDelete.value) {
            response = await shiftService.deleteMultiple(selectedIds.value);
        } else {
            response = await shiftService.delete(deleteId.value);
        }

        if (response) {
            showWarning.value = false;
            const currentBulkStatus = isBulkDelete.value;
            isBulkDelete.value = false;
            deleteId.value = null;
            selectedIds.value = [];

            pageIndex.value = 1;
            await handleFetchShifts();
        }
    } catch (error) {
        console.error(error);
        isBackendError.value = true;
        dialogType.value = 'warning';
        warningMessage.value = error.response.data.UserMsg || "Có lỗi xảy ra khi xóa.";
        showWarning.value = true;
    }
};

const selectRow = (id) => { selectedId.value = id; };

const toggleMenu = (id) => {
    activeMenuId.value = activeMenuId.value === id ? null : id;
    if (activeMenuId.value) selectedId.value = id;
};

// --- Logic Phân trang (Bổ sung) ---
const goToFirstPage = () => {
    if (pageIndex.value > 1) pageIndex.value = 1;
};

const goToPreviousPage = () => {
    if (pageIndex.value > 1) pageIndex.value--;
};

const goToNextPage = () => {
    if (pageIndex.value < totalPages.value) pageIndex.value++;
};

const goToLastPage = () => {
    if (pageIndex.value < totalPages.value) pageIndex.value = totalPages.value;
};

// --- Watchers ---
let debounceTimer = null;

// Theo dõi từ khóa tìm kiếm trong tableState
watch(() => tableState.value.KeyWord, (newVal) => {
    clearTimeout(debounceTimer);
    debounceTimer = setTimeout(() => {
        pageIndex.value = 1;
        shiftFilterProcess.saveToStorage(tableState.value);
        handleFetchShifts();

    }, 500);
});

watch(pageIndex, () => {
    selectedIds.value = [];
    handleFetchShifts();
});

// Theo dõi khi đổi số dòng trên một trang
watch(pageSize, (newSize) => {
    localStorage.setItem(PAGE_SIZE_KEY, newSize.toString());
    pageIndex.value = 1;
    handleFetchShifts();
});

// --- Helpers & Format ---
const rangeInfo = computed(() => {
    if (totalRecords.value === 0) return '0 - 0';
    const start = (pageIndex.value - 1) * pageSize.value + 1;
    const end = Math.min(pageIndex.value * pageSize.value, totalRecords.value);
    return `${start} - ${end}`;
});

const formatTime = (timeStr) => timeStr ? timeStr.substring(0, 5) : '-';
const formatNumber = (val) => {
    if (val == null || val === '') return '-';
    return Number(val).toLocaleString('vi-VN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
};
const formatDate = (dateStr) => {
    if (!dateStr || dateStr.includes('0001-01-01')) return '-';
    return new Date(dateStr).toLocaleDateString('vi-VN');
};

const applySavedWidths = () => {
    const savedWidths = JSON.parse(localStorage.getItem(STORAGE_KEY) || '{}');
    const tableHeaders = document.querySelectorAll('.main-table thead th');
    tableHeaders.forEach(th => {
        const colId = th.getAttribute('data-col');
        if (colId && savedWidths[colId]) {
            th.style.width = savedWidths[colId];
            th.style.minWidth = savedWidths[colId];
        }
    });
};

const initResize = (e) => {
    const th = e.target.parentElement;
    const colId = th.getAttribute('data-col');
    const startX = e.pageX;
    const startWidth = th.offsetWidth;
    document.body.style.userSelect = 'none';
    document.body.style.cursor = 'col-resize';
    const onMouseMove = (moveEvent) => {
        const newWidth = startWidth + (moveEvent.pageX - startX);
        if (newWidth > 60) {
            th.style.width = newWidth + 'px';
            th.style.minWidth = newWidth + 'px';
        }
    };
    const onMouseUp = () => {
        if (colId) {
            const savedWidths = JSON.parse(localStorage.getItem(STORAGE_KEY) || '{}');
            savedWidths[colId] = th.style.width;
            localStorage.setItem(STORAGE_KEY, JSON.stringify(savedWidths));
        }
        document.body.style.userSelect = 'auto';
        document.body.style.cursor = 'default';
        document.removeEventListener('mousemove', onMouseMove);
        document.removeEventListener('mouseup', onMouseUp);
    };
    document.addEventListener('mousemove', onMouseMove);
    document.addEventListener('mouseup', onMouseUp);
};

onMounted(() => {
    handleFetchShifts();
    applySavedWidths();
    window.addEventListener('click', (e) => {
        if (!e.target.closest('.action-wrapper')) activeMenuId.value = null;
        if (!e.target.closest('.main-table thead th') && !e.target.closest('.base-filter-menu')) {
            isShowFilter.value = false;
        }
    });
});
</script>

<template>
    <div class="shift-app">
        <div class="shift-header-wrapper">
            <div class="display-flex justify-content-between align-items-center mb-16">
                <h2 class="text-bold m-0">Ca làm việc</h2>
                <div class="btn-group">
                    <button class="btn btn-primary btn-add" @click="openAddPopup">
                        <i class="icon-shift icon-add mr-8 fz-18"></i>Thêm
                    </button>
                </div>
            </div>

            <div class="card display-flex justify-content-between align-items-center p-12">
                <div class="display-flex align-items-center flex-1">
                    <div class="search-input-wrapper" :class="{ 'search-minimized': selectedIds.length > 0 }">
                        <i class="icon-shift icon-search"></i>
                        <input v-model="tableState.KeyWord" class="input-find-shift" placeholder="Tìm kiếm">
                    </div>

                    <div v-if="selectedIds.length > 0" class="bulk-actions-area">
                        <div class="divider-vertical"></div>

                        <span class="selected-text">Đã chọn <strong class="text-bold">{{ selectedIds.length
                        }}</strong></span>

                        <button class="btn-unselect" @click="selectedIds = []">Bỏ chọn</button>

                        <div class="action-buttons-group">
                            <button v-if="showUseBtn" class="btn btn-action-outline btn-use-bulk"
                                @click="handleBulkUpdateStatus(false)">
                                <i class="icon-shift icon-change-using-header"></i>Sử dụng
                            </button>

                            <button v-if="showStopBtn" class="btn btn-action-outline btn-stop-bulk"
                                @click="handleBulkUpdateStatus(true)">
                                <i class="icon-shift icon-stop-using-header"></i>Ngừng sử dụng
                            </button>

                            <button class="btn btn-action-outline btn-delete-bulk" @click="handleBulkDelete">
                                <i class="icon-shift icon-delete"></i>Xóa
                            </button>
                        </div>
                    </div>
                </div>

                <div class="display-flex align-items-center">
                    <button class="btn btn-outline mr-8" @click="reloadList">
                        <i class="icon-shift icon-reload-shift"></i>
                    </button>
                </div>
            </div>
        </div>

        <div class="table-container">
            <div class="table-wrapper">
                <table class="main-table">
                    <thead>
                        <tr>
                            <th width="45" class="col-check header-checkbox-sticky" data-col="check">
                                <input type="checkbox" :checked="isAllSelected" @change="toggleSelectAll">
                            </th>

                            <th style="width: 150px" data-col="shiftCode"
                                @click="handleHeaderClick($event, 'ShiftCode')">
                                <div class="display-flex align-items-center">
                                    Mã ca <i v-if="getSortIcon('ShiftCode')"
                                        :class="['icon-shift', getSortIcon('ShiftCode'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="shiftName"
                                @click="handleHeaderClick($event, 'ShiftName')">
                                <div class="display-flex align-items-center">
                                    Tên ca <i v-if="getSortIcon('ShiftName')"
                                        :class="['icon-shift', getSortIcon('ShiftName'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 250px" data-col="beginShiftTime"
                                @click="handleHeaderClick($event, 'BeginShiftTime')">
                                <div class="display-flex align-items-center">
                                    Giờ vào ca <i v-if="getSortIcon('BeginShiftTime')"
                                        :class="['icon-shift', getSortIcon('BeginShiftTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 220px" data-col="endShiftTime"
                                @click="handleHeaderClick($event, 'EndShiftTime')">
                                <div class="display-flex align-items-center">
                                    Giờ hết ca <i v-if="getSortIcon('EndShiftTime')"
                                        :class="['icon-shift', getSortIcon('EndShiftTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 200px" data-col="beginBreakTime"
                                @click="handleHeaderClick($event, 'BeginBreakTime')">
                                <div class="display-flex align-items-center">
                                    Bắt đầu nghỉ giữa ca <i v-if="getSortIcon('BeginBreakTime')"
                                        :class="['icon-shift', getSortIcon('BeginBreakTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="endBreakTime"
                                @click="handleHeaderClick($event, 'EndBreakTime')">
                                <div class="display-flex align-items-center">
                                    Kết thúc nghỉ giữa ca <i v-if="getSortIcon('EndBreakTime')"
                                        :class="['icon-shift', getSortIcon('EndBreakTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="workingTime"
                                @click="handleHeaderClick($event, 'WorkingTime')">
                                <div class="display-flex align-items-center">
                                    Thời gian làm việc (giờ) <i v-if="getSortIcon('WorkingTime')"
                                        :class="['icon-shift', getSortIcon('WorkingTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 150px" data-col="breakingTime"
                                @click="handleHeaderClick($event, 'BreakingTime')">
                                <div class="display-flex align-items-center">
                                    Thời gian nghỉ giữa ca (giờ) <i v-if="getSortIcon('BreakingTime')"
                                        :class="['icon-shift', getSortIcon('BreakingTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 120px" data-col="inactive" @click="handleHeaderClick($event, 'Inactive')">
                                <div class="display-flex align-items-center">
                                    Trạng thái <i v-if="getSortIcon('Inactive')"
                                        :class="['icon-shift', getSortIcon('Inactive'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 150px" data-col="createdBy"
                                @click="handleHeaderClick($event, 'CreatedBy')">
                                <div class="display-flex align-items-center">
                                    Người tạo <i v-if="getSortIcon('CreatedBy')"
                                        :class="['icon-shift', getSortIcon('CreatedBy'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="createdDate"
                                @click="handleHeaderClick($event, 'CreatedDate')">
                                <div class="display-flex align-items-center">
                                    Ngày tạo <i v-if="getSortIcon('CreatedDate')"
                                        :class="['icon-shift', getSortIcon('CreatedDate'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 150px" data-col="modifiedBy"
                                @click="handleHeaderClick($event, 'ModifiedBy')">
                                <div class="display-flex align-items-center">
                                    Người sửa <i v-if="getSortIcon('ModifiedBy')"
                                        :class="['icon-shift', getSortIcon('ModifiedBy'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="modifiedDate"
                                @click="handleHeaderClick($event, 'ModifiedDate')">
                                <div class="display-flex align-items-center">
                                    Ngày sửa <i v-if="getSortIcon('ModifiedDate')"
                                        :class="['icon-shift', getSortIcon('ModifiedDate'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th class="sticky-action-column header-blank"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="item in shifts" :key="item.shiftId" class="shift-row" :class="{
                            'is-selected': selectedId === item.shiftId || selectedIds.includes(item.shiftId),
                            'has-menu-active': activeMenuId === item.shiftId
                        }" @click="selectRow(item.shiftId)">


                            <td class="sticky-checkbox-column">
                                <input type="checkbox" :checked="selectedIds.includes(item.shiftId)"
                                    @click.stop="toggleSelectItem(item.shiftId)">
                            </td>
                            <td>{{ item.shiftCode || '-' }}</td>
                            <td>{{ item.shiftName || '-' }}</td>
                            <td>{{ formatTime(item.beginShiftTime) }}</td>
                            <td>{{ formatTime(item.endShiftTime) }}</td>
                            <td>{{ formatTime(item.beginBreakTime) }}</td>
                            <td>{{ formatTime(item.endBreakTime) }}</td>
                            <td class="text-right">{{ formatNumber(item.workingTime) }}</td>
                            <td class="text-right">{{ formatNumber(item.breakingTime) }}</td>
                            <td>
                                <span :class="['status-badge', item.inactive ? 'status-stopped' : 'status-active']">
                                    {{ item.inactive ? 'Ngừng sử dụng' : 'Đang sử dụng' }}
                                </span>
                            </td>
                            <td>{{ item.createdBy || '-' }}</td>
                            <td>{{ formatDate(item.createdDate) }}</td>
                            <td>{{ item.modifiedBy || '-' }}</td>
                            <td>{{ formatDate(item.modifiedDate) }}</td>
                            <td class="sticky-action-column">
                                <div class="action-wrapper">
                                    <div class="action-overlay">
                                        <button class="btn-edit-float btn-circle" title="Sửa"
                                            @click.stop="handleEdit(item)">
                                            <i class="icon-shift icon-edit-shift"></i>
                                        </button>
                                        <button class="btn-more-float btn-circle" title="Khác"
                                            @click.stop="toggleMenu(item.shiftId)">
                                            <i class="icon-shift icon-more-activity"></i>
                                        </button>
                                    </div>
                                    <div v-if="activeMenuId === item.shiftId" class="context-menu">
                                        <div class="menu-item" @click="handleDuplicate(item)">
                                            <i class="icon-shift icon-duplicate"></i> <span>Nhân bản</span>
                                        </div>
                                        <div class="menu-item" @click="toggleStatus(item)">
                                            <template v-if="item.inactive">
                                                <i class="icon-shift icon-change-using"></i> <span>Sử dụng</span>
                                            </template>
                                            <template v-else>
                                                <i class="icon-shift icon-stop-using"></i> <span>Ngừng sử dụng</span>
                                            </template>
                                        </div>
                                        <div class="menu-item" @click="handleDelete(item)">
                                            <i class="icon-shift icon-delete"></i> <span>Xóa</span>
                                        </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>

        <div class="footer">
            <div class="footer-left">Tổng số: <strong class="text-bold">{{ totalRecords }}</strong></div>
            <div class="footer-right">
                <div class="pagination-group">
                    <span class="label">Số dòng/trang:</span>
                    <select v-model="pageSize" class="select-page-size">
                        <option :value="10">10</option>
                        <option :value="20">20</option>
                        <option :value="50">50</option>
                        <option :value="100">100</option>
                    </select>
                </div>
                <span class="range-info text-bold">{{ rangeInfo }}</span>
                <div class="pagination-nav display-flex ml-16">
                    <button class="btn-nav" @click="goToFirstPage" :disabled="pageIndex <= 1">
                        <i class="icon-shift icon-first"></i>
                    </button>
                    <button class="btn-nav" @click="goToPreviousPage" :disabled="pageIndex <= 1">
                        <i class="icon-shift icon-prev"></i>
                    </button>
                    <button class="btn-nav" @click="goToNextPage" :disabled="pageIndex >= totalPages">
                        <i class="icon-shift icon-next"></i>
                    </button>
                    <button class="btn-nav" @click="goToLastPage" :disabled="pageIndex >= totalPages">
                        <i class="icon-shift icon-last"></i>
                    </button>
                </div>
            </div>
        </div>

        <ShiftPopUp v-if="isShowPopup" :mode="popupMode" :initialData="editData" @close="isShowPopup = false"
            @save="handleSaveShift" />
        <BaseFilterMenu v-model="isShowFilter" :position="filterPosition" @action="handleFilterAction" />

        <Warning v-if="showWarning" :message="warningMessage" :is-error="isBackendError" :type="dialogType"
            @close="showWarning = false" @confirm="confirmDelete" />
    </div>
</template>

<style scoped>
@import "./css/index.css";

.display-flex.align-items-center {
    display: flex;
    align-items: center;
}

.btn-nav:disabled {
    opacity: 0.5;
    cursor: not-allowed;
}

input[type="checkbox"] {
    cursor: pointer;
    accent-color: #009b71;
    width: 14.4px;
    height: 14.4px;
}

.icon-stop-using-header {
    background-color: #dc2626;
    mask-position: -177px -1px;
    width: 14px;
    height: 14px;
}

.icon-change-using-header {
    background-color: #009b71;
    mask-position: -193px -1px;
    width: 14px;
    height: 14px;
}
</style>