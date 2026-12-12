using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;


namespace ProductInventoryManagementSystemMVC.Models
{
    public class Product
    {

        public int Id { get; set; }
        [Required]
        [Display(Name = "Product Name")]
        public string? ProductName { get; set; }

        [Required]
        public string? Category { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal? Price { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")]
        public int? Quantity { get; set; }

        [Required]
        public string? Supplier { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Expiry Date")]
        public DateTime ExpiryDate { get; set; }

        public decimal CostPrice { get; set; }

        public decimal ProfitMargin { get; set; }

    }
}
