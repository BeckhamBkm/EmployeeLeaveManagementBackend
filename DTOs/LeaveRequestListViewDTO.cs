using EmployeeLeaveManagementSystem.Models;
using System.Text.Json.Serialization;

namespace EmployeeLeaveManagementSystem.ViewModels;

public class LeaveRequestListViewDTO
{
    public int Id { get; set; }
    [JsonPropertyName("employeeId")]
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public required string EmployeeName { get; set; }
    [JsonPropertyName("department")]
    public required string EmployeeDepartment { get; set; }
    [JsonPropertyName("leaveType")]
    public required string LeaveTypeName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedDate { get; set; }

}
