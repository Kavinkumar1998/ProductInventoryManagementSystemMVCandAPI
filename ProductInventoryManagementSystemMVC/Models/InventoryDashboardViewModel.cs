using ProductInventoryManagementSystemMVC.Models;

namespace ProductInventoryManagementSystemMVC.Models
{
    public class InventoryDashboardViewModel
    {
        public string? Search { get; set; }
        public string? SelectedCategory { get; set; }
        public List<string> Categories { get; set; } = [];
        public List<Product> Products { get; set; } = [];
        public List<Product> LowStockProducts { get; set; } = [];
        public int TotalProductCount { get; set; }
        public int LowStockThreshold { get; set; } = 10;
    }
}
