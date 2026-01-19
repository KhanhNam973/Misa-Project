using Microsoft.AspNetCore.Http;
using Misa.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Interface.Service
{
    public interface IEmployeeService: IBaseService<Employee>
    {
        //Employee Insert(Employee employee);
        //Employee Update(Employee employee);
        Employee Delete(Employee employee);
        List<Employee> Import(IFormFile file);

        IFormFile Export(String departmentId);
    }
}
