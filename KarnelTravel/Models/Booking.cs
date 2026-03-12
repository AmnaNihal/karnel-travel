using System.ComponentModel.DataAnnotations;

namespace KarnelTravel.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int TravelPackageId { get; set; }
        public TravelPackage? TravelPackage { get; set; }


        public required string UserName { get; set; }

        [EmailAddress]
        public required string Email { get; set; }

        
        public int PeopleCount { get; set; }

       
        public DateTime TravelDate { get; set; }

        public DateTime BookedAt { get; set; } = DateTime.Now;
    }
}
