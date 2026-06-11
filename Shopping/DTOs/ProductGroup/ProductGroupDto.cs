using Shopping.DTOs.Product;

namespace Shopping.DTOs.ProductGroup
{
    public class ProductGroupDto 
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<ProductDto>? Products { get; set; }
    }
}
