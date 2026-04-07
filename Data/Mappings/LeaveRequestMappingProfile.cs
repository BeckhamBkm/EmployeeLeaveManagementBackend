using AutoMapper;
using EmployeeLeaveManagementSystem.Models;
using EmployeeLeaveManagementSystem.ViewModels;

namespace EmployeeLeaveManagementSystem.Data.Mappings
{
    public class LeaveRequestMappingProfile : Profile
    {
        public LeaveRequestMappingProfile()
        {
            CreateMap<LeaveRequest, LeaveRequestListViewDTO>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
                .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.Employee.Id))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.LeaveTypeId, opt => opt.MapFrom(src => src.LeaveTypeId))
                .ForMember(dest => dest.EmployeeDepartment, opt => opt.MapFrom(src =>src.Employee.Department))
                .ReverseMap();

            CreateMap<LeaveRequest, LeaveRequestDetailsDTO>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
                .ForMember(dest => dest.ReviewedByName, opt => opt.MapFrom(src => src.ReviewedBy!.FullName))
                .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveType!.Name))
                .ForMember(dest => dest.LeaveTypeId, opt => opt.MapFrom(src => src.LeaveTypeId))
                .ReverseMap();

            CreateMap<LeaveRequest, LeaveRequestCreateDTO>()
                .ForMember(dest => dest.LeaveTypeId, opt => opt.MapFrom(src => src.LeaveTypeId)) 
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Employee.Department))
                .ReverseMap()
                .ForMember(dest => dest.LeaveType, opt => opt.Ignore())     
                .ForMember(dest => dest.Employee, opt => opt.Ignore());    


        }
    }
}
