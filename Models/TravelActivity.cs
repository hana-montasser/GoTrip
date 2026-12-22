using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoTrip.Models
{
    // One thing a visitor can do in a destination.
    public class TravelActivity
    {
        [Key]
        [MaxLength(50)]
        public string Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string DestinationId { get; set; }

        [Required]
        [MaxLength(120)]
        public string Name { get; set; }

        [MaxLength(40)]
        public string Category { get; set; }

        [MaxLength(40)]
        public string Duration { get; set; }

        public int Price { get; set; }

        [MaxLength(400)]
        public string Description { get; set; }

        [MaxLength(250)]
        public string ImageKey { get; set; }

        [ForeignKey("DestinationId")]
        public Destination Destination { get; set; }
    }
}
