using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.Models;

public class User
{
    [Key]
    public int UserId { get; set; }
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    [Required]
    public string FullName { get; set; } = string.Empty;
    [Required]
    public string Role { get; set; } = "Employee"; 
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } 
}