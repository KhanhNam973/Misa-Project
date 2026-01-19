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

                    <div class="active-filters-bar"
                        v-if="activeFilterLabels && activeFilterLabels.length > 0 && selectedIds.length === 0">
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
                        <div class="divider-vertical"></div>
                        <span class="selected-text">
                            Đã chọn <strong class="text-bold">{{ selectedIds.length }}</strong>
                        </span>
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
import BaseFilterMenu from '@/conpoments/BaseFilterMenu.vue';
// 1. Import Constants & Utils
import { PAGE_SIZE_KEY, STORAGE_KEY, COLUMN_CONFIGS, ADVANCED_FILTER_FIELD_MAP } from './js/shift_constants';
import { formatDate, formatNumber, formatTime } from '@/utils/format';

// 2. Import Composables
import { useTableSelection } from '@/composables/useTableSelection';
import { useTableResize } from '@/composables/useTableResize';
import { usePagination } from '@/composables/usePagination';

// 3. Components
import ShiftPopUp from './ShiftPopUp.vue';
import Warning from '@/conpoments/Warning.vue';
import ShiftAdvanceFilter from './ShiftAdvanceFilter.vue';

const activeFilterLabels = computed(() => {
    const labels = [];
    const state = tableState.value;

    Object.keys(ADVANCED_FILTER_FIELD_MAP).forEach(colKey => {
        const dtoField = ADVANCED_FILTER_FIELD_MAP[colKey];
        const filterTypeField = dtoField + 'Filter';

        const filterValue = state[dtoField];
        const filterType = state[filterTypeField];

        // --- SỬ DỤNG COLUMN_CONFIGS Ở ĐÂY ---
        const config = COLUMN_CONFIGS[colKey];

        // Nếu cột này không có trong config hoặc không có filter thì bỏ qua
        if (!config) return;

        if (filterValue !== undefined && filterValue !== null && filterValue !== '' && filterType !== 0) {
            let displayVal = filterValue;

            // Tự động xử lý format dựa trên config.type từ file constant
            if (config.type === 'date') displayVal = formatDate(filterValue);
            if (config.type === 'boolean') displayVal = filterValue ? 'Ngừng sử dụng' : 'Đang sử dụng';

            labels.push({
                field: colKey,
                label: config.label, // Lấy từ constant
                operatorText: getOperatorText(filterType, config.type), // Lấy type từ constant
                displayVal: displayVal,
                isBoolean: config.type === 'boolean'
            });
        }
    });

    return labels;
});

const getOperatorText = (op, dataType) => {
    const stringMap = { 1: 'Chứa', 2: 'Không chứa', 3: 'Bắt đầu với', 4: 'Kết thúc với' };
    const numberMap = { 1: 'Bằng', 2: 'Khác', 3: 'Nhỏ hơn', 4: 'Nhỏ hơn hoặc bằng', 5: 'Lớn hơn', 6: 'Lớn hơn hoặc bằng' };

    if (dataType === 'string') return stringMap[op] || 'chứa';
    if (dataType === 'number' || dataType === 'date') return numberMap[op] || 'bằng';
    return ''; // Boolean không cần text nối
};

// Thêm vào trong <script setup>
const handleFilterAction = async (actionData) => {
    // 1. Lưu lại trạng thái "Đang chọn tất cả" 
    const wasAllSelected = isAllSelected.value;

    // 2. Xử lý logic Sắp xếp
    if (typeof actionData === 'string' && actionData.startsWith('sort-')) {
        let newOrder = actionData === 'sort-asc' ? 1 : (actionData === 'sort-desc' ? 2 : 0);
        const fieldName = currentFilterCol.value;

        // Tìm đúng field trong mảng sorts (Truy xuất qua tableState.value)
        if (tableState.value && tableState.value.sorts) {
            const sortItem = tableState.value.sorts.find(
                s => s.field.toLowerCase() === fieldName.toLowerCase()
            );

            if (sortItem) {
                sortItem.order = newOrder;
            }
        }
    }
    pageIndex.value = 1;

    if (window.shiftFilterProcess) {
        shiftFilterProcess.saveToStorage(tableState.value);
    }
    isShowFilter.value = false;

    await handleFetchShifts();
    if (wasAllSelected && shifts.value.length > 0) {
        selectedIds.value = shifts.value.map(item => item.shiftId);
    }
};

const shifts = ref([]);           // Danh sách dữ liệu bảng
const totalRecords = ref(0);      // Tổng số bản ghi
const totalPages = ref(0);        // Tổng số trang
const pageIndex = ref(1);         // Trang hiện tại
const pageSize = ref(parseInt(localStorage.getItem(PAGE_SIZE_KEY)) || 10);

// State cho Filter và Tìm kiếm
const tableState = ref({ ...shiftFilterProcess.loadFromStorage(), KeyWord: "" });

