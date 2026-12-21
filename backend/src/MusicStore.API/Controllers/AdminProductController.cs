using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Application.DTOS.Products;
using MusicStore.Application.Interface.Products.Services.admin;

using System.Diagnostics;
namespace MusicStore.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/admin/products")]
    [ApiController]
    public class AdminProductController : ControllerBase
    {

        private readonly IAdminProductService _productService;

        public AdminProductController(IAdminProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();

            return Ok(products);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateProductRequestDto request)
        {
            Console.WriteLine("========== FORM DATA ==========");

            foreach (var item in Request.Form)
            {
                Console.WriteLine($"{item.Key} = {item.Value}");
            }

            Console.WriteLine("========== ATTRIBUTES JSON ==========");
            Console.WriteLine(request.AttributesJson);

            Console.WriteLine(
    $"Contains: {Request.Form.ContainsKey("AttributesJson")}");

            Console.WriteLine(
                $"Value: {Request.Form["AttributesJson"]}");

            Console.WriteLine(
                $"DTO: {request.AttributesJson}");

            Console.WriteLine("========== ATTRIBUTES JSON ==========");
            Console.WriteLine($"Value: {request.AttributesJson}");
            Console.WriteLine($"Is Null: {request.AttributesJson is null}");
            Console.WriteLine($"Is Empty: {string.IsNullOrWhiteSpace(request.AttributesJson)}");

            var product = await _productService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { Id = product.Id },
                product
            );
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(string Id)
        {
            var product = await _productService.GetByIdAsync(Id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }
        [HttpPut("{Id}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ProductDto>> Update(string Id,[FromForm] UpdateProductRequestDto request)
        {
            Console.WriteLine("UPDATE CONTROLLER REACHED!");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // اطمینان از عدم تداخل Route و Form
            if (!Request.HasFormContentType)
                return BadRequest("Expected multipart/form-data.");

            var product = await _productService.UpdateAsync(Id, request);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(string Id)
        {
            var isDeleted = await _productService.DeleteAsync(Id);

            if (!isDeleted)
                return NotFound();

            return NoContent();
        }

    }
}
