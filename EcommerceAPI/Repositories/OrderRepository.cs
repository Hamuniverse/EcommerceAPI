using Dapper;
using EcommerceAPI.Database;
using EcommerceAPI.DTOs;
using EcommerceAPI.Models;

namespace EcommerceAPI.Repositories
{
    public class OrderRepository
    {
        private readonly DbContext _db;

        public OrderRepository(DbContext db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Order>(
                "SELECT * FROM orders ORDER BY created_at DESC"
            );
        }

        // GET BY ID
        public async Task<Order?> GetByIdAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Order>(
                "SELECT * FROM orders WHERE id = @Id",
                new { Id = id }
            );
        }

        // CREATE
        public async Task<Order> CreateAsync(OrderCreateDto dto)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstAsync<Order>(
                @"INSERT INTO orders (customer_id, notes)
                  VALUES (@CustomerId, @Notes)
                  RETURNING *",
                new { dto.CustomerId, dto.Notes }
            );
        }

        // UPDATE
        public async Task<Order?> UpdateAsync(int id, OrderUpdateDto dto)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Order>(
                @"UPDATE orders
                  SET status = @Status, notes = @Notes, updated_at = NOW()
                  WHERE id = @Id
                  RETURNING *",
                new { dto.Status, dto.Notes, Id = id }
            );
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _db.CreateConnection();
            var affected = await conn.ExecuteAsync(
                "DELETE FROM orders WHERE id = @Id",
                new { Id = id }
            );
            return affected > 0;
        }
    }
}