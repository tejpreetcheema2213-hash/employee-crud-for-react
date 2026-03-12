using employee_crud_for_react.Data;
using employee_crud_for_react.models;
using employee_crud_for_react.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace employee_crud_for_react.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public EmployeeRepository(ApplicationDbContext dbcontext)
        {
           _dbContext = dbcontext; 
        }
        public async Task<string> CreateEmployee(Employee employee)
        {
            if (employee == null)
            {
                return "Employee data Required";
            }
             _dbContext.Add(employee);
            await _dbContext.SaveChangesAsync();
            return "Employee Created SuccessFully";
        }

        public async Task<string> DeleteEmployee(int employeeId)
        {
            if (employeeId == null)
            {
                return "Employee Id Required";
            }
   
           
            int  deletedemployees = await _dbContext.Employees.Where(employee=>employee.Id==employeeId).ExecuteDeleteAsync();
            return deletedemployees > 0 ? "Employee Deleted Successfully" : "No Employee Found";
        }

        public async Task<IList<Designation>> GetDesignations()
        {
            return await _dbContext.Designations.ToListAsync();
        }

        public async Task<IList<Employee>> GetEmployees()
        {
            return await  _dbContext.Employees.ToListAsync();
          
        }

        public async Task<string> UpdateEmployee(Employee updemployee)
        {
            //var updatemployee = _dbContext.Employees.Where(employee => employee.Id == updemployee.Id).ToList();
            //if (updatemployee == null)
            //{
            //    return "no Employee Found";
            //}
            _dbContext.Employees.Update(updemployee);
            await _dbContext.SaveChangesAsync();
            return "Employee Updated SuccessFully!";
        }
    }
}
