using EmployeeManagement.Models;
namespace EmployeeManagement.Web.Services;
public interface IEmployeeService
{
    Task<List<Employee>> GetEmployees(); Task<Employee?> GetEmployee(int id);
    Task CreateEmployee(Employee employee); Task UpdateEmployee(Employee employee); Task DeleteEmployee(int id);
}
