using EmployeeManagement.Api.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EmployeeManagement.Api.Controllers;
[ApiController, Route("api/[controller]")]
public class EmployeesController(AppDbContext db) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees() => await db.Employees.Include(e => e.Department).OrderBy(e => e.LastName).ToListAsync();
    [HttpGet("{id:int}")] public async Task<ActionResult<Employee>> GetEmployee(int id)
    {
        var employee = await db.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.EmployeeId == id);
        return employee is null ? NotFound() : employee;
    }
    [HttpPost] public async Task<ActionResult<Employee>> Create(Employee employee)
    {
        if (!await db.Departments.AnyAsync(d => d.DepartmentId == employee.DepartmentId)) return BadRequest("Department does not exist.");
        if (employee.DateOfBirth > DateTime.Today) return BadRequest("Date of birth cannot be in the future.");
        employee.EmployeeId = 0; employee.Department = null;
        db.Employees.Add(employee); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetEmployee), new { id = employee.EmployeeId }, employee);
    }
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, Employee employee)
    {
        if (id != employee.EmployeeId) return BadRequest("Employee ID does not match.");
        if (!await db.Departments.AnyAsync(d => d.DepartmentId == employee.DepartmentId)) return BadRequest("Department does not exist.");
        if (employee.DateOfBirth > DateTime.Today) return BadRequest("Date of birth cannot be in the future.");
        var existing = await db.Employees.FindAsync(id); if (existing is null) return NotFound();
        existing.FirstName = employee.FirstName; existing.LastName = employee.LastName; existing.Email = employee.Email;
        existing.DateOfBirth = employee.DateOfBirth; existing.Gender = employee.Gender; existing.DepartmentId = employee.DepartmentId; existing.PhotoPath = employee.PhotoPath;
        await db.SaveChangesAsync(); return NoContent();
    }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id)
    {
        var employee = await db.Employees.FindAsync(id); if (employee is null) return NotFound();
        db.Employees.Remove(employee); await db.SaveChangesAsync(); return NoContent();
    }
}
