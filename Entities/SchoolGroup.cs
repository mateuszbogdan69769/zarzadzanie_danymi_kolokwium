using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class SchoolGroup : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public List<Lesson> Lessons { get; } = [];

    private SchoolGroup()
    {
    }

    public SchoolGroup(string name)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Group name is required.", nameof(name)) : name.Trim();
    }
}
