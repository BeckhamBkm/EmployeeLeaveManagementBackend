using AutoMapper;
using EmployeeLeaveManagementSystem.Data;
using EmployeeLeaveManagementSystem.Services.Interfaces;
using EmployeeLeaveManagementSystem.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;


namespace EmployeeLeaveManagementSystem.Controllers;

[ApiController]
[Route("[Controller]")]
public class LeaveRequestsController(IEmployeeService employeeService,
ILeaveTypeService leaveTypeService,
ILeaveRequestService leaveRequestService,
IValidator<LeaveRequestCreateViewModel> validator,IMapper mapper 
) : ControllerBase
{
    private readonly IEmployeeService _employeeService = employeeService;
    private readonly ILeaveTypeService _leaveTypeService = leaveTypeService;
    private readonly ILeaveRequestService _leaveRequestService = leaveRequestService;
    private readonly IValidator<LeaveRequestCreateViewModel> _validator = validator;
    private readonly IMapper _mapper = mapper;


    [HttpGet]
    public async Task<IActionResult> GetAllLeaveRequest(string? name, string? status, int page = 1, int pageSize = 10)
    
    {
        var requests = await _leaveRequestService.GetAllAsync(name, status, page, pageSize);
        return Ok(requests);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLeaveById(int id)
    {
        var request = await _leaveRequestService.GetByIdAsync(id);
        return Ok(request);
    }



    [HttpPost]
    public async Task<IActionResult> Create(LeaveRequestCreateViewModel model)
    { 
        var validationResult = await _validator.ValidateAsync(model);

        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return BadRequest(model);
        }

        await _leaveRequestService.CreateAsync(model);
        return Ok(model);
    }

    [HttpPost("approve")]
    public async Task<IActionResult> Approve(int id)
    {
        await _leaveRequestService.ApproveAsync(id, 5);
        return NoContent();
    }

    [HttpPost("reject")]
    public async Task<IActionResult> Reject(int id)
    {
        await _leaveRequestService.RejectAsync(id, 5);
        return NoContent();
    }

}
