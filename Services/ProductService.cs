using ASP_HW13.Models;

namespace ASP_HW13.Services
{
    public class ProductService : IProductService
    {
        public List<Product> GetTopProducts() => new()
        {
            new() { Name="Телевізор", Description="4K UHD Smart TV", Price=45000, ImageUrl="/images/tv.jpg" },
            new() { Name="Монітор", Description="27'' QHD", Price=15000, ImageUrl="/images/monitor.jpg" },
            new() { Name="Ноутбук", Description="Gaming", Price=50000, ImageUrl="/images/laptop.jpg" }
        };
    }
}
