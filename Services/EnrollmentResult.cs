public enum EnrollmentStatus
{
    Success,
    StudentNotFound,
    CourseNotFound,
    AlreadyEnrolled
}

public class EnrollmentResult
{
    public EnrollmentStatus Status { get; set; }
    public EnrollmentDto? Enrollment { get; set; }
}