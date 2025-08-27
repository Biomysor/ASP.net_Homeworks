using Microsoft.AspNetCore.Mvc;
using SimpleApp.Models;

namespace _001_SimpleApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductReader _reader = new ProductReader();
        public IActionResult List()
        {
            var products = _reader.ReadFromFile();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var products = _reader.ReadFromFile();
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
