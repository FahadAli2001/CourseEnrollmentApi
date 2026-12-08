public class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _enrollmentRepo;
    private readonly IStudentRepository _studentRepo;
    private readonly ICourseRepository _courseRepo;

    public EnrollmentService(
        IEnrollmentRepository enrollmentRepo,
        IStudentRepository studentRepo,
        ICourseRepository courseRepo)
    {
        _enrollmentRepo = enrollmentRepo;
        _studentRepo = studentRepo;
        _courseRepo = courseRepo;
    }

    public async Task<bool> CancelAsync(int id)
    {
        var enrollment = await _enrollmentRepo.GetByIdAsync(id);
        if (enrollment is null) return false;
        await _enrollmentRepo.DeleteAsync(enrollment);
        return true;
    }

    public async Task<EnrollmentResult> EnrollAsync(CreateEnrollmentDtos dto)
    {
        var student = await _studentRepo.GetStudentByIdAsync(dto.StudentId);

        if (student is null)
            return new EnrollmentResult { Status = EnrollmentStatus.StudentNotFound };
        var course = await _courseRepo.GetByIdAsync(dto.CourseId);
        if (course is null)
            return new EnrollmentResult { Status = EnrollmentStatus.CourseNotFound };
        if (await _enrollmentRepo.ExistsAsync(dto.StudentId, dto.CourseId))
            return new EnrollmentResult { Status = EnrollmentStatus.AlreadyEnrolled };

        var enrollment = new Enrollment
        {
            StudentId = dto.StudentId,
            CourseId = dto.CourseId,
            EnrolledAt = DateTime.UtcNow
        };

        await _enrollmentRepo.AddAsync(enrollment);
        return new EnrollmentResult
        {
            Status = EnrollmentStatus.Success,
            Enrollment = new EnrollmentDto
            {
                Id = enrollment.Id,
                CourseId = enrollment.CourseId,
                StudentId = enrollment.StudentId,
                CourseTitle = course.Title,
                EnrolledAt = enrollment.EnrolledAt
            }
        };
    }

    public async Task<List<EnrollmentDto>> GetByStudentIdAsync(int studentId)
    {
        var enrollments = await _enrollmentRepo.GetByStudentIdAsync(studentId);
        return enrollments.Select(e => new EnrollmentDto
        {
            Id = e.Id,
            StudentId = e.StudentId,
            CourseId = e.CourseId,
            CourseTitle = e.Course.Title,
            EnrolledAt = e.EnrolledAt
        }).ToList();
    }
}