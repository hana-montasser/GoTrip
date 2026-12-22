using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoTrip.Models
{
    // Sample flight option used for comparison only.
    public class Flight
    {
        [Key]
        [MaxLength(50)]
        public string Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string DestinationId { get; set; }

        [MaxLength(80)]
        public string Airline { get; set; }

        [MaxLength(40)]
        public string Code { get; set; }

        [MaxLength(80)]
        public string FromCity { get; set; }

        [MaxLength(80)]
        public string ToCity { get; set; }

        [MaxLength(20)]
        public string Depart { get; set; }

        [MaxLength(20)]
        public string Arrive { get; set; }

        [MaxLength(20)]
        public string Duration { get; set; }

        [MaxLength(40)]
        public string Stops { get; set; }

        public int Price { get; set; }

        [MaxLength(400)]
        public string ImageUrl { get; set; }

        [ForeignKey("DestinationId")]
        public Destination Destination { get; set; }
    }
}
