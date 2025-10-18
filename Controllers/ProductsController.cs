using Microsoft.AspNetCore.Mvc;
using ASP_HW13.Models;

namespace ASP_HW13.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new() { Name="Ноутбук", Description="Потужний ноутбук для роботи", Price=38000, ImageUrl="/images/laptop.jpg" },
                new() { Name="Телефон", Description="Смартфон із гарною камерою", Price=25000, ImageUrl="/images/phone.jpg" },
                new() { Name="Навушники", Description="Bluetooth навушники", Price=5000, ImageUrl="/images/headphones.jpg" }
            };
            return View(products);
        }
    }
}
