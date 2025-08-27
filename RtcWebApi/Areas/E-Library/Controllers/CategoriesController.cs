using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Data;
using RtcWebApi.Areas.ELibrary.Models;

namespace RtcWebApi.Areas.ELibrary.Controllers
{
    [Area("E-Library")]
    public class CategoriesController : Controller
    {
        private readonly RtcWebApiDbContext _context;

        public CategoriesController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: E-Library/Categories
        public async Task<IActionResult> Index()
        {
            return View(await _context.Categories.ToListAsync());
        }

        // GET: E-Library/Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: E-Library/Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: E-Library/Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: E-Library/Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: E-Library/Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: E-Library/Categories/Delete/5
        // UPDATED with safety check
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .Include(c => c.LearningResources) // Eagerly load the related resources
                .FirstOrDefaultAsync(m => m.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            // Safety Check: Check if any resources are using this category
            if (category.LearningResources.Any())
            {
                // If yes, pass an error message to the view
                ViewData["ErrorMessage"] = $"The category '{category.Name}' cannot be deleted because it is assigned to {category.LearningResources.Count()} resource(s). Please reassign them first.";
            }

            return View(category);
        }

        // POST: E-Library/Categories/Delete/5
        // UPDATED with final safety check
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
                                         .Include(c => c.LearningResources)
                                         .FirstOrDefaultAsync(c => c.Id == id);

            if (category != null)
            {
                // Final Safety Check
                if (category.LearningResources.Any())
                {
                    // If the category is still in use, return to the view with an error
                    ViewData["ErrorMessage"] = $"The category '{category.Name}' cannot be deleted because it is in use.";
                    return View(category);
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}