namespace workshop_csharp.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public int StudentId { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    public Class Class { get; set; } = null!;
    public User Student { get; set; } = null!;
}
