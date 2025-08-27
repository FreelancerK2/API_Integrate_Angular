using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Data;
using RtcWebApi.Areas.ELibrary.Models;

namespace RtcWebApi.Areas.ELibrary.Controllers
{
    [Area("E-Library")]
    public class LearningResourcesController : Controller
    {
        private readonly RtcWebApiDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public LearningResourcesController(RtcWebApiDbContext context, IWebHostEnvironment webHostEnvironment)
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
                new SelectListItem { Text = "Category (Z-A)", Value = "category_desc" },
                new SelectListItem { Text = "Type (A-Z)", Value = "type" },
                new SelectListItem { Text = "Type (Z-A)", Value = "type_desc" },
            };

            var resources = _context.LearningResources
                                    .Where(r => r.ResourceType != ResourceType.Book)
                                    .Include(r => r.Category)
                                    .Include(r => r.Tags) // Eagerly load tags for display
                                    .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                resources = resources.Where(r => r.Title.Contains(searchString)
                                               || (r.Author != null && r.Author.Contains(searchString))
                                               || (r.Description != null && r.Description.Contains(searchString)));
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
                case "type":
                    resources = resources.OrderBy(r => r.ResourceType);
                    break;
                case "type_desc":
                    resources = resources.OrderByDescending(r => r.ResourceType);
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
            var learningResource = await _context.LearningResources
                                                 .Include(l => l.Category)
                                                 .Include(l => l.Tags)
                                                 .FirstOrDefaultAsync(m => m.Id == id);

            if (learningResource == null || learningResource.ResourceType == ResourceType.Book) return NotFound();

            learningResource.ViewCount++;
            _context.Update(learningResource);
            await _context.SaveChangesAsync();
            return View(learningResource);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LearningResource learningResource, IFormFile? assetFile, IFormFile? coverImageFile, string tags)
        {
            if (learningResource.ResourceType == ResourceType.Book)
            {
                ModelState.AddModelError("ResourceType", "Books cannot be created here. Please use the 'Manage Books' section.");
            }

            if (ModelState.IsValid)
            {
                if (assetFile != null) { learningResource.AssetUrl = await SaveFile(assetFile, "materials"); }
                if (coverImageFile != null) { learningResource.CoverImageUrl = await SaveFile(coverImageFile, "covers"); }

                await UpdateResourceTags(learningResource, tags);

                _context.Add(learningResource);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", learningResource.CategoryId);
            return View(learningResource);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var learningResource = await _context.LearningResources
                                                 .Include(lr => lr.Tags)
                                                 .FirstOrDefaultAsync(lr => lr.Id == id);

            if (learningResource == null || learningResource.ResourceType == ResourceType.Book) return NotFound();

            ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", learningResource.CategoryId);
            return View(learningResource);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ResourceType,CategoryId,Description,Author,Publisher,PublishedDate,ISBN")] LearningResource learningResource, IFormFile? assetFile, IFormFile? coverImageFile, string tags)
        {
            if (id != learningResource.Id) return NotFound();

            if (learningResource.ResourceType == ResourceType.Book)
            {
                ModelState.AddModelError("ResourceType", "Resources cannot be changed to type 'Book'.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var resourceToUpdate = await _context.LearningResources
                                                         .Include(lr => lr.Tags)
                                                         .FirstOrDefaultAsync(lr => lr.Id == id);
                    if (resourceToUpdate == null) return NotFound();

                    _context.Entry(resourceToUpdate).CurrentValues.SetValues(learningResource);

                    if (assetFile != null)
                    {
                        DeleteFile(resourceToUpdate.AssetUrl);
                        resourceToUpdate.AssetUrl = await SaveFile(assetFile, "materials");
                    }
                    if (coverImageFile != null)
                    {
                        DeleteFile(resourceToUpdate.CoverImageUrl);
                        resourceToUpdate.CoverImageUrl = await SaveFile(coverImageFile, "covers");
                    }

                    await UpdateResourceTags(resourceToUpdate, tags);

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
            var learningResource = await _context.LearningResources
                                                 .Include(l => l.Category)
                                                 .FirstOrDefaultAsync(m => m.Id == id);
            if (learningResource == null || learningResource.ResourceType == ResourceType.Book) return NotFound();
            return View(learningResource);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var learningResource = await _context.LearningResources.FindAsync(id);
            if (learningResource != null)
            {
                DeleteFile(learningResource.AssetUrl);
                DeleteFile(learningResource.CoverImageUrl);
                _context.LearningResources.Remove(learningResource);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LearningResourceExists(int id)
        {
            return _context.LearningResources.Any(e => e.Id == id);
        }

        private async Task<string> SaveFile(IFormFile file, string subfolder)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", subfolder);
            Directory.CreateDirectory(uploadsFolder);
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return $"/uploads/{subfolder}/{uniqueFileName}";
        }

        private void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;
            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        private async Task UpdateResourceTags(LearningResource resource, string? tagsString)
        {
            if (_context.Entry(resource).State != EntityState.Detached && !_context.Entry(resource).Collection(r => r.Tags).IsLoaded)
            {
                await _context.Entry(resource).Collection(r => r.Tags).LoadAsync();
            }

            if (string.IsNullOrWhiteSpace(tagsString))
            {
                resource.Tags.Clear();
                return;
            }

            var tagNames = tagsString.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim().ToLower()).Distinct().ToList();
            var existingTags = await _context.Tags.Where(t => tagNames.Contains(t.Name)).ToListAsync();
            var existingTagNames = existingTags.Select(t => t.Name);
            var newTagNames = tagNames.Except(existingTagNames);
            var newTags = newTagNames.Select(name => new Tag { Name = name }).ToList();

            resource.Tags.Clear();
            foreach (var tag in existingTags.Concat(newTags))
            {
                resource.Tags.Add(tag);
            }
        }
    }
}