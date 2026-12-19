
namespace SalesManagement.Model.Entities
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ProductCode { get; set; } = string.Empty;

        // Foreign Keys
        public int CategoryId { get; set; }

        public int UnitId { get; set; }

        public decimal PurchasePrice { get; set; }

        public decimal SellingPrice { get; set; }

        public decimal StockQuantity { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public Category Category { get; set; } = null!;

        public Unit Unit { get; set; } = null!;
    }
}
