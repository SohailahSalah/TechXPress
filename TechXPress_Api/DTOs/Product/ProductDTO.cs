namespace TechXPress_Api.DTOs.Product
{
    public class ProductDTO
    {
        public int ProductID { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? Image { get; set; }
        public int CategoryID { get; set; }
        public string? CategoryName { get; set; }
    }
}
