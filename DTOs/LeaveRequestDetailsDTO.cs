using EmployeeLeaveManagementSystem.Models;
using System.Text.Json.Serialization;

namespace EmployeeLeaveManagementSystem.ViewModels;

public class LeaveRequestDetailsDTO
{
    public int Id { get; set; }
    public string EmployeeId { get; set; } = null!;
    public string LeaveTypeId { get; set; } = null!;
    public string EmployeeName { get; set; } = null!;
    public string Department { get; set; } = null!;
    [JsonPropertyName("leaveType")]
    public string LeaveTypeName { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
    public string Status { get; set; } = null!;
    public string? ReviewedByName { get; set; }
    public DateTime? ReviewedDate { get; set; }
    public DateTime CreatedDate { get; set; }
}
