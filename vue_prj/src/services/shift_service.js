import axios from 'axios';

const API_URL = 'https://localhost:7204/api/shift';

const mapToEntity = (formData, workDuration, breakDuration) => {

    const formatTimeSpan = (timeStr) => {
        if (!timeStr || timeStr.trim() === '') return null;
        if (timeStr.length === 5) return `${timeStr}:00`;
        return timeStr;
    };

    const parseNum = (val) => {
        if (typeof val === 'number') return val;
        if (typeof val === 'string') {
            // Thay dấu phẩy tiếng Việt thành dấu chấm và parse
            return parseFloat(val.replace('.', '').replace(',', '.')) || 0;
        }
        return 0;
    };

    //Tạo Object Entity khớp chính xác với class Shift trong C#
    const entity = {
        ShiftCode: formData.shiftCode,
        ShiftName: formData.shiftName,
        BeginShiftTime: formatTimeSpan(formData.beginShiftTime),
        EndShiftTime: formatTimeSpan(formData.endShiftTime),
        BeginBreakTime: formatTimeSpan(formData.beginBreakTime),
        EndBreakTime: formatTimeSpan(formData.endBreakTime),
        Description: formData.description || null,
        WorkingTime: parseNum(workDuration),
        BreakingTime: parseNum(breakDuration),
        Inactive: formData.inactive || false,
        CreatedDate: formData.createdDate,
        CreatedBy: formData.createdBy || "KN",
        ModifiedBy: "KN",
        ModifiedDate: new Date().toISOString()
    };

    // Nếu là sửa (Edit) thì phải có Id
    if (formData.shiftId) {
        entity.ShiftId = formData.shiftId;
    }

    return entity;
};

export const shiftService = {
    /**
     * Thêm mới ca làm việc
     */
    async postShift(formData, workDuration, breakDuration) {
        const entity = mapToEntity(formData, workDuration, breakDuration);
        // Khi thêm mới, CreatedDate thường để BE tự sinh hoặc truyền null để BE xử lý
        return await axios.post(API_URL, entity);
    },

    /**
     * Cập nhật ca làm việc
     */
    async update(formData, workDuration, breakDuration) {
        const entity = mapToEntity(formData, workDuration, breakDuration);
        // Log để kiểm tra trước khi gửi: F12 Console
        console.log("Entity gửi lên Update:", entity);
        return await axios.put(API_URL, entity);
    },

    async delete(id) {
        return await axios.delete(`${API_URL}/${id}`);
    },

    async getByFilter(payload) {
        try {
            const { pageIndex, pageSize, ...filterBody } = payload;
            const response = await axios.post(`${API_URL}/filter`, filterBody, {
                params: {
                    pageIndex: pageIndex || 1,
                    pageSize: pageSize || 10
                }
            });
            return response.data;
        } catch (error) {
            console.error("Lỗi filter:", error);
            throw error;
        }
    },

    async exportExcel(payload) {
        try {
            const { pageIndex, pageSize, ...filterBody } = payload;
            const response = await axios.post(`${API_URL}/export`, filterBody, {
                responseType: 'blob',
            });

            const url = window.URL.createObjectURL(new Blob([response.data]));
            const link = document.createElement('a');
            link.href = url;
            const fileName = `Danh_sach_ca_lam_viec_${new Date().toISOString().slice(0, 10)}.xlsx`;
            link.setAttribute('download', fileName);
            document.body.appendChild(link);
            link.click();
            link.remove();
            window.URL.revokeObjectURL(url);
            return true;
        } catch (error) {
            console.error("Lỗi khi xuất file Excel:", error);
            throw error;
        }
    },

    /**
     * Xóa hàng loạt ca làm việc
     * @param {Array} ids Danh sách ID cần xóa
     */
    async deleteMultiple(ids) {
        try {
            // Backend nhận [FromBody] MultipleShiftProcessDTO { ShiftId: List<string> }
            const response = await axios.post(`${API_URL}/deletemultiple`, {
                shiftId: ids
            });
            return response.data; // Trả về text thông báo từ BE
        } catch (error) {
            console.error("Lỗi xóa hàng loạt:", error);
            throw error;
        }
    },

    /**
     * Cập nhật trạng thái hàng loạt
     * @param {Boolean} isInactive Trạng thái mong muốn (true: Ngừng sd, false: Sử dụng)
     * @param {Array} ids Danh sách ID cần cập nhật
     */
    async updateStatusMultiple(isInactive, ids) {
        try {
            // Backend nhận [FromQuery] inactive và [FromBody] DTO
            const response = await axios.post(`${API_URL}/statusmultiple`,
                { shiftId: ids, ModifiedBy: "KN" },
                { params: { inactive: isInactive } }
            );
            return response.data;
        } catch (error) {
            console.error("Lỗi cập nhật trạng thái hàng loạt:", error);
            throw error;
        }
    },
};