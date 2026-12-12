using Microsoft.AspNetCore.Mvc;
using ProductInventoryManagementSystemMVC.Models;
using ProductInventoryManagementSystemMVC.Service;

namespace ProductInventoryManagementSystemMVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IService _service;
        
        public ProductController(IService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _service.GetProducts();
            return View(products);
        }



        [HttpGet]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _service.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }


        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {

            if (ModelState.IsValid)
            {
                await _service.AddProduct(product);
                return RedirectToAction("GetProducts");
            }
            return View(product);
        }


        [HttpPut]
        public async Task<IActionResult> Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                await _service.UpdateProduct(product);
                return RedirectToAction("GetProducts");
            }
            return View(product);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _service.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            await _service.DeleteProduct(id);
            return RedirectToAction(nameof(GetProducts));
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard(string? search, string? category)
        {
            var dashboardViewModel = await _service.GetDashboard(search, category);
            return View(dashboardViewModel);
        }

    }
}
