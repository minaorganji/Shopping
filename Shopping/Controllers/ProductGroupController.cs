using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Shopping.DTOs.ProductGroup;
using Shopping.Services;
using System.ComponentModel;

namespace Shopping.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductGroupController(IProductGroupService service) : Controller
    {

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await service.GetByIdAsync(id);
            if (record == null) { return NotFound(); }
            return Ok(record);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var records = await service.GetAllAsync();
            return Ok(records);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductGroupDto dto)
        {
            var record = await service.CreateAsync(dto);
            return Ok(record);
        }
        [HttpPut]
        public async void Update(UpdateProductGroupDto dto)
        {
            var record = await service.UpdateAsync(dto);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            if (!result) return NotFound();
            return Ok();
        }
    }
}
