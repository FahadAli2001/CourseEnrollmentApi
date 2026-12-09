public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IStudentService _studentService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwt;

    public AuthService(
        IUserRepository userRepo,
        IStudentService studentService,
        IPasswordHasher hasher,
        IJwtService jwt)
    {
        _userRepository = userRepo;
        _studentService = studentService;
        _passwordHasher = hasher;
        _jwt = jwt;
    }


    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(email);
        if (user is null || !_passwordHasher.verify(dto.Password, user.PasswordHash))
            return null;

        return BuildResponse(user);
    }

    public async Task<AuthResponseDto?> RegisterAsync(CreateStudentDto dto)
    {
        var result = await _studentService.CreateAsync(dto);
        if (result.status != StudentCreateStatus.Success) return null;

        var user = await _userRepository.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
        return user is null ? null : BuildResponse(user);
    }

    private AuthResponseDto BuildResponse(User user) => new()
    {
        Token = _jwt.GenerateToken(user),
        UserId = user.Id.ToString(),
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role
    };
}