using AutoMapper;
using LeaveManagement.DTOs;
using LeaveManagement.Entities;
using LeaveManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveRequestController : ControllerBase
{
    private readonly LeaveRequestService _service;
    private readonly IMapper _mapper;

    public LeaveRequestController(
        LeaveRequestService service,
        IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateLeaveRequestDto dto)
    {
        var leaveRequest = _mapper.Map<LeaveRequest>(dto);

        var created = await _service.CreateLeaveRequestAsync(leaveRequest);

        if (created == null)
        {
            return NotFound("Employee not found.");
        }

        var result = _mapper.Map<LeaveRequestDto>(created);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var leaveRequest = await _service.GetLeaveRequestByIdAsync(id);

        if (leaveRequest == null)
        {
            return NotFound();
        }

        var result = _mapper.Map<LeaveRequestDto>(leaveRequest);

        return Ok(result);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateLeaveRequestDto dto)
    {
        var updated = await _service.UpdateLeaveRequestAsync(id, dto);

        if (updated == null)
        {
            return NotFound();
        }

        var result = _mapper.Map<UpdateLeaveRequestDto>(updated);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteLeaveRequestAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}