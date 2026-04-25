using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class Subject : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public List<Lesson> Lessons { get; } = [];

    private Subject()
    {
    }

    public Subject(string name)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Subject name is required.", nameof(name)) : name.Trim();
    }
}
