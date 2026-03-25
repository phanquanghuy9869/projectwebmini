using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS.Api.Data;
using LMS.Api.DTOs;
using LMS.Api.Models;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ParentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ParentDto>> CreateParent(CreateParentDto dto)
    {
        var parent = new Parent
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email
        };

        _context.Parents.Add(parent);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetParent), new { id = parent.Id }, 
            MapToDto(parent));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ParentDetailDto>> GetParent(int id)
    {
        var parent = await _context.Parents
            .Include(p => p.Students)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (parent == null)
            return NotFound();

        return MapToDetailDto(parent);
    }

    private ParentDto MapToDto(Parent parent)
    {
        return new ParentDto
        {
            Id = parent.Id,
            Name = parent.Name,
            Phone = parent.Phone,
            Email = parent.Email
        };
    }

    private ParentDetailDto MapToDetailDto(Parent parent)
    {
        return new ParentDetailDto
        {
            Id = parent.Id,
            Name = parent.Name,
            Phone = parent.Phone,
            Email = parent.Email,
            Students = parent.Students.Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                Dob = s.Dob,
                Gender = s.Gender,
                CurrentGrade = s.CurrentGrade,
                ParentId = s.ParentId
            }).ToList()
        };
    }
}
