using LMS.Api.Data;
using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Services;

public interface IRegistrationService
{
    Task<(bool Success, string Message, ClassRegistration? Registration)> RegisterStudentInClassAsync(
        int classId, int studentId);
    Task<(bool Success, string Message)> CancelRegistrationAsync(int registrationId);
}

public class RegistrationService : IRegistrationService
{
    private readonly AppDbContext _context;
    private readonly ITimeSlotService _timeSlotService;

    public RegistrationService(AppDbContext context, ITimeSlotService timeSlotService)
    {
        _context = context;
        _timeSlotService = timeSlotService;
    }

    public async Task<(bool Success, string Message, ClassRegistration? Registration)> RegisterStudentInClassAsync(
        int classId, int studentId)
    {
        // Get the class
        var @class = await _context.Classes
            .Include(c => c.Registrations)
            .FirstOrDefaultAsync(c => c.Id == classId);

        if (@class == null)
            return (false, "Class not found", null);

        // Check capacity
        if (@class.Registrations.Count >= @class.MaxStudents)
            return (false, $"Class is full. Maximum {@class.MaxStudents} students allowed", null);

        // Get the student
        var student = await _context.Students
            .Include(s => s.Registrations)
            .ThenInclude(r => r.Class)
            .Include(s => s.Subscriptions)
            .FirstOrDefaultAsync(s => s.Id == studentId);

        if (student == null)
            return (false, "Student not found", null);

        // Check for schedule conflict
        var conflict = student.Registrations
            .Where(r => r.Class != null && r.Class.DayOfWeek == @class.DayOfWeek)
            .Any(r => _timeSlotService.DoesOverlap(r.Class!.TimeSlot, @class.TimeSlot));

        if (conflict)
            return (false, "Student already has a class on this day with overlapping time slot", null);

        // Check subscription
        var activeSubscription = student.Subscriptions
            .FirstOrDefault(s => s.EndDate >= DateTime.Now && s.UsedSessions < s.TotalSessions);

        if (activeSubscription == null)
            return (false, "Student has no active subscription or all sessions have been used", null);

        // Create registration
        var registration = new ClassRegistration
        {
            ClassId = classId,
            StudentId = studentId,
            RegisteredAt = DateTime.Now,
            ScheduledDateTime = GetNextClassDateTime(@class)
        };

        _context.ClassRegistrations.Add(registration);
        activeSubscription.UsedSessions++;

        await _context.SaveChangesAsync();
        return (true, "Student registered successfully", registration);
    }

    public async Task<(bool Success, string Message)> CancelRegistrationAsync(int registrationId)
    {
        var registration = await _context.ClassRegistrations
            .Include(r => r.Class)
            .Include(r => r.Student)
            .ThenInclude(s => s!.Subscriptions)
            .FirstOrDefaultAsync(r => r.Id == registrationId);

        if (registration == null)
            return (false, "Registration not found");

        var @class = registration.Class;
        if (@class == null)
            return (false, "Class information not found");

        // Check if more than 24 hours away
        var hoursUntilClass = registration.ScheduledDateTime.HasValue
            ? (registration.ScheduledDateTime.Value - DateTime.Now).TotalHours
            : 25; // Default to more than 24 hours if not set

        _context.ClassRegistrations.Remove(registration);

        // Refund session if more than 24 hours away
        if (hoursUntilClass > 24 && registration.Student != null)
        {
            var subscription = registration.Student.Subscriptions
                .FirstOrDefault(s => s.EndDate >= DateTime.Now && s.UsedSessions > 0);

            if (subscription != null)
            {
                subscription.UsedSessions--;
            }
        }

        await _context.SaveChangesAsync();
        return (true, "Registration cancelled successfully");
    }

    private DateTime GetNextClassDateTime(Class @class)
    {
        var now = DateTime.Now;
        var today = now.Date;
        var todayOfWeek = today.DayOfWeek;

        // Calculate days until the next occurrence of the class day
        var daysUntilClass = ((int)@class.DayOfWeek - (int)todayOfWeek + 7) % 7;
        if (daysUntilClass == 0 && now.TimeOfDay > new TimeSpan(23, 59, 0))
        {
            daysUntilClass = 7;
        }

        var nextClassDate = today.AddDays(daysUntilClass);
        var (startTime, _) = new TimeSlotService().ParseTimeSlot(@class.TimeSlot);
        return nextClassDate.Add(startTime);
    }
}
