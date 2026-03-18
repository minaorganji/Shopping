using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.DTOs.Product;
using Shopping.DTOs.ProductGroup;

namespace Shopping.Services
{
    public class ProductGroupService(AppDbContext context) : IProductGroupService
    {

        public Task<ProductGroupDto> CreateAsync(CreateProductGroupDto createProductGroupDto)
        {
            throw new NotImplementedException();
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
                Name = record.Name,
                Description = record.Description,
            };
        }

        public Task<ProductGroupDto> UpdateAsync(UpdateProductGroupDto updateProductGroupDto)
        {
            throw new NotImplementedException();
        }
    }
}
