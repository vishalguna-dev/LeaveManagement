using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagement.Models;

public class LeaveRequest
{
    [Key]
    public int LeaveRequestId { get; set; }

    [Required]
    public int EmployeeId { get; set; }
    [ForeignKey("EmployeeId")]
    public User? Employee { get; set; }

    [Required]
    public int LeaveTypeId { get; set; }
    [ForeignKey("LeaveTypeId")]
    public LeaveType? LeaveType { get; set; }

    [Required]
    public DateTime FromDate { get; set; }
    [Required]
    public DateTime ToDate { get; set; }

    [Required]
    public int Days { get; set; }

    [Required, MinLength(10)]
    public string Reason { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending"; // Pending, Approved, Declined, Withdrawn

    public int? ManagerId { get; set; }
    [ForeignKey("ManagerId")]
    public User? Manager { get; set; }

    public string? ManagerComment { get; set; }
    public DateTime SubmittedOn { get; set; } 
    public DateTime LastModifiedOn { get; set; } 
}