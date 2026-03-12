namespace KarnelTravel.Models
{
    public class SearchResultView
    {
        public string? SelectedCategory { get; set; }
        public string? City { get; set; }
        public int? MinRating { get; set; }
        public bool? Availability { get; set; }
        public List<Hotel>? Hotels { get; set; }
        public List<Restaurant>? Restaurants { get; set; }
        public List<Resort>? Resorts { get; set; }
        public List<TravelPackage>? TravelPackages { get; set; }

        public List<TouristSpot>? TouristSpots { get; set; }
        public List<TravelInfo>? TravelInfos { get; set; }
    }
}
