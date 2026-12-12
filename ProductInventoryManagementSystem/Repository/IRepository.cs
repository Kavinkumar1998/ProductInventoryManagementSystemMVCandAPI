using ProductInventoryManagementSystem.Models;

namespace ProductInventoryManagementSystem.Repository;

public interface IRepository
{
    Task<List<Product>> GetProducts();
    Task<Product?> GetProductById(int id);
    Task<Product> AddProduct(Product product);
    Task<bool> UpdateProduct(Product product);
    Task<bool> DeleteProduct(int id);
}