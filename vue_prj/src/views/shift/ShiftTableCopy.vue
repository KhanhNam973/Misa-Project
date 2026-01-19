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

                    <div class="active-filters-bar" v-if="activeFilterLabels.length > 0 && selectedIds.length === 0">
                        <div v-for="tag in activeFilterLabels" :key="tag.field" class="filter-tag">
                            <span class="tag-content">
                                <span class="text-label">{{ tag.label }}</span>

                                <span class="text-highlight"> {{ tag.operatorText }} </span>

                                <span :class="{ 'text-highlight': tag.isBoolean }">
                                    {{ tag.isBoolean ? tag.displayVal : `"${tag.displayVal}"` }}
                                </span>
                            </span>

                            <i class="icon-shift icon-close-filter-header"
                                @click="onAdvancedFilterClear(tag.field)"></i>
                        </div>
                        <button class="btn-clear-all-filter" @click="clearAllFilters">Bỏ lọc</button>
                    </div>

                    <div v-if="selectedIds.length > 0" class="bulk-actions-area">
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

                            <th style="width: 150px" data-col="ShiftCode"
                                @click="handleHeaderClick($event, 'ShiftCode')">
                                <div class="header-main-content">
                                    Mã ca <i v-if="getSortIcon('ShiftCode')"
                                        :class="['icon-shift', getSortIcon('ShiftCode'), 'ml-4']"></i>
                                </div>
                                <div class="header-filter-icon" :class="{ 'has-filter': hasFilter('ShiftCode') }"
                                    @click.stop="openFilter($event, 'ShiftCode')">
                                    <div class="icon-shift"
                                        :class="hasFilter('ShiftCode') ? 'icon-filter-filled' : 'icon-advance-filter'">
                                    </div>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="ShiftName"
                                @click="handleHeaderClick($event, 'ShiftName')">
                                <div class="header-main-content">
                                    Tên ca <i v-if="getSortIcon('ShiftName')"
                                        :class="['icon-shift', getSortIcon('ShiftName'), 'ml-4']"></i>
                                </div>
                                <div class="header-filter-icon" :class="{ 'has-filter': hasFilter('ShiftName') }"
                                    @click.stop="openFilter($event, 'ShiftName')">
                                    <div class="icon-shift"
                                        :class="hasFilter('ShiftName') ? 'icon-filter-filled' : 'icon-advance-filter'">
                                    </div>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 250px" data-col="BeginShiftTime"
                                @click="handleHeaderClick($event, 'BeginShiftTime')">
                                <div class="header-main-content">
                                    Giờ vào ca <i v-if="getSortIcon('BeginShiftTime')"
                                        :class="['icon-shift', getSortIcon('BeginShiftTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 220px" data-col="EndShiftTime"
                                @click="handleHeaderClick($event, 'EndShiftTime')">
                                <div class="header-main-content">
                                    Giờ hết ca <i v-if="getSortIcon('EndShiftTime')"
                                        :class="['icon-shift', getSortIcon('EndShiftTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 200px" data-col="BeginBreakTime"
                                @click="handleHeaderClick($event, 'BeginBreakTime')">
                                <div class="header-main-content">
                                    Bắt đầu nghỉ giữa ca <i v-if="getSortIcon('BeginBreakTime')"
                                        :class="['icon-shift', getSortIcon('BeginBreakTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="EndBreakTime"
                                @click="handleHeaderClick($event, 'EndBreakTime')">
                                <div class="header-main-content">
                                    Kết thúc nghỉ giữa ca <i v-if="getSortIcon('EndBreakTime')"
                                        :class="['icon-shift', getSortIcon('EndBreakTime'), 'ml-4']"></i>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="WorkingTime"
                                @click="handleHeaderClick($event, 'WorkingTime')">
                                <div class="header-main-content">
                                    Thời gian làm việc (giờ) <i v-if="getSortIcon('WorkingTime')"
                                        :class="['icon-shift', getSortIcon('WorkingTime'), 'ml-4']"></i>
                                </div>
                                <div class="header-filter-icon" :class="{ 'has-filter': hasFilter('WorkingTime') }"
                                    @click.stop="openFilter($event, 'WorkingTime')">
                                    <div class="icon-shift"
                                        :class="hasFilter('WorkingTime') ? 'icon-filter-filled' : 'icon-advance-filter'">
                                    </div>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 150px" data-col="BreakingTime"
                                @click="handleHeaderClick($event, 'BreakingTime')">
                                <div class="header-main-content">
                                    Thời gian nghỉ giữa ca (giờ) <i v-if="getSortIcon('BreakingTime')"
                                        :class="['icon-shift', getSortIcon('BreakingTime'), 'ml-4']"></i>
                                </div>
                                <div class="header-filter-icon" :class="{ 'has-filter': hasFilter('BreakingTime') }"
                                    @click.stop="openFilter($event, 'BreakingTime')">
                                    <div class="icon-shift"
                                        :class="hasFilter('BreakingTime') ? 'icon-filter-filled' : 'icon-advance-filter'">
                                    </div>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 120px" data-col="Inactive" @click="handleHeaderClick($event, 'Inactive')">
                                <div class="header-main-content">
                                    Trạng thái <i v-if="getSortIcon('Inactive')"
                                        :class="['icon-shift', getSortIcon('Inactive'), 'ml-4']"></i>
                                </div>
                                <div class="header-filter-icon" :class="{ 'has-filter': hasFilter('Inactive') }"
                                    @click.stop="openFilter($event, 'Inactive')">
                                    <div class="icon-shift"
                                        :class="hasFilter('Inactive') ? 'icon-filter-filled' : 'icon-advance-filter'">
                                    </div>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 150px" data-col="CreatedBy"
                                @click="handleHeaderClick($event, 'CreatedBy')">
                                <div class="header-main-content">
                                    Người tạo <i v-if="getSortIcon('CreatedBy')"
                                        :class="['icon-shift', getSortIcon('CreatedBy'), 'ml-4']"></i>
                                </div>
                                <div class="header-filter-icon" :class="{ 'has-filter': hasFilter('CreatedBy') }"
                                    @click.stop="openFilter($event, 'CreatedBy')">
                                    <div class="icon-shift"
                                        :class="hasFilter('CreatedBy') ? 'icon-filter-filled' : 'icon-advance-filter'">
                                    </div>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="CreatedDate"
                                @click="handleHeaderClick($event, 'CreatedDate')">
                                <div class="header-main-content">
                                    Ngày tạo <i v-if="getSortIcon('CreatedDate')"
                                        :class="['icon-shift', getSortIcon('CreatedDate'), 'ml-4']"></i>
                                </div>
                                <div class="header-filter-icon" :class="{ 'has-filter': hasFilter('CreatedDate') }"
                                    @click.stop="openFilter($event, 'CreatedDate')">
                                    <div class="icon-shift"
                                        :class="hasFilter('CreatedDate') ? 'icon-filter-filled' : 'icon-advance-filter'">
                                    </div>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 150px" data-col="ModifiedBy"
                                @click="handleHeaderClick($event, 'ModifiedBy')">
                                <div class="header-main-content">
                                    Người sửa <i v-if="getSortIcon('ModifiedBy')"
                                        :class="['icon-shift', getSortIcon('ModifiedBy'), 'ml-4']"></i>
                                </div>
                                <div class="header-filter-icon" :class="{ 'has-filter': hasFilter('ModifiedBy') }"
                                    @click.stop="openFilter($event, 'ModifiedBy')">
                                    <div class="icon-shift"
                                        :class="hasFilter('ModifiedBy') ? 'icon-filter-filled' : 'icon-advance-filter'">
                                    </div>
                                </div>
                                <div class="resizer" @mousedown.stop="initResize"></div>
                            </th>

                            <th style="width: 180px" data-col="ModifiedDate"
                                @click="handleHeaderClick($event, 'ModifiedDate')">
                                <div class="header-main-content">
                                    Ngày sửa <i v-if="getSortIcon('ModifiedDate')"
                                        :class="['icon-shift', getSortIcon('ModifiedDate'), 'ml-4']"></i>
                                </div>
                                <div class="header-filter-icon" :class="{ 'has-filter': hasFilter('ModifiedDate') }"
                                    @click.stop="openFilter($event, 'ModifiedDate')">
                                    <div class="icon-shift"
                                        :class="hasFilter('ModifiedDate') ? 'icon-filter-filled' : 'icon-advance-filter'">
                                    </div>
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
                        }" @click="selectRow(item.shiftId)" @dblclick="handleEdit(item)">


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
                <div v-if="shifts.length === 0" class="no-data-container">
                    <div class="no-data-image"></div>
                    <div class="no-data-text">Không có dữ liệu</div>
                </div>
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
        <ShiftAdvanceFilter v-model="isShowAdvancedFilter" :key="currentFilterCol" :position="filterPosition"
            :columnField="currentFilterCol" :columnLabel="currentColumnInfo.label" :filterType="currentColumnInfo.type"
            :currentValue="tableState[currentFilterCol]" :currentType="tableState[currentFilterCol + 'Filter']"
            @apply="onAdvancedFilterApply" @clear="onAdvancedFilterClear" />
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

