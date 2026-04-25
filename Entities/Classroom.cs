using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class Classroom : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public int Capacity { get; private set; }
    public List<Lesson> Lessons { get; } = [];

    private Classroom()
    {
    }

    public Classroom(string name, int capacity)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Classroom name is required.", nameof(name)) : name.Trim();
        Capacity = capacity > 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
    }
}
