using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Data;
using RtcWebApi.Areas.ELibrary.Models;

namespace RtcWebApi.Areas.ELibrary.Controllers
{
    [Area("E-Library")]
    public class HomeController : Controller
    {
        private readonly RtcWebApiDbContext _context;

        public HomeController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // --- NEW: Prepare Data for Grouped Bar Chart (Resource Types by Category) ---

            var chartData = await _context.Categories
                .Select(category => new
                {
                    CategoryName = category.Name,
                    Books = category.LearningResources.Count(lr => lr.ResourceType == ResourceType.Book),
                    Pdfs = category.LearningResources.Count(lr => lr.ResourceType == ResourceType.PDF),
                    Videos = category.LearningResources.Count(lr => lr.ResourceType == ResourceType.Video),
                    Articles = category.LearningResources.Count(lr => lr.ResourceType == ResourceType.Article)
                })
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            // Pass the category names (e.g., "Programming", "History") as labels
            ViewBag.ChartLabels = chartData.Select(d => d.CategoryName).ToList();

            // Create a structured object for the different data series
            var datasets = new
            {
                Books = chartData.Select(d => d.Books).ToList(),
                Pdfs = chartData.Select(d => d.Pdfs).ToList(),
                Videos = chartData.Select(d => d.Videos).ToList(),
                Articles = chartData.Select(d => d.Articles).ToList()
            };

            // Pass the datasets object to the view
            ViewBag.ChartDatasets = datasets;


            // --- ViewModel for stats and recent items remains the same ---
            var viewModel = new DashboardViewModel
            {
                TotalResources = await _context.LearningResources.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                TotalBooks = await _context.LearningResources.CountAsync(r => r.ResourceType == ResourceType.Book),
                TotalPdfs = await _context.LearningResources.CountAsync(r => r.ResourceType == ResourceType.PDF),
                TotalVideos = await _context.LearningResources.CountAsync(r => r.ResourceType == ResourceType.Video),
                RecentlyAddedResources = await _context.LearningResources
                                                        .Include(r => r.Category)
                                                        .OrderByDescending(r => r.Id)
                                                        .Take(5)
                                                        .ToListAsync()
            };

            return View(viewModel);
        }
    }
}