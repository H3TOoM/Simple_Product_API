namespace Simple_Product_API.DTOs
{
    public class CategoryResDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<ProductDto> Products { get; set; } = new List<ProductDto>();
    }
}
