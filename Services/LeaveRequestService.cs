using LeaveManagement.Entities;
using LeaveManagement.Repositories;
using LeaveManagement.DTOs;

namespace LeaveManagement.Services;

public class LeaveRequestService
{
    private readonly LeaveRequestRepository _repository;
    private readonly EmployeeRepository _employeeRepository;

    public LeaveRequestService(
        LeaveRequestRepository repository,
        EmployeeRepository employeeRepository)
    {
        _repository = repository;
        _employeeRepository = employeeRepository;
    }

    public async Task<LeaveRequest?> CreateLeaveRequestAsync(
        LeaveRequest leaveRequest)
    {
        var employee = await _employeeRepository
            .GetByIdAsync(leaveRequest.EmployeeId);

        if (employee == null)
        {
            return null;
        }

        return await _repository.CreateAsync(leaveRequest);
    }

    public async Task<LeaveRequest?> GetLeaveRequestByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<LeaveRequest?> UpdateLeaveRequestAsync(
        int id,
        UpdateLeaveRequestDto dto)
    {
        var leaveRequest = await _repository.GetByIdAsync(id);

        if (leaveRequest == null)
        {
            return null;
        }

        if (dto.StartDate.HasValue)
        {
            leaveRequest.StartDate = dto.StartDate.Value;
        }

        if (dto.EndDate.HasValue)
        {
            leaveRequest.EndDate = dto.EndDate.Value;
        }

        if (dto.Reason != null)
        {
            leaveRequest.Reason = dto.Reason;
        }

        return await _repository.UpdateAsync(leaveRequest);
    }

    public async Task<bool> DeleteLeaveRequestAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}