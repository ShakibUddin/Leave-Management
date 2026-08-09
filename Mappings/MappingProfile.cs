using AutoMapper;
using LeaveManagement.DTOs;
using LeaveManagement.Entities;

namespace LeaveManagement.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateEmployeeDto, Employee>();
        CreateMap<UpdateEmployeeDto, Employee>();
        CreateMap<Employee, EmployeeDto>();

        CreateMap<CreateLeaveRequestDto, LeaveRequest>();

        CreateMap<LeaveRequest, LeaveRequestDto>()
            .ForMember(
                dest => dest.Employee,
                opt => opt.MapFrom(src => src.Employee));

        CreateMap<UpdateLeaveRequestDto, LeaveRequest>()
            .ForAllMembers(opt =>
                opt.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<LeaveRequest, UpdateLeaveRequestDto>();
    }
}