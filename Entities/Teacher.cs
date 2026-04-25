using KolokwiumApi.Common;

namespace KolokwiumApi.Entities;

public class Teacher : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public List<Lesson> Lessons { get; } = [];

    private Teacher()
    {
    }

    public Teacher(string firstName, string lastName)
    {
        FirstName = string.IsNullOrWhiteSpace(firstName) ? throw new ArgumentException("Teacher first name is required.", nameof(firstName)) : firstName.Trim();
        LastName = string.IsNullOrWhiteSpace(lastName) ? throw new ArgumentException("Teacher last name is required.", nameof(lastName)) : lastName.Trim();
    }
}
