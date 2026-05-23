using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagement.Models;

public class LeaveType
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)] // Prevent auto-increment to stick to required seeds
    public int LeaveTypeId { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    public int DefaultEntitlementDaysPerYear { get; set; }
}