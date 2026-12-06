public interface IStudentService
{
    Task<List<StudentDto>> GetAllAsync();
    Task<StudentDto?> GetByIdAsync(int id);
    Task<StudentCreateResult> CreateAsync(CreateStudentDto dto);
    Task<bool> DeleteAsync(int id);
}