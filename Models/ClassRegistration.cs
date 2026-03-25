namespace LMS.Api.Models;

public class ClassRegistration
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public Class? Class { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime? ScheduledDateTime { get; set; } // next class occurrence
}
