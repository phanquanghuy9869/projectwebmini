namespace LMS.Api.DTOs;

// Parent DTOs
public class CreateParentDto
{
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
}

public class ParentDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
}

public class ParentDetailDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public List<StudentDto> Students { get; set; } = new();
}

// Student DTOs
public class CreateStudentDto
{
    public required string Name { get; set; }
    public DateOnly Dob { get; set; }
    public required string Gender { get; set; }
    public required string CurrentGrade { get; set; }
    public int ParentId { get; set; }
}

public class StudentDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly Dob { get; set; }
    public required string Gender { get; set; }
    public required string CurrentGrade { get; set; }
    public int ParentId { get; set; }
}

public class StudentDetailDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly Dob { get; set; }
    public required string Gender { get; set; }
    public required string CurrentGrade { get; set; }
    public int ParentId { get; set; }
    public required ParentDto Parent { get; set; }
}

// Class DTOs
public class CreateClassDto
{
    public required string Name { get; set; }
    public required string Subject { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public required string TimeSlot { get; set; }
    public required string TeacherName { get; set; }
    public int MaxStudents { get; set; }
}

public class ClassDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Subject { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public required string TimeSlot { get; set; }
    public required string TeacherName { get; set; }
    public int MaxStudents { get; set; }
}

// ClassRegistration DTOs
public class RegisterStudentInClassDto
{
    public int StudentId { get; set; }
}

public class ClassRegistrationDto
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public int StudentId { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime? ScheduledDateTime { get; set; }
}

// Subscription DTOs
public class CreateSubscriptionDto
{
    public int StudentId { get; set; }
    public required string PackageName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalSessions { get; set; }
}

public class SubscriptionDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public required string PackageName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalSessions { get; set; }
    public int UsedSessions { get; set; }
    public int RemainingSession { get; set; }
}
