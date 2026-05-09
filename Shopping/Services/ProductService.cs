using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.DTOs.Product;
using Shopping.Models;

namespace Shopping.Services
{
    public class ProductService(AppDbContext context) : IProductService
    {
        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return null;
            }

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price
            };
        }

        public async Task<List<ProductDto>> GetAllProductAsync()
        {
            var products = await context.Products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price
            }).ToListAsync();
            return products;
        }
        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            var product = new Product
            {
                Name = createProductDto.Name,
                Description = createProductDto.Description,
                Price = createProductDto.Price
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price
            };
        }
        public async Task<ProductDto?> UpdateProductAsync(UpdateProductDto updateProductDto)
        {
            var existingProduct = await context.Products.FindAsync(updateProductDto.Id);
            if (existingProduct == null)
            {
                return null;
            }
            if (updateProductDto.Name != null || updateProductDto.Name != "") { existingProduct.Name = updateProductDto.Name; }
            if (updateProductDto.Description != null || updateProductDto.Description != "") { existingProduct.Description = updateProductDto.Description; }
            if (updateProductDto.Price != 0) { existingProduct.Price = updateProductDto.Price; }

            await context.SaveChangesAsync();
            return new ProductDto
            {
                Id = existingProduct.Id,
                Name = existingProduct.Name,
                Description = existingProduct.Description,
                Price = existingProduct.Price
            };

        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await context.Products.FindAsync(id);
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
