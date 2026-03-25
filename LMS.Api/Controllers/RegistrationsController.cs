using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS.Api.Data;
using LMS.Api.DTOs;
using LMS.Api.Services;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/classes/{classId}/[controller]")]
public class RegistrationsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(AppDbContext context, IRegistrationService registrationService)
    {
        _context = context;
        _registrationService = registrationService;
    }

    [HttpPost]
    public async Task<ActionResult<ClassRegistrationDto>> RegisterStudentInClass(
        int classId, RegisterStudentInClassDto dto)
    {
        var (success, message, registration) = 
            await _registrationService.RegisterStudentInClassAsync(classId, dto.StudentId);

        if (!success)
            return BadRequest(new { error = message });

        return CreatedAtAction(nameof(GetRegistration), new { id = registration!.Id }, 
            MapToDto(registration));
    }

    [HttpDelete("/api/registrations/{id}")]
    public async Task<IActionResult> CancelRegistration(int id)
    {
        var (success, message) = await _registrationService.CancelRegistrationAsync(id);

        if (!success)
            return BadRequest(new { error = message });

        return Ok(new { message });
    }

    [HttpGet("/api/registrations/{id}")]
    public async Task<ActionResult<ClassRegistrationDto>> GetRegistration(int id)
    {
        var registration = await _context.ClassRegistrations
            .FirstOrDefaultAsync(r => r.Id == id);

        if (registration == null)
            return NotFound();

        return MapToDto(registration);
    }

    private ClassRegistrationDto MapToDto(LMS.Api.Models.ClassRegistration registration)
    {
        return new ClassRegistrationDto
        {
            Id = registration.Id,
            ClassId = registration.ClassId,
            StudentId = registration.StudentId,
            RegisteredAt = registration.RegisteredAt,
            ScheduledDateTime = registration.ScheduledDateTime
        };
    }
}
