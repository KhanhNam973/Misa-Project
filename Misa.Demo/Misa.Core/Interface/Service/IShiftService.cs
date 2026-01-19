using Misa.Core.DTO;
using Misa.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Interface.Service
{
    public interface IShiftService : IBaseService<Shift>
    {
        /// <summary>
        /// Hàm phân trang (test)
        /// </summary>
        public List<Shift> GetPaging(int pageIndex, int pageSize);
        /// <summary>
        /// Lấy các ca làm việc theo mã ca
        /// </summary>
        Shift GetByShiftCode(string shiftCode);
        /// <summary>
        /// Lấy các ca làm việc theo filter và phân trang
        /// </summary>
        public PageResultDTO<Shift> GetByFilter(ShiftFilterDTO? filter, int? pageIndex, int? pageSize);
        /// <summary>
        /// Viết các ca làm việc được filter thành file excel
        /// </summary>
        public byte[] ExportToExcel(ShiftFilterDTO? filter);
        /// <summary>
        /// Đổi trạng thái nhiều ca
        /// </summary>
        public int ChangeStatusMultipleShift(bool inactive, MultipleShiftProcessDTO shiftProcessDTO);
        /// <summary>
        /// Xóa nhiều ca cùng lúc
        /// </summary>
        public int DeleteMultiple(List<String> ids);
    }
}
