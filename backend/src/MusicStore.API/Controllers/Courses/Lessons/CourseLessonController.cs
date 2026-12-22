using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Application.DTOS.Courses.Lessons;
using MusicStore.Application.Interface.Courses.Services.Lessons;

namespace MusicStore.API.Controllers.Courses.Lessons;

[Route("api/admin/course-lessons")]
[ApiController]
[Authorize(Roles = "Admin")]
public class CourseLessonController : ControllerBase
{
    private readonly ICourseLessonService _courseLessonService;

    public CourseLessonController(
        ICourseLessonService courseLessonService)
    {
        _courseLessonService = courseLessonService;
    }



    [HttpGet("section/{sectionId}")]
    public async Task<IActionResult> GetBySectionId(string sectionId)
    {
        var lessons = await _courseLessonService.GetBySectionIdAsync(sectionId);

        return Ok(lessons);
    }

    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById(string Id)
    {
        var lesson = await _courseLessonService.GetByIdAsync(Id);

        if (lesson == null)
            return NotFound("Course lesson not found.");

        return Ok(lesson);
    }



    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateCourseLessonDto request)
    {
        var lesson = await _courseLessonService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { Id = lesson.Id },
            lesson
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string Id,[FromForm] UpdateCourseLessonDto request)
    {
        var lesson = await _courseLessonService.UpdateAsync(Id, request);

        if (lesson == null)
            return NotFound("Course lesson not found.");

        return Ok(lesson);
    }


    [HttpDelete("{Id}")]
    public async Task<IActionResult> Delete(string Id)
    {
        var result = await _courseLessonService.DeleteAsync(Id);

        if (!result)
            return NotFound("Course lesson not found.");

        return NoContent();
    }
}                                                             