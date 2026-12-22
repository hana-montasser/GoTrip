using System.ComponentModel.DataAnnotations;

namespace GoTrip.Models
{
    // Register form. The RegularExpression rules are checked on the server.
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Please enter your full name.")]
        [RegularExpression(@"^[A-Za-z\s]{3,50}$",
            ErrorMessage = "Name should be 3 to 50 letters only.")]
        [Display(Name = "Full name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Please enter your Gmail address.")]
        [RegularExpression(@"(?i)^[A-Za-z0-9._%+\-]+@gmail\.com$",
            ErrorMessage = "Please use a Gmail address, for example name@gmail.com.")]
        [Display(Name = "Gmail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter a password.")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,50}$",
            ErrorMessage = "Password should be 6 to 50 characters and include a letter and a number.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please type the password again.")]
        [Compare("Password", ErrorMessage = "The two passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; }
    }
}
