using Microsoft.AspNetCore.Http;
using Misa.Core.Entity;
using Misa.Core.Exception;
using Misa.Core.Interface.Repository;
using Misa.Core.Interface.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Service
{
    public class EmployeeService //: IEmployeeService
    {
        IEmployeeRepo _employeeRepo;
        public EmployeeService(IEmployeeRepo employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }
        public Employee Delete(Employee employee)
        {
            throw new NotImplementedException();
        }

        public IFormFile Export(string departmentId)
        {
            throw new NotImplementedException();
        }

        public List<Employee> Import(IFormFile file)
        {
            throw new NotImplementedException();
        }

        public Employee Insert(Employee employee)
        {
            //kiểm tra thông tin hợp lệ
            if (employee.FullName == "") { 
                throw new ValidateException("Tên nhân viên không được để trống");
            }
            //... các kiểm tra khác
            var emp=_employeeRepo.Insert(employee);
            return emp;
        }

        public Employee Update(Employee employee)
        {
            throw new NotImplementedException();
        }
    }
}
