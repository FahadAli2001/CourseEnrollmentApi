public enum StudentCreateStatus
{
    Success,
    EmailAlreadyExsist
}

public class StudentCreateResult
{
    public StudentCreateStatus status { get; set; }
    public StudentDto? Student { get; set; }
}