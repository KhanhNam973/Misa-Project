using Misa.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Interface.Repository
{
    public interface IEmployeeRepo: IBaseRepo<Employee>
    {
        /// <summary>
        /// Lấy tất cả nhân viên
        /// </summary>
        /// <returns>Danh sách nhân viên</returns>
        /// CreatedBy: NHNKhanh (06/01/2025) 
        /// EditedBy: NHNKhanh - Tại sao sửa/lý do/ngày sửa
        void Delete(Employee employee);
    }
}
