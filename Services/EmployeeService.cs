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

    public List<Employee> GetAllEmployees()
    {
        return _repository.GetAll();
    }

    public Employee CreateEmployee(Employee employee)
    {
        return _repository.Create(employee);
    }

    public Employee? GetEmployeeById(int id)
    {
        return _repository.GetById(id);
    }

    public Employee? UpdateEmployee(int id, Employee employee)
    {
        return _repository.Update(id, employee);
    }

    public bool DeleteEmployee(int id)
    {
        return _repository.Delete(id);
    }
}