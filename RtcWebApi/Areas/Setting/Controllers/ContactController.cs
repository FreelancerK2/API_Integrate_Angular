using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.Setting.Models;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.Setting.Controllers
{

    namespace RtcWebApi.Areas.Setting.Controllers
    {
        [Area("Setting")]
        public class ContactController : Controller
        {
            private readonly RtcWebApiDbContext _context;

            public ContactController(RtcWebApiDbContext context)
            {
                _context = context;
            }

            public async Task<IActionResult> Index()
            {
                var contact = await _context.ContactInfos.FirstOrDefaultAsync();
                return View(contact ?? new ContactInfo());
            }

            [HttpPost]
            public async Task<IActionResult> Index(ContactInfo model)
            {
                var contact = await _context.ContactInfos.FirstOrDefaultAsync();
                if (contact == null)
                    _context.ContactInfos.Add(model);
                else
                {
                    contact.Address = model.Address;
                    contact.Email = model.Email;
                    contact.Phone = model.Phone;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
        }
    }

}
