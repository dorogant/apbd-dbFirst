using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public CoursesController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetActiveCourses([FromQuery] bool activeOnly = true)
    {
        var courses = _context.Courses.AsNoTracking().AsQueryable();
        if (activeOnly)
            courses = courses.Where(c => c.IsActive);

        var coursesDtos = await courses.Select(c => new CourseDto()
        {
            CourseId = c.CourseId,
            Code = c.Code,
            Name = c.Name,
            Credits = c.Credits,
            IsActive = c.IsActive,
            AssignmentCount = c.Assignments.Count
        }).ToListAsync();

        return Ok(coursesDtos);
    }

    [HttpGet("{courseId}/assignments")]
    public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetCoursesAssignments(int courseId,
        [FromQuery] bool publishedOnly = true)
    {
        var course = await _context.Courses.FindAsync(courseId);
        if (course == null)
            return NotFound();
        
        var assignments = _context.Assignments.AsNoTracking().AsQueryable();
        if (publishedOnly)
        {
            assignments = assignments.Where(a => a.CourseId == courseId && a.IsPublished);
        }
        else
        {
            assignments = assignments.Where(a => a.CourseId == courseId);
        }

        var assignmentDtos = await assignments.Select(a => new AssignmentDto()
        {
            AssignmentId = a.AssignmentId,
            CourseId = a.CourseId,
            Title = a.Title,
            Description = a.Description,
            IsPublished = a.IsPublished,
            DueDate = a.DueDate,
            MaxPoints = a.MaxPoints,
            SubmissionCount = a.Submissions.Count
        }).ToListAsync();

        return Ok(assignmentDtos);
    }
}