.header-filter-icon.has-filter {
    visibility: visible !important;
    opacity: 1 !important;
}
</style>

<script setup>
import { ref, onMounted, computed, watch } from 'vue';
import { shiftService } from '@/services/shift_service';
import { shiftFilterProcess } from '@/services/shift/shift_filter_process';
import ShiftPopUp from './ShiftPopUp.vue';
import BaseFilterMenu from '@/conpoments/BaseFilterMenu.vue';
import Warning from '@/conpoments/Warning.vue';
import ShiftAdvanceFilter from './ShiftAdvanceFilter.vue';

const showWarning = ref(false), warningMessage = ref(''), isBackendError = ref(false);
const dialogType = ref('warning'), deleteId = ref(null), isBulkDelete = ref(false);
const isShowFilter = ref(false), filterPosition = ref({ top: 0, left: 0 }), currentFilterCol = ref(null);
const selectedIds = ref([]), shifts = ref([]), totalRecords = ref(0), totalPages = ref(0), pageIndex = ref(1);
const selectedId = ref(null), activeMenuId = ref(null), isShowPopup = ref(false), popupMode = ref('add'), editData = ref(null);

const PAGE_SIZE_KEY = 'shift_table_page_size', STORAGE_KEY = 'shift_table_column_widths';
const pageSize = ref(parseInt(localStorage.getItem(PAGE_SIZE_KEY)) || 10);
const tableState = ref({ ...shiftFilterProcess.loadFromStorage(), KeyWord: "" });

