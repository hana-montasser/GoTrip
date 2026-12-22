using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoTrip.Models
{
    // A saved trip plan for one logged-in user.
    public class Trip
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string DestinationId { get; set; }

        [MaxLength(50)]
        public string FlightId { get; set; }

        [MaxLength(50)]
        public string HotelId { get; set; }

        [Required(ErrorMessage = "Please choose a start date.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Please choose an end date.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Range(1, 10, ErrorMessage = "Number of travellers must be between 1 and 10.")]
        public int Travelers { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("DestinationId")]
        public Destination Destination { get; set; }

        [ForeignKey("FlightId")]
        public Flight Flight { get; set; }

        [ForeignKey("HotelId")]
        public Hotel Hotel { get; set; }

        public List<TripActivity> TripActivities { get; set; } = new List<TripActivity>();
    }
}
