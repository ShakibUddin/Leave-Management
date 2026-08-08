using LeaveManagement.Services;
using LeaveManagement.Entities;
using Microsoft.AspNetCore.Mvc;
using LeaveManagement.DTOs;

namespace LeaveManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly EmployeeService _service;

    public EmployeeController(EmployeeService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var employees = _service.GetAllEmployees();

        var result = employees.Select(employee => new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email
        });

        return Ok(result);
    }

    [HttpPost]
    public IActionResult Create(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email
        };

        var createdEmployee = _service.CreateEmployee(employee);

        var result = new EmployeeDto
        {
            Id = createdEmployee.Id,
            FirstName = createdEmployee.FirstName,
            LastName = createdEmployee.LastName,
            Email = createdEmployee.Email
        };

        return Ok(result);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var employee = _service.GetEmployeeById(id);

        if (employee == null)
        {
            return NotFound();
        }

        var result = new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email
        };

        return Ok(result);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateEmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email
        };

        var updatedEmployee = _service.UpdateEmployee(id, employee);

        if (updatedEmployee == null)
        {
            return NotFound();
        }

        var result = new EmployeeDto
        {
            Id = updatedEmployee.Id,
            FirstName = updatedEmployee.FirstName,
            LastName = updatedEmployee.LastName,
            Email = updatedEmployee.Email
        };

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _service.DeleteEmployee(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}