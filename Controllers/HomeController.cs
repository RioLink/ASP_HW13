using System.Diagnostics;
using ASP_HW13.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW13.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
