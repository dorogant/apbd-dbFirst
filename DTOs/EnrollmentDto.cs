using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.DTOs;

public class EnrollmentDto
{
    public int EnrollmentId { get; set; }

    public string CourseName { get; set; } = null!;

    public DateOnly EnrolledAt { get; set; }

    public string Status { get; set; } = null!;
}