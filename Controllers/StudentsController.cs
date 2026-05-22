using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public StudentsController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    //GET /api/students/{idStudent}/dashboard
    //Return student details, enrollments, and submissions.
    //Avoid the N+1 problem by using Include, ThenInclude, or projection.
    [HttpGet("{idStudent:int}/dashboard")]
    public async Task<ActionResult<StudentDashboardDto>> GetCoursesAssignments(int idStudent)
    {
        var st = await _context.Students.FindAsync(idStudent);
        if (st == null)
            return NotFound();

        var student = _context.Students
            .AsNoTracking()
            .Include(s => s.Submissions)
            .Include(s => s.Enrollments)
            .Where(s => s.StudentId == idStudent)
            .AsQueryable();


        var dashboard = await student.Select(s => new StudentDashboardDto()
        {
            StudentId = s.StudentId,
            IndexNumber = s.IndexNumber,
            FullName = s.FullName,
            IsActive = s.IsActive,
            Enrollments = s.Enrollments.Select(e => new EnrollmentDto()
            {
                EnrollmentId = e.EnrollmentId,
                CourseName = e.Course.Name,
                EnrolledAt = e.EnrolledAt,
                Status = e.Status
            }).ToList(),
            Submissions = s.Submissions.Select(s => new SubmissionDashboardDto()
            {
                SubmissionId = s.SubmissionId,
                RepositoryUrl = s.RepositoryUrl,
                Status = s.Status,
                Score = s.Score,
                Feedback = s.Feedback,
            }).ToList()
        }).FirstOrDefaultAsync();

        return Ok(dashboard);
    }
}