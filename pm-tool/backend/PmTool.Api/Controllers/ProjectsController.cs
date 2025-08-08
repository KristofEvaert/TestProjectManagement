using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PmTool.Api.Data;
using PmTool.Api.Models;

namespace PmTool.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public ProjectsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Project>>> GetAll()
    {
        var projects = await _dbContext.Projects.AsNoTracking().ToListAsync();
        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Project>> GetById(int id)
    {
        var project = await _dbContext.Projects.FindAsync(id);
        if (project is null) return NotFound();
        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<Project>> Create(Project project)
    {
        project.CreatedAtUtc = DateTime.UtcNow;
        project.UpdatedAtUtc = DateTime.UtcNow;
        _dbContext.Projects.Add(project);
        await _dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, Project update)
    {
        if (id != update.Id) return BadRequest();
        var existing = await _dbContext.Projects.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Name = update.Name;
        existing.Description = update.Description;
        existing.Status = update.Status;
        existing.StartDate = update.StartDate;
        existing.DueDate = update.DueDate;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existing = await _dbContext.Projects.FindAsync(id);
        if (existing is null) return NotFound();
        _dbContext.Projects.Remove(existing);
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }
}