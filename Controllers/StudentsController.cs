using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    public StudentsController(IStudentService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _service.GetByIdAsync(id);
        if (student is null) return NotFound($"Student {id} not found.");
        return Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result.status == StudentCreateStatus.EmailAlreadyExsist)
            return Conflict("A user with this email already exists.");

        return CreatedAtAction(nameof(GetById), new { id = result.Student!.Id }, result.Student);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound($"Student {id} not found.");
        return NoContent();
    }
}