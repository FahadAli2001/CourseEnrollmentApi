public class CourseService : ICourseService
{
    private readonly ICourseRepository _repo;
    public CourseService(ICourseRepository repo) => _repo = repo;

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
    {
        var course = new Course
        { 
           Title = dto.Title.Trim(),
           Description = dto.Description.Trim(),
           Fee = dto.Fee,
           DurationWeeks = dto.DurationWeek

        };

        await _repo.AddAsync(course);

        return new CourseDto
        {
            Id =  course.Id,
            Title = course.Title.Trim(),
            Description = course.Description.Trim(),
            Fee = course.Fee,
            DurationWeeks = course.DurationWeeks,
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course =await _repo.GetByIdAsync(id);
        if (course is null) return false;
        await _repo.DeleteAsync(course);
        return true;
    }

    public async Task<List<CourseDto>> GetAllAsync()
    {
        var course = await _repo.GetAllAsync();
        return course.Select(c => new CourseDto
            {
                Id =  c.Id,
                Title =  c.Title,
                Description = c.Description,
            }
        ).ToList();
    }

    public async Task<CourseDto?> GetByIdAsync(int id)
    {
        var c = await _repo.GetByIdAsync(id);
        if (c is null) return null;
        return new CourseDto
        {
            Id =   c.Id,
            Title = c.Title,
            Description = c.Description,
            DurationWeeks = c.DurationWeeks,
            Fee = c.Fee
        };
        
    }

    public async Task<bool> UpdateAsync(int id, UpdateCourseDto dto)
    {
        var course = await _repo.GetByIdAsync(id);
        if (course is null) return false;

        course.Title = dto.Title.Trim();
        course.Description = dto.Description.Trim();
        course.Fee = dto.Fee;
        course.DurationWeeks = dto.DurationWeek;

        await _repo.UpdateAsync(course);
        return true;
    }
}