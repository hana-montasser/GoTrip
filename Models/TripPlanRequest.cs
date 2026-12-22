using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GoTrip.Models
{
    // JSON body sent by the trip planner page.
    public class TripPlanRequest
    {
        [Required(ErrorMessage = "Please choose a destination.")]
        public string DestinationId { get; set; }

        [Required(ErrorMessage = "Please choose a start date.")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "Please choose an end date.")]
        public DateTime? EndDate { get; set; }

        [Range(1, 10, ErrorMessage = "Number of travellers must be between 1 and 10.")]
        public int Travelers { get; set; } = 1;

        [Required(ErrorMessage = "Please choose a flight.")]
        public string FlightId { get; set; }

        [Required(ErrorMessage = "Please choose a hotel.")]
        public string HotelId { get; set; }

        public List<TripDayRequest> Days { get; set; } = new List<TripDayRequest>();
    }

    public class TripDayRequest
    {
        public int Day { get; set; }
        public List<string> ActivityIds { get; set; } = new List<string>();
    }

    public class FavoriteRequest
    {
        [Required]
        public string DestinationId { get; set; }
    }
}