// State cho UI/Popups
const isShowPopup = ref(false);
const popupMode = ref('add');     // add, edit, duplicate
const editData = ref(null);
const selectedId = ref(null);     // ID dòng đang được focus (click)
const activeMenuId = ref(null);   // ID dòng đang mở context menu
const isShowFilter = ref(false);
const isShowAdvancedFilter = ref(false);
const filterPosition = ref({ top: 0, left: 0 });
const currentFilterCol = ref(null);

// State cho Warning/Delete
const showWarning = ref(false);
const warningMessage = ref('');
const isBackendError = ref(false);
const dialogType = ref('warning');
const deleteId = ref(null);
const isBulkDelete = ref(false);

// --- 2. Sử dụng Composables (Sau khi đã có ref) ---
const { selectedIds, isAllSelected, toggleSelectAll, toggleSelectItem } = useTableSelection(shifts, 'shiftId');
const { applySavedWidths, initResize } = useTableResize(STORAGE_KEY);
const { goToFirstPage, goToPreviousPage, goToNextPage, goToLastPage } = usePagination(pageIndex, totalPages);

// --- 3. Computed Logic ---
const selectedRows = computed(() => shifts.value.filter(item => selectedIds.value.includes(item.shiftId)));
const hasActive = computed(() => selectedRows.value.some(row => !row.inactive));
const hasStopped = computed(() => selectedRows.value.some(row => row.inactive));
const showUseBtn = computed(() => hasStopped.value);
const showStopBtn = computed(() => hasActive.value);

const rangeInfo = computed(() => {
    if (totalRecords.value === 0) return '0 - 0';
    const start = (pageIndex.value - 1) * pageSize.value + 1;
    const end = Math.min(pageIndex.value * pageSize.value, totalRecords.value);
    return `${start} - ${end}`;
});

const currentColumnInfo = computed(() => COLUMN_CONFIGS[currentFilterCol.value] || { label: '', type: 'string' });

// --- 4. Methods: API & Logic ---
const handleFetchShifts = async () => {
    try {
        const params = {
            ...tableState.value,
            pageIndex: pageIndex.value,
            pageSize: pageSize.value
        };
        const data = await shiftService.getByFilter(params);
        shifts.value = data.items || [];
        totalRecords.value = data.totalItems || 0;
        totalPages.value = data.totalPages || 0;
    } catch (error) {
        console.error("Lỗi fetch:", error);
    }
};

const reloadList = () => handleFetchShifts();

const openAddPopup = () => {
    isShowFilter.value = false;
    isShowAdvancedFilter.value = false;
    popupMode.value = 'add';
    editData.value = null;
    isShowPopup.value = true;
};

const handleEdit = (item) => {
    isShowFilter.value = false;
    isShowAdvancedFilter.value = false;
    popupMode.value = 'edit';
    editData.value = { ...item };
    isShowPopup.value = true;
};

const handleDuplicate = (item) => {
    popupMode.value = 'duplicate';
    editData.value = { ...item };
    isShowPopup.value = true;
};

const handleSaveShift = async () => {
    isShowPopup.value = false;
    await handleFetchShifts();
};

// --- 5. Methods: Filter & Sort ---
const hasFilter = (colId) => {
    const dtoField = ADVANCED_FILTER_FIELD_MAP[colId];
    if (!dtoField) return false;
    const value = tableState.value[dtoField];
    const filterType = tableState.value[dtoField + 'Filter'];
    return filterType !== 0 && value !== null && value !== undefined && value !== '';
};

const getSortIcon = (colId) => {
    const sortItem = tableState.value.sorts.find(s => s.field.toLowerCase() === colId.toLowerCase());
    if (!sortItem || sortItem.order === 0) return null;
    return sortItem.order === 1 ? 'icon-sort-asc' : 'icon-sort-desc';
};

const clearAllFilters = async () => {
    Object.keys(ADVANCED_FILTER_FIELD_MAP).forEach(colId => {
        const dtoField = ADVANCED_FILTER_FIELD_MAP[colId];
        tableState.value[dtoField] = null;
        tableState.value[dtoField + 'Filter'] = 0;
    });

    if (shiftFilterProcess.saveToStorage) {
        shiftFilterProcess.saveToStorage(tableState.value);
    }

    // 3. Đưa về trang 1 và load lại dữ liệu một lần duy nhất
    pageIndex.value = 1;
    await handleFetchShifts();
};

const selectRow = (id) => {
    selectedId.value = id;
};

const toggleMenu = (id) => {
    activeMenuId.value = activeMenuId.value === id ? null : id;
};

const handleHeaderClick = (event, colId) => {
    if (event.target.classList.contains('resizer')) return;
    const rect = event.currentTarget.getBoundingClientRect();
    filterPosition.value = { top: rect.bottom + window.scrollY + 5, left: rect.left + window.scrollX };
    currentFilterCol.value = colId;
    isShowFilter.value = true;
};

