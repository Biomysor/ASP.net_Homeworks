using Homework3.Models;
using Microsoft.AspNetCore.Mvc;
namespace Homework3.Controllers
{
    public class CalculatorController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new CalculatorModel());
        }

        [HttpPost]
        public IActionResult Index(CalculatorModel model)
        {
            Console.WriteLine($"DEBUG: Operand1={model.Operand1}, Operand2={model.Operand2}, Operation={model.Operation}");
            switch (model.Operation)
            {
                case "Add":
                    model.Result = model.Operand1 + model.Operand2;
                    break;
                case "Sub":
                    model.Result = model.Operand1 - model.Operand2;
                    break;
                case "Mul":
                    model.Result = model.Operand1 * model.Operand2;
                    break;
                case "Div":
                    if (model.Operand2 == 0)
                    {
                        ViewBag.Error = "На нуль ділити не можна!";
                        model.Result = 0;
                    }
                    else
                    {
                        model.Result = model.Operand1 / model.Operand2;
                    }
                    break;
            }
            return View(model);
        }
    }
}
