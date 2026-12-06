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

    public Task<bool> CancelAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<EnrollmentResult> EnrollAsync(CreateEnrollmentDtos dto)
    {
        var student = _studentRepo;
        throw new NotImplementedException();
    }

    public Task<List<EnrollmentDto>> GetByStudentIdAsync(int studentId)
    {
        throw new NotImplementedException();
    }
}