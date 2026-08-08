using LeaveManagement.Data;
using LeaveManagement.Entities;

namespace LeaveManagement.Repositories;

public class EmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Employee> GetAll()
    {
        return _context.Employees.ToList();
    }

    public Employee Create(Employee employee)
    {
        _context.Employees.Add(employee);
        _context.SaveChanges();
        return employee;
    }

    public Employee? GetById(int id)
    {
        return _context.Employees.FirstOrDefault(e => e.Id == id);
    }

    public Employee? Update(int id, Employee updatedEmployee)
    {
        var employee = _context.Employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
            return null;

        employee.FirstName = updatedEmployee.FirstName;
        employee.LastName = updatedEmployee.LastName;
        employee.Email = updatedEmployee.Email;

        _context.SaveChanges();

        return employee;
    }

    public bool Delete(int id)
    {
        var employee = _context.Employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
            return false;

        _context.Employees.Remove(employee);
        _context.SaveChanges();

        return true;
    }
}