const isAllSelected = computed(() => shifts.value.length > 0 && shifts.value.every(item => selectedIds.value.includes(item.shiftId)));
const selectedRows = computed(() => shifts.value.filter(item => selectedIds.value.includes(item.shiftId)));
const hasActive = computed(() => selectedRows.value.some(row => !row.inactive));
const hasStopped = computed(() => selectedRows.value.some(row => row.inactive));
const showUseBtn = computed(() => hasStopped.value);
const showStopBtn = computed(() => hasActive.value);
const rangeInfo = computed(() => {
    if (totalRecords.value === 0) return '0 - 0';
    const start = (pageIndex.value - 1) * pageSize.value + 1;
    return `${start} - ${Math.min(pageIndex.value * pageSize.value, totalRecords.value)}`;
});

const handleFetchShifts = async () => {
    try {
        const data = await shiftService.getByFilter({ ...tableState.value, pageIndex: pageIndex.value, pageSize: pageSize.value });
        shifts.value = data.items || [];
        totalRecords.value = data.totalItems || 0;
        totalPages.value = data.totalPages || 0;
    } catch (error) { console.error("Lỗi khi fetch dữ liệu:", error); }
};

const handleHeaderClick = (event, colId) => {
    if (event.target.classList.contains('resizer')) return;
    const rect = event.currentTarget.getBoundingClientRect();
    filterPosition.value = { top: rect.bottom + window.scrollY + 5, left: rect.left + window.scrollX };
    currentFilterCol.value = colId;
    isShowFilter.value = true;
};

const getSortIcon = (colId) => {
    const sortItem = tableState.value.sorts.find(s => s.field.toLowerCase() === colId.toLowerCase());
    return (!sortItem || sortItem.order === 0) ? null : (sortItem.order === 1 ? 'icon-sort-asc' : 'icon-sort-desc');
};

const handleFilterAction = async (actionData) => {
    const wasAllSelected = isAllSelected.value;

    if (typeof actionData === 'string' && actionData.startsWith('sort-')) {
        let newOrder = actionData === 'sort-asc' ? 1 : (actionData === 'sort-desc' ? 2 : 0);
        const fieldName = currentFilterCol.value;
        const sortItem = tableState.value.sorts.find(
            s => s.field.toLowerCase() === fieldName.toLowerCase()
        );
        if (sortItem) {
            sortItem.order = newOrder;
        }
    }

    pageIndex.value = 1;
    shiftFilterProcess.saveToStorage(tableState.value);
    isShowFilter.value = false;

    await handleFetchShifts();

    if (wasAllSelected && shifts.value.length > 0) {
        selectedIds.value = shifts.value.map(item => item.shiftId);
    }
};

