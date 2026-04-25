namespace KolokwiumApi.DTOs;

public class CreateLessonRequest
{
    public int SubjectId { get; set; }
    public int TeacherId { get; set; }
    public int ClassroomId { get; set; }
    public int GroupId { get; set; }
}
