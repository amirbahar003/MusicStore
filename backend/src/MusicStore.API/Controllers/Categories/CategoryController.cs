using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Application.DTOS.Categories;
using MusicStore.Application.Interface.Categories.Services;

namespace MusicStore.API.Controllers.Categories
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {

        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }



        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryService.GetAllAsync();

            return Ok(categories);
        }


        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(string Id)
        {
            var category = await _categoryService.GetByIdAsync(Id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }


        [HttpGet("slug/{slug}")]
        public async Task<IActionResult> GetBySlug(string slug)
        {
            var category = await _categoryService.GetBySlugAsync(slug);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateDto categoryDto)
        {
            var category = await _categoryService.AddAsync(categoryDto);

            return CreatedAtAction(
                nameof(GetById),
                new { Id = category.Id },
                category
            );
        }


        //[Authorize(Roles = "Admin")]
        [HttpPut("{Id}")]
        public async Task<IActionResult> Update(string Id,CategoryUpdateDto categoryDto)
        {
            var category = await _categoryService.UpdateAsync(Id, categoryDto);

            return Ok(category);
        }


        //[Authorize(Roles = "Admin")]
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(string Id)
        {
            await _categoryService.DeleteAsync(Id);

            return NoContent();
        }
    }
}
