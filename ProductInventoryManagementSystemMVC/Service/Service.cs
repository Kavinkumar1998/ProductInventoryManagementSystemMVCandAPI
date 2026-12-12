using Microsoft.AspNetCore.Mvc;
using ProductInventoryManagementSystemMVC.Models;

namespace ProductInventoryManagementSystemMVC.Service
{
    public class Service : IService
    {
        private readonly HttpClient _httpClient;

        public Service(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7294/api/");
        }

        public async Task<List<Product>> GetProducts()
        {
            var response = await _httpClient.GetAsync("product");

            if (response.IsSuccessStatusCode)
            {
                var products = await response.Content.ReadFromJsonAsync<List<Product>>();
                return products ?? [];
            }

            throw new Exception(
                $"Failed to retrieve products. Status code: {response.StatusCode}");
        }

        public async Task<Product?> GetProductById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid product ID.", nameof(id));
            }

            var response = await _httpClient.GetAsync($"product/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Product>();
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            throw new Exception(
                $"Failed to retrieve product. Status code: {response.StatusCode}");
        }

        public async Task<Product> AddProduct(Product product)
        {
            var response = await _httpClient.PostAsJsonAsync("product", product);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Product>()
                    ?? throw new Exception("Failed to deserialize the created product.");
            }

            throw new Exception(
                $"Failed to add product. Status code: {response.StatusCode}");
        }

        public async Task<Product> UpdateProduct(Product product)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"product/{product.Id}", product);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Product>()
                    ?? throw new Exception("Failed to deserialize the updated product.");
            }

            throw new Exception(
                $"Failed to update product. Status code: {response.StatusCode}");
        }

        public async Task<Product?> DeleteProduct(int id)
        {
            var response = await _httpClient.DeleteAsync($"product/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Product>();
            }

            throw new Exception(
                $"Failed to delete product. Status code: {response.StatusCode}");
        }

        public async Task<InventoryDashboardViewModel> GetDashboard(
            string? search,
            string? category)
        {
            var allProducts =
                await _httpClient.GetFromJsonAsync<List<Product>>("product")
                ?? [];

            var normalizedSearch = search?.Trim();
            var normalizedCategory = category?.Trim();
            var filteredProducts = allProducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(normalizedSearch))
            {
                filteredProducts = filteredProducts.Where(product =>
                    (product.ProductName?.Contains(
                        normalizedSearch,
                        StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (product.Supplier?.Contains(
                        normalizedSearch,
                        StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (product.Category?.Contains(
                        normalizedSearch,
                        StringComparison.OrdinalIgnoreCase) ?? false));
            }

            if (!string.IsNullOrWhiteSpace(normalizedCategory))
            {
                filteredProducts = filteredProducts.Where(product =>
                    string.Equals(
                        product.Category,
                        normalizedCategory,
                        StringComparison.OrdinalIgnoreCase));
            }

            const int lowStockThreshold = 10;

            return new InventoryDashboardViewModel
            {
                Search = normalizedSearch,
                SelectedCategory = normalizedCategory,
                Categories = allProducts
                    .Where(product => !string.IsNullOrWhiteSpace(product.Category))
                    .Select(product => product.Category!)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(categoryName => categoryName)
                    .ToList(),
                Products = filteredProducts.ToList(),
                LowStockProducts = allProducts
                    .Where(product =>
                        product.Quantity.HasValue &&
                        product.Quantity.Value < lowStockThreshold)
                    .OrderBy(product => product.Quantity)
                    .ToList(),
                TotalProductCount = allProducts.Count,
                LowStockThreshold = lowStockThreshold
            };
        }
    }
}