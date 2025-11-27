using Microsoft.EntityFrameworkCore;
using MyWebApi.Data;
using MyWebApi.Models;

namespace MyWebApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;

        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Product>> GetAllAsync(
            string? search,
            string? sortBy,
            string? sortOrder,
            int pageNumber,
            int pageSize)
        {
            var query = _db.Products.AsNoTracking().AsQueryable();

            // 🔍 SEARCHING
            if (!string.IsNullOrWhiteSpace(search))
            {
                string lower = search.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(lower) ||
                    p.Description.ToLower().Contains(lower));
            }

            // 🔎 FILTERING (EXAMPLE: Category)
            // if (!string.IsNullOrEmpty(category))
            //     query = query.Where(p => p.Category == category);

            // ↕️ SORTING
            sortBy = string.IsNullOrWhiteSpace(sortBy) ? "Id" : sortBy;
            sortOrder = sortOrder?.ToLower() == "desc" ? "desc" : "asc";

            query = sortBy.ToLower() switch
            {
                "name" => sortOrder == "asc" ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
                "price" => sortOrder == "asc" ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
                "createdat" => sortOrder == "asc" ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderBy(p => p.Id)
            };

            // 📄 PAGINATION
            int skip = (pageNumber - 1) * pageSize;

            return await query
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id) =>
            await _db.Products.FindAsync(id);

        public async Task<Product> AddAsync(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> UpdateAsync(Product product)
        {
            var exists = await _db.Products.FindAsync(product.Id);
            if (exists == null) return null;

            exists.Name = product.Name;
            exists.Description = product.Description;
            exists.Price = product.Price;

            await _db.SaveChangesAsync();
            return exists;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var e = await _db.Products.FindAsync(id);
            if (e == null) return false;

            _db.Products.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
