using LeaveManagement.DTOs;
using LeaveManagement.Entities;
using LeaveManagement.Repositories;

namespace LeaveManagement.Services;

public class LeaveRequestService
{
    private readonly LeaveRequestRepository _repository;
    private readonly EmployeeRepository _employeeRepository;
    private readonly ILogger<LeaveRequestService> _logger;

    public LeaveRequestService(
        LeaveRequestRepository repository,
        EmployeeRepository employeeRepository,
        ILogger<LeaveRequestService> logger)
    {
        _repository = repository;
        _employeeRepository = employeeRepository;
        _logger = logger;
    }

    public async Task<LeaveRequest?> CreateLeaveRequestAsync(
        LeaveRequest leaveRequest)
    {
        _logger.LogInformation(
            "Creating leave request for employee {EmployeeId}",
            leaveRequest.EmployeeId);

        var employee = await _employeeRepository
            .GetByIdAsync(leaveRequest.EmployeeId);

        if (employee == null)
        {
            _logger.LogWarning(
                "Cannot create leave request: employee {EmployeeId} was not found",
                leaveRequest.EmployeeId);

            return null;
        }

        var created =
            await _repository.CreateAsync(leaveRequest);

        _logger.LogInformation(
            "Leave request {LeaveRequestId} created successfully for employee {EmployeeId}",
            created.Id,
            created.EmployeeId);

        return created;
    }

    public async Task<LeaveRequest?> GetLeaveRequestByIdAsync(int id)
    {
        _logger.LogInformation(
            "Fetching leave request with ID {LeaveRequestId}",
            id);

        var leaveRequest =
            await _repository.GetByIdAsync(id);

        if (leaveRequest == null)
        {
            _logger.LogWarning(
                "Leave request with ID {LeaveRequestId} was not found",
                id);
        }

        return leaveRequest;
    }

    public async Task<LeaveRequest?> UpdateLeaveRequestAsync(
        int id,
        UpdateLeaveRequestDto dto)
    {
        _logger.LogInformation(
            "Updating leave request with ID {LeaveRequestId}",
            id);

        var leaveRequest =
            await _repository.GetByIdAsync(id);

        if (leaveRequest == null)
        {
            _logger.LogWarning(
                "Cannot update leave request with ID {LeaveRequestId}: not found",
                id);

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

        var updated =
            await _repository.UpdateAsync(leaveRequest);

        _logger.LogInformation(
            "Leave request with ID {LeaveRequestId} updated successfully",
            id);

        return updated;
    }

    public async Task<bool> DeleteLeaveRequestAsync(int id)
    {
        _logger.LogInformation(
            "Deleting leave request with ID {LeaveRequestId}",
            id);

        var deleted =
            await _repository.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogWarning(
                "Cannot delete leave request with ID {LeaveRequestId}: not found",
                id);

            return false;
        }

        _logger.LogInformation(
            "Leave request with ID {LeaveRequestId} deleted successfully",
            id);

        return true;
    }
}