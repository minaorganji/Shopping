using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.DTOs.Product;
using Shopping.DTOs.ProductGroup;
using Shopping.Models;

namespace Shopping.Services
{
    public class ProductGroupService(AppDbContext context, ILogger<ProductGroupService> logger) : IProductGroupService
    {
        private readonly ILogger<ProductGroupService> _logger = logger;

        public async Task<ProductGroupDto> CreateAsync(CreateProductGroupDto createProductGroupDto)
        {
            try
            {
                var record = new ProductGroup
                {
                    Name = createProductGroupDto.Name,
                    Description = createProductGroupDto.Description,
                };

                context.ProductGroups.Add(record);
                await context.SaveChangesAsync();

                _logger.LogInformation("Created ProductGroup Id={Id} Name={Name}", record.Id, record.Name);

                return new ProductGroupDto
                {
                    Id = record.Id,
                    Name = record.Name,
                    Description = record.Description,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ProductGroup Name={Name}", createProductGroupDto.Name);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var record = await context.ProductGroups.FindAsync(id);
                if (record == null)
                {
                    _logger.LogWarning("Attempted to delete non-existing ProductGroup Id={Id}", id);
                    return false;
                }
                context.ProductGroups.Remove(record);
                await context.SaveChangesAsync();
                _logger.LogInformation("Deleted ProductGroup Id={Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting ProductGroup Id={Id}", id);
                throw;
            }
        }

        public async Task<List<ProductGroupDto>> GetAllAsync()
        {
            try
            {
                var productGroups = await context.ProductGroups
                    .Include(pg => pg.Products)
                    .Select(p => new ProductGroupDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                        Products = p.Products.Select(pr => new ProductDto
                        {
                            Id = pr.Id,
                            Name = pr.Name,
                            Description = pr.Description,
                            Price = pr.Price,
                            ProductGroupId = pr.ProductGroupId
                        }).ToList()
                    }).ToListAsync();

                _logger.LogInformation("Fetched {Count} product groups", productGroups.Count);
                return productGroups;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all product groups");
                throw;
            }
        }

        public async Task<ProductGroupDto?> GetByIdAsync(int id)
        {
            try
            {
                var record = await context.ProductGroups
                    .Include(pg => pg.Products)
                    .FirstOrDefaultAsync(pg => pg.Id == id);
                if (record == null)
                {
                    _logger.LogWarning("ProductGroup not found Id={Id}", id);
                    return null;
                }
                return new ProductGroupDto
                {
                    Id = record.Id,
                    Name = record.Name,
                    Description = record.Description,
                    Products = record.Products.Select(pr => new ProductDto
                    {
                        Id = pr.Id,
                        Name = pr.Name,
                        Description = pr.Description,
                        Price = pr.Price,
                        ProductGroupId = pr.ProductGroupId
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ProductGroup by Id={Id}", id);
                throw;
            }
        }

        public async Task<ProductGroupDto?> UpdateAsync(UpdateProductGroupDto updateProductGroupDto)
        {
            try
            {
                var record = await context.ProductGroups.FindAsync(updateProductGroupDto.Id);
                if (record == null)
                {
                    _logger.LogWarning("Attempt to update non-existing ProductGroup Id={Id}", updateProductGroupDto.Id);
                    return null;
                }

                record.Name = updateProductGroupDto.Name ?? record.Name;
                record.Description = updateProductGroupDto.Description ?? record.Description;

                await context.SaveChangesAsync();
                _logger.LogInformation("Updated ProductGroup Id={Id}", record.Id);
                return new ProductGroupDto
                {
                    Id = record.Id,
                    Name = record.Name,
                    Description = record.Description,
                    Products = record.Products?.Select(pr => new ProductDto
                    {
                        Id = pr.Id,
                        Name = pr.Name,
                        Description = pr.Description,
                        Price = pr.Price,
                        ProductGroupId = pr.ProductGroupId
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ProductGroup Id={Id}", updateProductGroupDto.Id);
                throw;
            }
        }
    }
}
