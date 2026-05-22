using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.DTOs;

public class SubmissionDto
{
    public int SubmissionId { get; set; }
    
    public string RepositoryUrl { get; set; } = null!;
    
    public int? Score { get; set; }

    public string? Feedback { get; set; }

    public string Status { get; set; } = null!;

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}