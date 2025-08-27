using Microsoft.AspNetCore.Mvc;

namespace Homework3.Controllers
{
    public class InfoController : Controller
    {
        public IActionResult Info()
        {
            var ipAdress = HttpContext.Connection.RemoteIpAddress.ToString();
            var whatbrowser = HttpContext.Request.Headers["User-Agent"].ToString();

            ViewBag.IP = ipAdress;
            ViewBag.Browser = whatbrowser;

            return View();
        }
    }
}
