namespace EcommerceAPI.DTOs
{
    public class OrderCreateDto
    {
        public int CustomerId { get; set; }
        public string? Notes { get; set; }
    }

    public class OrderUpdateDto
    {
        public string Status { get; set; } = "pending";
        public string? Notes { get; set; }
    }
}