using ProductInventoryManagementSystemMVC.Models;

namespace ProductInventoryManagementSystemMVC.Service
{
    public interface IService
    {
        Task<List<Product>> GetProducts();
        Task<Product?> GetProductById(int id);
        Task<Product> AddProduct(Product product);
        Task<Product> UpdateProduct(Product product);
        Task<Product?> DeleteProduct(int id);
        Task<InventoryDashboardViewModel> GetDashboard(string? search, string? category);
    }
}
