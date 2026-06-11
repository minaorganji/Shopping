using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.DTOs.Product;
using Shopping.Models;
using Microsoft.Extensions.Logging;

namespace Shopping.Services
{
    public class ProductService(AppDbContext context, ILogger<ProductService> logger) : IProductService
    {
        private readonly ILogger<ProductService> _logger = logger;
        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
                if (product == null)
                {
                    _logger.LogWarning("Product not found with Id={Id}", id);
                    return null;
                }

                return new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price
                    ,
                    ProductGroupId = product.ProductGroupId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by Id={Id}", id);
                throw;
            }
        }

        public async Task<List<ProductDto>> GetAllProductAsync()
        {
            try
            {
                var products = await context.Products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price
                    ,
                    ProductGroupId = p.ProductGroupId
                }).ToListAsync();
                return products;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products");
                throw;
            }
        }
        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            try
            {
                var product = new Product
                {
                    Name = createProductDto.Name,
                    Description = createProductDto.Description,
                    Price = createProductDto.Price,
                    ProductGroupId = createProductDto.ProductGroupId
                };
                context.Products.Add(product);
                await context.SaveChangesAsync();
                _logger.LogInformation("Created Product Id={Id} Name={Name}", product.Id, product.Name);
                return new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    ProductGroupId = product.ProductGroupId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product Name={Name}", createProductDto.Name);
                throw;
            }
        }
        public async Task<ProductDto?> UpdateProductAsync(UpdateProductDto updateProductDto)
        {
            try
            {
                var existingProduct = await context.Products.FindAsync(updateProductDto.Id);
                if (existingProduct == null)
                {
                    _logger.LogWarning("Attempt to update non-existing Product Id={Id}", updateProductDto.Id);
                    return null;
                }
                existingProduct.Name =
                    updateProductDto.Name ?? existingProduct.Name;

                existingProduct.Description =
                    updateProductDto.Description ?? existingProduct.Description;

                if (updateProductDto.Price.HasValue)
                {
                    existingProduct.Price = updateProductDto.Price.Value;
                }

                if (updateProductDto.ProductGroupId.HasValue)
                {
                    existingProduct.ProductGroupId = updateProductDto.ProductGroupId.Value;
                }

                await context.SaveChangesAsync();
                _logger.LogInformation("Updated Product Id={Id} Name={Name}", existingProduct.Id, existingProduct.Name);
                return new ProductDto
                {
                    Id = existingProduct.Id,
                    Name = existingProduct.Name,
                    Description = existingProduct.Description,
                    Price = existingProduct.Price,
                    ProductGroupId = existingProduct.ProductGroupId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product Id={Id}", updateProductDto.Id);
                throw;
            }

        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                var product = await context.Products.FindAsync(id);
                if (product == null) return false;
                context.Products.Remove(product);
                await context.SaveChangesAsync();
                _logger.LogInformation("Deleted Product Id={Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product Id={Id}", id);
                throw;
            }
        }
    }
}
