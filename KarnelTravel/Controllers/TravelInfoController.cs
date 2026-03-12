using KarnelTravel.Data;
using KarnelTravel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravel.Controllers
{
    public class TravelInfoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TravelInfoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TravelInfos
        public async Task<IActionResult> Index()
        {
            return View(await _context.TravelInfos.ToListAsync());
        }

        // GET: TravelInfos/Create
        public IActionResult Create()
        {
            var categories = new List<string>();

            if (_context.Hotels.Any()) categories.Add("Hotel");
            if (_context.Restaurants.Any()) categories.Add("Restaurant");
            if (_context.Resorts.Any()) categories.Add("Resort");
            if (_context.TouristSpots.Any()) categories.Add("Tourist Spot");

            categories.Add("General");

            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Text = c,
                Value = c
            }).ToList();


            return View();
        }


        // GET: travels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.TravelInfos == null)
            {
                return NotFound();
            }

            var travel = await _context.TravelInfos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travel == null)
            {
                return NotFound();
            }

           

            return View(travel);
        }


        // POST: TravelInfos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TravelInfo travelInfo)
        {
            if (ModelState.IsValid)
            {
                if (travelInfo.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + travelInfo.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await travelInfo.ImageFile.CopyToAsync(stream);
                    }

                    travelInfo.ImagePath = "/uploads/" + uniqueFileName;
                }

                _context.Add(travelInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var categories = new List<string>();

            if (_context.Hotels.Any()) categories.Add("Hotel");
            if (_context.Restaurants.Any()) categories.Add("Restaurant");
            if (_context.Resorts.Any()) categories.Add("Resort");
            if (_context.TouristSpots.Any()) categories.Add("Tourist Spot");

            categories.Add("General");

            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Text = c,
                Value = c
            }).ToList();


            return View(travelInfo);
        }

        // GET: TravelInfos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var travelInfo = await _context.TravelInfos.FindAsync(id);
            if (travelInfo == null) return NotFound();

            var categories = new List<string>();

            if (_context.Hotels.Any()) categories.Add("Hotel");
            if (_context.Restaurants.Any()) categories.Add("Restaurant");
            if (_context.Resorts.Any()) categories.Add("Resort");
            if (_context.TouristSpots.Any()) categories.Add("Tourist Spot");

            categories.Add("General");

            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Text = c,
                Value = c
            }).ToList();


            return View(travelInfo);
        }

        // POST: TravelInfos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TravelInfo travelInfo)
        {
            if (id != travelInfo.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (travelInfo.ImageFile != null)
                    {
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                        Directory.CreateDirectory(uploadsFolder);

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + travelInfo.ImageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await travelInfo.ImageFile.CopyToAsync(stream);
                        }

                        travelInfo.ImagePath = "/uploads/" + uniqueFileName;
                    }

                    _context.Update(travelInfo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TravelInfos.Any(e => e.Id == travelInfo.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var categories = new List<string>();

            if (_context.Hotels.Any()) categories.Add("Hotel");
            if (_context.Restaurants.Any()) categories.Add("Restaurant");
            if (_context.Resorts.Any()) categories.Add("Resort");
            if (_context.TouristSpots.Any()) categories.Add("Tourist Spot");

            categories.Add("General");

            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Text = c,
                Value = c
            }).ToList();


            return View(travelInfo);
        }

        // GET: TravelInfos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var travelInfo = await _context.TravelInfos.FirstOrDefaultAsync(m => m.Id == id);
            if (travelInfo == null) return NotFound();

            return View(travelInfo);
        }

        // POST: TravelInfos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var travelInfo = await _context.TravelInfos.FindAsync(id);
            if (travelInfo != null)
            {
                // Delete the image file
                if (!string.IsNullOrEmpty(travelInfo.ImagePath))
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", travelInfo.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(path))
                        System.IO.File.Delete(path);
                }

                _context.TravelInfos.Remove(travelInfo);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // ✅ PUBLIC VIEW for homepage or menu
        [AllowAnonymous]
        public async Task<IActionResult> Public()
        {
            var infos = await _context.TravelInfos.ToListAsync();
            return View(infos);
        }


       



    }
}
