using Dapper;
using EcommerceAPI.Database;
using EcommerceAPI.DTOs;
using EcommerceAPI.Models;

namespace EcommerceAPI.Repositories
{
    public class ProductRepository
    {
        private readonly DbContext _db;

        public ProductRepository(DbContext db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Product>(
                "SELECT * FROM products ORDER BY created_at DESC"
            );
        }

        // GET BY ID
        public async Task<Product?> GetByIdAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Product>(
                "SELECT * FROM products WHERE id = @Id",
                new { Id = id }
            );
        }

        // CREATE
        public async Task<Product> CreateAsync(ProductCreateDto dto)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstAsync<Product>(
                @"INSERT INTO products (name, description, price, stock, category)
                  VALUES (@Name, @Description, @Price, @Stock, @Category)
                  RETURNING *",
                new { dto.Name, dto.Description, dto.Price, dto.Stock, dto.Category }
            );
        }

        // UPDATE
        public async Task<Product?> UpdateAsync(int id, ProductUpdateDto dto)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Product>(
                @"UPDATE products
                  SET name = @Name, description = @Description, price = @Price,
                      stock = @Stock, category = @Category, updated_at = NOW()
                  WHERE id = @Id
                  RETURNING *",
                new { dto.Name, dto.Description, dto.Price, dto.Stock, dto.Category, Id = id }
            );
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _db.CreateConnection();
            var affected = await conn.ExecuteAsync(
                "DELETE FROM products WHERE id = @Id",
                new { Id = id }
            );
            return affected > 0;
        }
    }
}