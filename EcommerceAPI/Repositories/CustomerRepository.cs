using Dapper;
using EcommerceAPI.Database;
using EcommerceAPI.DTOs;
using EcommerceAPI.Models;

namespace EcommerceAPI.Repositories
{
    public class CustomerRepository
    {
        private readonly DbContext _db;

        public CustomerRepository(DbContext db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Customer>(
                "SELECT * FROM customers ORDER BY created_at DESC"
            );
        }

        // GET BY ID
        public async Task<Customer?> GetByIdAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Customer>(
                "SELECT * FROM customers WHERE id = @Id",
                new { Id = id }
            );
        }

        // CREATE
        public async Task<Customer> CreateAsync(CustomerCreateDto dto)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstAsync<Customer>(
                @"INSERT INTO customers (name, email, phone, address)
                  VALUES (@Name, @Email, @Phone, @Address)
                  RETURNING *",
                new { dto.Name, dto.Email, dto.Phone, dto.Address }
            );
        }

        // UPDATE
        public async Task<Customer?> UpdateAsync(int id, CustomerUpdateDto dto)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Customer>(
                @"UPDATE customers
                  SET name = @Name, phone = @Phone, address = @Address, updated_at = NOW()
                  WHERE id = @Id
                  RETURNING *",
                new { dto.Name, dto.Phone, dto.Address, Id = id }
            );
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _db.CreateConnection();
            var affected = await conn.ExecuteAsync(
                "DELETE FROM customers WHERE id = @Id",
                new { Id = id }
            );
            return affected > 0;
        }
    }
}