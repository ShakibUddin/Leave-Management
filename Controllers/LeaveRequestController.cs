using AutoMapper;
using LeaveManagement.DTOs;
using LeaveManagement.Entities;
using LeaveManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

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

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateLeaveRequestDto dto)
    {
        var leaveRequest = _mapper.Map<LeaveRequest>(dto);

        var created =
            await _service.CreateLeaveRequestAsync(leaveRequest);

        if (created == null)
        {
            return NotFound("Employee not found.");
        }

        var result = _mapper.Map<LeaveRequestDto>(created);

        var response = new ApiResponse<LeaveRequestDto>
        {
            Success = true,
            Message = "Leave request created successfully",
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
        var leaveRequest =
            await _service.GetLeaveRequestByIdAsync(id);

        if (leaveRequest == null)
        {
            return NotFound();
        }

        var result = _mapper.Map<LeaveRequestDto>(leaveRequest);

        var response = new ApiResponse<LeaveRequestDto>
        {
            Success = true,
            Message = "Leave request retrieved successfully",
            Data = result
        };

        return Ok(response);
    }

    [Authorize]
    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(
            int id,
            UpdateLeaveRequestDto dto)
    {
        var updated =
            await _service.UpdateLeaveRequestAsync(id, dto);

        if (updated == null)
        {
            return NotFound();
        }

        var result = _mapper.Map<UpdateLeaveRequestDto>(updated);

        var response = new ApiResponse<UpdateLeaveRequestDto>
        {
            Success = true,
            Message = "Leave request updated successfully",
            Data = result
        };

        return Ok(response);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted =
            await _service.DeleteLeaveRequestAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        var response = new ApiResponse<object>
        {
            Success = true,
            Message = "Leave request deleted successfully",
            Data = null
        };

        return Ok(response);
    }
}