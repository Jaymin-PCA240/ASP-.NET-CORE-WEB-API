using MyWebApi.Models;

namespace MyWebApi.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(string? search,
    string? sortBy = "id",
    string? sortOrder = "asc",
    int pageNumber = 1,
    int pageSize = 10);
        Task<Product?> GetByIdAsync(int id);
        Task<Product> AddAsync(Product product);
        Task<Product?> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
    }
}
