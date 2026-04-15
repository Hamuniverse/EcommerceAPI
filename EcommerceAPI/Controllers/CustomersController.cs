using EcommerceAPI.DTOs;
using EcommerceAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerRepository _repo;

        public CustomersController(CustomerRepository repo)
        {
            _repo = repo;
        }

        // GET api/customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _repo.GetAllAsync();
            return Ok(new { success = true, message = "Data customers berhasil diambil", data });
        }

        // GET api/customers/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data == null)
                return NotFound(new { success = false, message = $"Customer dengan id {id} tidak ditemukan" });

            return Ok(new { success = true, message = "Data customer berhasil diambil", data });
        }

        // POST api/customers
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
        {
            var data = await _repo.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = data.Id },
                new { success = true, message = "Customer berhasil dibuat", data });
        }

        // PUT api/customers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerUpdateDto dto)
        {
            var data = await _repo.UpdateAsync(id, dto);
            if (data == null)
                return NotFound(new { success = false, message = $"Customer dengan id {id} tidak ditemukan" });

            return Ok(new { success = true, message = "Customer berhasil diupdate", data });
        }

        // DELETE api/customers/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { success = false, message = $"Customer dengan id {id} tidak ditemukan" });

            return Ok(new { success = true, message = "Customer berhasil dihapus" });
        }
    }
}