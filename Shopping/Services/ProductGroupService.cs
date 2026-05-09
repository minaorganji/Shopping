using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.DTOs.Product;
using Shopping.DTOs.ProductGroup;
using Shopping.Models;

namespace Shopping.Services
{
    public class ProductGroupService(AppDbContext context) : IProductGroupService
    {

        public async Task<ProductGroupDto> CreateAsync(CreateProductGroupDto createProductGroupDto)
        {
            var record = new ProductGroup
            {
                Name = createProductGroupDto.Name,
                Description = createProductGroupDto.Description,
            };

            context.ProductGroups.Add(record);
            await context.SaveChangesAsync();

            return new ProductGroupDto
            {
                Name = record.Name,
                Description = record.Description,
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var record = await context.ProductGroups.FindAsync(id);
            context.ProductGroups.Remove(record);
            context.SaveChanges();
            return true;
        }

        public async Task<List<ProductGroupDto>> GetAllAsync()
        {
            var productGroups = await context.ProductGroups.Select(p => new ProductGroupDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
            }).ToListAsync();
            return productGroups;
        }

        public async Task<ProductGroupDto?> GetByIdAsync(int id)
        {
            var record = await context.ProductGroups.FindAsync(id);
            if (record == null) { return null; }
            return new ProductGroupDto
            {
                Id = record.Id,
                Name = record.Name,
                Description = record.Description,
            };
        }

        public async Task<ProductGroupDto> UpdateAsync(UpdateProductGroupDto updateProductGroupDto)
        {
            var record = await context.ProductGroups.FindAsync(updateProductGroupDto.Id);

            if (record == null) return null;

            record.Name = updateProductGroupDto.Name;
            record.Description = updateProductGroupDto.Description;

            await context.SaveChangesAsync();

            return new ProductGroupDto
            {
                Id = record.Id,
                Name = record.Name,
                Description = record.Description,
            };
        }
    }
}
