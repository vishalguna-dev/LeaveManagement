using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagement.Models;

public class LeaveBalance
{
    [Key]
    public int LeaveBalanceId { get; set; }

    [Required]
    public int EmployeeId { get; set; }
    [ForeignKey("EmployeeId")]
    public User? Employee { get; set; }

    [Required]
    public int LeaveTypeId { get; set; }
    [ForeignKey("LeaveTypeId")]
    public LeaveType? LeaveType { get; set; }

    [Required]
    public int Year { get; set; }

    public decimal EntitlementDays { get; set; }
    public decimal UsedDays { get; set; } = 0;
}