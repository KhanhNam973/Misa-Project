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



const clearAllFilters = () => {
    Object.keys(columnConfigs).forEach(colId => onAdvancedFilterClear(colId));
};