using System;
using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.DTOs;

public class CreateLeaveRequestDto
{
    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    [MaxLength(500)]
    public string Reason { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }
}