using Microsoft.AspNetCore.Mvc;
using MyWebApi.DTOs.Request;
using MyWebApi.Services;
using MyWebApi.Models;

namespace MyWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _svc;

        public ProductsController(IProductService svc)
        {
            _svc = svc;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(string? search,
    string? sortBy = "id",
    string? sortOrder = "asc",
    int pageNumber = 1,
    int pageSize = 10)
        {
            return Ok(new ApiResponse<object> { Success = true,Message = "Product fetched successfully!", Data = await _svc.GetAllAsync(search, sortBy, sortOrder, pageNumber, pageSize) });
        }

        [HttpGet("{id}", Name = "GetProduct")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _svc.GetByIdAsync(id);
            if (item == null)
            {
                return NotFound(new ApiResponse<object> { Success = false, Message = "Product not found" });
            }
            return Ok(new ApiResponse<object> { Success = true, Data = item });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest req)
        {
            var created = await _svc.CreateAsync(req);
            return CreatedAtRoute("GetProduct", new { id = created.Id }, new ApiResponse<object>
            {
                Success = true,
                Message = "Product created successfully",
                Data = created
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateProductRequest req)
        {
            var updated = await _svc.UpdateAsync(id, req);
            return updated == null ? NotFound(new ApiResponse<object> { Success = false, Message = "Product not found" }) : Ok(new ApiResponse<object> { Success = true, Data = updated });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _svc.DeleteAsync(id) ? NoContent() : NotFound(new ApiResponse<object> { Success = false, Message = "Product not found" });
        }
    }
}
