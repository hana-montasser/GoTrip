using System.ComponentModel.DataAnnotations;

namespace GoTrip.Models
{
    // Login form. Gmail and password are checked on the server.
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please enter your Gmail address.")]
        [RegularExpression(@"(?i)^[A-Za-z0-9._%+\-]+@gmail\.com$",
            ErrorMessage = "Please use a Gmail address, for example name@gmail.com.")]
        [Display(Name = "Gmail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter your password.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string ReturnUrl { get; set; }
    }
}
