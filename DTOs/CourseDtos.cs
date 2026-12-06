using System.ComponentModel.DataAnnotations;

public class CreateCourseDto
{
    [Required,MaxLength(200)] public string Title { get; set; } = string.Empty;
    [MaxLength(100)] public string Description { get; set; } = string.Empty;
    [Range(0,1000000)]public decimal Fee { get; set; }
   [Range(1,52)] public int DurationWeek { get; set; }


}

public class UpdateCourseDto : CreateCourseDto{}

public class CourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Fee { get; set; }
    public int DurationWeeks { get; set; }
}