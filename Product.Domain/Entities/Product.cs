namespace Product.Domain.Entities
{
    public enum ProductStatus
    {
        Inactive = 0,
        Active = 1
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ProductStatus Status { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public void Activate()
        {
            Status = ProductStatus.Active;
        }

        public void Deactivate()
        {
            Status = ProductStatus.Inactive;
        }

        public decimal CalculateFinalPrice(decimal discount)
        {
            return Price * (100 - discount) / 100;
        }
    }
}
