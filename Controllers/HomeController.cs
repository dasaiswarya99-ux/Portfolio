using Microsoft.AspNetCore.Mvc;
using PortfolioSite.Models;
using System.Collections.Generic;

namespace PortfolioSite.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Projects()
        {
            var projects = new List<Project>
            {
                new Project { Title = "E-commerce API", Description = "Built using .NET Core Web API + SQL Server", Tech = ".NET 8, SQL, Azure" },
                new Project { Title = "Admin Dashboard", Description = "MVC CRUD system with authentication", Tech = "ASP.NET Core MVC" }
            };

            return View(projects);
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}
