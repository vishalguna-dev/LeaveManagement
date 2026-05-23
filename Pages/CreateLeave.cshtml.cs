using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using LeaveManagement.Data;
using LeaveManagement.Models;
using LeaveManagement.Services;
using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.Pages;

public class CreateLeaveModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly LeaveService _leaveService;

    public CreateLeaveModel(ApplicationDbContext context, LeaveService leaveService)
    {
        _context = context;
        _leaveService = leaveService;
    }

    [BindProperty]
    public FormInput Form { get; set; } = new();

    public SelectList? LeaveTypesOptions { get; set; }
    public string? ErrorMessage { get; set; }

    public class FormInput
    {
        [Required(ErrorMessage = "Select a leave type.")]
        public int LeaveTypeId { get; set; }

        [Required(ErrorMessage = "Start date required.")]
        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "End date required.")]
        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; } = DateTime.Today;

        [Required, MinLength(10, ErrorMessage = "Reason requires at least 10 characters.")]
        public string Reason { get; set; } = string.Empty;
    }

    public void OnGet()
    {
        LeaveTypesOptions = new SelectList(_context.LeaveTypes, "LeaveTypeId", "Name");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/Index");

        if (Form.ToDate < Form.FromDate)
        {
            ModelState.AddModelError("Form.ToDate", "End Date cannot occur prior to Start Date.");
        }
        if (Form.FromDate < DateTime.Today)
        {
            ModelState.AddModelError("Form.FromDate", "Backdated entries are not permitted.");
        }

        if (!ModelState.IsValid)
        {
            LeaveTypesOptions = new SelectList(_context.LeaveTypes, "LeaveTypeId", "Name");
            return Page();
        }

        // Check for overlapping leave requests using the service layer
        bool overlapDetected = await _leaveService.IsOverlappingAsync(userId.Value, Form.FromDate, Form.ToDate);
        if (overlapDetected)
        {
            ErrorMessage = "Conflict Error: Overlapping leave intervals detected for this scheduling duration.";
            LeaveTypesOptions = new SelectList(_context.LeaveTypes, "LeaveTypeId", "Name");
            return Page();
        }

        // Calculate days requested
        int calculatedDays = (Form.ToDate - Form.FromDate).Days + 1;

        var newRequest = new LeaveRequest
        {
            EmployeeId = userId.Value,
            LeaveTypeId = Form.LeaveTypeId,
            FromDate = DateTime.SpecifyKind(Form.FromDate, DateTimeKind.Utc),
            ToDate = DateTime.SpecifyKind(Form.ToDate, DateTimeKind.Utc),
            Days = calculatedDays,
            Reason = Form.Reason,
            Status = "Pending",
            SubmittedOn = DateTime.UtcNow,
            LastModifiedOn = DateTime.UtcNow
        };

        _context.LeaveRequests.Add(newRequest);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Dashboard");
    }
}