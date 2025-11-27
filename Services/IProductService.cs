using MyWebApi.DTOs.Request;
using MyWebApi.DTOs.Response;

namespace MyWebApi.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponse>> GetAllAsync(string? search,
    string? sortBy = "id",
    string? sortOrder = "asc",
    int pageNumber = 1,
    int pageSize = 10);
        Task<ProductResponse?> GetByIdAsync(int id);
        Task<ProductResponse> CreateAsync(CreateProductRequest req);
        Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest req);
        Task<bool> DeleteAsync(int id);
    }
}
