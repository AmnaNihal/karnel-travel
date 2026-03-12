using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravel.Models
{
    public class TouristSpot
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Location { get; set; }
        public required string City { get; set; }
        public required string Description { get; set; }
        public int Rating { get; set; }
       
        public string? ImagePath { get; set; }

      
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public required string Category { get; set; }
    }
}
