using Microsoft.AspNetCore.Mvc;
using Shopping.DTOs.Product;
using Shopping.Services;
using Microsoft.Extensions.Logging;

namespace Shopping.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController(IProductService service, ILogger<ProductController> logger) : Controller
    {
        private readonly ILogger<ProductController> _logger = logger;

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await service.GetAllProductAsync();
            _logger.LogInformation("Getting all products");
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await service.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            _logger.LogInformation("Get product: {Name}", product.Name);
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            var product = await service.CreateProductAsync(createProductDto);

            _logger.LogInformation("Product created with Id: {Id}", product.Id);

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto)
        {
            var product = await service.UpdateProductAsync(updateProductDto);
            if (product == null)
            {
                return NotFound();
            }
            _logger.LogInformation("Product '{Name}' updated", product.Name);

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await service.DeleteProductAsync(id);
            if (!result)
            {
                return NotFound();
            }
            _logger.LogInformation("Product deleted");

            return NoContent();
        }
    }
}
