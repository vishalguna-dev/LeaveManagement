using Microsoft.EntityFrameworkCore;
using LeaveManagement.Data;
using LeaveManagement.Models;

namespace LeaveManagement.Services;

public class LeaveService
{
    private readonly ApplicationDbContext _context;
    public LeaveService(ApplicationDbContext context) => _context = context;

    // Validation Query: Check for overlapping entries
    public async Task<bool> IsOverlappingAsync(int employeeId, DateTime from, DateTime to)
    {
        var utcFrom = DateTime.SpecifyKind(from, DateTimeKind.Utc);
        var utcTo = DateTime.SpecifyKind(to, DateTimeKind.Utc);
        return await _context.LeaveRequests
         .AnyAsync(r => r.EmployeeId == employeeId &&
                        (r.Status == "Approved" || r.Status == "Pending") &&
                        utcFrom <= r.ToDate && utcTo >= r.FromDate);
    }

    // Required Transactional Operation: Atomically change state and balance sheets
    public async Task<bool> ProcessApprovalAsync(int requestId, int managerId, string comment, bool isApproved)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var request = await _context.LeaveRequests.FindAsync(requestId);
            if (request == null || request.Status != "Pending") return false;

            request.Status = isApproved ? "Approved" : "Declined";
            request.ManagerId = managerId;
            request.ManagerComment = comment;
            request.LastModifiedOn = DateTime.UtcNow;

            if (isApproved)
            {
                var balance = await _context.LeaveBalances.FirstOrDefaultAsync(b =>
                    b.EmployeeId == request.EmployeeId &&
                    b.LeaveTypeId == request.LeaveTypeId &&
                    b.Year == request.FromDate.Year);

                if (balance != null)
                {
                    balance.UsedDays += request.Days; // Increments Used Balance
                }
            }

            // Create notification entry
            _context.Notifications.Add(new Notification
            {
                UserId = request.EmployeeId,
                Message = $"Your request has been {request.Status}.",
                CreatedOn = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync(); // Commit changes safely together
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            return false;
        }
    }
}