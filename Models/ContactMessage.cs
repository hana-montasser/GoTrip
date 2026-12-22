using System.ComponentModel.DataAnnotations;

namespace GoTrip.Models
{
    // Contact form record. The RegularExpression rules are checked on the server.
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [RegularExpression(@"^[A-Za-z\s]{3,50}$",
            ErrorMessage = "Name should be 3 to 50 letters only.")]
        [Display(Name = "Full name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email address.")]
        [RegularExpression(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$",
            ErrorMessage = "Please enter a valid email, for example name@email.com.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [RegularExpression(@"^$|^[0-9+\-\s]{8,15}$",
            ErrorMessage = "Phone should be 8 to 15 digits. You may use + or spaces.")]
        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Please choose a subject.")]
        [MaxLength(80)]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Please write a short message.")]
        [RegularExpression(@"^[\s\S]{10,500}$",
            ErrorMessage = "Message should be between 10 and 500 characters.")]
        public string Message { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
