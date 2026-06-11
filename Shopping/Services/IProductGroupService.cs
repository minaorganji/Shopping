using Shopping.DTOs.ProductGroup;

namespace Shopping.Services
{
    public interface IProductGroupService
    {
        Task<ProductGroupDto?> GetByIdAsync(int id);
        Task<List<ProductGroupDto>> GetAllAsync();
        Task<ProductGroupDto> CreateAsync(CreateProductGroupDto createProductGroupDto);
        Task<ProductGroupDto?> UpdateAsync(UpdateProductGroupDto updateProductGroupDto);
        Task<bool> DeleteAsync(int id);

    }
}
