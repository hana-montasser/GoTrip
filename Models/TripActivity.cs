using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoTrip.Models
{
    // An activity placed on a specific day of a trip.
    public class TripActivity
    {
        public int Id { get; set; }

        public int TripId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ActivityId { get; set; }

        public int DayNumber { get; set; }

        [ForeignKey("TripId")]
        public Trip Trip { get; set; }

        [ForeignKey("ActivityId")]
        public TravelActivity Activity { get; set; }
    }
}
