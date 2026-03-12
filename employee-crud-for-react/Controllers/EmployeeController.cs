using employee_crud_for_react.models;
using employee_crud_for_react.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace employee_crud_for_react.Controllers
{
    [Route("api/employee")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeController(IEmployeeRepository employeeRepository)
        {
           _employeeRepository  = employeeRepository; 
        }
        #region Commands
        [Authorize(Policy = "Employee.create")]
        [Route("CreateEmployee")]
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(Employee employee)
        {
            if(employee == null || !ModelState.IsValid)
            {
                return BadRequest("Model State Is Invalid");
            }
           var result =await _employeeRepository.CreateEmployee(employee);
            return Ok(new { message = result });
        }
        [Authorize(Policy = "Employee.update")]
        [HttpPost]
        [Route("UpdatePerson")]
        public async Task<IActionResult> UpdatePerson(Employee employee)
        {
            if (employee == null || !ModelState.IsValid)
            {
                return BadRequest("Enter Valid Data");
            }
            var result = await _employeeRepository.UpdateEmployee(employee);
            return Ok(new { message = result });
        }
        [HttpPost]
        [Authorize(Policy = "Employee.delete")]
        [Route("DeleteEmployee")]
        public async Task<IActionResult> DeleteEmployee([FromQuery] int id)
        {
            if (id == null)
            {
                return BadRequest("Employee Id required");
            }
            var result = await _employeeRepository.DeleteEmployee(id);
            return Ok(new { message = result });
        }
        #endregion
        #region Queries
        [Authorize(Policy = "Employee.create")]
        [Route("GetEmployees")]
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            return Ok(await _employeeRepository.GetEmployees());
        }
        [Route("GetDesignations")]
        [HttpGet]
        public async Task<IActionResult> GetDesignations()
        {
            var result = await _employeeRepository.GetDesignations();
            return Ok(result);
        }
        #endregion
    }
}
