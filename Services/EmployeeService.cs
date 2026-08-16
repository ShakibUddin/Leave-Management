using LeaveManagement.Entities;
using LeaveManagement.Repositories;

namespace LeaveManagement.Services;

public class EmployeeService
{
    private readonly EmployeeRepository _repository;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(
        EmployeeRepository repository,
        ILogger<EmployeeService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        _logger.LogInformation("Fetching all employees");

        return await _repository.GetAllAsync();
    }

    public async Task<Employee> CreateEmployeeAsync(Employee employee)
    {
        _logger.LogInformation(
            "Creating employee with email {Email}",
            employee.Email);

        var createdEmployee =
            await _repository.CreateAsync(employee);

        _logger.LogInformation(
            "Employee created successfully with ID {EmployeeId}",
            createdEmployee.Id);

        return createdEmployee;
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        _logger.LogInformation(
            "Fetching employee with ID {EmployeeId}",
            id);

        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
        {
            _logger.LogWarning(
                "Employee with ID {EmployeeId} was not found",
                id);
        }

        return employee;
    }

    public async Task<Employee?> UpdateEmployeeAsync(
        int id,
        Employee employee)
    {
        _logger.LogInformation(
            "Updating employee with ID {EmployeeId}",
            id);

        var updatedEmployee =
            await _repository.UpdateAsync(id, employee);

        if (updatedEmployee == null)
        {
            _logger.LogWarning(
                "Cannot update employee with ID {EmployeeId}: employee not found",
                id);
        }
        else
        {
            _logger.LogInformation(
                "Employee with ID {EmployeeId} updated successfully",
                id);
        }

        return updatedEmployee;
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        _logger.LogInformation(
            "Deleting employee with ID {EmployeeId}",
            id);

        var deleted = await _repository.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogWarning(
                "Cannot delete employee with ID {EmployeeId}: employee not found",
                id);

            return false;
        }

        _logger.LogInformation(
            "Employee with ID {EmployeeId} deleted successfully",
            id);

        return true;
    }
}