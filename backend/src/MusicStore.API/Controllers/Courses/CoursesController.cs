
using Microsoft.AspNetCore.Mvc;
using MusicStore.Application.Interface.Courses.Services;
using MusicStore.Application.DTOS.Courses;

namespace MusicStore.API.Controllers.Courses;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var courses = await _courseService.GetAllAsync();

        return Ok(courses);
    }


    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById(string Id)
    {
        var course = await _courseService.GetByIdAsync(Id);

        if (course == null)
        {
            return NotFound("Course not found");
        }

        return Ok(course);
    }



    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var course = await _courseService.GetBySlugAsync(slug);

        if (course == null)
        {
            return NotFound("Course not found");
        }

        return Ok(course);
    }


    [HttpPost]
    public async Task<IActionResult> AddCourse(CreateCourseDto courseDto)
    {
        var course = await _courseService.AddAsync(courseDto);

        return CreatedAtAction(
            nameof(GetById),
            new { course.Id },
            course
        );
    }




    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateCourse(
        string Id,
        UpdateCourseDto courseDto)
    {
        var course = await _courseService.UpdateAsync(Id, courseDto);

        return Ok(course);
    }




    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteCourse(string Id)
    {
        await _courseService.DeleteAsync(Id);

        return NoContent();
    }





    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged(
        [FromQuery] CoursePaginationRequestDto request)
    {
        var courses = await _courseService.GetPagedAsync(request);

        return Ok(courses);
    }

}
