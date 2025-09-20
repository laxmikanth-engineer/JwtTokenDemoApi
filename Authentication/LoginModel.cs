using System.ComponentModel.DataAnnotations;

namespace JwtDemoApi.Authentication
{
    public class LoginModel
    {
        [Required(ErrorMessage ="User Name is Required")]
        public required string Username { get; set; }

        [Required(ErrorMessage ="Password is Requried")]
        public required string Password { get; set; }
    }
}
