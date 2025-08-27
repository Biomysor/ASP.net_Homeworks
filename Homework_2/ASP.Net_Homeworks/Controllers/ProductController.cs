using ASP.Net_Homeworks.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP.Net_Homeworks.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult List(string? category)
        {
            ProductReader reader = new ProductReader();
            var products = reader.ReadFromFile();

            if (!string.IsNullOrEmpty(category))
            {
                products = products
                    .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(products);

        }
        public IActionResult Details(int id)
        {
            ProductReader reader = new ProductReader();
            var products = reader.ReadFromFile();

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

    }
}

