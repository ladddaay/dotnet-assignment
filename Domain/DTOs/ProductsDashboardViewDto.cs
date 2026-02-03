namespace Domain.DTOs
{
    public class ProductsDashboardViewDto
    {
        public List<Domain.DTOs.ProductDetailDto> Products { get; set; } = new();
        public int TotalProductCount { get; set; }
    }
}
