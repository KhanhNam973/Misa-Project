using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Interface.Repository
{
    public interface IBaseRepo<T>
    {
        /// <summary>
        /// Lấy tất cả dữ liệu trong bảng
        /// </summary>
        List<T> GetAll();
        /// <summary>
        /// Lấy item theo mã khóa
        /// </summary>
        T GetById(string id);
        /// <summary>
        /// Thêm dữ liệu (item) vào bảng
        /// </summary>
        T Insert(T entity);
        /// <summary>
        /// Cập nhập dữ liệu (item) trong bảng
        /// </summary>
        T Update(T entity);
        /// <summary>
        /// Xóa dữ liệu (item) trong bảng bằng id
        /// </summary>
        bool Delete(string id);
        /// <summary>
        /// Xóa nhiều item trong dữ liệu
        /// </summary>
        public int DeleteMultiple(List<String> ids);
    }
}
