using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Data;
using RtcWebApi.Areas.ELibrary.Models;

namespace RtcWebApi.Areas.ELibrary.Controllers
{
    [Area("E-Library")]
    public class ReportsController : Controller
    {
        private readonly RtcWebApiDbContext _context;

        public ReportsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // --- 1. Most Viewed Materials Report (no change) ---
            var mostViewed = await _context.LearningResources
                .OrderByDescending(r => r.ViewCount)
                .Take(10)
                .ToListAsync();

            // --- 2. Most Active Categories Report (no change) ---
            var mostActive = await _context.Categories
                .Select(c => new CategoryActivityReport
                {
                    CategoryName = c.Name,
                    TotalViews = c.LearningResources.Sum(lr => lr.ViewCount)
                })
                .OrderByDescending(c => c.TotalViews)
                .Take(10)
                .ToListAsync();

            // --- 3. Recent Uploads Report (no change) ---
            var recentUploads = await _context.LearningResources
                .Include(r => r.Category)
                .OrderByDescending(r => r.Id)
                .Take(10)
                .ToListAsync();

            // --- 4. NEW: Breakdown by Author Report ---
            var authorReport = await _context.LearningResources
                .Where(r => !string.IsNullOrEmpty(r.Author)) // Only include resources that have an author
                .GroupBy(r => r.Author) // Group them by the author's name
                .Select(g => new AuthorReport // Create a new report object for each author
                {
                    AuthorName = g.Key ?? string.Empty,
                    ResourceCount = g.Count()
                })
                .OrderByDescending(a => a.ResourceCount) // Show the most prolific authors first
                .Take(10) // Limit to the top 10
                .ToListAsync();

            // --- Populate the ViewModel ---
            var viewModel = new ReportsViewModel
            {
                MostViewedResources = mostViewed,
                MostActiveCategories = mostActive,
                RecentUploads = recentUploads,
                AuthorReport = authorReport // Add the new report data
            };

            return View(viewModel);
        }
    }
}