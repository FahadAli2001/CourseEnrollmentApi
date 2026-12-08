public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    private readonly IPasswordHasher _hasher;

    public StudentService(IStudentRepository repo, IPasswordHasher hasher)
    {
        _repo = repo;
        _hasher = hasher;
    }

    public async Task<List<StudentDto>> GetAllAsync()
    {
        var students = await _repo.GetAllAsync();

        return students.Select(s => new StudentDto
        {
            Id = s.Id,
            UserId = s.UserId,
            FullName = s.User.FullName,
            Email = s.User.Email
        }).ToList();
    }

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var s = await _repo.GetStudentByIdAsync(id);
        if (s is null) return null;

        return new StudentDto
        {
            Id = s.Id,
            UserId = s.UserId,
            FullName = s.User.FullName,
            Email = s.User.Email
        };
    }

    public async Task<StudentCreateResult> CreateAsync(CreateStudentDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _repo.EmailExistsAsync(email))
            return new StudentCreateResult { status = StudentCreateStatus.EmailAlreadyExsist };

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(dto.Password),
            Role = "Student",
            CreatedAt = DateTime.UtcNow
        };

        var saved = await _repo.CreateWithUserAsync(user, new Student());

        return new StudentCreateResult
        {
            status = StudentCreateStatus.Success,
            Student = new StudentDto
            {
                Id = saved.Id,
                UserId = saved.UserId,
                FullName = user.FullName,
                Email = user.Email
            }
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _repo.GetStudentByIdAsync(id);
        if (student is null) return false;

        await _repo.DeleteAsync(student);
        return true;
    }
}