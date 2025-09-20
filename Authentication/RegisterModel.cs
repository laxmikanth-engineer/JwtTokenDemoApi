using System.ComponentModel.DataAnnotations;

namespace JwtDemoApi.Authentication
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "User Name is Required")]
        public required string Username { get; set; }

        [Required(ErrorMessage = "Password is Required")]
        public required string Password { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        public required string Email { get; set; }
    }
}
