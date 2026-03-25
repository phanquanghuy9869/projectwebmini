namespace LMS.Api.Models;

public class Student
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly Dob { get; set; }
    public required string Gender { get; set; }
    public required string CurrentGrade { get; set; }
    public int ParentId { get; set; }
    public Parent? Parent { get; set; }
    public ICollection<ClassRegistration> Registrations { get; set; } = new List<ClassRegistration>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
