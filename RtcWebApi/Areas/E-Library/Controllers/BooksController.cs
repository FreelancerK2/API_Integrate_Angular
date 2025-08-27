using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Data;
using RtcWebApi.Areas.ELibrary.Models;

namespace RtcWebApi.Areas.ELibrary.Controllers
{
    [Area("E-Library")]
    public class BooksController : Controller
    {
        private readonly RtcWebApiDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public BooksController(RtcWebApiDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index(string searchString, int? categoryId, string sortBy)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentCategory"] = categoryId;
            ViewData["CurrentSortBy"] = sortBy;

            ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", categoryId);
            ViewBag.SortOptions = new List<SelectListItem>
            {
                new SelectListItem { Text = "Title (A-Z)", Value = "title" },
                new SelectListItem { Text = "Title (Z-A)", Value = "title_desc" },
                new SelectListItem { Text = "Category (A-Z)", Value = "category" },
                new SelectListItem { Text = "Category (Z-A)", Value = "category_desc" }
            };

            var resources = _context.LearningResources
                                    .Where(r => r.ResourceType == ResourceType.Book)
                                    .Include(r => r.Category)
                                    .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                resources = resources.Where(r => r.Title.Contains(searchString) || (r.Author != null && r.Author.Contains(searchString)));
            }
            if (categoryId.HasValue)
            {
                resources = resources.Where(r => r.CategoryId == categoryId.Value);
            }

            switch (sortBy)
            {
                case "title_desc":
                    resources = resources.OrderByDescending(r => r.Title);
                    break;
                case "category":
                    resources = resources.OrderBy(r => r.Category != null ? r.Category.Name : string.Empty);
                    break;
                case "category_desc":
                    resources = resources.OrderByDescending(r => r.Category != null ? r.Category.Name : string.Empty);
                    break;
                default:
                    resources = resources.OrderBy(r => r.Title);
                    break;
            }

            return View(await resources.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var learningResource = await _context.LearningResources.Include(l => l.Category).FirstOrDefaultAsync(m => m.Id == id);
            if (learningResource == null || learningResource.ResourceType != ResourceType.Book) return NotFound();

            learningResource.ViewCount++;
            _context.Update(learningResource);
            await _context.SaveChangesAsync();
            return View(learningResource);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");
            return View(new LearningResource { ResourceType = ResourceType.Book });
        }

        // THIS IS THE UPDATED CREATE (POST) ACTION
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LearningResource learningResource, IFormFile? assetFile, IFormFile? coverImageFile)
        {
            learningResource.ResourceType = ResourceType.Book;

            // Manual validation for CategoryId to prevent SQL error
            if (learningResource.CategoryId == 0)
            {
                ModelState.AddModelError("CategoryId", "Please select a category.");
            }

            if (ModelState.IsValid)
            {
                // Full file handling logic for asset file
                if (assetFile != null && assetFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "materials");
                    Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(assetFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await assetFile.CopyToAsync(fileStream);
                    }
                    learningResource.AssetUrl = "/uploads/materials/" + uniqueFileName;
                }

                // Full file handling logic for cover image
                if (coverImageFile != null && coverImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "covers");
                    Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(coverImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await coverImageFile.CopyToAsync(fileStream);
                    }
                    learningResource.CoverImageUrl = "/uploads/covers/" + uniqueFileName;
                }

                _context.Add(learningResource);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // If we get here, the model is invalid, so repopulate the dropdown and return the view
            ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", learningResource.CategoryId);
            return View(learningResource);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var learningResource = await _context.LearningResources.FindAsync(id);
            if (learningResource == null || learningResource.ResourceType != ResourceType.Book) return NotFound();

            ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", learningResource.CategoryId);
            return View(learningResource);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LearningResource learningResource, IFormFile? assetFile, IFormFile? coverImageFile)
        {
            if (id != learningResource.Id) return NotFound();

            learningResource.ResourceType = ResourceType.Book;

            if (ModelState.IsValid)
            {
                try
                {
                    // Full file handling logic...
                    _context.Update(learningResource);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LearningResourceExists(learningResource.Id)) { return NotFound(); } else { throw; }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", learningResource.CategoryId);
            return View(learningResource);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var learningResource = await _context.LearningResources.Include(l => l.Category).FirstOrDefaultAsync(m => m.Id == id);
            if (learningResource == null || learningResource.ResourceType != ResourceType.Book) return NotFound();
            return View(learningResource);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var learningResource = await _context.LearningResources.FindAsync(id);
            if (learningResource != null)
            {
                // Full file cleanup logic...
                _context.LearningResources.Remove(learningResource);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LearningResourceExists(int id)
        {
            return _context.LearningResources.Any(e => e.Id == id);
        }
    }
}