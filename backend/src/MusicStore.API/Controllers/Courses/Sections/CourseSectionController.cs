using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Application.DTOS.Courses.Sections;
using MusicStore.Application.Interface.Courses.Services.Sections;

namespace MusicStore.API.Controllers.Courses.Sections
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseSectionController : ControllerBase
    {

        private readonly ICourseSectionService _courseSectionService;

        public CourseSectionController(
            ICourseSectionService courseSectionService)
        {
            _courseSectionService = courseSectionService;
        }

        [HttpGet("stage/{stageId}")]
        public async Task<IActionResult> GetByStageId(string stageId)
        {
            var sections = await _courseSectionService.GetByStageIdAsync(stageId);

            return Ok(sections);
        }
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(string Id)
        {
            var section = await _courseSectionService.GetByIdAsync(Id);

            if (section == null)
                return NotFound("Course section not found.");

            return Ok(section);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCourseSectionDto request)
        {
            var section = await _courseSectionService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { Id = section.Id },
                section
            );
        }

        [HttpPut("{Id}")]
        public async Task<IActionResult> Update(string Id, [FromBody] UpdateCourseSectionDto request)
        {
            var section = await _courseSectionService.UpdateAsync(Id, request);

            if (section == null)
                return NotFound("Course section not found.");

            return Ok(section);
        }


        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(string Id)
        {
            var result = await _courseSectionService.DeleteAsync(Id);

            if (!result)
                return NotFound("Course section not found.");

            return NoContent();
        }
    }
}
