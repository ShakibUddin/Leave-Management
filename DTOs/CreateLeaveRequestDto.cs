using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.DTOs;

public class CreateLeaveRequestDto
{
    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public string Reason { get; set; }

    [Required]
    public int EmployeeId { get; set; }
}