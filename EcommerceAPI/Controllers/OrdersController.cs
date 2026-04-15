using EcommerceAPI.DTOs;
using EcommerceAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderRepository _repo;

        public OrdersController(OrderRepository repo)
        {
            _repo = repo;
        }

        // GET api/orders
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _repo.GetAllAsync();
            return Ok(new { success = true, message = "Data orders berhasil diambil", data });
        }

        // GET api/orders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data == null)
                return NotFound(new { success = false, message = $"Order dengan id {id} tidak ditemukan" });

            return Ok(new { success = true, message = "Data order berhasil diambil", data });
        }

        // POST api/orders
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
        {
            var data = await _repo.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = data.Id },
                new { success = true, message = "Order berhasil dibuat", data });
        }

        // PUT api/orders/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] OrderUpdateDto dto)
        {
            var data = await _repo.UpdateAsync(id, dto);
            if (data == null)
                return NotFound(new { success = false, message = $"Order dengan id {id} tidak ditemukan" });

            return Ok(new { success = true, message = "Order berhasil diupdate", data });
        }

        // DELETE api/orders/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { success = false, message = $"Order dengan id {id} tidak ditemukan" });

            return Ok(new { success = true, message = "Order berhasil dihapus" });
        }
    }
}