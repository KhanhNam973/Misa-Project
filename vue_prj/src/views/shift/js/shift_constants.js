export const PAGE_SIZE_KEY = 'shift_table_page_size';
export const STORAGE_KEY = 'shift_table_column_widths';

export const COLUMN_CONFIGS = {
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

export const ADVANCED_FILTER_FIELD_MAP = {
    ShiftCode: 'ShiftCode', ShiftName: 'ShiftName', WorkingTime: 'WorkingTime',
    BreakingTime: 'BreakingTime', Inactive: 'Inactive', CreatedBy: 'CreatedBy',
    CreatedDate: 'CreatedDate', ModifiedBy: 'ModifiedBy', ModifiedDate: 'ModifiedDate',
};