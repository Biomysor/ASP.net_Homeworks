using Microsoft.AspNetCore.Mvc;
using Task5.Models;

namespace Task5.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = GeneratorOfProducts.GenerateProducts(10);

            ViewBag.Products = products;

            return View(products);
        }
    }
}
