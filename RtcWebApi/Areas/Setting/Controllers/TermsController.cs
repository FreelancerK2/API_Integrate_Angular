using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.Setting.Models;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.Setting.Controllers
{
    [Area("Setting")]
    public class TermsController : Controller
    {
        private readonly RtcWebApiDbContext _context;

        public TermsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _context.Terms.FirstOrDefaultAsync();
            return View(data ?? new Terms());
        }

        [HttpPost]
        public async Task<IActionResult> Index(Terms model)
        {
            var terms = await _context.Terms.FirstOrDefaultAsync();
            if (terms == null)
                _context.Terms.Add(model);
            else
                terms.Content = model.Content;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}