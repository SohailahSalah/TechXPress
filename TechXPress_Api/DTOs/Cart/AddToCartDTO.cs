namespace TechXPress_Api.DTOs.Cart
{
    public class AddToCartDTO
    {
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
    }
}
