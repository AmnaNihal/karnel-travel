using KarnelTravel.Data;
using KarnelTravel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravel.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create(int packageId)
        {
            // 🔍 Check if a valid TravelPackage with that ID exists
            var packageExists = _context.TravelPackages.Any(p => p.Id == packageId);
            if (!packageExists)
            {
                return NotFound(); // ⛔ stops user from booking a non-existent package
            }

            // ✅ Proceed with booking object setup
            var booking = new Booking
            {
                TravelPackageId = packageId,
                TravelDate = DateTime.Now.AddDays(7),
                UserName = string.Empty,
                Email = string.Empty
            };

            return View(booking);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                TempData["BookingSuccess"] = "🎉 Your booking has been confirmed! We’ll contact you shortly."; 

                return RedirectToAction("UserView", "TravelPackage");
            } 
            return View(booking);
        }



        public async Task<IActionResult> Index()
        {
            var bookings = await _context.Bookings.Include(b => b.TravelPackage).ToListAsync();
            return View(bookings);
        }


        //[Authorize(Roles = "User")]
        //[HttpGet]
        //public async Task<IActionResult> MyBookings()
        //{
        //    var userEmail = User?.Identity?.Name;

        //    if (string.IsNullOrWhiteSpace(userEmail))
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }


        //    var bookings = await _context.Bookings
        //        .Include(b => b.TravelPackage)
        //        .Where(b => b.Email == userEmail)
        //        .ToListAsync();

        //    return View(bookings);
        //}


    }
}
