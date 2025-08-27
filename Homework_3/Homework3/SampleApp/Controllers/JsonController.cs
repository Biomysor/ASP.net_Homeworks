using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ActionResultsSamples.Controllers
{
    public class JsonController : Controller
    {
        public IActionResult Index()
        {
            var clients = new List<Client>()
            {
                new Client() { Id = 100, Login = "user1", Email = "user1@example.com" },
                new Client() { Id = 101, Login = "user2", Email = "user2@example.com" },
                new Client() { Id = 102, Login = "user3", Email = "user3@example.com" }
            };

            return View(clients);
        }

    }

    public class Client
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
    }
}
