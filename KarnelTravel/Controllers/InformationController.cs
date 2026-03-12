using KarnelTravel.Data;
using KarnelTravel.Models;
using Microsoft.AspNetCore.Mvc;

namespace KarnelTravel.Controllers
{
    public class InformationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InformationController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? sortOrder)
        {

            ViewBag.SortOrder = sortOrder;

            // Sort logic
            var hotels = _context.Hotels.AsQueryable();
            var restaurants = _context.Restaurants.AsQueryable();
            var resorts = _context.Resorts.AsQueryable();
            var packages = _context.TravelPackages.AsQueryable();

            switch (sortOrder)
            {
                case "price_desc":
                    hotels = hotels.OrderByDescending(h => h.PricePerNight);
                    restaurants = restaurants.OrderByDescending(r => r.AvgCostPerMeal);
                    resorts = resorts.OrderByDescending(r => r.PricePerNight);
                    packages = packages.OrderByDescending(p => p.Price);
                    break;

                case "price_asc":
                    hotels = hotels.OrderBy(h => h.PricePerNight);
                    restaurants = restaurants.OrderBy(r => r.AvgCostPerMeal);
                    resorts = resorts.OrderBy(r => r.PricePerNight);
                    packages = packages.OrderBy(p => p.Price);
                    break;

                case "name_asc":
                    hotels = hotels.OrderBy(h => h.Name);
                    restaurants = restaurants.OrderBy(r => r.Name);
                    resorts = resorts.OrderBy(r => r.Name);
                    packages = packages.OrderBy(p => p.PackageName);
                    break;

                case "name_desc":
                    hotels = hotels.OrderByDescending(h => h.Name);
                    restaurants = restaurants.OrderByDescending(r => r.Name);
                    resorts = resorts.OrderByDescending(r => r.Name);
                    packages = packages.OrderByDescending(p => p.PackageName);
                    break;
            }

            ViewBag.Hotels = hotels.ToList();
            ViewBag.Restaurants = restaurants.ToList();
            ViewBag.Resorts = resorts.ToList();
            ViewBag.TouristSpots = _context.TouristSpots.ToList();
            ViewBag.TravelPackages = packages.ToList();

            return View();
        }






        public IActionResult Hotels()
        {
            var hotels = _context.Hotels.ToList();
            return View(hotels);
        }

        public IActionResult Restaurants()
        {
            var restaurants = _context.Restaurants.ToList();
            return View(restaurants);
        }

        public IActionResult Resorts()
        {
            var resorts = _context.Resorts.ToList();
            return View(resorts);
        }

        public IActionResult TouristSpots()
        {
            var spots = _context.TouristSpots.ToList();
            return View(spots);
        }

        public IActionResult Transports()
        {
            var transports = _context.TravelInfos.ToList(); // Replace with your actual DbSet name
            return View(transports);
        }


        public IActionResult TravelPackages()
        {
            var packages = _context.TravelPackages.ToList();
            return View(packages);
        }


    }
}
