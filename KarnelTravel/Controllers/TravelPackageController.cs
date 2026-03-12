using KarnelTravel.Data;
using KarnelTravel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravel.Controllers
{
    public class TravelPackageController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public TravelPackageController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var packages = await _context.TravelPackages.ToListAsync();
            return View(packages);
        }

        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var package = await _context.TravelPackages.FirstOrDefaultAsync(p => p.Id == id);

            if (package == null)
                return NotFound(); // this prevents null from going to the view

            return View(package); // ✅ must pass a non-null TravelPackage model
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TravelPackage package)
        {
            if (ModelState.IsValid)
            {
                if (package.ImgFile != null)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string fileName = Path.GetFileNameWithoutExtension(package.ImgFile.FileName);
                    string extension = Path.GetExtension(package.ImgFile.FileName);
                    package.ImageName = fileName = fileName + DateTime.Now.ToString("yyyyMMddHHmmssfff") + extension;
                    string path = Path.Combine(wwwRootPath + "/uploads/", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await package.ImgFile.CopyToAsync(stream);
                    }
                }

                _context.Add(package);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(package);
        }


        public async Task<IActionResult> UserView()
        {
            var availablePackages = await _context.TravelPackages
                .Where(p => p.Availability)
                .ToListAsync();

            return View(availablePackages);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var travelPackage = await _context.TravelPackages.FindAsync(id);
            if (travelPackage == null)
                return NotFound();

            return View(travelPackage);
        }



        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var package = await _context.TravelPackages.FindAsync(id);
            if (package == null)
                return NotFound();

            return View(package);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TravelPackage package)
        {
            if (id != package.Id)
                return NotFound();

            if (package.ImgFile == null || package.ImgFile.Length == 0)
            {
                ModelState.AddModelError("ImgFile", "Please select an image.");
                return View(package);
            }

            if (ModelState.IsValid)
            {
                // Save new image
                string wwwRootPath = _hostEnvironment.WebRootPath;
                string fileName = Path.GetFileNameWithoutExtension(package.ImgFile.FileName);
                string extension = Path.GetExtension(package.ImgFile.FileName);
                fileName = fileName + DateTime.Now.ToString("yyyyMMddHHmmssfff") + extension;

                string path = Path.Combine(wwwRootPath + "/uploads/", fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await package.ImgFile.CopyToAsync(stream);
                }

                package.ImageName = fileName;

                try
                {
                    _context.Update(package);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index)); // ✅ THIS WILL REDIRECT
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TravelPackages.Any(e => e.Id == package.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            return View(package);
        }







        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var travelPackage = await _context.TravelPackages.FindAsync(id);
            if (travelPackage != null)
            {
                _context.TravelPackages.Remove(travelPackage);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


    }
}
