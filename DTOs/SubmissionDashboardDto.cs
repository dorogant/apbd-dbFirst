namespace UniversityTasksDbFirstApi.DTOs;

public class SubmissionDashboardDto
{
    public int SubmissionId { get; set; }
    
    public string RepositoryUrl { get; set; } = null!;
    
    public int? Score { get; set; }

    public string? Feedback { get; set; }

    public string Status { get; set; } = null!;
}