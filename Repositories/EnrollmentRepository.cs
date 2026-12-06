using Microsoft.EntityFrameworkCore;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly AppDbContext _db;
    public EnrollmentRepository(AppDbContext db) => _db = db;

    public async Task<Enrollment> AddAsync(Enrollment enrollment)
    {
        _db.Enrollment.Add(enrollment);
        await _db.SaveChangesAsync();
        return enrollment;
    }

    public async Task DeleteAsync(Enrollment enrollment)
    {
        _db.Enrollment.Remove(enrollment);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int studentId, int courseId)
    {
        return await _db.Enrollment.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
    }

    public async Task<Enrollment?> GetByIdAsync(int id)
    {
        return await _db.Enrollment.Include(e => e.Course).FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<Enrollment>> GetByStudentIdAsync(int studentId)
    {
        return await _db.Enrollment.AsNoTracking().Include(e => e.Course).Where(e => e.StudentId == studentId)
            .ToListAsync();
    }
}