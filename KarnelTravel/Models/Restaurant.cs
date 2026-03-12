using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravel.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Location { get; set; }
        public required string City { get; set; }
        public required string CuisineType { get; set; }
        public decimal AvgCostPerMeal { get; set; }
        public float Rating { get; set; }
        public bool Availability { get; set; }
        // ✅ Store the image path in the database
        public string? ImagePath { get; set; }

        // ✅ Use this for upload only (not stored in DB)
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
