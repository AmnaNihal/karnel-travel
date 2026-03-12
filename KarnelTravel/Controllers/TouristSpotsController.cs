using KarnelTravel.Data;
using KarnelTravel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravel.Controllers
{
    public class TouristSpotsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TouristSpotsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TouristSpots
        public async Task<IActionResult> Index()
        {
            return View(await _context.TouristSpots.ToListAsync());
        }

        // GET: TouristSpots/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.TouristSpots == null)
            {
                return NotFound();
            }

            var touristSpot = await _context.TouristSpots
                .FirstOrDefaultAsync(m => m.Id == id);
            if (touristSpot == null)
            {
                return NotFound();
            }

            return View(touristSpot);
        }

        // GET: TouristSpots/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TouristSpots/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TouristSpot touristSpot)
        {
            if (ModelState.IsValid)
            {
                if (touristSpot.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + touristSpot.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await touristSpot.ImageFile.CopyToAsync(stream);
                    }

                    touristSpot.ImagePath = "/uploads/" + uniqueFileName;
                }

                _context.Add(touristSpot);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(touristSpot);
        }


        // GET: TouristSpots/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.TouristSpots == null)
            {
                return NotFound();
            }

            var touristSpot = await _context.TouristSpots.FindAsync(id);
            if (touristSpot == null)
            {
                return NotFound();
            }
            return View(touristSpot);
        }

        // POST: TouristSpots/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TouristSpot touristSpot)
        {
            if (id != touristSpot.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (touristSpot.ImageFile != null)
                    {
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                        Directory.CreateDirectory(uploadsFolder);

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + touristSpot.ImageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await touristSpot.ImageFile.CopyToAsync(stream);
                        }

                        touristSpot.ImagePath = "/uploads/" + uniqueFileName;
                    }

                    _context.Update(touristSpot);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TouristSpots.Any(e => e.Id == touristSpot.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(touristSpot);
        }


        // GET: TouristSpots/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.TouristSpots == null)
            {
                return NotFound();
            }

            var touristSpot = await _context.TouristSpots
                .FirstOrDefaultAsync(m => m.Id == id);
            if (touristSpot == null)
            {
                return NotFound();
            }

            return View(touristSpot);
        }

        // POST: TouristSpots/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var touristspot = await _context.TouristSpots.FindAsync(id);
            if (touristspot != null)
            {
                if (!string.IsNullOrEmpty(touristspot.ImagePath))
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", touristspot.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(path))
                        System.IO.File.Delete(path);
                }

                _context.TouristSpots.Remove(touristspot);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


        private bool TouristSpotExists(int id)
        {
            return (_context.TouristSpots?.Any(e => e.Id == id)).GetValueOrDefault();
        }

    }
}
