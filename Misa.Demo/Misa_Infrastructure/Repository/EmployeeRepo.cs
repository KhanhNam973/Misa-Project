using Misa.Core.Entity;
using Misa.Core.Interface.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa_Infrastructure.Repository
{
    public class EmployeeRepo //: BaseRepo<Employee>,IEmployeeRepo
    {
        public void Delete(Employee employee)
        {
            Console.WriteLine("Delete Employee Repo");
            throw new NotImplementedException();
        }

        //public Employee Delete(string id)
        //{
        //    throw new NotImplementedException();
        //}

        //public List<Employee> GetAll()
        //{
        //    throw new NotImplementedException();
        //}

        //public Employee GetById(string id)
        //{
        //    throw new NotImplementedException();
        //}

        //public Employee Insert(Employee employee)
        //{
        //    throw new NotImplementedException();
        //}

        //public Employee Update(Employee employee)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
