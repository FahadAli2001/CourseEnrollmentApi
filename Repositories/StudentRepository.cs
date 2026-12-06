using Microsoft.EntityFrameworkCore;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;
    public StudentRepository(AppDbContext db) => _db = db;

    public async Task<Student> CreateWithUserAsync(User user, Student student)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        _db.User.Add(user);
        await _db.SaveChangesAsync();

        student.UserId = user.Id;
        student.User = user;
        _db.Student.Add(student);
        await _db.SaveChangesAsync()
            ;
        await transaction.CommitAsync();
        return student;
    }

    public async Task DeleteAsync(Student student)
    {
        _db.Student.Remove(student);
        await _db.SaveChangesAsync();
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        return _db.User.AnyAsync(u => u.Email == email);
    }

    public async Task<List<Student>> GetAllAsync()
    {
        return await _db.Student.Include(s => s.User).AsNoTracking().ToListAsync();
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await _db.Student.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task UpdateAsync(Student student)
    {
        _db.Student.Update(student);
        await _db.SaveChangesAsync();
    }
}