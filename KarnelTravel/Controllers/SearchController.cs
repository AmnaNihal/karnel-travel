using KarnelTravel.Data;
using KarnelTravel.Models;
using Microsoft.AspNetCore.Mvc;

namespace KarnelTravel.Controllers
{
    public class SearchController : Controller
    {

        private readonly ApplicationDbContext _context;
       

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Index(string? category, string? city, DateTime? checkIn, DateTime? checkOut,
                             int adults = 1, int kids = 0, int? minRating = null, bool? availability = null)
        {
            var viewModel = new SearchResultView
            {
                SelectedCategory = category,
                City = city,
                MinRating = minRating,
                Availability = availability,

                Hotels = (category == "Hotel" || string.IsNullOrEmpty(category))
                    ? _context.Hotels
                        .Where(h =>
                            (string.IsNullOrEmpty(city) || h.City.Contains(city)) &&
                            (!minRating.HasValue || h.Rating >= minRating) &&
                            (!availability.HasValue || h.Availability == availability))
                        .ToList()
                    : null,

                Restaurants = (category == "Restaurant" || string.IsNullOrEmpty(category))
                    ? _context.Restaurants
                        .Where(r =>
                            (string.IsNullOrEmpty(city) || r.City.Contains(city)) &&
                            (!minRating.HasValue || r.Rating >= minRating) &&
                            (!availability.HasValue || r.Availability == availability))
                        .ToList()
                    : null,

                Resorts = (category == "Resort" || string.IsNullOrEmpty(category))
                    ? _context.Resorts
                        .Where(r =>
                            (string.IsNullOrEmpty(city) || r.City.Contains(city)) &&
                            (!minRating.HasValue || r.Rating >= minRating) &&
                            (!availability.HasValue || r.Availability == availability))
                        .ToList()
                    : null,

                TouristSpots = (category == "TouristSpot" || string.IsNullOrEmpty(category))
                    ? _context.TouristSpots
                        .Where(t =>
                            (string.IsNullOrEmpty(city) || t.City.Contains(city)) &&
                            (!minRating.HasValue || t.Rating >= minRating))
                        .ToList()
                    : null,

                TravelPackages = _context.TravelPackages.ToList() // Optional filter here later
            };

            ViewBag.City = city;

            ViewBag.Cities = _context.Hotels.Select(h => h.City)
                .Union(_context.Restaurants.Select(r => r.City))
                .Union(_context.Resorts.Select(r => r.City))
                .Union(_context.TouristSpots.Select(t => t.City))
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            return View(viewModel);
        }


    }
}
