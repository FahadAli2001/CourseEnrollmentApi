public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task<bool> EmailExistsAsync(string email);
    Task<Student> CreateWithUserAsync(User user, Student student);
    Task UpdateAsync(Student student);
    Task DeleteAsync(Student student);
}