using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _service;
    public EnrollmentsController(IEnrollmentService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Enroll(CreateEnrollmentDtos dto)
    {
        var result = await _service.EnrollAsync(dto);

        return result.Status switch
        {
            EnrollmentStatus.StudentNotFound => NotFound("Student not found."),
            EnrollmentStatus.CourseNotFound => NotFound("Course not found."),
            EnrollmentStatus.AlreadyEnrolled => Conflict("Student is already enrolled in this course."),
            _ => CreatedAtAction(nameof(GetByStudent), new { studentId = dto.StudentId }, result.Enrollment)
        };
    }

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetByStudent(int studentId) =>
        Ok(await _service.GetByStudentIdAsync(studentId));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var cancelled = await _service.CancelAsync(id);
        if (!cancelled) return NotFound($"Enrollment {id} not found.");
        return NoContent();
    }
}