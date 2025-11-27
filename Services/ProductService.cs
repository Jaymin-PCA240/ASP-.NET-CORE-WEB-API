using AutoMapper;
using MyWebApi.DTOs.Request;
using MyWebApi.DTOs.Response;
using MyWebApi.Models;
using MyWebApi.Repositories;

namespace MyWebApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductResponse>> GetAllAsync(string? search,
    string? sortBy = "id",
    string? sortOrder = "asc",
    int pageNumber = 1,
    int pageSize = 10)
        {
            var items = await _repo.GetAllAsync(search, sortBy, sortOrder, pageNumber, pageSize);
            return _mapper.Map<IEnumerable<ProductResponse>>(items);
        }

        public async Task<ProductResponse?> GetByIdAsync(int id)
        {
            var prod = await _repo.GetByIdAsync(id);
            return prod == null ? null : _mapper.Map<ProductResponse>(prod);
        }

        public async Task<ProductResponse> CreateAsync(CreateProductRequest req)
        {
            var prod = _mapper.Map<Product>(req);
            var created = await _repo.AddAsync(prod);
            return _mapper.Map<ProductResponse>(created);
        }

        public async Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest req)
        {
            var entity = _mapper.Map<Product>(req);
            entity.Id = id;

            var updated = await _repo.UpdateAsync(entity);
            return updated == null ? null : _mapper.Map<ProductResponse>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
