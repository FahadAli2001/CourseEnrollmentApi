public interface IEnrollmentService
{
    Task<EnrollmentResult> EnrollAsync(CreateEnrollmentDtos dto);
    Task<List<EnrollmentDto>> GetByStudentIdAsync(int studentId);
    Task<bool> CancelAsync(int id);
}