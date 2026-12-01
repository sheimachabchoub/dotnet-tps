using System.ComponentModel.DataAnnotations;
namespace EmployeeManagement.Models;
public class Employee
{
    public int EmployeeId { get; set; }
    [Required, StringLength(80)] public string FirstName { get; set; } = "";
    [Required, StringLength(80)] public string LastName { get; set; } = "";
    [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = "";
    [Required] public DateTime? DateOfBirth { get; set; }
    [Required, EnumDataType(typeof(Gender))] public Gender? Gender { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Please select a department.")] public int DepartmentId { get; set; }
    public Department? Department { get; set; }
    [Url, StringLength(1000)] public string? PhotoPath { get; set; }
}
