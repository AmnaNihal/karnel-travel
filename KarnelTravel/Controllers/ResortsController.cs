using KarnelTravel.Data;
using KarnelTravel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravel.Controllers
{
    public class ResortsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResortsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: resorts
        public async Task<IActionResult> Index()
        {
            return View(await _context.Resorts.ToListAsync());
        }

        // GET: resorts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Resorts == null)
            {
                return NotFound();
            }

            var resort = await _context.Resorts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resort == null)
            {
                return NotFound();
            }

            return View(resort);
        }

        // GET: resorts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: resorts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Resort resort)
        {
            if (ModelState.IsValid)
            {
                if (resort.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + resort.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await resort.ImageFile.CopyToAsync(stream);
                    }

                    resort.ImagePath = "/uploads/" + uniqueFileName;
                }

                _context.Add(resort);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(resort);
        }

        // GET: resorts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Resorts == null)
            {
                return NotFound();
            }

            var resort = await _context.Resorts.FindAsync(id);
            if (resort == null)
            {
                return NotFound();
            }
            return View(resort);
        }

        // POST: resorts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Resort resort)
        {
            if (id != resort.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Handle new image if uploaded
                    if (resort.ImageFile != null)
                    {
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                        Directory.CreateDirectory(uploadsFolder);

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + resort.ImageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await resort.ImageFile.CopyToAsync(stream);
                        }

                        resort.ImagePath = "/uploads/" + uniqueFileName;
                    }

                    _context.Update(resort);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Resorts.Any(e => e.Id == resort.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(resort);
        }

        private bool resortExists(object id)
        {
            throw new NotImplementedException();
        }

        // GET: resorts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Resorts == null)
            {
                return NotFound();
            }

            var resort = await _context.Resorts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resort == null)
            {
                return NotFound();
            }

            return View(resort);
        }

        // POST: resorts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Resorts == null)
            {
                return Problem("Entity set 'ApplicationDbContext.resorts'  is null.");
            }
            var resort = await _context.Resorts.FindAsync(id);
            if (resort != null)
            {
                _context.Resorts.Remove(resort);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool resortExists(int id)
        {
            return (_context.Resorts?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
