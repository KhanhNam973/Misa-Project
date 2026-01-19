using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Interface.Service
{
    public interface IBaseService<T>
    {
        List<T>GetAll();
        T GetById(String id);
        T Insert(T entity);
        T Update(T entity);
        bool Delete(String id);
    }
}
