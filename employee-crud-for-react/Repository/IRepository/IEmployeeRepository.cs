using employee_crud_for_react.models;

namespace employee_crud_for_react.Repository.IRepository
{
    public interface IEmployeeRepository
    {
        Task<string> CreateEmployee(Employee employee);
        Task<string> UpdateEmployee(Employee employee);
        Task<string> DeleteEmployee(int employeeId);
        Task<IList<Employee>> GetEmployees();
        Task<IList<Designation>> GetDesignations();
    }
}
