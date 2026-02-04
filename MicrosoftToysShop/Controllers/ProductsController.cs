using Microsoft.AspNetCore.Mvc;
using MicrosoftToysShop.Data;

namespace MicrosoftToysShop.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index(string category = "")
        {
            var products = ProductData.GetProducts();
            
            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            ViewBag.Categories = ProductData.GetCategories();
            ViewBag.SelectedCategory = category;
            
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = ProductData.GetProducts().FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}