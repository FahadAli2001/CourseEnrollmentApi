using Microsoft.AspNetCore.Mvc;

[ApiController] // validation fail ho to khud 400 bhejta hai.
[Route("api/controller")] // URL banta hai /api/courses.
public class CourseController : ControllerBase
{
    private readonly ICourseService _service;
    public CourseController(ICourseService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var course = await _service.GetByIdAsync(id);
        if (course is null) return NotFound($"Course {id} not found.");
        return Ok(course);
    
    }
    [HttpPost]
    public async Task<IActionResult> AddAsync(CreateCourseDto dto)
    {
        var course = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById),new {id=course.Id},course);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateCourseDto dto)
    {
        var updated = await _service.UpdateAsync(id,dto);
        if (!updated) return NotFound($"Course {id} not found.");
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound($"Course {id} not found.");
        return NoContent();
    }
}