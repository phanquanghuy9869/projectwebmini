using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS.Api.Data;
using LMS.Api.DTOs;
using LMS.Api.Models;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SubscriptionsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<SubscriptionDto>> CreateSubscription(CreateSubscriptionDto dto)
    {
        // Check if student exists
        var student = await _context.Students.FindAsync(dto.StudentId);
        if (student == null)
            return BadRequest("Student not found");

        var subscription = new Subscription
        {
            StudentId = dto.StudentId,
            PackageName = dto.PackageName,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            TotalSessions = dto.TotalSessions,
            UsedSessions = 0
        };

        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSubscription), new { id = subscription.Id }, 
            MapToDto(subscription));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SubscriptionDto>> GetSubscription(int id)
    {
        var subscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.Id == id);

        if (subscription == null)
            return NotFound();

        return MapToDto(subscription);
    }

    [HttpPatch("{id}/use")]
    public async Task<ActionResult<SubscriptionDto>> UseSession(int id)
    {
        var subscription = await _context.Subscriptions.FindAsync(id);

        if (subscription == null)
            return NotFound();

        if (subscription.UsedSessions >= subscription.TotalSessions)
            return BadRequest("All sessions have been used");

        subscription.UsedSessions++;
        await _context.SaveChangesAsync();

        return MapToDto(subscription);
    }

    private SubscriptionDto MapToDto(Subscription subscription)
    {
        return new SubscriptionDto
        {
            Id = subscription.Id,
            StudentId = subscription.StudentId,
            PackageName = subscription.PackageName,
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            TotalSessions = subscription.TotalSessions,
            UsedSessions = subscription.UsedSessions,
            RemainingSession = subscription.RemainingSession
        };
    }
}
