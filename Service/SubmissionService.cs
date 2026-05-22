using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi;

public class SubmissionService
{
    private readonly UniversityTasksDbContext _context;

    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }
    
    public async Task<Submission?> CreateSubmission(CreateSubmissionDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
            return null;

        var student = await _context.Students
            .Where(e => e.StudentId == dto.StudentId && e.IsActive)
            .FirstOrDefaultAsync(ct);
        if (student == null)
            return null;

        var assignment = await _context.Assignments
            .Where(e => e.AssignmentId == dto.AssignmentId && e.IsPublished)
            .FirstOrDefaultAsync(ct);
        if (assignment == null)
            return null;

        var course = await _context.Courses
            .Where(e => e.CourseId == assignment.CourseId)
            .FirstOrDefaultAsync(ct);
        if (course == null)
            return null;

        var enrollment = await _context.Enrollments
            .Where(e => e.CourseId == course.CourseId && e.StudentId == student.StudentId)
            .FirstOrDefaultAsync(ct);
        if (enrollment == null || enrollment.Status != "Active" && enrollment.Status != "Completed")
            return null;
        var submitted = await _context.Submissions
            .Where(e => e.AssignmentId == assignment.AssignmentId && e.StudentId == student.StudentId)
            .AnyAsync(ct);
        if (submitted == true)
            return null;

        var submission = new Submission()
        {
            AssignmentId = assignment.AssignmentId,
            StudentId = student.StudentId,
            SubmittedAt =  DateTime.UtcNow,
            RepositoryUrl = dto.RepositoryUrl,
            Student = student,
            Assignment = assignment,
            Status = DateTime.UtcNow > assignment.DueDate ? "Late" : "Submitted"
        };
        
        await _context.AddAsync(submission, ct);
        await _context.SaveChangesAsync(ct);
        return submission;
    }

    public async Task<Submission?> GradeSubmission(int submissionId, GradeSubmissionDto dto, CancellationToken ct)
    {
        if (dto.Score is null or < 0)
            return null;
        
        var sub = await _context.Submissions
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(e => e.SubmissionId == submissionId, ct);
        if (sub == null)
            return null;
        
        if (dto.Score > sub.Assignment.MaxPoints)
            return  null;
        
        sub.Score = dto.Score;
        sub.Feedback = dto.Feedback;
        sub.Status = "Graded";
        await _context.SaveChangesAsync(ct);
        return sub;
    }

    public async Task<Submission?> DeleteSubmission(int submissionId)
    {
        var submission = await _context.Submissions
            .FirstOrDefaultAsync(e => e.SubmissionId == submissionId);
        if (submission == null || submission.Score != null)
            return null;
        
        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();
        return submission;
    }
}