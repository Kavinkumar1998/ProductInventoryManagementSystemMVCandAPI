using Microsoft.EntityFrameworkCore;
using ProductInventoryManagementSystem.Models;
using ProductInventoryManagementSystem.Data;

namespace ProductInventoryManagementSystem.Repository;

public class Repository : IRepository
{
    private readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Product> AddProduct(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<List<Product>> GetProducts()
    {
        return await _context.Products
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Product?> GetProductById(int id)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(product => product.Id == id);
    }

    public async Task<bool> UpdateProduct(Product product)
    {
        var existingProduct = await _context.Products
            .FirstOrDefaultAsync(item => item.Id == product.Id);

        if (existingProduct == null)
        {
            return false;
        }

        existingProduct.ProductName = product.ProductName;
        existingProduct.Category = product.Category;
        existingProduct.Price = product.Price;
        existingProduct.Quantity = product.Quantity;
        existingProduct.Supplier = product.Supplier;
        existingProduct.ExpiryDate = product.ExpiryDate;
        existingProduct.CostPrice = product.CostPrice;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteProduct(int id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product == null)
        {
            return false;
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return true;
    }
}