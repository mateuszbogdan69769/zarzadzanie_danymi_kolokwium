using KolokwiumApi.DTOs;

namespace KolokwiumApi.Services;

public interface IClassroomService
{
    Task<IReadOnlyList<ClassroomResponse>> GetClassroomsAsync(CancellationToken cancellationToken = default);
    Task<CreateLessonResponse> CreateLessonAsync(CreateLessonRequest request, CancellationToken cancellationToken = default);
}
