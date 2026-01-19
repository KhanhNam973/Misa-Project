using Misa.Core.DTO;
using Misa.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Interface.Repository
{
    public interface IShiftRepo : IBaseRepo<Shift>
    {
        /// <summary>
        /// Phân trang (hàm test)
        /// </summary>
        List<Shift> GetPaging(int pageIndex, int pageSize);
        /// <summary>
        /// Lấy ca theo mã ca
        /// </summary>
        Shift GetByShiftCode(string shiftCode);
        /// <summary>
        /// Phân trang và filter các ca làm việc
        /// </summary>
        public PageResultDTO<Shift> GetByFilter(ShiftFilterDTO? filter, int? pageIndex, int? pageSize);
        /// <summary>
        /// Đổi trạng thái nhiều ca
        /// </summary>
        public int ChangeStatusMultipleShift(bool inactive, MultipleShiftProcessDTO shiftProcessDTO);
    }
}
