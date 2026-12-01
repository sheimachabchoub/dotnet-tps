using System.Net.Http.Json;
using EmployeeManagement.Models;
namespace EmployeeManagement.Web.Services;
public class EmployeeService(HttpClient http) : IEmployeeService
{
    public async Task<List<Employee>> GetEmployees() => await http.GetFromJsonAsync<List<Employee>>("api/employees") ?? [];
    public Task<Employee?> GetEmployee(int id) => http.GetFromJsonAsync<Employee>($"api/employees/{id}");
    public async Task CreateEmployee(Employee employee) { var r = await http.PostAsJsonAsync("api/employees", employee); await Check(r); }
    public async Task UpdateEmployee(Employee employee) { var r = await http.PutAsJsonAsync($"api/employees/{employee.EmployeeId}", employee); await Check(r); }
    public async Task DeleteEmployee(int id) { var r = await http.DeleteAsync($"api/employees/{id}"); await Check(r); }
    private static async Task Check(HttpResponseMessage r) { if (!r.IsSuccessStatusCode) throw new Exception($"API error ({(int)r.StatusCode}): {await r.Content.ReadAsStringAsync()}"); }
}
