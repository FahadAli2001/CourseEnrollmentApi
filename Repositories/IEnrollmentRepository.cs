public interface IEnrollmentRepository
{
    Task<Enrollment?> GetByIdAsync(int id);
    Task<List<Enrollment>> GetByStudentIdAsync(int studentId);
    Task<bool> ExistsAsync(int studentId, int courseId);
    Task<Enrollment> AddAsync(Enrollment enrollment);
    Task DeleteAsync(Enrollment enrollment);
}