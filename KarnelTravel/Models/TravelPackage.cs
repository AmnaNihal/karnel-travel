using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace KarnelTravel.Models
{
    public class TravelPackage
    {

        public int Id { get; set; }

       
        public required string PackageName { get; set; }

      
        public required string Destination { get; set; }

     
        public required string Duration { get; set; } // e.g., "5 Days / 4 Nights"

        [Required]
        [Range(0, 100000)]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        public bool Availability { get; set; } = true; // default to available


        public string? Inclusions { get; set; } // Comma-separated or HTML list

        public string? Exclusions { get; set; }

        public string? Itinerary { get; set; } // Can be rich text or HTML

        public string? ImageName { get; set; } // Saved filename of the uploaded image

        [NotMapped]
        public IFormFile? ImgFile { get; set; } // For image upload


    }
}
