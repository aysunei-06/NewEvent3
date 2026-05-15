using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewEvent.Models;

namespace NewEvent.Areas.admin.Controllers
{
    [Area("admin")]
    public class SpeakersController : Controller
    {
        public readonly DAL.AppDBContext _context;
        public SpeakersController(DAL.AppDBContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Speakers> speaker = _context.Speakers.ToList();
            return View(speaker);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Speakers speaker)
        {
            if (ModelState.IsValid)
            {
                _context.Speakers.Add(speaker);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(speaker);
        }
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null)
                return NotFound();

            var speaker = await _context.Speakers.FindAsync(id);
            if (speaker == null)
                return NotFound();

            return View(speaker);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id,   Speakers speaker)
        {
            if (id != speaker.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(speaker);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(speaker);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _context.Speakers.FirstOrDefaultAsync(m => m.Id == id);
            if (member == null)
                return NotFound();

            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var speaker = await _context.Speakers.FindAsync(id);
            if (speaker != null)
            {
                _context.Speakers.Remove(speaker);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null)
                return NotFound();

            var speaker = await _context.Speakers.FirstOrDefaultAsync(m => m.Id == id);

            if (speaker == null)
                return NotFound();

            return View(speaker);
        }
    }

}

