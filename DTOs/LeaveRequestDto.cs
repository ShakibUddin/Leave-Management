namespace LeaveManagement.DTOs;

public class LeaveRequestDto
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; }
    public int EmployeeId { get; set; }
    public EmployeeDto Employee { get; set; }
}