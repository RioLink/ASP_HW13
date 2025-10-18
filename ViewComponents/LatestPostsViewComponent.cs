using Microsoft.AspNetCore.Mvc;

namespace ASP_HW13.ViewComponents
{
    public class LatestPostsViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(bool compact = false)
        {
            var posts = new List<string>
            {
                "Новинка! Знижки на ноутбуки",
                "Як вибрати монітор у 2025 році",
                "ТОП-5 аксесуарів для геймерів"
            };

            string view = compact ? "Compact" : "Default";
            return await Task.FromResult(View(view, posts));
        }
    }
}
