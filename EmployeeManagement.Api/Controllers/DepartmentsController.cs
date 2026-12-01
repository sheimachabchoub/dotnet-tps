using EmployeeManagement.Api.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EmployeeManagement.Api.Controllers;
[ApiController, Route("api/[controller]")]
public class DepartmentsController(AppDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<Department>>> GetDepartments() => await db.Departments.OrderBy(d => d.DepartmentName).ToListAsync();
    [HttpGet("{id:int}")] public async Task<ActionResult<Department>> GetDepartment(int id)
    {
        var department = await db.Departments.FindAsync(id); return department is null ? NotFound() : department;
    }
    [HttpPost] public async Task<ActionResult<Department>> Create(Department department)
    {
        department.DepartmentName = department.DepartmentName.Trim();
        if (string.IsNullOrWhiteSpace(department.DepartmentName)) return BadRequest("Department name is required.");
        if (await db.Departments.AnyAsync(d => d.DepartmentName.ToLower() == department.DepartmentName.ToLower())) return Conflict("Department already exists.");
        department.DepartmentId = 0; db.Departments.Add(department); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetDepartment), new { id = department.DepartmentId }, department);
    }
}
