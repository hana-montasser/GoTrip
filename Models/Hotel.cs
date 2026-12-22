using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoTrip.Models
{
    // Sample hotel option used for comparison only.
    public class Hotel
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

        [MaxLength(80)]
        public string City { get; set; }

        public int Stars { get; set; }

        public int Price { get; set; }

        public double Rating { get; set; }

        [MaxLength(40)]
        public string Tag { get; set; }

        [MaxLength(400)]
        public string ImageUrl { get; set; }

        [MaxLength(200)]
        public string Features { get; set; }

        [ForeignKey("DestinationId")]
        public Destination Destination { get; set; }
    }
}
