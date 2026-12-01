using EmployeeManagement.Models;
namespace EmployeeManagement.Web.Services;
public interface IDepartmentService { Task<List<Department>> GetDepartments(); Task<Department?> GetDepartment(int id); Task CreateDepartment(Department department); }
