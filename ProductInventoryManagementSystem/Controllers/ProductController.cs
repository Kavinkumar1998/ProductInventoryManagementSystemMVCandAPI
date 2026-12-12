using Microsoft.AspNetCore.Mvc;
using ProductInventoryManagementSystem.Models;
using ProductInventoryManagementSystem.DTO;
using ProductInventoryManagementSystem.Repository;

namespace ProductInventoryManagementSystem.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IRepository _repository;

    public ProductController(IRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(PostDTO postItems)
    {
        var product = new Product
        {
            ProductName = postItems.ProductName,
            Category = postItems.Category,
            Price = postItems.Price,
            Quantity = postItems.Quantity,
            Supplier = postItems.Supplier,
            ExpiryDate = postItems.ExpiryDate,
            CostPrice = postItems.CostPrice
        };

        var createdProduct = await _repository.AddProduct(product);

        return CreatedAtAction(
            nameof(GetProductById),
            new { id = createdProduct.Id },
            createdProduct);
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _repository.GetProducts();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await _repository.GetProductById(id);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(
        int id,
        PostDTO postItems)
    {
        var product = new Product
        {
            Id = id,
            ProductName = postItems.ProductName,
            Category = postItems.Category,
            Price = postItems.Price,
            Quantity = postItems.Quantity,
            Supplier = postItems.Supplier,
            ExpiryDate = postItems.ExpiryDate,
            CostPrice = postItems.CostPrice
        };

        var updated = await _repository.UpdateProduct(product);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var deleted = await _repository.DeleteProduct(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}