using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class UserLogin
    {

        [Required(ErrorMessage = "Please indicate a username")]
        public string Username { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please indicate a Password")]
        public string Password { get; set; } = string.Empty;

    }
}
