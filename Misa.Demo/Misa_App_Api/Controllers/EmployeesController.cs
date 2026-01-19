//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Misa.Core.Entity;
//using Misa.Core.Interface.Repository;
//using Misa.Core.Interface.Service;

//namespace Misa_App_Api.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class EmployeesController : ControllerBase
//    {
        
//        IEmployeeService _employeeService;
//        IEmployeeRepo _employeeRepo;
//        public EmployeesController(
//            IEmployeeService employeeService,
//            IEmployeeRepo employeeRepo)
//            {
//                _employeeService = employeeService;
//                _employeeRepo = employeeRepo;
//            }
//        [HttpGet]
//        public IActionResult Get()
//        {
//            var data = _employeeRepo.GetAll();
//            return Ok(data);
//        }

//        [HttpPost]
//        public IActionResult Post(Employee employee)
//        {
//            try
//            {
//                var emp = _employeeService.Insert(employee);
//                return Ok(emp);
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(ex.Message);
//            }
//        }

//    }
//}