const openFilter = (event, colId) => {
    const rect = event.currentTarget.getBoundingClientRect();
    filterPosition.value = { top: rect.bottom + window.scrollY + 5, left: rect.left + window.scrollX };
    currentFilterCol.value = colId;
    isShowFilter.value = false;
    isShowAdvancedFilter.value = true;
};

const onAdvancedFilterApply = async ({ field, value, type }) => {
    const dtoField = ADVANCED_FILTER_FIELD_MAP[field];
    if (!dtoField) return;
    tableState.value[dtoField] = value;
    tableState.value[dtoField + 'Filter'] = type;
    pageIndex.value = 1;
    shiftFilterProcess.saveToStorage(tableState.value);
    await handleFetchShifts();
    isShowAdvancedFilter.value = false;
};

const onAdvancedFilterClear = async (field) => {
    const dtoField = ADVANCED_FILTER_FIELD_MAP[field];
    if (!dtoField) return;
    tableState.value[dtoField] = null;
    tableState.value[dtoField + 'Filter'] = 0;
    shiftFilterProcess.saveToStorage(tableState.value);
    await handleFetchShifts();
    isShowAdvancedFilter.value = false;
};

// --- 7. Watchers & Lifecycle ---
let debounceTimer = null;
watch(() => tableState.value.KeyWord, () => {
    clearTimeout(debounceTimer);
    debounceTimer = setTimeout(() => {
        pageIndex.value = 1;
        handleFetchShifts();
    }, 500);
});

watch([pageIndex, pageSize], () => {
    //selectedIds.value = [];
    handleFetchShifts();
});

// Lưu pageSize vào LocalStorage khi thay đổi
watch(pageSize, (newVal) => {
    localStorage.setItem(PAGE_SIZE_KEY, newVal);
});

onMounted(() => {
    handleFetchShifts();
    applySavedWidths();

    // Xử lý click ngoài để đóng menu
    window.addEventListener('click', (e) => {
        if (!e.target.closest('.action-wrapper')) activeMenuId.value = null;
        if (!e.target.closest('.main-table thead th') && !e.target.closest('.base-filter-menu')) isShowFilter.value = false;
        if (!e.target.closest('.advanced-filter-popup') && !e.target.closest('.header-filter-icon')) isShowAdvancedFilter.value = false;
    });
});

const handleBulkDelete = () => {
    // Kiểm tra nếu chưa chọn bản ghi nào thì không làm gì cả
    if (selectedIds.value.length === 0) return;

    isBulkDelete.value = true;
    dialogType.value = 'confirm';
    isBackendError.value = false;

    // Gán nội dung thông báo (Sử dụng .value cho ref)
    warningMessage.value = `Bạn có chắc chắn muốn xóa <b>${selectedIds.value.length}</b> ca làm việc đã chọn không?`;

    // Hiển thị popup warning
    showWarning.value = true;
};

const handleBulkUpdateStatus = async (isInactive) => {
    // Nếu chưa chọn cái nào thì thoát
    if (selectedIds.value.length === 0) return;

    try {
        // Gọi API từ service
        const resultMsg = await shiftService.updateStatusMultiple(isInactive, selectedIds.value);

        // Hiển thị thông báo thành công
        warningMessage.value = resultMsg;
        dialogType.value = 'warning';
        isBackendError.value = false;
        showWarning.value = true;

        // Reset danh sách đã chọn và tải lại dữ liệu
        selectedIds.value = [];
        await handleFetchShifts();

    } catch (error) {
        // Xử lý lỗi từ server trả về
        warningMessage.value = error.response.data.userMsg || "Có lỗi xảy ra khi cập nhật trạng thái.";
        dialogType.value = 'warning';
        isBackendError.value = true;
        showWarning.value = true;
    }
};

const confirmDelete = async () => {
    try {
        // Gọi API xóa hàng loạt hoặc xóa đơn lẻ dựa trên flag isBulkDelete
        const response = isBulkDelete.value
            ? await shiftService.deleteMultiple(selectedIds.value)
            : await shiftService.delete(deleteId.value);

        if (response) {
            // Hiển thị thông báo thành công
            warningMessage.value = response.data || response || "Xóa thành công.";
            dialogType.value = 'warning';

            // Reset các trạng thái về mặc định
            isBulkDelete.value = false;
            deleteId.value = null;
            selectedIds.value = [];

            // Đưa về trang 1 và tải lại danh sách
            pageIndex.value = 1;
            await handleFetchShifts();
        }
    } catch (error) {
        // Xử lý khi có lỗi từ phía Server
        isBackendError.value = true;
        dialogType.value = 'warning';
        showWarning.value = true;

        // Lưu ý: Kiểm tra kỹ phím UserMsg hoặc userMsg (tùy backend của bạn)
        warningMessage.value = error.response.data.UserMsg ||
            error.response.data.userMsg ||
            "Có lỗi xảy ra khi xóa."
    }
};
</script>