using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Application.DTOS.Courses.Stages;
using MusicStore.Application.Interface.Courses.Services.Stages;

namespace MusicStore.API.Controllers.Courses.Stages
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseStageController : ControllerBase
    {
        private readonly ICourseStageService _courseStageService;

        public CourseStageController(ICourseStageService courseStageService)
        {
            _courseStageService = courseStageService;
        }

        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetByCourseId(string courseId)
        {
            var stages = await _courseStageService.GetByCourseIdAsync(courseId);

            return Ok(stages);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string Id)
        {
            var stage = await _courseStageService.GetByIdAsync(Id);

            if (stage == null)
                return NotFound("Course stage not found.");

            return Ok(stage);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCourseStageDto request)
        {
            var stage = await _courseStageService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { Id = stage.Id },
                stage
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string Id, [FromBody] UpdateCourseStageDto request)
        {
            var stage = await _courseStageService.UpdateAsync(Id, request);

            if (stage == null)
                return NotFound("Course stage not found.");

            return Ok(stage);
        }
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(string Id)
        {
            var result = await _courseStageService.DeleteAsync(Id);

            if (!result)
                return NotFound("Course stage not found.");

            return NoContent();
        }
    }
}
