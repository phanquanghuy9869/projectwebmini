namespace LMS.Api.Models;

public class Class
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Subject { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public required string TimeSlot { get; set; }  // e.g. "08:00-09:30"
    public required string TeacherName { get; set; }
    public int MaxStudents { get; set; }
    public ICollection<ClassRegistration> Registrations { get; set; } = new List<ClassRegistration>();
}
