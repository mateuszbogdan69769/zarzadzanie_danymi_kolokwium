using Microsoft.EntityFrameworkCore;
using KolokwiumApi.Data;
using KolokwiumApi.DTOs;
using KolokwiumApi.Entities;

namespace KolokwiumApi.Services;

public class ClassroomService : IClassroomService
{
    private readonly AppDbContext _db;

    public ClassroomService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ClassroomResponse>> GetClassroomsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Classrooms
            .AsNoTracking()
            .Select(x => new ClassroomResponse
            {
                Id = x.Id,
                Name = x.Name,
                Capacity = x.Capacity,
                LessonCount = x.Lessons.Count
            })
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<CreateLessonResponse> CreateLessonAsync(CreateLessonRequest request, CancellationToken cancellationToken = default)
    {
        if (request.SubjectId <= 0 || request.TeacherId <= 0 || request.ClassroomId <= 0 || request.GroupId <= 0)
        {
            return new CreateLessonResponse
            {
                IsSuccess = false,
                Message = "Wszystkie identyfikatory musza byc wieksze od zera."
            };
        }

        var subject = await _db.Subjects.FirstOrDefaultAsync(x => x.Id == request.SubjectId, cancellationToken);
        var teacher = await _db.Teachers.FirstOrDefaultAsync(x => x.Id == request.TeacherId, cancellationToken);
        var classroom = await _db.Classrooms.FirstOrDefaultAsync(x => x.Id == request.ClassroomId, cancellationToken);
        var group = await _db.SchoolGroups.FirstOrDefaultAsync(x => x.Id == request.GroupId, cancellationToken);

        if (subject is null || teacher is null || classroom is null || group is null)
        {
            return new CreateLessonResponse
            {
                IsSuccess = false,
                Message = "Nie udalo sie utworzyc lekcji, poniewaz czesc powiazanych danych nie istnieje."
            };
        }

        var lesson = new Lesson(subject, teacher, classroom, group);

        _db.Lessons.Add(lesson);
        await _db.SaveChangesAsync(cancellationToken);

        return new CreateLessonResponse
        {
            IsSuccess = true,
            Message = "Lekcja zostala utworzona poprawnie."
        };
    }
}
