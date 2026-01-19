using Misa.Core.Interface.Repository;
using Misa.Core.Interface.Service;
using Misa.Core.Exception;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Misa.Core.Service
{
    public class BaseService<T> : IBaseService<T>
    {
        protected readonly IBaseRepo<T> _repo;

        public BaseService(IBaseRepo<T> repo)
        {
            _repo = repo;
        }
        /// <summary>
        /// Lấy dữ liệu theo Id
        /// </summary>
        /// <returns>Danh sách entity</returns>
        public T GetById(string id)
        {
            return _repo.GetById(id);
        }
        /// <summary>
        /// Lấy tất cả dữ liệu
        /// </summary>
        /// <returns>Danh sách entity</returns>
        public virtual List<T> GetAll()
        {
            return _repo.GetAll();
        }

        /// <summary>
        /// Thêm mới entity, kiểm tra validate các trường [Required]
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>Entity vừa thêm</returns>
        public virtual T Insert(T entity)
        {
            ValidateRequired(entity);
            return _repo.Insert(entity);
        }

        /// <summary>
        /// Cập nhật entity, kiểm tra validate các trường [Required]
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>Entity vừa cập nhật</returns>
        public virtual T Update(T entity)
        {
            ValidateRequired(entity);
            return _repo.Update(entity);
        }

        /// <summary>
        /// Xóa entity theo id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>true nếu xóa thành công</returns>
        public virtual bool Delete(string id)
        {
            return _repo.Delete(id);
        }

        /// <summary>
        /// Kiểm tra các property có [Required] 
        /// Nếu thiếu dữ liệu sẽ ném ValidateException
        /// </summary>
        /// <param name="entity"></param>
        private void ValidateRequired(T entity)
        {
            var errors = new List<string>();

            var props = typeof(T).GetProperties();
            foreach (var prop in props)
            {
                var requiredAttr = prop.GetCustomAttribute<RequiredAttribute>();
                if (requiredAttr != null)
                {
                    var value = prop.GetValue(entity);
                    bool isEmpty = value == null ||
                                   (prop.PropertyType == typeof(string) && string.IsNullOrWhiteSpace((string)value));
                    if (isEmpty)
                    {
                        string msg = string.IsNullOrEmpty(requiredAttr.ErrorMessage)
                            ? $"{prop.Name} is required."
                            : requiredAttr.ErrorMessage;
                        errors.Add(msg);
                    }
                }
            }

            if (errors.Any())
                throw new ValidateException(errors);
        }
    }
}
