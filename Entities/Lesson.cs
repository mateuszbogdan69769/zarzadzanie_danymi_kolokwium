using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class Lesson : BaseEntity
{
    public int SubjectId { get; private set; }
    public Subject Subject { get; private set; } = null!;

    public int TeacherId { get; private set; }
    public Teacher Teacher { get; private set; } = null!;

    public int ClassroomId { get; private set; }
    public Classroom Classroom { get; private set; } = null!;

    public int GroupId { get; private set; }
    public SchoolGroup Group { get; private set; } = null!;

    public DateTime CreatedOn { get; private set; }

    private Lesson()
    {
    }

    public Lesson(Subject subject, Teacher teacher, Classroom classroom, SchoolGroup group)
    {
        Subject = subject ?? throw new ArgumentNullException(nameof(subject));
        Teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
        Classroom = classroom ?? throw new ArgumentNullException(nameof(classroom));
        Group = group ?? throw new ArgumentNullException(nameof(group));

        SubjectId = subject.Id;
        TeacherId = teacher.Id;
        ClassroomId = classroom.Id;
        GroupId = group.Id;
        CreatedOn = DateTime.UtcNow;
    }
}
