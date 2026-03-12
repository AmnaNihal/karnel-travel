using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravel.Models
{
    public class TravelInfo
    {
       
            public int Id { get; set; }


            public required string Title { get; set; }

            public required string? Description { get; set; }

            public required string? ImagePath { get; set; }

            public required string Category { get; set; }

        [NotMapped]
            public IFormFile? ImageFile { get; set; }

            public required decimal? Cost { get; set; }  // Optional: for paid tours or packages 


    }
}
