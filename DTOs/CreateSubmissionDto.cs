using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public class CreateSubmissionDto
{
    public int AssignmentId { get; set; }

    public int StudentId { get; set; }
    
    [Required]
    public string RepositoryUrl { get; set; } = null!;
    
}