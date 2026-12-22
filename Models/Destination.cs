using System.ComponentModel.DataAnnotations;

namespace GoTrip.Models
{
    // One travel city in the catalogue.
    public class Destination
    {
        [Key]
        [MaxLength(50)]
        public string Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Name { get; set; }

        [Required]
        [MaxLength(80)]
        public string Country { get; set; }

        [MaxLength(40)]
        public string Region { get; set; }

        [MaxLength(40)]
        public string Type { get; set; }

        [MaxLength(40)]
        public string Budget { get; set; }

        public int DailyBudget { get; set; }

        [MaxLength(200)]
        public string ImageKey { get; set; }

        [MaxLength(400)]
        public string Description { get; set; }

        [MaxLength(400)]
        public string Highlights { get; set; }

        public List<TravelActivity> Activities { get; set; } = new List<TravelActivity>();
        public List<Flight> Flights { get; set; } = new List<Flight>();
        public List<Hotel> Hotels { get; set; } = new List<Hotel>();
    }
}
