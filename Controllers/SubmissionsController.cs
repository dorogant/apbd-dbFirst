using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionService _submissionService;

    public SubmissionsController(SubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubmission(CreateSubmissionDto dto, CancellationToken ct)
    {
        var submission = await _submissionService.CreateSubmission(dto, ct);
        if (submission == null)
            return BadRequest();
        return Ok(new SubmissionCreationResponse()
        {
            SubmissionId = submission.SubmissionId,
            RepositoryUrl = submission.RepositoryUrl,
            Score = submission.Score,
            Feedback = submission.Feedback,
            Status = submission.Status,
            AssignmentId = submission.AssignmentId,
            StudentId = submission.StudentId,
            SubmittedAt =  submission.SubmittedAt
        });
    }


    [HttpDelete("{submissionId}")]
    public async Task<IActionResult> DeleteSubmission(int submissionId)
    {
        var submission = await _submissionService.DeleteSubmission(submissionId);
        if (submission == null)
            return BadRequest();
        return NoContent();
    }

    [HttpPut("{submissionId}/grade")]
    public async Task<IActionResult> GradeSubmission(int submissionId, GradeSubmissionDto dto, CancellationToken ct)
    {
        var submission = await _submissionService.GradeSubmission(submissionId, dto, ct);
        if (submission == null)
            return NotFound();
        return Ok(submission);
    }
}