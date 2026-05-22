namespace UniversityTasksDbFirstApi.DTOs;

public class SubmissionCreationResponse
{
    public int SubmissionId { get; set; }
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public string RepositoryUrl { get; set; } = null!;
    public DateTime SubmittedAt { get; set; }
    public int? Score { get; set; }
    public string? Feedback { get; set; }
    public string Status { get; set; } = null!;
}