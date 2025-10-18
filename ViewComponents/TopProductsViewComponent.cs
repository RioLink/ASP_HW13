using Microsoft.AspNetCore.Mvc;
using ASP_HW13.Services;

namespace ASP_HW13.ViewComponents
{
    public class TopProductsViewComponent : ViewComponent
    {
        private readonly IProductService _service;
        public TopProductsViewComponent(IProductService service) => _service = service;

        public IViewComponentResult Invoke()
        {
            var products = _service.GetTopProducts();
            return View(products);
        }
    }
}
