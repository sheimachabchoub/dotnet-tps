using System.Net.Http.Json;
using EmployeeManagement.Models;
namespace EmployeeManagement.Web.Services;
public class DepartmentService(HttpClient http) : IDepartmentService
{
    public async Task<List<Department>> GetDepartments() => await http.GetFromJsonAsync<List<Department>>("api/departments") ?? [];
    public Task<Department?> GetDepartment(int id) => http.GetFromJsonAsync<Department>($"api/departments/{id}");
    public async Task CreateDepartment(Department department) { var r = await http.PostAsJsonAsync("api/departments", department); if (!r.IsSuccessStatusCode) throw new Exception($"API error ({(int)r.StatusCode}): {await r.Content.ReadAsStringAsync()}"); }
}
