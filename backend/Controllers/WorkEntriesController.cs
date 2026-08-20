using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.DTOs;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkEntriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public WorkEntriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkEntry>>> GetWorkEntries()
    {
        return await _context.WorkEntries.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<WorkEntry>> CreateWorkEntry(CreateWorkEntryDto dto)
    {
     var startedDateTime = dto.WorkDate.ToDateTime(
        dto.StartTime,
        DateTimeKind.Utc);

    var endedDateTime = dto.WorkDate.ToDateTime(
        dto.EndTime,
        DateTimeKind.Utc);

    if (endedDateTime <= startedDateTime)
    {
        return BadRequest(new
        {
            message = "End time must be later than start time."
        });
    }

    if (dto.BreakMinutes < 0)
    {
        return BadRequest(new
        {
            message = "Break minutes cannot be negative."
        });
    }

    var userExists = await _context.Users
        .AnyAsync(user => user.Id == dto.UserId);

    if (!userExists)
    {
        return BadRequest(new
        {
            message = "The selected employee does not exist."
        });
    }

    var projectExists = await _context.Projects
        .AnyAsync(project =>
            project.Id == dto.ProjectId &&
            project.IsActive);

    if (!projectExists)
    {
        return BadRequest(new
        {
            message = "The selected project is unavailable."
        });
    }

    var workEntry = new WorkEntry
    {
        UserId = dto.UserId,
        ProjectId = dto.ProjectId,

        StartedAtUtc = new DateTimeOffset(startedDateTime),
        EndedAtUtc = new DateTimeOffset(endedDateTime),

        BreakMinutes = dto.BreakMinutes,
        Notes = dto.Notes?.Trim(),

        CreatedAtUtc = DateTimeOffset.UtcNow,
        UpdatedAtUtc = DateTimeOffset.UtcNow
    };

    _context.WorkEntries.Add(workEntry);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetWorkEntries), new { id = workEntry.Id }, workEntry);
    }
}