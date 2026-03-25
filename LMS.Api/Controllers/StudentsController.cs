using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS.Api.Data;
using LMS.Api.DTOs;
using LMS.Api.Models;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<StudentDto>> CreateStudent(CreateStudentDto dto)
    {
        // Check if parent exists
        var parent = await _context.Parents.FindAsync(dto.ParentId);
        if (parent == null)
            return BadRequest("Parent not found");

        var student = new Student
        {
            Name = dto.Name,
            Dob = dto.Dob,
            Gender = dto.Gender,
            CurrentGrade = dto.CurrentGrade,
            ParentId = dto.ParentId
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, 
            MapToDto(student));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDetailDto>> GetStudent(int id)
    {
        var student = await _context.Students
            .Include(s => s.Parent)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
            return NotFound();

        return MapToDetailDto(student);
    }

    private StudentDto MapToDto(Student student)
    {
        return new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Dob = student.Dob,
            Gender = student.Gender,
            CurrentGrade = student.CurrentGrade,
            ParentId = student.ParentId
        };
    }

    private StudentDetailDto MapToDetailDto(Student student)
    {
        return new StudentDetailDto
        {
            Id = student.Id,
            Name = student.Name,
            Dob = student.Dob,
            Gender = student.Gender,
            CurrentGrade = student.CurrentGrade,
            ParentId = student.ParentId,
            Parent = student.Parent != null ? new ParentDto
            {
                Id = student.Parent.Id,
                Name = student.Parent.Name,
                Phone = student.Parent.Phone,
                Email = student.Parent.Email
            } : null!
        };
    }
}
