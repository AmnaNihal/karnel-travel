using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravel.Models
{
    public class Hotel
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        
        public required string City { get; set; }

        public required string Location { get; set; }
        public decimal PricePerNight { get; set; }
        public float Rating { get; set; }
        public bool Availability { get; set; }
        public required string Description { get; set; }
        // ✅ Store the image path in the database
        public string? ImagePath { get; set; }

        // ✅ Use this for upload only (not stored in DB)
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
