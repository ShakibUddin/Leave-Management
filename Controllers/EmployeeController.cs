using AutoMapper;
using LeaveManagement.DTOs;
using LeaveManagement.Entities;
using LeaveManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly EmployeeService _service;
    private readonly IMapper _mapper;

    public EmployeeController(
        EmployeeService service,
        IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _service.GetAllEmployeesAsync();

        var result = _mapper.Map<List<EmployeeDto>>(employees);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto dto)
    {
        var employee = _mapper.Map<Employee>(dto);

        var createdEmployee =
            await _service.CreateEmployeeAsync(employee);

        var result = _mapper.Map<EmployeeDto>(createdEmployee);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _service.GetEmployeeByIdAsync(id);

        if (employee == null)
        {
            return NotFound();
        }

        var result = _mapper.Map<EmployeeDto>(employee);

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateEmployeeDto dto)
    {
        var employee = _mapper.Map<Employee>(dto);

        var updatedEmployee =
            await _service.UpdateEmployeeAsync(id, employee);

        if (updatedEmployee == null)
        {
            return NotFound();
        }

        var result = _mapper.Map<EmployeeDto>(updatedEmployee);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteEmployeeAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}