using Microsoft.EntityFrameworkCore;

public class CourseRepository : ICourseRepository
{
    private readonly AppDbContext _db;
    public CourseRepository(AppDbContext db) => _db = db;

    public async Task<Course> AddAsync(Course course)
    {
        _db.Course.Add(course);
        await _db.SaveChangesAsync();
        return course;
    }

    public async Task DeleteAsync(Course course)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Course>> GetAllAsync()
    {
        return await _db.Course.AsNoTracking().ToListAsync();
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        return await _db.Course.FindAsync(id);
    }

    public async Task UpdateAsync(Course course)
    {
        _db.Course.Update(course);
        await _db.SaveChangesAsync();
    }
}