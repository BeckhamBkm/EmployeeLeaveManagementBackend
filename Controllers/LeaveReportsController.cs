using EmployeeLeaveManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace EmployeeLeaveManagementSystem.Controllers;

[ApiController]
[Route("[Controller]")]

public class LeaveReportsController(IReportService reportService,IEmployeeService employeeService) : ControllerBase
{
    private readonly IReportService _reportService = reportService;
    private readonly IEmployeeService _employeeService = employeeService;
    public async Task<IActionResult> GetAllLeaveReports(int? employeeId)
    {
        var employees = await _employeeService.GetAllAsync();

        var report = await _reportService.GetLeaveBalancesAsync(employeeId);
        return Ok(report);
    }
}
