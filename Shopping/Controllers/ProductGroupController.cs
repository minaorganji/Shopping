using Microsoft.AspNetCore.Mvc;
using Shopping.DTOs.ProductGroup;
using Shopping.Services;
using System.ComponentModel;

namespace Shopping.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductGroupController(IProductGroupService service, ILogger<ProductGroupController> logger) : Controller
    {
        private readonly ILogger<ProductGroupController> _logger = logger;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await service.GetByIdAsync(id);
            if (record == null) { return NotFound(); }
            _logger.LogInformation("Fetched ProductGroup with Id={Id}", id);
            return Ok(record);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var records = await service.GetAllAsync();
            _logger.LogInformation("Fetched {Count} product groups", records?.Count ?? 0);
            return Ok(records);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductGroupDto dto)
        {
            var record = await service.CreateAsync(dto);
            _logger.LogInformation("Created ProductGroup with Id={Id} Name={Name}", record.Id, record.Name);
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateProductGroupDto dto)
        {
            var record = await service.UpdateAsync(dto);
            if (record == null)
            {
                _logger.LogWarning("Attempted update for non-existing ProductGroup Id={Id}", dto.Id);
                return NotFound();
            }
            _logger.LogInformation("Updated ProductGroup Id={Id}", record.Id);
            return Ok(record);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            if (!result)
            {
                _logger.LogWarning("Attempted delete for non-existing ProductGroup Id={Id}", id);
                return NotFound();
            }
            _logger.LogInformation("Deleted ProductGroup Id={Id}", id);
            return Ok();
        }
    }
}