const handleBulkDelete = () => {
    if (selectedIds.value.length === 0) return;
    isBulkDelete.value = true; dialogType.value = 'confirm'; isBackendError.value = false;
    warningMessage.value = `Bạn có chắc chắn muốn xóa <b>${selectedIds.value.length}</b> ca làm việc đã chọn không?`;
    showWarning.value = true;
};

const handleBulkUpdateStatus = async (isInactive) => {
    try {
        const resultMsg = await shiftService.updateStatusMultiple(isInactive, selectedIds.value);
        warningMessage.value = resultMsg;
        dialogType.value = 'warning'; isBackendError.value = false; showWarning.value = true;
        selectedIds.value = [];
        await handleFetchShifts();
    } catch (error) {
        warningMessage.value = error.response.data.userMsg || "Có lỗi xảy ra.";
        dialogType.value = 'warning'; isBackendError.value = true; showWarning.value = true;
    }
};

const toggleSelectAll = () => {
    const currentIds = shifts.value.map(s => s.shiftId);
    if (isAllSelected.value) selectedIds.value = selectedIds.value.filter(id => !currentIds.includes(id));
    else shifts.value.forEach(item => !selectedIds.value.includes(item.shiftId) && selectedIds.value.push(item.shiftId));
};

const toggleSelectItem = (id) => {
    const index = selectedIds.value.indexOf(id);
    index > -1 ? selectedIds.value.splice(index, 1) : selectedIds.value.push(id);
};

const toggleStatus = async (item) => {
    try {
        const response = await shiftService.update({ ...item, inactive: !item.inactive }, item.workingTime, item.breakingTime);
        if (response.status === 200 || response.status === 201) { activeMenuId.value = null; await handleFetchShifts(); }
    } catch (error) { console.error("Lỗi thay đổi trạng thái:", error); }
};

const handleDuplicate = (item) => {
    selectedId.value = item.shiftId; popupMode.value = 'add'; isShowPopup.value = true; activeMenuId.value = null;
    editData.value = { ...item, isCopy: true, shiftId: undefined, shiftCode: '' };
};

const openAddPopup = () => { isShowFilter.value = false; isShowAdvancedFilter.value = false; popupMode.value = 'add'; editData.value = null; isShowPopup.value = true; };
const handleEdit = (item) => { isShowFilter.value = false; isShowAdvancedFilter.value = false; selectedId.value = item.shiftId; popupMode.value = 'edit'; editData.value = { ...item }; isShowPopup.value = true; };
const handleSaveShift = async () => {
    //isShowPopup.value = false;
    editData.value = null; await handleFetchShifts();
};
const reloadList = () => handleFetchShifts();

const handleDelete = (item) => {
    deleteId.value = item.shiftId; isBulkDelete.value = false; dialogType.value = 'confirm'; isBackendError.value = false;
    warningMessage.value = `Ca làm việc <b>${item.shiftCode}</b> sau khi bị xóa sẽ không thể khôi phục.`;
    showWarning.value = true;
};

const confirmDelete = async () => {
    try {
        const response = isBulkDelete.value
            ? await shiftService.deleteMultiple(selectedIds.value)
            : await shiftService.delete(deleteId.value);

        if (response) {
            warningMessage.value = response.data || response || "Xóa thành công.";
            dialogType.value = 'warning';
            isBulkDelete.value = false;
            deleteId.value = null;
            selectedIds.value = [];
            pageIndex.value = 1;
        }
        handleFetchShifts();
    } catch (error) {
        isBackendError.value = true;
        dialogType.value = 'warning';
        showWarning.value = true;
        warningMessage.value = error.response.data.UserMsg || "Có lỗi xảy ra khi xóa.";
    }
};

const selectRow = (id) => selectedId.value = id;
const toggleMenu = (id) => { activeMenuId.value = activeMenuId.value === id ? null : id; if (activeMenuId.value) selectedId.value = id; };

// --- Pagination & Format ---
const goToFirstPage = () => pageIndex.value > 1 && (pageIndex.value = 1);
const goToPreviousPage = () => pageIndex.value > 1 && pageIndex.value--;
const goToNextPage = () => pageIndex.value < totalPages.value && pageIndex.value++;
const goToLastPage = () => pageIndex.value < totalPages.value && (pageIndex.value = totalPages.value);

