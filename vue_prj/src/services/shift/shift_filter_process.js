const STORAGE_STATE_KEY = 'shift_table_full_state';

export const shiftFilterProcess = {
    /**
     * Khởi tạo object ShiftFilterDTO mặc định theo yêu cầu Backend
     */
    getInitialState: () => ({
        KeyWord: "",
        ShiftCode: "",
        ShiftCodeFilter: 0,
        ShiftName: "",
        ShiftNameFilter: 0,
        CreatedBy: "",
        CreatedByFilter: 0,
        ModifiedBy: "",
        ModifiedByFilter: 0,
        BeginShiftTime: null,
        BeginShiftTimeFilter: 0,
        EndShiftTime: null,
        EndShiftTimeFilter: 0,
        WorkingTime: null,
        WorkingTimeFilter: 0,
        BreakingTime: null,
        BreakingTimeFilter: 0,
        CreatedDate: null,
        CreatedDateFilter: 0,
        ModifiedDate: null,
        ModifiedDateFilter: 0,
        Inactive: null,
        // Khởi tạo sẵn tất cả các trường với order = 0
        sorts: [
            { field: "ShiftCode", order: 0 },
            { field: "ShiftName", order: 0 },
            { field: "BeginShiftTime", order: 0 },
            { field: "EndShiftTime", order: 0 },
            { field: "WorkingTime", order: 0 },
            { field: "BreakingTime", order: 0 },
            { field: "Inactive", order: 0 },
            { field: "CreatedBy", order: 0 },
            { field: "CreatedDate", order: 0 },
            { field: "ModifiedBy", order: 0 },
            { field: "ModifiedDate", order: 0 }
        ]
    }),

    /**
     * Lưu trạng thái hiện tại vào LocalStorage
     */
    saveToStorage: (state) => {
        localStorage.setItem(STORAGE_STATE_KEY, JSON.stringify(state));
    },

    /**
     * Lấy trạng thái từ LocalStorage, nếu không có trả về mặc định
     */
    loadFromStorage: () => {
        const saved = localStorage.getItem(STORAGE_STATE_KEY);
        if (saved) {
            try {
                return JSON.parse(saved);
            } catch (e) {
                console.error("Lỗi parse LocalStorage:", e);
            }
        }
        return shiftFilterProcess.getInitialState();
    },

    /**
     * Cập nhật giá trị sắp xếp cho một trường cụ thể
     */
    // shift_filter_process.js
    updateSort: (state, fieldName, type) => {
        // 1. Tạo mảng sorts mới (Immutability)
        const newSorts = state.sorts.map(s => {
            if (s.field.toLowerCase() === fieldName.toLowerCase()) {
                let newOrder = 0;
                if (type === 'sort-asc') newOrder = 1;
                else if (type === 'sort-desc') newOrder = 2;
                return { ...s, order: newOrder };
            }
            // Reset các cột khác về 0 (Sắp xếp đơn cột)
            return { ...s, order: 0 };
        });
        return {
            ...state,
            sorts: newSorts
        };
    }
};