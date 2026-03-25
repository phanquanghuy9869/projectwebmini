using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS.Api.Data;
using LMS.Api.DTOs;
using LMS.Api.Models;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClassesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ClassDto>> CreateClass(CreateClassDto dto)
    {
        var @class = new Class
        {
            Name = dto.Name,
            Subject = dto.Subject,
            DayOfWeek = dto.DayOfWeek,
            TimeSlot = dto.TimeSlot,
            TeacherName = dto.TeacherName,
            MaxStudents = dto.MaxStudents
        };

        _context.Classes.Add(@class);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClassesByDay), new { day = @class.DayOfWeek }, 
            MapToDto(@class));
    }

    [HttpGet]
    public async Task<ActionResult<List<ClassDto>>> GetClassesByDay([FromQuery] DayOfWeek? day)
    {
        IQueryable<Class> query = _context.Classes;

        if (day.HasValue)
            query = query.Where(c => c.DayOfWeek == day.Value);

        var classes = await query.ToListAsync();
        return classes.Select(MapToDto).ToList();
    }

    private ClassDto MapToDto(Class @class)
    {
        return new ClassDto
        {
            Id = @class.Id,
            Name = @class.Name,
            Subject = @class.Subject,
            DayOfWeek = @class.DayOfWeek,
            TimeSlot = @class.TimeSlot,
            TeacherName = @class.TeacherName,
            MaxStudents = @class.MaxStudents
        };
    }
}
