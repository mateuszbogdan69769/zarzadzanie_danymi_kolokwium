using Microsoft.AspNetCore.Mvc;
using KolokwiumApi.DTOs;
using KolokwiumApi.Services;

namespace KolokwiumApi.Controllers;

[ApiController]
[Route("api/classrooms")]
public class ClassroomsController : ControllerBase
{
    private readonly IClassroomService _classroomService;

    public ClassroomsController(IClassroomService classroomService)
    {
        _classroomService = classroomService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClassroomResponse>>> GetClassrooms(CancellationToken cancellationToken)
    {
        var classrooms = await _classroomService.GetClassroomsAsync(cancellationToken);
        return Ok(classrooms);
    }

    [HttpPost("lessons")]
    public async Task<ActionResult<CreateLessonResponse>> CreateLesson([FromBody] CreateLessonRequest request, CancellationToken cancellationToken)
    {
        var response = await _classroomService.CreateLessonAsync(request, cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }
}
