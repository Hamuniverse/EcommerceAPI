using EcommerceAPI.DTOs;
using EcommerceAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductRepository _repo;

        public ProductsController(ProductRepository repo)
        {
            _repo = repo;
        }

        // GET api/products
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _repo.GetAllAsync();
            return Ok(new { success = true, message = "Data products berhasil diambil", data });
        }

        // GET api/products/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data == null)
                return NotFound(new { success = false, message = $"Product dengan id {id} tidak ditemukan" });

            return Ok(new { success = true, message = "Data product berhasil diambil", data });
        }

        // POST api/products
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
        {
            var data = await _repo.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = data.Id },
                new { success = true, message = "Product berhasil dibuat", data });
        }

        // PUT api/products/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateDto dto)
        {
            var data = await _repo.UpdateAsync(id, dto);
            if (data == null)
                return NotFound(new { success = false, message = $"Product dengan id {id} tidak ditemukan" });

            return Ok(new { success = true, message = "Product berhasil diupdate", data });
        }

        // DELETE api/products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { success = false, message = $"Product dengan id {id} tidak ditemukan" });

            return Ok(new { success = true, message = "Product berhasil dihapus" });
        }
    }
}