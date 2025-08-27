using Microsoft.AspNetCore.Mvc;

namespace SampleApp.Controllers
{
    public class CalcController : Controller
    {
        public IActionResult Add(int a, int b)
        {
            int result = a + b;
            ViewBag.Result = result;
            ViewBag.Operation = $"{a} + {b}";
            return View("Result");
        }

        public IActionResult Sub(int a, int b)
        {
            int result = a - b;
            ViewBag.Result = result;
            ViewBag.Operation = $"{a} - {b}";
            return View("Result");
        }

        public IActionResult Mul(int a, int b)
        {
            int result = a * b;
            ViewBag.Result = result;
            ViewBag.Operation = $"{a} * {b}";
            return View("Result");
        }

        public IActionResult Div(int a, int b)
        {
            if (b == 0)
            {
                ViewBag.Result = "Ділення на нуль неможливе!";
                ViewBag.Operation = $"{a} / {b}";
                return View("Result");
            }

            int result = a / b;
            ViewBag.Result = result;
            ViewBag.Operation = $"{a} / {b}";
            return View("Result");
        }
    }
}