const formatTime = (timeStr) => timeStr ? timeStr.substring(0, 5) : '-';
const formatNumber = (val) => (val == null || val === '') ? '-' : Number(val).toLocaleString('vi-VN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
const formatDate = (dateStr) => (!dateStr || dateStr.includes('0001-01-01')) ? '-' : new Date(dateStr).toLocaleDateString('vi-VN');

// --- Table Width & Resize ---
const applySavedWidths = () => {
    const savedWidths = JSON.parse(localStorage.getItem(STORAGE_KEY) || '{}');
    document.querySelectorAll('.main-table thead th').forEach(th => {
        const colId = th.getAttribute('data-col');
        if (colId && savedWidths[colId]) th.style.width = th.style.minWidth = savedWidths[colId];
    });
};

const initResize = (e) => {
    const th = e.target.parentElement, colId = th.getAttribute('data-col'), startX = e.pageX, startWidth = th.offsetWidth;
    document.body.style.userSelect = 'none'; document.body.style.cursor = 'col-resize';
    const onMouseMove = (moveEvent) => {
        const newWidth = startWidth + (moveEvent.pageX - startX);
        if (newWidth > 60) th.style.width = th.style.minWidth = newWidth + 'px';
    };
    const onMouseUp = () => {
        if (colId) {
            const saved = JSON.parse(localStorage.getItem(STORAGE_KEY) || '{}');
            saved[colId] = th.style.width;
            localStorage.setItem(STORAGE_KEY, JSON.stringify(saved));
        }
        document.body.style.userSelect = 'auto'; document.body.style.cursor = 'default';
        document.removeEventListener('mousemove', onMouseMove); document.removeEventListener('mouseup', onMouseUp);
    };
    document.addEventListener('mousemove', onMouseMove); document.addEventListener('mouseup', onMouseUp);
};

// --- Watchers & Lifecycle ---
let debounceTimer = null;
watch(() => tableState.value.KeyWord, () => {
    clearTimeout(debounceTimer);
    debounceTimer = setTimeout(() => { pageIndex.value = 1; shiftFilterProcess.saveToStorage(tableState.value); handleFetchShifts(); }, 500);
});
watch(pageIndex, () => { selectedIds.value = []; handleFetchShifts(); });

watch(pageSize, async (newSize) => {
    localStorage.setItem(PAGE_SIZE_KEY, newSize.toString());
    pageIndex.value = 1;
    await handleFetchShifts();
    const currentShiftIds = shifts.value.map(s => s.shiftId);
    selectedIds.value = selectedIds.value.filter(id => currentShiftIds.includes(id));
});

onMounted(() => {
    handleFetchShifts();
    applySavedWidths();

    // Lắng nghe scroll của table để đóng popup
    const tableWrapper = document.querySelector('.table-wrapper');
    if (tableWrapper) {
        tableWrapper.addEventListener('scroll', () => {
            isShowAdvancedFilter.value = false;
        });
    }

    window.addEventListener('click', (e) => {
        if (!e.target.closest('.action-wrapper')) activeMenuId.value = null;
        if (!e.target.closest('.main-table thead th') && !e.target.closest('.base-filter-menu')) isShowFilter.value = false;
        // Đóng AdvanceFilter khi click bên ngoài
        if (!e.target.closest('.advanced-filter-popup') && !e.target.closest('.header-filter-icon')) {
            isShowAdvancedFilter.value = false;
        }
    });
});

//Filter nâng cao

const ADVANCED_FILTER_FIELD_MAP = {
    ShiftCode: 'ShiftCode',
    ShiftName: 'ShiftName',
    WorkingTime: 'WorkingTime',
    BreakingTime: 'BreakingTime',
    Inactive: 'Inactive',
    CreatedBy: 'CreatedBy',
    CreatedDate: 'CreatedDate',
    ModifiedBy: 'ModifiedBy',
    ModifiedDate: 'ModifiedDate',
};


// Trạng thái ẩn hiện của popup lọc nâng cao
const isShowAdvancedFilter = ref(false);

// Cấu hình để Popup biết cột nào là String, Number, Date để hiện toán tử tương ứng
const columnConfigs = {
    'ShiftCode': { label: 'Mã ca', type: 'string' },
    'ShiftName': { label: 'Tên ca', type: 'string' },
    'WorkingTime': { label: 'Thời gian làm việc', type: 'number' },
    'BreakingTime': { label: 'Thời gian nghỉ', type: 'number' },
    'Inactive': { label: 'Trạng thái', type: 'boolean' },
    'CreatedBy': { label: 'Người tạo', type: 'string' },
    'CreatedDate': { label: 'Ngày tạo', type: 'date' },
    'ModifiedBy': { label: 'Người sửa', type: 'string' },
    'ModifiedDate': { label: 'Ngày sửa', type: 'date' },
};

// Computed lấy thông tin cột hiện tại đang click icon lọc
const currentColumnInfo = computed(() => {
    return columnConfigs[currentFilterCol.value] || { label: '', type: 'string' };
});

/**
 * 1. Hàm mở Filter nâng cao (Gắn vào @click.stop của icon-advance-filter)
 */
const openFilter = (event, colId) => {
    const rect = event.currentTarget.getBoundingClientRect();
    // Tính toán vị trí hiển thị popup
    filterPosition.value = {
        top: rect.bottom + window.scrollY + 5,
        left: rect.left + window.scrollX
    };
    currentFilterCol.value = colId;

    // Đóng menu Sort (nếu đang mở) và mở thẳng popup Advanced
    isShowFilter.value = false;
    isShowAdvancedFilter.value = true;
};

const onAdvancedFilterApply = async ({ field, value, type }) => {
    const wasAllSelected = isAllSelected.value;

    const dtoField = ADVANCED_FILTER_FIELD_MAP[field];
    if (!dtoField) return;

    tableState.value[dtoField] = value;
    tableState.value[dtoField + 'Filter'] = type;

    pageIndex.value = 1;
    shiftFilterProcess.saveToStorage(tableState.value);
    await handleFetchShifts();

    if (wasAllSelected && shifts.value.length > 0) {
        selectedIds.value = shifts.value.map(item => item.shiftId);
    }

    isShowAdvancedFilter.value = false;
};


const onAdvancedFilterClear = async (field) => {
    const wasAllSelected = isAllSelected.value;

    const dtoField = ADVANCED_FILTER_FIELD_MAP[field];
    if (!dtoField) return;

    tableState.value[dtoField] = null;
    tableState.value[dtoField + 'Filter'] = 0;

    pageIndex.value = 1;
    shiftFilterProcess.saveToStorage(tableState.value);
    await handleFetchShifts();

    if (wasAllSelected && shifts.value.length > 0) {
        selectedIds.value = shifts.value.map(item => item.shiftId);
    }

    isShowAdvancedFilter.value = false;
};

// Thêm vào phần Methods
const hasFilter = (colId) => {
    const dtoField = ADVANCED_FILTER_FIELD_MAP[colId];
    if (!dtoField) return false;

    const value = tableState.value[dtoField];
    const filterType = tableState.value[dtoField + 'Filter'];

    return filterType !== 0 && value !== null && value !== undefined;
};

// Danh sách các filter đang hoạt động để hiển thị thành tag ở header
const activeFilterLabels = computed(() => {
    const activeList = [];

    Object.keys(columnConfigs).forEach(colId => {
        const dtoField = ADVANCED_FILTER_FIELD_MAP[colId];
        if (!dtoField) return;

        const value = tableState.value[dtoField];
        const filterType = tableState.value[dtoField + 'Filter'];
        const config = columnConfigs[colId];

        if (filterType !== 0 && value !== null && value !== undefined && value !== '') {
            let operatorText = '';
            let displayVal = value;
            let isBoolean = false;

            if (config.type === 'string') {
                operatorText = { 1: 'Chứa', 2: 'Không chứa', 3: 'Bắt đầu với', 4: 'Kết thúc với' }[filterType];
            } else if (config.type === 'number' || config.type === 'date') {
                operatorText = { 1: 'Bằng', 2: 'Khác', 3: 'Nhỏ hơn', 4: 'Nhỏ hơn hoặc bằng', 5: 'Lớn hơn' }[filterType];
                if (config.type === 'date') displayVal = formatDate(value);
            } else if (config.type === 'boolean') {
                isBoolean = true;
                operatorText = '';
                displayVal = value ? 'Ngừng sử dụng' : 'Đang sử dụng';
            }

            activeList.push({
                field: colId,
                label: config.label,
                operatorText: operatorText, // Tách riêng
                displayVal: displayVal,     // Tách riêng
                isBoolean: isBoolean        // Đánh dấu để xử lý hiển thị đặc biệt
            });
        }
    });
    return activeList;
});

const clearAllFilters = () => {
    Object.keys(columnConfigs).forEach(colId => onAdvancedFilterClear(colId));
};
</script>