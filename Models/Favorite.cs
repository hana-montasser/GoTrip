using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoTrip.Models
{
    // A destination saved by a logged-in user.
    public class Favorite
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string DestinationId { get; set; }

        [ForeignKey("DestinationId")]
        public Destination Destination { get; set; }
    }
}
