using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.ViewModels;

public class LeaveRequestCreateDTO
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = null!;
    public string Department { get; set; } = null!;
    public int LeaveTypeId { get; set; }

    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime EndDate { get; set; } = DateTime.UtcNow;

    public string? Reason { get; set; }

}
