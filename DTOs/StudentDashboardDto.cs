using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.DTOs;

public class StudentDashboardDto
{
    public int StudentId { get; set; }

    public string IndexNumber { get; set; } = null!;

    public string FullName { get; set; } = null!;
    
    public bool IsActive { get; set; }

    public virtual ICollection<EnrollmentDto> Enrollments { get; set; } = new List<EnrollmentDto>();

    public virtual ICollection<SubmissionDashboardDto> Submissions { get; set; } = new List<SubmissionDashboardDto>();
}