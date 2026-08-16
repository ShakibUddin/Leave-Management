using AutoMapper;
using LeaveManagement.DTOs;
using LeaveManagement.Entities;
using LeaveManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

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

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _service.GetAllEmployeesAsync();

        var result = _mapper.Map<List<EmployeeDto>>(employees);

        var response = new ApiResponse<List<EmployeeDto>>
        {
            Success = true,
            Message = "Employees retrieved successfully",
            Data = result
        };

        return Ok(response);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto dto)
    {
        var employee = _mapper.Map<Employee>(dto);

        var createdEmployee =
            await _service.CreateEmployeeAsync(employee);

        var result = _mapper.Map<EmployeeDto>(createdEmployee);

        var response = new ApiResponse<EmployeeDto>
        {
            Success = true,
            Message = "Employee created successfully",
            Data = result
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            response
        );
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _service.GetEmployeeByIdAsync(id);

        if (employee == null)
        {
            return NotFound();
        }

        var result = _mapper.Map<EmployeeDto>(employee);

        var response = new ApiResponse<EmployeeDto>
        {
            Success = true,
            Message = "Employee retrieved successfully",
            Data = result
        };

        return Ok(response);
    }

    [Authorize]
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

        var response = new ApiResponse<EmployeeDto>
        {
            Success = true,
            Message = "Employee updated successfully",
            Data = result
        };

        return Ok(response);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteEmployeeAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        var response = new ApiResponse<object>
        {
            Success = true,
            Message = "Employee deleted successfully",
            Data = null
        };

        return Ok(response);
    }
}