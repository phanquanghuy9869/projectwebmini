namespace LMS.Api.Models;

public class Parent
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public ICollection<Student> Students { get; set; } = new List<Student>();
}
