using LeaveManagement.Entities;
using LeaveManagement.Repositories;

namespace LeaveManagement.Services;

public class EmployeeService
{
    private readonly EmployeeRepository _repository;

    public EmployeeService(EmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Employee> CreateEmployeeAsync(Employee employee)
    {
        return await _repository.CreateAsync(employee);
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Employee?> UpdateEmployeeAsync(
        int id,
        Employee employee)
    {
        return await _repository.UpdateAsync(id, employee);
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}